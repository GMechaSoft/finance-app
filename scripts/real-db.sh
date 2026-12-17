#!/usr/bin/env bash
# Backs up and restores the real database (docker-compose.real.yml).
#   scripts/real-db.sh backup           -> backups/finance-real-<date>.dump
#   scripts/real-db.sh restore <file>   -> replaces the real data with that backup
set -euo pipefail
cd "$(dirname "$0")/.."
umask 077

DB=finance-real.database
compose() { docker compose --env-file .env.real "$@"; }

backup() {
    mkdir -p backups
    local file
    file="backups/finance-real-$(date +%Y-%m-%d-%H%M%S).dump"
    # Written under another name first, so a failed backup never looks like a good one.
    docker exec "$DB" pg_dump -U postgres -Fc Finance > "$file.partial"
    docker exec -i "$DB" pg_restore --list < "$file.partial" > /dev/null
    mv "$file.partial" "$file"
    echo "Backup: $PWD/$file"
}

restore() {
    local file=${1:?usage: scripts/real-db.sh restore <file>}
    docker exec -i "$DB" pg_restore --list < "$file" > /dev/null
    echo "This replaces ALL the real data with: $file"
    read -rp 'Type "restore" to continue: ' answer
    [ "$answer" = restore ] || { echo "Cancelled."; exit 1; }
    backup
    compose stop finance.api
    # One transaction: if it fails, the data stays as it was.
    docker exec -i "$DB" pg_restore -U postgres -d Finance --clean --if-exists --single-transaction < "$file" \
        || { compose start finance.api; echo "Restore failed, nothing changed."; exit 1; }
    compose start finance.api
    echo "Restored."
}

case "${1:-}" in
    backup) backup ;;
    restore) restore "${2:-}" ;;
    *) sed -n '2,4s/^# \{0,1\}//p' "$0"; exit 1 ;;
esac
