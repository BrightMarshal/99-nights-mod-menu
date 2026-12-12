#!/bin/sh
set -eu
while IFS= read -r line; do
  printf '%s\n' "$line"
done < presets.txt
# d4j3-be80
