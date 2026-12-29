"""Evamor's card, third painting job. Owner: black is a dual sword assassin, white is a ranger, a spirit turning into a human."""
import json
X = "D:/AnimeArt/HeroGacha/cards-xl/"
start = "2girls, sisters, original, adult women, small heads, slender, long legs, "
black = "older sister assassin with very long black hair, red-brown eyes, cold sharp eyes, white frilled headband, black hair bows, short fitted black coat, high collar, black scarf, leather straps, buckled belts, empty sword sheaths, black gloves, black trousers, knee high flat boots, dual wielding, two very long thin glowing white spirit swords, "
white = "younger sister spirit ranger with very long silver white hair, many white ribbons in hair, violet eyes, white porcelain half mask over one eye, short white hooded capelet, white fitted tunic, quiver of glowing arrows, leather arm guard, drawing a longbow made of black smoke, arrow of white light, no legs, body below the waist turns into swirling white spirit flame, ghost, translucent, spirit taking human form, "
end = "backlighting, rim light, muted colors, flat color, thin lineart, anime coloring, simple background, plain gray violet background, cowboy shot"
negative = "chibi, big head, child, loli, thick outlines, painterly, large breasts, glossy, black background, maid, long dress, gown, ball gown, frilled long skirt, wings, halo, animal ears, wolf, sheep, lamb, full face mask, 1girl, 3girls, extra arms, extra hands, metal sword, standing still"
poses = {"ev4-a-crouch": "dynamic pose, assassin crouching low in front, one sword forward, one sword held back in reverse grip, ranger floating above and behind her aiming the drawn bow past her shoulder, ",
         "ev4-b-spin": "dynamic pose, low angle, assassin spinning mid slash, coat flaring, swords sweeping in a wide arc, ranger rising out of her shadow as white flame, bow fully drawn toward viewer, "}
json.dump([{"name": n, "share": [0.5], "seeds": [24, 7, 101, 5], "prompt": start + p + black + white + end, "negative": negative} for n, p in poses.items()], open(X + "jobs/evamor4.json", "w"), indent=1)
