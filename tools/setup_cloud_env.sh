#!/bin/bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
ROOT="$(cd "$SCRIPT_DIR/.." && pwd)"
TARGETS="$ROOT/solution_private.targets"
EXAMPLE="$ROOT/solution_private.targets.example"

if [ ! -f "$EXAMPLE" ]; then
    echo "error: missing $EXAMPLE" >&2
    exit 1
fi

if [ ! -f "$TARGETS" ]; then
    cp "$EXAMPLE" "$TARGETS"
    echo "Created $TARGETS from example (cloud/CI GameStubs path)."
else
    echo "Using existing $TARGETS"
fi

bash "$SCRIPT_DIR/build_stubs.sh" "$ROOT/GameStubs"
