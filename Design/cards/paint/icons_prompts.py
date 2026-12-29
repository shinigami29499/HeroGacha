"""icons_prompts.py : writes p-ic-<set>.txt, four skill squares in one 2048 picture."""
H=("Four separate square skill paintings of one hero for a polished anime game, arranged as a 2 by 2 grid. Each painting fills exactly one quarter of the picture right up to its neighbours: no frames, no borders, no gaps, no rounded corners, no text, no letters, no numbers. "
"Every square shows ONE bold subject, large, clear and readable at thumbnail size, in a dynamic diagonal composition, with real depth: foreground, middle and a soft dark background. Finish of high-end anime key art: painted light with one strong light source, bright rim light, glowing cores, deep shadows, rich material (metal, feather, smoke, flame, water), fine particles, crisp fine line work where it helps. Never flat clip art, never simple geometric shapes, never thick even outlines, never a child's drawing. "
"No whole people, no bodies, no faces, no legs, no feet. ")
S=dict(
lin=("All four share one mood: fire, scarlet red, orange and gold on a deep dark red ground.",
 "a clenched fist in a worn brown leather vambrace, wreathed in rising flames, punching upwards towards the viewer, sparks bursting off the knuckles",
 "a dome of living fire seen from outside, a dark iron arrow shattering on its wall in a white-gold flash, rings of force running over the fire",
 "a comet of fire racing low over cracked dark stone, leaving a burning curved trail of embers behind it",
 "the head and curving neck of an eastern dragon made of golden fire, antlers and whiskers of flame, jaws open, diving out of the dark"),
celestia=("All four share one mood: holy morning light, warm white, soft gold and pale periwinkle blue.",
 "a large luminous white lily opening, a column of soft light falling into it, three bright stars of light rising from its heart",
 "a giant closed white flower of glowing translucent petals standing like a sheltering tent in the dark, warm golden light shining out between the petals",
 "a radiant golden halo shield of engraved light, stopping the point of a great dark blade in a burst of white sparks",
 "one open hand in a white and gold sleeve reaching down out of brilliant light towards the viewer, warm light gathering in the palm, white petals drifting; five natural fingers"),
lielle=("All four share one mood: clear deep water, sapphire blue, ice white and silver.",
 "a dark spear striking a curved wall of clear water which catches it, rings of ripples and a crown of splashing drops around the point",
 "a slender silver rapier with a white lily-shaped guard, a powerful current of water spiralling around the blade, drops flying",
 "a heavy dark round iron shield bursting into shards, a thin silver rapier with a white lily guard driven through its centre, a white flash at the point",
 "one long curved crescent slash of water and white light, shaped like a calm smile, cutting across the dark, an empty dark knight's helmet split behind it, one white lily falling in front"),
eva1=("All four share one mood: the spirit world, black smoke against white light, dark violet grey ground, no gold, no fire colours.",
 "two spirit flames, one pure white and one deep black, twined around each other like one breath, a thin thread of light passing between them",
 "an arrow of black smoke with violet embers piercing a glowing violet mark in the air, while two streaks of white blade-light race after it",
 "a wisp of white spirit flame slipping away sideways between the closing dark claws of a shadow, leaving a fading white trail and one loose black ribbon",
 "a black arrow standing in cracked ground inside a ring of dark smoke; high above it the clouds open and a great pair of white wings of light plunges down towards it"),
eva2=("All four share one mood: the spirit world, white blades of light against black smoke, dark violet grey ground, no gold, no fire colours.",
 "two long narrow blades of white water-light shooting forward side by side out of black smoke, with fading after-images behind them, nobody holding them",
 "a long narrow blade of white water-light turning a heavy steel sword aside, a brilliant star of white sparks where the edges meet",
 "a veil of rolling black smoke covering the ground, a dense volley of black arrows with violet gleams raining into it from the upper right",
 "an emblem: a white flame and a black flame bent into one closed circle, each with a small spark of the other colour in its heart"),
wolf=("All four share one mood: moonless night, violet black smoke, cold white light, violet gleams; no animal is shown anywhere, no blood, no gore.",
 "three long claw slashes torn through the dark, glowing deep red at the edges, with red motes trailing behind them",
 "a steel blade cutting straight through a whirl of thick black smoke that simply parts around it and closes again, violet lights deep in the smoke",
 "a black moon with a thin white rim, before it many curved white fang-like slashes striking from all sides into the centre, black smoke around",
 "a thin cold crescent moon over black mountains, wide rings of pale violet sound rolling out from the dark below it and tearing the mist apart"),
angel=("All four share one mood: pure white light and silver against storm-dark violet grey, white feathers, no gold, no halo, no cross.",
 "a pair of great white wings and a long white spear crashing down into the ground, a shock wave of white light and broken stone; the wings hide any figure",
 "a tall white and silver kite shield with a line like a feather down its middle, ramming forward, a bright white flash and shards of light before it",
 "a slender bow of white light fully drawn, its long arrow of light shooting as one straight beam through the dark, feathers in its wake",
 "two huge white wings folded together like a dome, seen from the front, soft white light glowing within, dark arrows breaking on the feathers outside"),
more=("All four share one mood: white light and black smoke on a dark violet grey ground, no gold, no fire colours.",
 "one giant spear of white light falling out of torn storm clouds, a trail like a falling star behind it, the ground far below already lit white",
 "one huge curved black fang, polished like obsidian, a violet gleam along its edge and black smoke curling off its point",
 "a tall white and silver kite shield standing firm, several layers of clear light building up in front of it, a blow glancing off in sparks",
 "one slim white arrow flying far through the night in a long straight line towards a small distant bright star, long perspective, wind lines"))
for n,(m,*q) in S.items():
    open(f'p-ic-{n}.txt','w').write(H+m+" "+" ".join(f"{w}: {t}." for w,t in zip(("Top left","Top right","Bottom left","Bottom right"),q))+" The first reference picture shows only the wanted line quality and calm colours, the second only the wanted finish of a skill square: do not copy their contents.")
print({n:len(open(f'p-ic-{n}.txt').read()) for n in S})
