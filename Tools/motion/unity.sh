#!/bin/bash
# unity.sh begin <commit> | alone | calls | moves | falls | field | figures | celestia | err | end: the motion lead's turn for Evamor and Celestia's stance. Only on the release lead's word.
M=/e/Project/HeroGacha; F=$M/Logs/film; O=/d/AnimeArt/HeroGacha/work/motion/unity-evamor; cd $M || exit 1
mine(){ grep -qs "motion lead" /d/AnimeArt/HeroGacha/work/heavy.lock/who.txt || { echo "not my lock"; exit 1; }; }
keep(){ rm -rf "$O/$1"; cp -r $F "$O/$1"; tail -22 $F/log.txt; for d in "$O/$1"/*/; do n=$(basename "$d"); ffmpeg -loglevel error -y -framerate 30 -i "$d%03d.jpg" -vf "pad=ceil(iw/2)*2:ceil(ih/2)*2" -pix_fmt yuv420p -crf 20 "$O/$1/$n.mp4" </dev/null & done; wait; date +%T; }
err(){ m=$(cat $O/mark.txt); tail -n +$m $M/Logs/editor.log | grep -E '^[A-Za-z]*Exception:|error CS|Shader error' | sort | uniq -c | sort -rn | head -5; echo "errors since the turn began: above"; }
film(){ mine; bash Tools/film.sh "$1" film/log.txt "film $3" | tail -1; keep "$2"; err; }
case $1 in
 begin) bash Tools/turn.sh begin "$2" "motion lead: Evamor and Celestia's stance" || exit 1; bash Tools/live.sh refresh | tail -1; sleep 40; for i in $(seq 60); do bash Tools/live.sh state | grep -q "state ok" && break; sleep 1; done; err; date +%T ;;
 next) mine; bash Tools/live.sh stop >/dev/null; for i in $(seq 40); do bash Tools/live.sh state | grep -q "playing False" && break; sleep 1; done; [ "$(git branch --show-current)" = unity-turn ] || exit 1; git checkout -q -B unity-turn "$2" && git log --oneline -1 | cat; n=$(grep -c "Domain Reload Profiling" Logs/editor.log); bash Tools/live.sh refresh | tail -1; for i in $(seq 60); do [ "$(grep -c "Domain Reload Profiling" Logs/editor.log)" -gt "$n" ] && break; sleep 1; done; sleep 3; for i in $(seq 60); do bash Tools/live.sh state | grep -q "state ok" && break; sleep 1; done; bash Tools/live.sh state | head -1; err; date +%T ;;
 columns) mine; bash Tools/touch.sh "columns" $O/columns.txt 200; cat $O/columns.txt | cut -c1-260 | tail -30; err; date +%T ;;
 build) mine; bash Tools/live.sh build | tail -3; bash Tools/live.sh evamor | tail -3; ls -la Assets/Generated/Resources/*.prefab; err; date +%T ;;
 field) film 90 field "field,evamor" ;;
 alone) film 200 attacks "evamor,eva,Attack 1,long dash,Push,Stun" ; film 90 arrows "evamor,mor,Arrows" ;;
 calls) film 300 calls "evamor,Tipping Scale,Full Circle,Come and Try,Sheltering Night,Numbered Days,Last Snow" ;;
 falls) film 240 falls "evamor,Thrown,Slammed,Launched,Light hit,The Other Half,Defeated" ;;
 walks) film 120 walks "evamor,pace 1.5,pace 4.5" ;;
 figures) film 60 figures "evamor,figures" ;;
 celestia) mine; film 90 celestia2 "chapter 4" ;;
 skills) film 200 skills "evamor,Tipping Scale,Full Circle,Come and Try,Sheltering Night,Numbered Days,Last Snow" ;;
 close2) film 100 close2 "healer,Sanctuary,Third Light,figures" ;;
 blows) film 100 blows "evamor,eva,Attack 1,The Other Half" ;;
 metas) mine; [ "$(git branch --show-current)" = unity-turn ] || exit 1; git ls-files --others --exclude-standard -- 'Assets/*.meta' | while read -r f; do [ -n "$(git ls-files -- "${f%.meta}" | head -1)" ] && echo "$f"; done > $O/metas.txt; cat $O/metas.txt; [ -s $O/metas.txt ] && git add --pathspec-from-file=$O/metas.txt && git commit -qm "Import files Unity made for Evamor's code and models" -m "Co-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>" --only --pathspec-from-file=$O/metas.txt; git log --oneline -1 | cat; git status --short | head -30 ;;
 skirts) film 200 skirts-sisters "evamor,Attack 1,pace 4.5,Slammed,Thrown"; film 160 skirts-lielle "lielle,Attack 1,Attack 2,pace 4.5,Slammed,Thrown" ;;
 end) mine; bash Tools/turn.sh end; date +%T ;;
esac
