# Hand-placed use case diagram (Figure 2.1), same use cases and relations as the PlantUML source of chapter 2.
# Writes fig-2-1-use-case-diagram.html (an SVG page) that Chrome exports to PNG.
import html

W = 1300
LX, RX = 480, 835          # centres of the left and right use case columns
RXL, RXR = 178, 150        # half widths
RY = 25                    # half height
ROW = 70
GROUP_X0, GROUP_X1 = 285, 1000
SYS_X0, SYS_X1 = 250, 1030
HOST_BUS, PLAYER_BUS, EXT_BUS = 168, 206, 1105
ACT_X, EXT_X = 88, 1195

bands = [
    ("Get into a match", [("UC-03", "Host a LAN match", "L"), ("UC-05", "Create an online room", "L"),
                          ("UC-02", "Play Offline vs Bot", "L"), ("UC-07", "Configure and start the match", "L"),
                          ("UC-04", "Join a LAN match", "L"), ("UC-06", "Find and join an online room", "L")]),
    ("Profile and help", [("UC-01", "Set up the pilot profile", "L"), ("UC-16", "Change settings", "L"),
                          ("UC-17", "Learn the controls", "L")]),
    ("In the match", [("UC-09", "Play a Quick Match", "L"), ("UC-08", "Control the ship", "L"),
                      ("UC-10", "Play a Classic match", "L"), ("UC-12", "Pause or leave a match", "L"),
                      ("UC-18", "Bot plays a match", "L")]),
    ("After the match", [("UC-11", "View results and vote for a rematch", "L"),
                         ("UC-14", "Sync and view match history", "L"), ("UC-15", "View the leaderboard", "L")]),
]

host_uc = ["UC-03", "UC-05", "UC-02", "UC-07"]
player_uc = ["UC-04", "UC-06", "UC-01", "UC-16", "UC-17", "UC-09", "UC-08", "UC-10", "UC-12", "UC-11", "UC-14", "UC-15"]
bot_uc = ["UC-18"]
ugs_uc = ["UC-05", "UC-07", "UC-06"]
be_uc = ["UC-01", "UC-14", "UC-15"]

pos = {}
groups = []
y = 92
for title, items in bands:
    top = y
    y += 62
    for uc, name, col in items:
        pos[uc] = (LX, y, name)
        y += ROW
    y += -ROW + RY + 22
    groups.append((title, top, y))
    y += 22
# UC-13 sits in the right column, between the two matches it extends.
pos["UC-13"] = (RX, (pos["UC-09"][1] + pos["UC-10"][1]) / 2, "Recover from a lost connection")
H = y + 40

out = []
A = out.append
A(f'<svg xmlns="http://www.w3.org/2000/svg" width="{W}" height="{H}" viewBox="0 0 {W} {H}" '
  'font-family="Arial, Helvetica, sans-serif">')
A('<defs><marker id="open" viewBox="0 0 12 12" refX="11" refY="6" markerWidth="11" markerHeight="11" orient="auto">'
  '<path d="M1,1 L11,6 L1,11" fill="none" stroke="#222" stroke-width="1.4"/></marker>'
  '<marker id="tri" viewBox="0 0 14 14" refX="13" refY="7" markerWidth="16" markerHeight="16" orient="auto">'
  '<path d="M1,1 L13,7 L1,13 Z" fill="#fff" stroke="#222" stroke-width="1.4"/></marker></defs>')
A(f'<rect width="{W}" height="{H}" fill="#fff"/>')

# System boundary and groups
A(f'<rect x="{SYS_X0}" y="40" width="{SYS_X1 - SYS_X0}" height="{H - 70}" fill="none" stroke="#222" stroke-width="1.6" rx="4"/>')
A(f'<text x="{(SYS_X0 + SYS_X1) / 2}" y="68" font-size="18" font-weight="bold" text-anchor="middle">Astro Clash (mobile app)</text>')
for title, top, bottom in groups:
    A(f'<rect x="{GROUP_X0}" y="{top}" width="{GROUP_X1 - GROUP_X0}" height="{bottom - top}" fill="#fafafa" stroke="#777" stroke-width="1.1" rx="3"/>')
    A(f'<text x="{GROUP_X0 + 12}" y="{top + 24}" font-size="15" font-weight="bold" fill="#333">{title}</text>')


def line(x1, y1, x2, y2, extra=''):
    A(f'<line x1="{x1}" y1="{y1}" x2="{x2}" y2="{y2}" stroke="#222" stroke-width="1.3" {extra}/>')


def poly(points, extra=''):
    p = ' '.join(f'{x},{y}' for x, y in points)
    A(f'<polyline points="{p}" fill="none" stroke="#222" stroke-width="1.3" {extra}/>')


def left_edge(uc):
    x, y, _ = pos[uc]
    return x - (RXL if x == LX else RXR), y


def right_edge(uc):
    x, y, _ = pos[uc]
    return x + (RXL if x == LX else RXR), y


