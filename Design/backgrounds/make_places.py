"""make_places.py : the list of the story's places; writes places.json and PLACES.md beside itself. Edit the rows here, then run it."""
import json, os

# id, name, chapters, look (the same words in every picture of the place), story view, floor, lane colour, edge colour, paved
ROWS = [
 ('lin-village', "Lin's village, the night of the flame", '1', 'old border village, timber and clay houses, straw roofs, deep night blue and ember orange', '(burning building:1.4), (house on fire:1.3), flames and black smoke pouring from one thatched cottage close by, dark village lane, night', 'trodden brown village earth, many small pebbles, a few flat stones, small cracks, bits of straw, short grass at the edges', '#94775e', '#69724e', False),
 ('mountain-yard', 'The mountain house and its swept yard', '2 4 92-102', 'small wooden house with a grey tile roof on a green grassy hillside, forested green hills behind, wooden fence, one old pine, summer morning, soft gold and green', 'a swept earth yard before the house, a pot by the door, green hills and white clouds beyond', 'swept bare earth yard, smooth packed soil, only a few small scattered pebbles, pine needles, short grass at the edges', '#c2a983', '#6f7a55', False),
 ('ford', 'The ford under the mountain', '3', 'wide clear shallow river in a quiet forest, smooth stones, a few amber autumn leaves, deep green and amber', 'shallow river crossing on flat stepping stones, grey grass on the far bank, silent pine and oak woods', 'shallow riverbed of smooth round pebbles and flat stones under still clear water, a few autumn leaves, grassy banks at the far and near edges', '#8fa6a0', '#8a7a4e', False),
 ('valley-road', 'The long road through the valleys', '5', 'quiet country valley, green and tan farmland, dirt road, low stone walls, a single wooden table set with cups, muted olive green turning to blue grey', 'a winding dirt road in the foreground leading over the hills, one wooden table with cups beside the road', 'old country road of smooth packed earth, two shallow ruts, short pale green grass at the edges', '#b39f80', '#808a68', False),
 ('elm-cross', 'Elm Cross, the town where all woke', '6', 'market town with tall timber houses, warm lamps in every window, deep blue evening and gold light', 'market square at night seen from the hill, every window lit', 'market square paved with large irregular cobblestones, visible joints, a little flat straw and moss at the edges', '#8b7a74', '#4a4a5c', True),
 ('herb-village', "Tansy's village and its one street", '7 33 34', 'small farming village, low houses with thatched roofs, herb gardens, huge leeks and marrows, drying herbs, warm green and lamp yellow', 'one village street with a lamp at each door, evening', 'village street of packed earth and worn cobbles, herb beds, vegetable leaves and flowers at the edges', '#ab9474', '#587048', True),
 ('dawn-road', 'The border road of the golden banner', '8 9 12', 'misty border grass meadows, short old stone milestones, golden cloth banner on a wooden pole, pale rose and gold dawn', 'an empty dirt road through morning mist, one single golden banner on a pole beside an old milestone', 'wide dirt road, dew, patches of pale grass and small weeds at the edges', '#c3ab8c', '#8c9474', False),
 ('evening-road', 'The camp by the evening road', '10', 'roadside camp under old leafy oak trees in late summer, green grass, a small campfire, folded blankets, violet and warm orange evening', 'a road at evening with a small campfire and a kettle', 'trampled earth of a roadside camp, only a few fallen leaves, small stones, grass at the edges', '#9c8070', '#6b6a4a', False),
 ('sheepfold-fork', 'The fork with the milestone and the sheepfold', '11', 'green summer hill farmland, low dry stone walls, a round dry stone enclosure, a gold painted stone marker, soft noon', 'a dirt path splitting into two paths at the stone marker, the sheep pen beside it, a small broken wooden bridge', 'wide dirt road through short green grass, wool tufts and small stones at the edges', '#b7a47e', '#6f8a52', False),
 ('silver-road', 'The road north to Argenmere', '13', 'northern lake country, silver birches, cool silver grey and pale blue', 'a path through silver birches toward a far shining city', 'soft earth path with small neat footprints, white flowers, birch leaves at the edges', '#a9a8ad', '#6c7b80', False),
 ('silver-city', 'The Silver City', '14', 'silver and pale stone city around a perfectly still lake, mirrors in doorways, polished, pale blue and lavender', 'clean streets with mirrored doorways beside the lake', 'street paved with large irregular polished pale grey flagstones, visible joints lined with silver, short moss at the edges', '#c4c6d2', '#8388a4', True),
 ('silver-palace', "The Regent's palace", '15 16', 'silver palace with tall mirrors, thin columns, deep blue carpets, moonlight', 'a long hall of mirrors with tall windows over the lake', 'polished marble floor with silver geometric inlay, a long deep blue carpet edge', '#b9bccb', '#40496e', True),
 ('silver-doors', 'The shut room and its silver doors', '17 18', 'windowless corridor of identical silver doors, cold white light, silver and ice blue', 'a long silver corridor of shut doors, grey water rising on the floor', 'riveted silver metal floor plates, cold reflections, a thin sheet of grey water at the edges', '#aeb4c2', '#666c80', True),
 ('silver-lake', 'The shore of the Silver Lake', '21', 'open lake shore below the silver city, yellow weed flowers between the stones, sunrise breaking the grey', 'wide lake shore, the city behind, light returning over the water', 'pale lakeside paving stones with yellow weed flowers between them, water lapping at the far edge', '#c6c2bc', '#7f93a8', True),
 ('under-stair', 'The stair under the palace', '19 20 22', 'ancient grey stone stair going down under the palace, silver sconces, colourless shadow, one gold banner', 'wide stair descending into darkness, faint silver lamps', 'wide worn grey stone landing, cracks, grey mist and darkness at the edges', '#83828c', '#282833', True),
 ('black-mere', 'The black shore under the world', '23', 'black still water that reflects nothing, hanging roots overhead, one warm ember light, black and deep violet', 'a black shore under hanging roots, a tiny warm glow', 'black sand shore, dark pebbles, motionless black water at the far edge, thin flat roots at the near edge', '#4a4450', '#17151f', False),
 ('still-town', 'The Still Town', '24 27', 'silent copied town under the world, crooked houses, washing lines, tables laid for supper, drained grey blue with one warm window', 'lane of grey houses with laid tables and hanging washing', 'grey cobbled lane, faded and colourless, dust and grey weeds at the edges', '#8e8d92', '#4b4d5a', True),
 ('lamp-orchard', 'The orchard of caged lights', '25 26', 'leafless black trees hung with small cages each holding a little light, violet darkness, warm sparks', 'orchard of bare trees full of glowing cages', 'dark soil with twisted roots, fallen black petals at the edges', '#574a56', '#241f2e', False),
 ('lamp-hill', 'The hill of dead lamps', '28-30', 'hill made of heaps of dead broken lamps, colourless grey, one stubborn warm light far above', 'a mountain of dead lamps under an empty sky', 'ground of broken old lanterns and glass trodden flat, grey ash, broken glass at the edges', '#77747a', '#35333d', False),
 ('lamp-road', 'The road of lamps into Orisande', '31', 'golden kingdom avenue, ivory stone, golden banners, rows of bronze lamps, flower petals, sunset gold', 'a broad avenue of lamps leading to the holy city', 'avenue paved with large irregular ivory flagstones, visible joints lined with gold, a few flower petals, golden border stones at the edges', '#d8c6a0', '#a88d55', True),
 ('throne-hall', 'The throne hall of the empty seat', '32 35 40', 'golden kingdom throne hall, ivory columns, stained glass, a crown resting on an empty throne, gold and ivory', 'tall hall with coloured light falling on an empty golden throne', 'ivory and gold marble floor with a great sun pattern, long crimson runner at the edge', '#d5c299', '#8e5a4a', True),
 ('white-vault', 'The vault with the pale stone and lamps', '36-39', 'underground vault below the throne, a pale altar stone ringed with lamps, great book stands, candle gold on dark brown', 'stone vault with a ring of lamps around a pale altar stone', 'old stone floor of large irregular flagstones, visible dark joints, a little dust in the joints', '#8f7d66', '#5a4a40', True),
 ('gale-pass', 'The Gale Pass', '41 48-50', 'high snow pass, a carved stone woman holding a flame, prayer ropes, hard wind, ice blue and storm grey', 'snow pass with the carved woman at its head', 'trodden wind packed snow over pale grey rock, long soft wind ridges running from left to right, pale grey rock showing faintly through', '#8a92a2', '#848c9c', 'snow'),
 ('skarne-halls', 'The low halls of Skarne', '42 43', 'low long timber halls with turf roofs in snow, thick posts, knotted ropes, fire light in blue dusk', 'village of low halls under falling snow', 'trodden snow and timber boardwalk, rope ends at the edges', '#c3c2c8', '#5d5f72', False),
 ('ice-valley', 'The valley of the sleepers', '44-47', 'long silent white valley of clear ice, standing carved stone, dim shapes under the ice, moonlit pale blue', 'a wide valley of ice with one great standing stone', 'flat clear blue ice with fine cracks, thin powder snow and small stone shards only at the far and near edges', '#8fa9c0', '#b9c8d6', 'ice'),
 ('vellamar-quay', 'The quay of Vellamar', '51 52 54-60', 'bright free port, painted wooden piers, sails, green glowing bottles, turquoise sea and coral orange sunset', 'harbour market with stalls of green bottles and a long game table on the quay', 'pier deck of long weathered wooden planks running from left to right, dark gaps between the boards, a few shells and small puddles, worn stone quay at the edges', '#b08d68', '#6f8c88', 'planks'),
 ('sea-isles', 'The washing isles', '53', 'small green islands with washing hung like flags, clear turquoise shallows, white cloud', 'ferry boat among small islands with flying washing', 'sandbank in clear turquoise shallows, shells, driftwood and grass tufts at the edges', '#dccb9c', '#4ba3a0', False),
 ('red-sands', 'The red road of Cindral', '61', 'endless red desert, red sky, stone waymarkers, deep red and ochre', 'a line of travellers marks across red dunes toward a far door', 'red desert sand with ripples, half buried red stone slabs, small bones and grit at the edges', '#b5604a', '#6e2f2c', False),
 ('ledger-hall', 'The hall of ledgers', '62 63', 'demon counting hall of dark red stone, towering shelves of account books, brass lamps, parchment', 'high hall lined with ledgers and contracts', 'dark red tiled floor with brass lines, loose parchment, ink stains at the edges', '#8c4f43', '#3a2226', True),
 ('kiln', "The Kiln of the maker", '64 65 68 69', 'vast cool clay kiln, endless shelves of unfinished clay figures, terracotta and ash grey', 'cavern of shelves holding half made clay creatures', 'dry terracotta clay floor, many small irregular cracks all over, a few tiny pottery crumbs', '#a86f52', '#4f3a34', False),
 ('great-door', 'The great door with the blank line', '66 67 70', 'giant ancient door of red bronze carved with rows of script, red mountain, evening', 'a colossal sealed door in a red cliff with a parchment nailed to it', 'worn red stone steps and paving before a great door, scorch marks, spilled salt at the edges', '#a4634f', '#55292a', True),
 ('deep-wood', 'The deep wood of Thornwild', '71-73', 'impossibly lush ancient forest, huge oaks, hanging villages, mossy pact stones, rich green and gold shafts of light', 'forest clearing with a ring of mossy standing stones', 'moss and forest earth, flat roots, fallen blossoms, moss and flat mossy stones at the edges', '#7d8a4f', '#33502f', False),
 ('far-glade', 'The glade of blue flowers over the graves', '74-80', 'quiet forest glade carpeted with blue flowers over old graves, one great heart oak, soft blue and green', 'a narrow swept path ending in a glade of blue flowers', 'swept bare earth and short grass, only a few tiny blue flowers in the middle, thick small blue flowers at the far and near edges, no stones', '#8a8a66', '#5c6f9c', False),
 ('pale-shore', 'The pale shore of the spirit realm', '81-84', 'spirit realm of white mist, a wide river with a flat ferry boat and landing, no birds, pearl and pale teal', 'landing on a wide misty river at dusk', 'pale fine sand, a few smooth flat pebbles, still water and a wooden landing edge only at the far and near edges', '#a7aa9f', '#6f8c92', False),
 ('mirror-pools', 'The still pools', '85-87', 'chain of mirror still pools in pale mist, small low house far off, silver teal and rose', 'still pools reflecting a low house in a hungry year', 'flat stones between mirror still pools, pale moss, soft reflections', '#a9bab8', '#5a7882', False),
 ('spirit-bank', 'The dark bank where the sister stands', '88-90', 'night bank of the spirit river, drifting soul lights, dark smoke, deep indigo and pale fire', 'a dark river bank with drifting lights and a long laid table', 'dark river bank earth, fallen grey leaves at the edges', '#5a5870', '#1e1d35', False),
 ('red-fortress', 'The training yard of the red fortress', '', 'cliff fortress of red stone, crimson cloth, dark bronze inlay, ember dusk', 'training yard high on a cliff fortress of red stone, towers and crimson banners, ember sunset', 'training yard paved with large irregular worn red flagstones, visible dark joints, grit and flat pebbles at the edges', '#a5584a', '#6e423a', True),
 ('hidden-village', 'The swordsmen yard of the hidden village', '', 'hidden mountain village of swordsmen, weathered wooden houses with grey tile roofs, bamboo, pale jade and soft grey, morning mist', 'swordsmen training yard between wooden houses and bamboo, mist and mountains behind', 'swept earth yard with flat stepping stones, fallen bamboo leaves, pale moss at the edges', '#b7b19c', '#7f9a86', False),
 ('night-road', 'The road on the night the last god lay down', '91', 'ancient road under a sky crowded with stars, falling lights, indigo and silver', 'a lone empty road under a vast starry sky', 'ancient flagstone road under starlight, fallen glowing fragments, dark grass at the edges', '#6f7290', '#232744', True),
]


