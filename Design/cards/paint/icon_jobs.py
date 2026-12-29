import json
END=", muted colors, flat color, thin lineart, anime coloring, simple background"; NO="1girl, face, head, person, hands, glossy, shiny, painterly, 3d, text, letters, frame, border, blurry, thick outlines, extra objects, busy background"
V,D,B,R=", plain muted violet background",", soft dawn sky background, gradient from periwinkle to peach",", plain muted blue background",", plain muted red background"
F="1girl, solo, original, mature female, adult, tall woman, slender, small head, full body, standing, wide shot, "
I=dict(
 e_shadow=("no humans, a white spirit flame sheltered behind a black crescent shield, arrow breaking on the crescent, bright spark of impact, white petals"+V,NO,.42),
 e_scale=("no humans, balance scale, silver scale, white flame on one pan, black lotus on the other pan, tilted"+V,NO,.42),
 e_half=("no humans, round medallion broken in two halves, black half with a pale lotus, white half blowing away as white flame, crescent of white light, white petals"+V,NO,.42),
 e_circle=("2girls, sisters, mature female, adult, full body, standing, from afar, small figures, black hair and white hair, short black dress, white dress, inside one closed ring, ring of white flame and black flame, half white half black ring"+V,"chibi, child, young, close-up, portrait, 3girls, maid, painterly, glossy, text, thick outlines",.34),
 n_fist=("no humans, close-up of a clenched fist on fire, burning fist, five fingers, brown leather vambrace, flames swirling around the forearm, flame"+R,"1girl, face, head, extra fingers, missing finger, glove, claws, black background, glossy, painterly",.40),
 n_dome=(F.replace("standing","fighting stance")+"from afar, small figure, scarlet red hair, single long braid, black sleeveless shirt, brown leather corset, long red coat skirt, brown boots, clenched fists, inside a dome of fire, barrier of flames, arrow breaking on the barrier, bright spark, flame"+R,"chibi, child, young, close-up, portrait, sword, weapon, gloves, multiple braids, painterly, glossy, black background, smoke",.42),
 n_step=("no humans, close-up of one leg, brown leather boot, laced boot, belt buckles, kick, crescent of fire, trail of flames behind the foot, sparks, flame"+R,"1girl, face, head, hands, two boots, bare leg, high heels, black background, glossy, painterly",.50),
 n_dragon=("no humans, eastern dragon made of fire, golden orange scales, horns, diving down, open mouth, ring of fire, fire bursting from the ground, impact, flame"+R,NO.replace("face, head, ","")+", two dragons, wings",.45),
 c_third=("no humans, large white lotus flower, glowing petals, beam of light from above, two small stars of light"+D,NO,.42),
 c_sanct=("no humans, giant white flower bud closed around golden light, two small silhouettes sheltered inside the flower, white petals"+D,NO.replace("person, ",""),.40),
 c_vow=("no humans, golden halo ring with rays as a shield, white lotus inside, dark blade stopped by a bright star of light, sparks"+D,NO,.42),
 c_return=("no humans, one hand reaching out to the viewer, open hand, five fingers, white sleeve, sun rays, holy light, white petals"+D,"1girl, face, head, extra fingers, missing finger, two hands, claws, long nails, glossy, painterly, text",.42),
 w_water=("no humans, dark spear passing through a wall of water, concentric ripples, water rings, water drops"+B,NO,.42),
 w_current=("no humans, rapier with a white lily guard, blue grip, thin blade, water current spiraling around the blade, water, water drops"+B,NO+", two swords",.45),
 w_trust=("no humans, round dark iron shield shattered into pieces, rapier with a white lily guard piercing its middle, bright star of light, shards flying"+B,NO,.42),
 w_smile=("no humans, empty knight helmet, closed visor, dark steel, white lily on the helmet, one curved crescent slash of water in front, white petals"+B,NO.replace("face, head, ","")+", eyes, two helmets",.42))
J=[]
old={j['name']:j for j in json.load(open('jobs/block3-stands.json'))}
J.append(dict(name="std-evamor",start="stand-evamor",share=[.5],much=[.42,.52],seeds=[24],prompt="2girls, sisters, original, mature female, adult, tall women, long legs, slender, small heads, full body, standing, head to toe, feet visible, very long hair, wavy hair, hair flowing, black hair, brown eyes, serious, white frilled headband, short black dress, loose frilled dress, off shoulder, bare legs, black shoes, holding a glowing white sword pointing down, other girl behind her, silver white hair, violet eyes, white dress, white spirit, lower body of white flame, ghost tail, holding arm, backlighting, rim light, clear face, bright face, muted colors, flat color, thin lineart, anime coloring, simple background, green background, plain background, looking at viewer, wide shot",negative="chibi, big head, short, young, child, petite, thick outlines, painterly, large breasts, huge breasts, cropped, cropped feet, out of frame, shadow on ground, floor, water, fire, glowing background, gradient background, green clothes, maid, apron, wings, halo, corset, shaded face, 3girls, extra legs, extra arms, tentacles, two swords"))
E_=("e_shadow","e_half","e_circle","e_scale")
def ic(n): p,neg,m=I[n]; return dict(square=1,share=[.5],seeds=[24],name="ic-"+n,start={"n_fist":"sk-n0","n_step":"sk-n2"}.get(n,"ic-"+n),much=[m],prompt=p+END,negative=neg)
J+=[ic(n) for n in E_]; J+=[old["std-lin"],old["std-celestia"]]; J+=[ic(n) for n in I if n not in E_]
json.dump(J,open('jobs/owner1.json','w'),indent=1); print(len(J),[j['name'] for j in J])