def actor(x, y, label, sub=None):
    A(f'<circle cx="{x}" cy="{y - 34}" r="11" fill="#f3f3f3" stroke="#222" stroke-width="1.5"/>')
    line(x, y - 23, x, y + 8)
    line(x - 20, y - 12, x + 20, y - 12)
    line(x, y + 8, x - 15, y + 32)
    line(x, y + 8, x + 15, y + 32)
    A(f'<text x="{x}" y="{y + 52}" font-size="15" font-weight="bold" text-anchor="middle">{label}</text>')
    if sub:
        A(f'<text x="{x}" y="{y + 70}" font-size="13" text-anchor="middle" fill="#444">{html.escape(sub)}</text>')


# Actor positions
host_y = (pos["UC-03"][1] + pos["UC-07"][1]) / 2
player_y = (pos["UC-04"][1] + pos["UC-15"][1]) / 2
bot_y = pos["UC-18"][1]
ugs_y = (pos["UC-05"][1] + pos["UC-06"][1]) / 2
be_y = (pos["UC-01"][1] + pos["UC-15"][1]) / 2


def bus(actor_x, actor_y, bus_x, ucs):
    ys = [pos[u][1] for u in ucs] + [actor_y]
    line(actor_x + 24, actor_y, bus_x, actor_y)
    line(bus_x, min(ys), bus_x, max(ys))
    for u in ucs:
        x, yy = left_edge(u)
        line(bus_x, yy, x, yy)
    A(f'<circle cx="{bus_x}" cy="{actor_y}" r="3" fill="#222"/>')


bus(ACT_X, host_y, HOST_BUS, host_uc)
bus(ACT_X, player_y, PLAYER_BUS, player_uc)
# Bot: its line crosses the Player bus, drawn with a small hop.
bx, by = left_edge("UC-18")
line(ACT_X + 24, bot_y, PLAYER_BUS - 7, bot_y)
A(f'<path d="M{PLAYER_BUS - 7},{bot_y} A7,7 0 0 1 {PLAYER_BUS + 7},{bot_y}" fill="none" stroke="#222" stroke-width="1.3"/>')
line(PLAYER_BUS + 7, bot_y, bx, by)

# Host is a Player: generalisation from Host down to Player.
line(ACT_X, host_y + 76, ACT_X, player_y - 50, 'marker-end="url(#tri)"')


def ext_bus(ex_y, ucs):
    ys = [pos[u][1] for u in ucs] + [ex_y]
    line(EXT_BUS, min(ys), EXT_BUS, max(ys))
    for u in ucs:
        x, yy = right_edge(u)
        line(x, yy, EXT_BUS, yy)
    line(EXT_BUS, ex_y, EXT_X - 24, ex_y)
    A(f'<circle cx="{EXT_BUS}" cy="{ex_y}" r="3" fill="#222"/>')


ext_bus(ugs_y, ugs_uc)
ext_bus(be_y, be_uc)

# Use cases
for uc, (x, yy, name) in pos.items():
    rx = RXL if x == LX else RXR
    A(f'<ellipse cx="{x}" cy="{yy}" rx="{rx}" ry="{RY}" fill="#f3f3f3" stroke="#333" stroke-width="1.4"/>')
    A(f'<text x="{x}" y="{yy + 5}" font-size="14.5" text-anchor="middle"><tspan font-weight="bold">{uc}</tspan> {html.escape(name)}</text>')


def dashed_v(src, dst, label):
    x, y1, _ = pos[src]
    _, y2, _ = pos[dst]
    sy = y1 + RY if y2 > y1 else y1 - RY
    ey = y2 - RY if y2 > y1 else y2 + RY
    line(x, sy, x, ey, 'stroke-dasharray="6,4" marker-end="url(#open)"')
    A(f'<text x="{x + 10}" y="{(sy + ey) / 2 + 5}" font-size="12.5" fill="#222">{html.escape(label)}</text>')


dashed_v("UC-02", "UC-07", "«include»")
dashed_v("UC-09", "UC-08", "«include»")
dashed_v("UC-10", "UC-08", "«include»")
dashed_v("UC-11", "UC-14", "«include» (save the result)")

# UC-13 extends both matches
x13, y13 = left_edge("UC-13")
for target in ("UC-09", "UC-10"):
    tx, ty = right_edge(target)
    line(x13, y13, tx + 4, ty, 'stroke-dasharray="6,4" marker-end="url(#open)"')
A(f'<text x="{RX}" y="{y13 - RY - 10}" font-size="12.5" text-anchor="middle">«extend» (connection lost)</text>')

actor(ACT_X, host_y, "Host")
actor(ACT_X, player_y, "Player")
actor(ACT_X, bot_y, "AI Bot", "«system»")
actor(EXT_X, ugs_y, "Unity Lobby / Relay", "«external»")
actor(EXT_X, be_y, "Backend", "«external»")
A('</svg>')

open('fig-2-1-use-case-diagram.html', 'w', encoding='utf-8').write(
    f'<!doctype html><html><head><meta charset="utf-8"><style>body{{margin:0;background:#fff}}</style></head><body>{"".join(out)}</body></html>')
print(W, int(H))
