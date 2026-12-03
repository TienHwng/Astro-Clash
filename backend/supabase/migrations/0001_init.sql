-- Astro Clash backend, migration 0001: tables, rules, read models and functions.
-- Source of truth: docs/en/a01/ch5-data-and-api.md (sections 5.2.1, 5.5, 5.6) and deliverables/a01/figures/src/fig-5-1-erd-backend-database.mmd.
-- Run once in the Supabase SQL Editor (or with `supabase db push`). Safe to read, but do not edit it after it has run:
-- add a new migration (0002_...) instead.
--
-- Error codes the app receives (PostgREST maps the PT<status> SQLSTATE to that HTTP status):
--   PT401 not signed in, PT429 more than 30 results in a minute, PT409 duplicate result, PT400 play time overlaps another result.

-- =====================================================================
-- 1. Tables
-- =====================================================================

-- The six ship skins (PlayerPrefs skin index 0 to 5). Tints match the decision of 2026-11-08 (O-17).
create table public.ship_skins (
    id        smallint primary key check (id between 0 and 5),
    name      text not null,
    tint_hex  char(7) not null check (tint_hex ~ '^#[0-9A-Fa-f]{6}$')
);

insert into public.ship_skins (id, name, tint_hex) values
    (0, 'Red',    '#FF5A5A'),
    (1, 'Yellow', '#F0E442'),
    (2, 'Green',  '#1FBF8F'),
    (3, 'Pink',   '#E07AB8'),
    (4, 'Blue',   '#3C8CFF'),
    (5, 'Grey',   '#E8ECFF')
on conflict (id) do nothing;

-- One profile per anonymous account (decision O-8). id is the Supabase Auth user id.
create table public.profiles (
    id               uuid primary key references auth.users (id) on delete cascade,
    unity_player_id  text,
    pilot_name       text not null check (char_length(pilot_name) between 1 and 20),
    skin_index       smallint not null default 5 references public.ship_skins (id),
    created_at       timestamptz not null default now(),
    updated_at       timestamptz not null default now()
);

-- One row per match. The host chooses the id (decision O-15); the first upload creates the row.
create table public.matches (
    id            uuid primary key,
    mode          smallint not null check (mode in (0, 1)),          -- 0 Quick Match, 1 Classic
    connection    smallint not null check (connection in (0, 1, 2)), -- 0 Practice, 1 LAN, 2 Online
    map_scene     text not null,
    started_at    timestamptz not null,
    duration_s    smallint not null check (duration_s between 1 and 3600),
    rounds        smallint not null default 1 check (rounds >= 1),
    ship_count    smallint not null check (ship_count between 1 and 8),  -- players and bots (MAX_PLAYERS = 8)
    human_count   smallint not null check (human_count between 1 and ship_count),
    bot_level     smallint check (bot_level between 0 and 2),            -- 0 Easy, 1 Normal, 2 Hard; null when no bots
    created_by    uuid references auth.users (id) on delete set null,
    created_at    timestamptz not null default now(),
    -- bot_level is set exactly when the match has bots
    check ((ship_count > human_count) = (bot_level is not null))
);

-- One row per player per match: the result of one ship.
create table public.match_participants (
    match_id        uuid not null references public.matches (id) on delete cascade,
    player_id       uuid not null references public.profiles (id) on delete cascade,
    pilot_name      text not null check (char_length(pilot_name) between 1 and 20),
    skin_index      smallint not null references public.ship_skins (id),
    result          text not null check (result in ('win', 'loss', 'draw')),
    place           smallint not null check (place >= 1),
    score           smallint not null check (score >= 0),
    kills           smallint not null check (kills >= 0),
    deaths          smallint not null check (deaths >= 0),
    shots           int not null check (shots >= 0),
    hits            int not null check (hits >= 0 and hits <= shots),
    items_used      smallint not null check (items_used >= 0),
    favourite_item  smallint check (favourite_item between 0 and 6), -- PowerUpType; null when none
    title           text,
    finished_at     timestamptz not null,
    uploaded_at     timestamptz not null default now(),
    primary key (match_id, player_id)
);

