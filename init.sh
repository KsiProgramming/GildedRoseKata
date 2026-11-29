#!/usr/bin/env sh
set -eu

dotnet build GildedRoseKata.sln --no-restore --verbosity quiet
