"""The starts for Evamor's redesigned card (owner, 29 December 2026): writes cards-xl/jobs/evamor3.json.
"not match the art style. with the others. not match the age as well. also let mor wear an mask and more more white ban on hair) for a unique heroin. this does not amazed me at all"."""
import json, pathlib
WHO = ("2girls, sisters, original, mature female, adult women, both 24 years old, tall women, long legs, slender, small heads, faces close together, "
       "girl in front with very long wavy black hair, red-brown eyes, sharp confident eyes, white frilled headband, black hair bows, "
       "short fitted black coat dress, high collar, long sleeves, silver buttons, flat ruffle hem, wide black sash, black gloves, white frilled cuffs, black trousers, knee high boots, ")
MOR = ("other girl with very long silver white hair, many white ribbons in hair, white hair bands, ribbons streaming, violet eyes, "
       "white porcelain half mask over one side of face, black flame pattern on mask, white frilled dress, black bows, "
       "no legs, lower body of white spirit flame, ghost, ")
STYLE = "backlighting, rim light, muted colors, flat color, thin lineart, anime coloring, simple background, plain gray violet background, cowboy shot"
POSES = {
    "a-arc": "dynamic pose, low angle, girl in front lunging, two long glowing white swords of light crossed, hair swept sideways, other girl flying above her shoulder upside down, drawing a black smoke bow, aiming at viewer, ",
    "b-back": "dynamic pose, back to back, turning, girl in front swinging a long glowing white sword toward viewer, second sword behind, other girl floating behind her, drawing a black smoke bow to the side, white flame spiralling around both, ",
    "c-embrace": "dramatic composition, girl in front holding two glowing white swords pointed down and outward, head tilted, looking at viewer, other girl floating behind and above, arms around her neck, cheek to cheek, black smoke bow behind them forming a great arc, white flame curling up in a spiral, ",
}
NEG = ("chibi, big head, short, young, child, teenage, petite, loli, thick outlines, painterly, large breasts, huge breasts, glossy, shiny, black background, maid apron, wings, halo, "
       "animal ears, wolf, fox mask, full face mask, shaded face, 1girl, 3girls, extra arms, extra hands, long dress, gown, hilt, crossguard, standing still")
jobs = [dict(name=f"ev3-{k}", share=[.5], seeds=[24, 7, 101, 5], prompt=WHO + MOR + pose + STYLE, negative=NEG) for k, pose in POSES.items()]
out = pathlib.Path("D:/AnimeArt/HeroGacha/cards-xl/jobs/evamor3.json"); json.dump(jobs, out.open("w"), indent=1); print(out, len(jobs))