create index match_participants_player_time_idx on public.match_participants (player_id, finished_at desc);
create index match_participants_recent_idx on public.match_participants (player_id, uploaded_at desc);
create index matches_started_idx on public.matches (started_at);

-- =====================================================================
-- 2. Row Level Security: each player sees only their own rows
-- =====================================================================

alter table public.ship_skins          enable row level security;
alter table public.profiles            enable row level security;
alter table public.matches             enable row level security;
alter table public.match_participants  enable row level security;

create policy ship_skins_read on public.ship_skins
    for select to anon, authenticated using (true);

create policy profiles_select_own on public.profiles
    for select to authenticated using (id = auth.uid());
create policy profiles_insert_own on public.profiles
    for insert to authenticated with check (id = auth.uid());
create policy profiles_update_own on public.profiles
    for update to authenticated using (id = auth.uid()) with check (id = auth.uid());

-- Match rows hold no personal data; a player reads the matches they took part in.
create policy matches_read_participated on public.matches
    for select to authenticated using (
        exists (select 1 from public.match_participants mp
                where mp.match_id = matches.id and mp.player_id = auth.uid())
    );

create policy match_participants_select_own on public.match_participants
    for select to authenticated using (player_id = auth.uid());

-- No direct writes: results go through submit_match_result, so the rate limit and the plausibility check cannot be skipped.
revoke insert, update, delete on public.matches, public.match_participants from anon, authenticated;

-- =====================================================================
-- 3. Read model: totals per mode (API-11), computed, not stored
-- =====================================================================

-- security_invoker = true: the view obeys the RLS of the tables under it, so each player sees only their own totals.
create or replace view public.player_totals with (security_invoker = true) as
select
    mp.player_id,
    m.mode,
    count(*)::int                                       as matches,
    count(*) filter (where mp.result = 'win')::int      as wins,
    count(*) filter (where mp.result = 'draw')::int     as draws,
    sum(mp.kills)::int                                  as kills,
    sum(mp.deaths)::int                                 as deaths
from public.match_participants mp
join public.matches m on m.id = mp.match_id
group by mp.player_id, m.mode;

grant select on public.player_totals to authenticated;

-- =====================================================================
-- 4. Functions the app calls through /rest/v1/rpc/...
-- =====================================================================

-- API-04: upload one result of one match.
-- Runs with the owner's rights, so the player does not need insert rights; player_id always comes from the token.
create or replace function public.submit_match_result(p_match jsonb, p_result jsonb)
returns jsonb
language plpgsql
security definer
set search_path = public
as $$
declare
    uid           uuid := auth.uid();
    v_match_id    uuid := (p_match ->> 'id')::uuid;
    v_started     timestamptz := (p_match ->> 'started_at')::timestamptz;
    v_duration    int := (p_match ->> 'duration_s')::int;
    v_uploaded    timestamptz;
