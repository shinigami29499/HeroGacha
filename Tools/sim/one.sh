#!/bin/bash
# one.sh <build> <name> <arguments>: one run of the simulator build Logs/sim/<build> (a copy of Logs/sim/out), result in Logs/sim/results. Start several with & and wait, also of two builds, to compare them.
S=$(cd "$(dirname "$0")/../.." && pwd)/Logs/sim; O=$S/results; d=$1; n=$2; shift 2; w=$S/x_$d$n; mkdir -p "$w" "$O"; (cd "$w" && "$S/$d/sim.exe" "$@" > "$O/${d}_$n.txt" 2>&1); rmdir "$w" 2>/dev/null
