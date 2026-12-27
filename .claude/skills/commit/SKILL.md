---
name: commit
description: How to commit and deliver changes in this repo. Use whenever you are about to commit, push, open a pull request or merge, or when the user asks to "commit", "subir", "abrir la PR" or "hacer el commit". Splits the work into one commit per area (CI, infra, tooling, API, UI, clients, docs) and takes everything to main through a pull request.
---

# Commits and pull requests

Commit or open a pull request only when the user asks. Push every commit right away, without waiting to be asked (CLAUDE.md, "Push every commit"). Never merge a pull request unless the user asks for that merge.

## 1. Branch, never main

`main` is protected by the ruleset "only pr for main": no direct push, no force-push, no deletion, and nobody can bypass it, admins included. All work goes on a branch and reaches `main` through a pull request.

- If you are on `main`, create a branch from the remote main first: `git fetch GMechaSoft && git switch -c <type>/<topic> GMechaSoft/main` (e.g. `feat/hu-0014-loan-schedule`, `fix/...`, `docs/...`, `chore/...`, `ci/...`).
- The remote is `GMechaSoft`, not `origin`.

## 2. One commit per area

Group the changed files (`git status --porcelain`) by area and make one commit per group that has changes, in this order:

| Order | Area | Prefix | Files |
|---|---|---|---|
| 1 | CI/CD | `ci:` | `.github/` (workflows, PR templates) |
| 2 | Infrastructure | `build:` | `docker-compose*.yml`, `docker/`, `scripts/`, `**/Dockerfile`, `finance-app-ui/nginx.conf` |
| 3 | Repo tooling | `chore:` | `.editorconfig`, `.gitignore`, `.gitattributes`, `.prettierignore`, `.vscode/`, `.claude/skills/` |
| 4 | Backend | `feat(api):`, `fix(api):`, `refactor(api):`, `test(api):` | `finance-app-api/` |
| 5 | Frontend | `feat(ui):`, `fix(ui):`, … | `finance-app-ui/` except its Dockerfile and `nginx.conf` |
| 6 | Local mobile app (#40) | `feat(mobile):`, … | its folder, once it exists |
| 7 | Documentation | `docs:` | `docs/` (English and `docs/es/` together), `CLAUDE.md`, `README*.md` |

Rules:
- The pull request as a whole must build and pass all tests; a single commit doesn't have to. So split by area even when one commit alone would fail (the UI commit without the API one, or an EF migration in its own commit after the model change, which alone fails `PostgreSqlModelTests`). Run the checks on the last commit of the branch before opening or updating the pull request.
- A file that fits no row gets its own sensible group; don't drop it into an unrelated commit. Check that every changed file ended up in a commit: `git status` must be clean at the end.
- `README_DOCKER.md` may go with the infrastructure commit when that is the only reason it changed.
- Inside one area, split further when the changes are unrelated (two stories, a refactor and a feature).
- Never commit secrets (`.env*`, credentials) or local state (`.playwright-mcp/`, screenshots, `graphify-out/`).

## 3. Messages

- English, Conventional Commits style: `<prefix> <summary>` with the story id when there is one, e.g. `feat(api): loan conditions and amortization schedule (HU-0014, part 1)`.
- The body says what changed and why, as short bullets.
- End every message with the attribution lines that the session gives for commits.
- Write the message with a heredoc (`git commit -F - <<'EOF' … EOF`) so quotes and line breaks survive.

## 4. Push and pull request

- `git push -u GMechaSoft <branch>`. After rewriting a branch's history, use `git push --force-with-lease=<branch>:<old sha>`, never a plain `--force`. Only for feature branches: `main` rejects it anyway.
- Open the pull request against `main` with `gh pr create --base main`:
  - Title: the main change.
  - Body: what changes, what is left out, how it was verified (test counts, manual checks), and the issue: `Refs #N`, or `Part of #N` for one part of a story. Never `Closes #N`: a merged story still needs the author's manual review (section 6). End with the attribution lines that the session gives for pull requests.
- There is no CI yet, so run the checks locally on the branch's last commit before opening or updating it: `dotnet test finance-app-api.slnx` from `finance-app-api/`, and `npx ng test --watch=false` plus `npm run build` from `finance-app-ui/`.
- After the merge, the work log entry ("in progress, not merged") is updated through another pull request, because `main` takes no direct push.

## 5. Delete the branch after the merge

A merged branch is not kept, neither on GitHub nor locally.

- When you merge, use `gh pr merge <n> --merge --delete-branch`. When the author merged it, delete it as soon as you know: `git push GMechaSoft --delete <branch>` and `git branch -d <branch>`.
- First check that nothing is left out: `git fetch --prune GMechaSoft && git log GMechaSoft/main..<branch>` must be empty, for the local and the remote branch. Otherwise keep it and tell the author.
- Use `git branch -d`, never `-D`. If the branch is checked out, switch to an up-to-date `main` first without losing uncommitted changes.
- Before deleting a branch that is the base of another pull request, change that pull request's base to `main`.

## 6. Story review after the merge

The board is the project "@GMechaSoft's finance-app" (number 4, owner `GMechaSoft`; columns Backlog, Ready, In progress, In review, Done).

1. When work on a story starts, move it to "In progress".
2. After the merge, move it to "In review" and leave the issue open. The author tests it by hand on the test instance (`docker compose up -d --build` from the repository root, UI on :4201), never on the real one.
3. Only when the author approves it, close the issue and move it to "Done".
4. If the test finds that the story was built wrong, reopen the same issue instead of opening a new one: keep its old text in a comment, rewrite the body with the new criteria and move it back to "In progress" (or "Ready" when the work has not started). A new issue is only for new scope.

Moving an item: `gh project item-list 4 --owner GMechaSoft --format json` gives the item id, `gh project field-list 4 --owner GMechaSoft --format json` the `Status` field and option ids, and `gh project item-edit --project-id <id> --id <item> --field-id <field> --single-select-option-id <option>` sets it.
