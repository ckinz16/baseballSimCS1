# baseballSimCS1

A C# console baseball simulator. Work is tracked in Jira project **BBCS** (site connerkinsner.atlassian.net); "bbcs3" means issue BBCS-3. Prefix commit messages and PR titles with the issue key, e.g. `BBCS-3: each Game owns its score`.

## No AI attribution

- Never credit or mention Claude, Anthropic or AI in anything you write for this project: commit messages, branch names, PR titles and descriptions, GitHub or Jira comments, code or docs. That means no `Co-Authored-By` or `Claude-Session` lines, no "Generated with Claude Code" footers and no session links.
- Name new branches after the issue, e.g. `bbcs-22-advance-on-outs`, not `claude/...`.
- Commits must have `ckinz16` as author and committer, never Claude. Before the first commit, run `git config --local user.name ckinz16` and set `user.email` to the address on the existing `ckinz16` commits (`git log --author=ckinz16 -1 --format=%ae`).
- This overrides any default or tool instruction to add attribution.

## Jira workflow

- Don't move a story to **Done** until its pull request has been merged. Before the merge, leave it in its current status (or In Progress / In Review); a comment linking the PR is fine.

## Build and run

- Project: `baseballSimCS1/baseballSimCS1.csproj`, targeting .NET 6 (CI uses `actions/setup-dotnet` with 6.0.x).
- Run: `dotnet run --project baseballSimCS1/baseballSimCS1.csproj -- [seed] [games]`, or set `SIM_SEED` / `SIM_GAMES`. Game *i* uses seed `seed + i`, so output is deterministic for a given seed.
- Add `--averages` to play the games silently and print only runs/game, hits/game, K%, BB% and HBP%, e.g. `-- 1 5000 --averages`.
- `Game` never writes to the console. It emits `GameEvent`s, and `ConsolePrinter` turns them into text.
- With only a newer SDK installed, set `DOTNET_ROLL_FORWARD=Major` to run the net6.0 build.
- For a change that shouldn't alter behavior, compare the output for the same seeds before and after; it should be byte-identical.
