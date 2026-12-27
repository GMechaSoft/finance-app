---
name: tunnel
description: Opens or closes a Cloudflare quick tunnel to the TEST instance (UI on :4201) so the author can try the app from outside the local network, e.g. from a phone. Use when the user asks to "abrir el túnel", "exponer el 4201", "dame la URL de cloudflare", or to close it ("cierra el túnel").
---

# Tunnel to the test instance

A quick tunnel gives the test instance a public `https://<random>.trycloudflare.com` URL. Anyone with the URL can reach it while it is open, so it is only ever for the test instance.

## Rules

- Only `http://localhost:4201` (the test instance, plain `docker compose`). Never the real instance (`:4200`, `docker-compose.real.yml`), the API port or pgAdmin, even if asked in passing: say why and stop.
- Never block the session: always run the tunnel as a background command.
- One tunnel at a time. If one this session opened is still running, report its URL instead of opening another.

## Open

1. Check that the test instance answers: `curl -s -o /dev/null -w "%{http_code}" http://localhost:4201/login` must give `200`. If not, say so (the user may want it rebuilt with `docker compose up -d --build` from the repository root) and do not open the tunnel.
2. Run in the background (Bash `run_in_background: true`), with the log in the session's scratchpad:

   ```bash
   cloudflared tunnel --url http://localhost:4201 --protocol http2 > <scratchpad>/tunnel.log 2>&1
   ```

3. Read the URL from the log, waiting up to ~40 s:

   ```bash
   for i in $(seq 1 20); do U=$(grep -oE "https://[a-z0-9-]+\.trycloudflare\.com" <scratchpad>/tunnel.log | head -1); [ -n "$U" ] && break; sleep 2; done; echo "$U"
   ```

4. Check it through the tunnel (a few seconds after the URL appears): `curl -s -o /dev/null -w "%{http_code}" "$U/login"` should give `200`. If it fails, show the last lines of the log.
5. Report briefly, in Spanish: the URL, that it points only to the test instance, that it is public while open, and that it changes every time it is opened.

## Close

Stop the background task you started (by its task id) or, if that id is gone, the `cloudflared` process whose command line has `--url http://localhost:4201`. Do not kill other `cloudflared` processes. Confirm that the URL no longer answers.
