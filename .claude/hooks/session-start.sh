#!/usr/bin/env bash
# SessionStart hook: shows the agent what the team has done recently, so work pushed from other machines is not missed.
# Claude Code adds everything this script prints to the agent's context. It never fails the session:
# without network or git it prints what this machine already has.

cd "${CLAUDE_PROJECT_DIR:-.}" || exit 0
git rev-parse --git-dir >/dev/null 2>&1 || exit 0

LOG_DIR="docs/worklog"
OLD_LOG_DIR="Docs/worklog"  # the folder was "Docs" until 2026-11-02; branches made before that still use it
MAX_ENTRIES=6       # newest entries to show
MAX_LINES=30        # lines shown per entry
MAX_BRANCHES=8      # recently pushed branches to show

git_q() { git -c core.quotePath=false "$@" 2>/dev/null; }

# Fetch so entries pushed from other machines are visible. Never prompt for credentials.
if GIT_TERMINAL_PROMPT=0 git fetch --quiet --prune origin >/dev/null 2>&1; then
	fetch_note="fetched from origin just now"
else
	fetch_note="could not fetch, showing what this machine already has"
fi

echo "# Team Progress"
echo
echo "Newest entries from \`$LOG_DIR\` on every branch ($fetch_note). Current branch: \`$(git_q branch --show-current)\`."
echo

# Entry files committed on any local or remote branch, plus new ones not committed yet on this machine.
# File names start with the date, so a reverse sort puts the newest first. An entry found under both spellings of
# the folder is shown once, from docs/ (in a reverse sort "docs/" comes before "Docs/").
entries=$(
	{
		git_q log --branches --remotes --format= --name-only -- "$LOG_DIR" "$OLD_LOG_DIR"
		git_q ls-files --others --exclude-standard -- "$LOG_DIR" "$OLD_LOG_DIR"
	} | grep -E "^[Dd]ocs/worklog/[0-9]{4}-[0-9]{2}-[0-9]{2}-[^/]+\.md$" \
		| awk -F/ '{ print $NF "\t" $0 }' | sort -r | awk -F'\t' '!seen[$1]++ { print $2 }' | head -n "$MAX_ENTRIES"
)

if [ -z "$entries" ]; then
	echo "No worklog entries yet."
else
	while IFS= read -r path; do
		if [ -f "$path" ]; then
			# The file is in this working tree: show this copy (it may hold uncommitted edits).
			where="in this working tree"
			content=$(head -n "$MAX_LINES" "$path")
		else
			# The file is only on another branch: show it from the newest commit that touched it.
			commit=$(git_q log --branches --remotes -1 --format=%H -- "$path")
			content=$(git_q show "$commit:$path" | head -n "$MAX_LINES")
			[ -z "$content" ] && continue    # deleted on that branch
			branches=$(git_q branch -a --contains "$commit" --format='%(refname:short)' | head -n 3 | paste -sd ',' -)
			where="on ${branches:-another branch}"
		fi
		echo "---"
		echo "Entry \`$path\` ($where):"
		echo
		echo "$content"
		echo
	done <<< "$entries"
fi

echo "---"
echo "Recently pushed branches:"
git_q for-each-ref --sort=-committerdate --count="$((MAX_BRANCHES + 1))" \
	--format='- %(committerdate:short) `%(refname:lstrip=3)` by %(authorname): %(subject)' refs/remotes/origin \
	| grep -v '`HEAD`' | head -n "$MAX_BRANCHES"
echo
echo "Before starting, check that the task does not overlap the work above. After finishing big work, run \`/handoff\` (rules in \`$LOG_DIR/README.md\`)."
exit 0