# the colours a place gives its battle floor. Floors take no other look words: houses, night and fire words ended up on the ground.
TONES = {
 'lin-village': 'muted warm brown and olive green',
 'mountain-yard': 'soft morning gold and pale green',
 'ford': 'cool green and amber',
 'valley-road': 'faded tan turning to blue grey',
 'elm-cross': 'warm gold and deep blue grey',
 'herb-village': 'warm green and soft yellow',
 'dawn-road': 'pale rose and gold',
 'evening-road': 'muted violet and warm orange',
 'sheepfold-fork': 'fresh green and soft tan',
 'silver-road': 'cool silver grey and pale blue',
 'silver-city': 'pale blue, silver and lavender',
 'silver-palace': 'silver and deep blue',
 'silver-doors': 'silver and ice blue',
 'silver-lake': 'pale grey and soft yellow',
 'under-stair': 'colourless stone grey',
 'black-mere': 'black and deep violet',
 'still-town': 'drained grey blue',
 'lamp-orchard': 'deep violet and plum',
 'lamp-hill': 'colourless ash grey',
 'lamp-road': 'ivory and warm gold',
 'throne-hall': 'gold and ivory',
 'white-vault': 'warm ochre and dark brown',
 'gale-pass': 'ice blue and storm grey',
 'skarne-halls': 'blue grey and warm amber',
 'ice-valley': 'pale blue and white',
 'vellamar-quay': 'weathered brown, turquoise and coral',
 'sea-isles': 'sand yellow and clear turquoise',
 'red-sands': 'deep red and ochre',
 'ledger-hall': 'dark red and brass',
 'kiln': 'terracotta and ash grey',
 'great-door': 'red bronze and dark brown',
 'deep-wood': 'rich green and gold',
 'far-glade': 'soft blue and green',
 'pale-shore': 'pearl and pale teal',
 'mirror-pools': 'silver teal and rose',
 'spirit-bank': 'deep indigo and grey',
 'red-fortress': 'brick red and dark bronze',
 'hidden-village': 'pale jade and soft grey',
 'night-road': 'indigo and silver',
}


