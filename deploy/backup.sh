#!/bin/sh
# Runs in the backup container. Keeps 14 days of the database, and a copy of every uploaded file.
set -eu
umask 077
name="database-$(date -u +%Y-%m-%d-%H%M%S).dump"

pg_dump --format=custom --file="/backups/$name.part"
mv "/backups/$name.part" "/backups/$name"

# Uploaded files never change, so only the new ones are copied.
mkdir -p /backups/uploads
cp -Ru /uploads/. /backups/uploads/

find /backups -maxdepth 1 -name 'database-*' -mtime +13 -delete
echo "Backup ready: $name"