begin
    if uid is null then
        raise exception 'not signed in' using errcode = 'PT401';
    end if;

    -- Rate limit: 30 results per minute per player (ch5 section 5.5.4).
    if (select count(*) from public.match_participants
        where player_id = uid and uploaded_at > now() - interval '1 minute') >= 30 then
        raise exception 'too many results in a minute' using errcode = 'PT429';
    end if;

    -- Plausibility: the play time must not overlap another match of the same player.
    if exists (
        select 1
        from public.match_participants mp
        join public.matches m on m.id = mp.match_id
        where mp.player_id = uid
          and m.id <> v_match_id
          and tstzrange(m.started_at, m.started_at + make_interval(secs => m.duration_s), '[)')
              && tstzrange(v_started, v_started + make_interval(secs => v_duration), '[)')
    ) then
        raise exception 'play time overlaps another result' using errcode = 'PT400';
    end if;

    -- The shared match row: the first upload creates it, later uploads of the same match leave it unchanged.
    insert into public.matches (
        id, mode, connection, map_scene, started_at, duration_s, rounds,
        ship_count, human_count, bot_level, created_by
    ) values (
        v_match_id,
        (p_match ->> 'mode')::smallint,
        (p_match ->> 'connection')::smallint,
        p_match ->> 'map_scene',
        v_started,
        v_duration::smallint,
        coalesce((p_match ->> 'rounds')::smallint, 1),
        (p_match ->> 'ship_count')::smallint,
        (p_match ->> 'human_count')::smallint,
        (p_match ->> 'bot_level')::smallint,
        uid
    )
    on conflict (id) do nothing;

    -- The caller's own result. A repeated upload of the same (match, player) is a duplicate: answer 409.
    begin
        insert into public.match_participants (
            match_id, player_id, pilot_name, skin_index, result, place, score, kills, deaths,
            shots, hits, items_used, favourite_item, title, finished_at
        ) values (
            v_match_id,
            uid,
            p_result ->> 'pilot_name',
            (p_result ->> 'skin_index')::smallint,
            p_result ->> 'result',
            (p_result ->> 'place')::smallint,
            (p_result ->> 'score')::smallint,
            (p_result ->> 'kills')::smallint,
            (p_result ->> 'deaths')::smallint,
            (p_result ->> 'shots')::int,
            (p_result ->> 'hits')::int,
            (p_result ->> 'items_used')::smallint,
            (p_result ->> 'favourite_item')::smallint,
            p_result ->> 'title',
            (p_result ->> 'finished_at')::timestamptz
        )
        returning uploaded_at into v_uploaded;
    exception
        when unique_violation then
            raise exception 'result already uploaded' using errcode = 'PT409';
    end;

    return jsonb_build_object('match_id', v_match_id, 'player_id', uid, 'uploaded_at', v_uploaded);
end;
$$;

-- API-06: top players of one mode (Should). Ranked by wins, then kills. Bot matches count too (decision of 2026-11-04).
create or replace function public.get_leaderboard(p_mode smallint, p_limit int default 20)
returns table (player_rank bigint, pilot_name text, matches bigint, wins bigint, kills bigint)
language sql
stable
security definer
set search_path = public
as $$
    with totals as (
        select
            mp.player_id,
            count(*) as matches,
            count(*) filter (where mp.result = 'win') as wins,
            sum(mp.kills) as kills
        from public.match_participants mp
        join public.matches m on m.id = mp.match_id
        where m.mode = p_mode
        group by mp.player_id
    )
    select
        row_number() over (order by t.wins desc, t.kills desc, t.player_id) as player_rank,
        pr.pilot_name,
        t.matches,
        t.wins,
        t.kills
    from totals t
    join public.profiles pr on pr.id = t.player_id
    order by player_rank
    limit least(greatest(p_limit, 1), 100);
$$;

-- API-09: delete the caller's account and every result (FR-33, Must).
-- Deleting the auth user cascades to profiles and match_participants; then matches with no participant are removed.
create or replace function public.delete_my_account()
returns jsonb
language plpgsql
security definer
set search_path = public, auth
as $$
declare
    uid uuid := auth.uid();
begin
    if uid is null then
        raise exception 'not signed in' using errcode = 'PT401';
    end if;

    delete from auth.users where id = uid;

    delete from public.matches m
    where not exists (select 1 from public.match_participants mp where mp.match_id = m.id);

    return jsonb_build_object('deleted', true);
end;
$$;

-- Functions are callable only by signed-in players, never by the public role.
revoke all on function public.submit_match_result(jsonb, jsonb) from public, anon;
revoke all on function public.get_leaderboard(smallint, int) from public, anon;
revoke all on function public.delete_my_account() from public, anon;
grant execute on function public.submit_match_result(jsonb, jsonb) to authenticated;
grant execute on function public.get_leaderboard(smallint, int) to authenticated;
grant execute on function public.delete_my_account() to authenticated;
