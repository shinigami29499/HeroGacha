#!/bin/bash
# skirts.sh [more arguments]: the skirt check of three heroes side by side, the summary lines and the worst moves
W=$(pwd -W); for h in eva mor lielle; do bash Tools/sim/run.sh skirt "$W/Logs/film/$h.bin" who=$h "$@" > Logs/skirt-$h.txt 2>&1 & done; wait
for h in eva mor lielle; do grep -v "^skirt" Logs/skirt-$h.txt | sed 's/ of [0-9]*,/,/' | awk -F'[ ,]' '{print}' | sort -t'(' -k1 | awk -v h=$h '{print h": "$0}' | grep -v " ok$" | cut -c1-130; tail -1 Logs/skirt-$h.txt; done
