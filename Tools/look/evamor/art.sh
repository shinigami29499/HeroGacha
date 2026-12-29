# art.sh <set>: renders the new effects by themselves
D=$(pwd -W)/Logs/look/spirit; F=$(pwd -W)/Logs/film
r() { bash Tools/sim/run.sh lit "$F/$1b.bin" "$D/a_$2.bin" "art $2" who=$1 way=right from=0 most=$3 $4 | grep -v Elapsed; }
v() { D:/AnimeArt/env/Scripts/python.exe Tools/look/spirit.py "$D/$1" "${@:2}"; }
b() { echo "$1=$D/a_$1.bin,$2"; }
case $1 in
1) r eva share 40 twin=$F/morb.bin & r eva slip 45 & r eva haste 100 & r mor turn 66 & r eva great 66 & r mor mark 125 & wait
   v art1 $(b share high=3.4,row=3+7+11+15+18) $(b slip high=3.6,right=1.5,row=2+5+8+13+18) $(b haste high=2.6,row=4+12+22+36+46) $(b turn high=3,row=4+8+13+19+26) $(b great high=3.4,up=.9,row=3+8+14+20+27) $(b mark high=3,right=4,row=4+10+25+45+59);;
2) r mor herald 95 & r eva parry 32 & r eva weak 36 & r eva doom 125 & r mor volley 85 & r mor veil 155 & wait
   v art2 $(b herald high=5,right=2.6,row=5+12+25+36+44) $(b parry high=2.6,right=.6,row=1+3+5+8+12) $(b weak high=2.8,right=2.6,row=1+3+5+8+13) $(b doom high=3,right=2.6,row=4+10+25+40+59) $(b volley high=5,right=2.6,row=5+13+15+18+25) $(b veil high=4.6,right=4,row=8+20+35+55+72);;
3) r mor claw 28 & r mor vanish 45 & r mor forms 40 & r mor rip 38 & r mor howl 85 & r eva bash 32 & wait
   v art3 $(b claw high=2.6,right=4,row=1+3+5+8+11) $(b vanish high=3,row=2+5+9+14+19) $(b forms high=3,row=3+7+10+13+17) $(b rip high=3,right=4,row=2+4+7+11+16) $(b howl high=6.4,row=6+12+18+25+33) $(b bash high=2.8,right=2.6,row=1+3+5+8+13);;
4) r eva soar 60 & r eva descend 115 & r eva cone 38 & r eva ray 40 & r eva rain 85 & r eva heaven 145 twin=$F/morb.bin & r eva spear 130 & wait
   v art4 $(b soar high=4.4,up=1.4,row=3+7+12+18+25) $(b descend high=5.2,up=1.2,right=2.6,row=12+17+20+26+36) $(b cone high=4,right=1,row=2+4+7+10+15) $(b ray high=4.6,right=3,row=2+4+6+10+15) $(b rain high=4.8,up=1,right=2.6,row=6+13+16+20+28) $(b heaven high=4,up=.9,row=5+10+20+40+68) $(b spear high=5.2,up=1.4,right=2.6,row=10+18+21+27+38);;
esac
a() { bash Tools/sim/run.sh lit "$F/$1b.bin" "$D/a_act_$2.bin" "art act $2" who=$1 way=right from=0 most=$3 $4 | grep -v Elapsed; }
case $1 in
5) a eva doom 110 & a mor volley1 170 & a mor smoke 70 & r mor wolf 80 & r eva angel 80 & a eva behind 60 & wait
   c() { echo "$1=$D/a_act_$1.bin,$2"; }
   v art5 $(c doom high=4.4,right=1.6,row=5+10+16+24+40) $(c volley1 high=4.8,right=2.6,row=8+15+22+35+60) $(c smoke high=4.4,right=1.4,row=3+7+11+15+20) $(b wolf high=4,up=.9,row=4+8+12+17+24) $(b angel high=4,up=.9,row=4+8+12+17+24) $(c behind high=3.6,right=1.6,row=3+6+10+13+18);;
esac
case $1 in
6) r eva arms 130; v art6 $(b arms high=2.6,right=1.4,row=5+20+32+38+44) $(echo "arms2=$D/a_arms.bin,high=1.5,right=2.3,up=.75,row=5+20+32+38+44");;
esac
case $1 in
7) r eva smoke 150; v art7 $(b smoke high=2.4,right=2.0,row=8+25+40+52+68);;
esac
