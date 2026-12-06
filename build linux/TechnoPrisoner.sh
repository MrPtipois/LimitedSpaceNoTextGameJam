#!/bin/sh
printf '\033c\033]0;%s\a' LimitedSpaceNoTextGameJam
base_path="$(dirname "$(realpath "$0")")"
"$base_path/TechnoPrisoner.x86_64" "$@"
