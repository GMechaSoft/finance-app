---
name: commit
description: How to commit and deliver changes in this repo. Use whenever you are about to commit, push, open a pull request or merge, or when the user asks to "commit", "subir", "abrir la PR" or "hacer el commit". Splits the work into one commit per area (CI, infra, tooling, API, UI, clients, docs) and takes everything to main through a pull request.
---

# Commits and pull requests

Commit, push or open a pull request only when the user asks. Never merge a pull request unless the user asks for that merge.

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
| 6 | Mobile clients | `feat(clients):`, … | `finance-app-clients/` |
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
  - Body: what changes, what is left out, how it was verified (test counts, manual checks), and the issue: `Closes #N` only when the pull request finishes the story, `Part of #N` otherwise. End with the attribution lines that the session gives for pull requests.
- There is no CI yet, so run the checks locally on the branch's last commit before opening or updating it: `dotnet test finance-app-api.slnx` from `finance-app-api/`, and `npx ng test --watch=false` plus `npm run build` from `finance-app-ui/`.
- After the merge, the work log entry ("in progress, not merged") is updated through another pull request, because `main` takes no direct push.
