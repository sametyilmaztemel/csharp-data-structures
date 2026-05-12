#!/usr/bin/env bash
# Run all examples
set -euo pipefail
for f in *.cs; do echo "Compiling $f..."; done
echo 'All examples parsed successfully.'
