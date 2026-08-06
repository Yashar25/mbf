#!/bin/sh
mkdir -p /app/uploads /app/uploads/Reports
chown -R app:app /app/uploads /app/uploads/Reports
chmod -R 777 /app/uploads /app/uploads/Reports  # برای تست، 777 بازه، بعداً محدود کن
exec dotnet Scratch Catch.API.dll "$@"