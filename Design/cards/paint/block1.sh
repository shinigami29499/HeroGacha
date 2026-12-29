cd /d/AnimeArt; P=env/Scripts/python.exe; R=HeroGacha/cards-xl
$P $R/paint_cards.py $R/jobs/proof.json > $R/block1-proof.log 2>&1; echo "proof ended $?"
DRAFT=1 $P $R/paint_cards.py $R/jobs/cards.json > $R/block1-cards.log 2>&1; echo "drafts ended $?"