# seeds of single pictures that failed with the place's own seed
SEEDS = {'lin-village': {'story': 221}, 'mountain-yard': {'story': 202}, 'ford': {'story': 203}, 'valley-road': {'story': 214, 'ground': 234},
         'dawn-road': {'story': 227}, 'evening-road': {'story': 208, 'ground': 208}, 'sheepfold-fork': {'story': 209, 'ground': 209},
         'white-vault': {'ground': 232}, 'kiln': {'ground': 230}, 'gale-pass': {'ground': 223}}
# words to keep out of one picture of one place
AVOIDS = {'lin-village': {'story': 'campfire, bonfire, fire pit, flower field, fire in the sky'}, 'dawn-road': {'story': 'lamp post, street lamp, lantern'},
          'sheepfold-fork': {'story': 'cliff, canyon, giant rocks, megalith, night, stars, torii, gate, shrine'}, 'gale-pass': {'ground': 'rock, stones, pebbles, boulders, dots'},
          'valley-road': {'ground': 'stones, rocks, pebbles, gems, crystals'}}


def numbers(text):
    out = []
    for part in text.split():
        a, _, b = part.partition('-')
        out += range(int(a), int(b or a) + 1)
    return out


def main():
    here = os.path.dirname(os.path.abspath(__file__))
    places = [dict(id=i, name=n, chapters=numbers(c), look=l, tone=TONES[i], story=s, ground=g, lane=a, edge=e, paved=p, seed=101 + k) for k, (i, n, c, l, s, g, a, e, p) in enumerate(ROWS)]
    for p in places:
        p['seeds'] = SEEDS.get(p['id'], {})
        p['avoid'] = AVOIDS.get(p['id'], {})
    for p in places:
        p['even'] = p['id'] in ('gale-pass', 'white-vault', 'kiln')       # one material over the whole height
    seen = sorted(x for p in places for x in p['chapters'])
    assert seen == list(range(1, 103)), [x for x in range(1, 103) if seen.count(x) != 1]
    with open(os.path.join(here, 'places.json'), 'w', encoding='utf-8', newline='\n') as f:
        json.dump(places, f, indent=1)
    lines = ['# Places of the story', '',
             'Made by `make_places.py` (edit there). A place keeps one look: views take its "look" words, battle floors its "tone" colours, and both its seed.',
             'Reference picture: `D:/AnimeArt/HeroGacha/work/backgrounds-2027-01-01/places/<id>-story-<seed>.png` (where not drawn yet, `<id>-ground-<seed>.png`).',
             'The pictures are our proposal; the places come from the chapter texts (`Assets/Game/Resources/chapters.txt`) and the owner\'s kingdoms (`Design/story/OWNER.md`).', '',
             '| Place (id) | Chapters | Look words | Seed |', '|---|---|---|---|']
    lines += [f"| {p['name']} (`{p['id']}`) | {r[2] or 'no chapter yet'} | {p['look']} | {p['seed']} |" for p, r in zip(places, ROWS)]
    with open(os.path.join(here, 'PLACES.md'), 'w', encoding='utf-8', newline='\n') as f:
        f.write('\n'.join(lines) + '\n')
    print(len(places), 'places')


main()
