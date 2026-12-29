# Celeste, the healer

The owner's second hero (26 December 2026). This page is the one source for her: art, model, skills and effects follow it. Where the owner said nothing, the choice is marked "ours" and may be changed.

## The world

The owner: a fantasy world of angels, a goddess, monsters and knights. All art follows that. Lin is the wandering fighter from far away in it; Celeste belongs to its middle: the light of the goddess.

## Who she is

- Adult woman. Look: `owner-picture.png` (painted on this PC, see "Where her picture comes from"). Very long pale blonde hair with a crown braid, a pink rose with a dark ribbon, rose-violet eyes, broken golden sun halo, white robe with short cape, gold borders, dark belt. A staff without lantern: an open ring with a white-gold crystal ("make the pink crystal to some what more holy color") (owner, 27 December 2026: "carrying a latern is not quite good", then "still need the staff"). Art style: `../CARDS.md` (`style.md` is replaced).
- **In her hand (owner, 27 December 2026):** "i want she hold a white bloom divine flower spell in her hand. represent life". Later the same day: "the flower is like a spell. not an actual flower". So a see-through flower shape of white-gold light over a fine magic circle, no leaves, no stem.
- **What she is (owner, 29 December 2026):** "Clestia. Avatar of spriit of the first dawn". In her pictures the ground is the sky of a first dawn: blue violet above, gold behind the halo, rose at the horizon, a few broad soft rays out of the halo (`../cards/paint/celestia_dawn.py`). Face, outfit and the card rule stay.
- **Mood (owner, 27 December 2026):** "naive, soft, full of hope". Big open eyes, tender smile; naive in mood, but clearly an adult. The opposite of Lin, who never smiles.
- Idea (ours): the flower grows from the last spark of the goddess. All her light comes out of it: shots, healing, barrier, and the beam that calls the fallen back. The owner approved the design on 27 December 2026: main picture `Assets/Art/celeste/portrait.png`, sheet for the 3D model `model-sheet.png`. Where the game still says lantern, the flower spell takes its place.
- Improvements we suggest (ours, the owner decides on the picture): a halo of her own shape, a ring with one ray missing; detail as rich as in Lin's final cards: embroidery, stitched leather, buckle, tassels; the four-pointed star as her sign everywhere instead of any real church sign; the robe open at the side over dark leggings and boots so that she can run; the cape and halo large and simple enough to be read when she is 60 pixels tall.
- Never sexualised, closed clothes.

## Skills, in the order the game shows them

The game shows for every hero: a passive, a skill, a passive, an ultimate, and the passive of the class. Names are ours.

0. **Attack.** From afar: a bolt of holy light out of the flower spell, magic damage. When an enemy has forced her into close combat she can only strike with the staff, extremely weak: about a third of the damage. Every attack of hers that lands lays **Weaken** (owner, 27 December 2026): the enemy deals 15 % less damage, for 3 s (ours), renewed by every hit, never adding up.
1. **Third Light** (passive; the owner's passive 1). Every third attack also sends a small holy heal to one ally, the one with the least health, with an animation of its own. Since 27 December 2026 the heal is a holy beam that comes down vertically on whoever is healed, there after 0.3 s, without a flower (owner: "just need a holy vertical beam on target. no need a flower effect").
2. **Sanctuary** (skill, waiting time; the owner's 2nd skill). A holy barrier, not a sphere, around herself and one ally: the ally in most danger. It waits 10 s and stands 5 s. When it opens it cleanses both (burn, poison, stun, Weaken; owner, 27 December 2026) and knocks away and stuns (1.5 s) the enemies in close contact with either; they lose their target. While it stands, whoever it covers takes 50 % less damage (owner) from blows, shots and lightning, not from burn and poison (ours), and can neither be pushed back nor knocked down; it stops no blow. It can be cast while she is in close combat, not while she is stunned. Card to touch. By herself she uses it when an ally in reach (8 m) is below 80 % health, when it has been ready but unused for 2 s, both only if somebody is there whom it protects, and at once when an enemy who fights by hand has got at her or strikes her. Its size is that of Lin's dome (owner, 28 December 2026: "put it same size with lin dom"): the ring 0.87 m; it pushes enemies within 1.4 m, as the blast of her dome does, because an enemy who strikes by hand stands about 1.2 m away.
3. **Unbroken Vow** (passive; the owner's passive 2). At 66 % and at 33 % of her health a blow that would go below the line stops exactly there. She cannot be hurt for a brief moment, seen as a barrier of light, cleanses herself, and enemies near her are knocked away and stunned (1.5 s). Each line has its own waiting time: 15 s (owner, 27 December 2026). After it she goes to a safe place, and three pushes follow around her there (owner, 28 December 2026: "on trigger, trigger 3 more push after celestia teleport to safe range"). Our numbers, all in `Celeste.cs`: she is gone 0.25 s after the blow, to the nearest place at least 3 m from every enemy, 2 to 6 m away. Each push reaches 2.4 m and moves an enemy 1.4 m, without a stun or a fall. It comes as soon as an enemy who stands is in reach, at the earliest 0.45 s after the one before, at the latest 1.2 s after it. On a fixed beat 55 of 57 pushes met nobody, because whoever the first push threw down still lay there.
4. **Return to Light** (ultimate, mana; the owner's 3rd skill). Cast on one ally; she calls for 1.55 s, then the light comes (owner, 27 December 2026: one second longer).
   - Somebody is down: that ally first. A beam of light falls on the body and lifts it about a metre off the floor, then the ally comes down with a hero's entrance (0.75 s from the touch of the floor until it stands, different for the classes) and fights on. From the beam to the landing the ally cannot be hurt. Comes back with 50 % health, then gets the barrier and the white light.
   - Nobody is down: the weakest ally is cleansed and healed by 30 % of the full health at half health or more, by more the less there is left, up to 60 % (owner, 27 December 2026), and gets the barrier and the white light.
   - Barrier of light: takes damage up to 50 % of the full health (owner), for 5 s (ours); burn and poison too. It loses petals as it is used up.
   - White light: 5 % of the full health a second for 5 s. It no longer lowers damage taken (owner).
5. **Gentle Flame** (passive of the class healer): she regains 2 % of her health a second all the time (owner, 27 December 2026).

She can be brought back by another healer, not by herself.

## Rules for everybody that came with her

- **From afar:** in the back line, always trying to stay out of reach of close combat. As soon as an enemy who fights hand to hand is on them, they can only use their weak close attack; spells may still be cast unless their text says otherwise. A mini stun hits them more easily.
- **Hand to hand:** they like to go for an enemy who fights from afar, if one is within a small distance, unless they are already in a duel. In a crowd, somebody who fights from afar is only forced into close combat by an enemy who has chosen exactly him or her.
- **Warrior:** protects the ones in the back line. Tries to step into the way of an assassin's dash and forces a fight.
- **Last Ember** (passive of the warrior): as health falls, besides attack and defence, a growing part of the damage dealt comes back as health, and an effect shows it.

## Her staff (rules prepared, switched off)

For the model with the staff (owner: she walks only, never runs, and strikes with her staff; about 1.7 to 2.2 m/s, so she stands further back and leaves earlier). The switch is `Celeste.Staff`, off until that model is in the game. The numbers are ours:

- She walks 1.7 m/s, and 2.2 m/s while somebody who is after her is nearer than 4 m.
- She wants 2 m more room to every enemy, likes to stand 3 m (not 1.8 m) behind the own warriors, and shoots also with somebody at her heels.
- Her light leaves the staff after 0.38 s (before: 0.24 s); the blow by hand is a push with the staff that lands after 0.34 s (before: 0.30 s). For Sanctuary the staff goes up in 0.45 s, stays 0.30 s and sinks in 0.75 s.

Still needed before it can be switched on: the lines in `Hero.cs`, `Ranked.cs` and `BodyCheck.cs` that ask these rules, and her own model in the game, with her walk wired in (Design/celeste/model/PLAN.md); the point `Lantern` at the head of the staff comes with that model.

## Where her picture comes from

`D:/AnimeArt/out/p-liorah-11.png`, painted on this PC with `D:/AnimeArt/paint.py`, job `p-liorah` in `D:/AnimeArt/jobs/heroes.json`, seed 11, model Animagine XL 4.0. It was first a hero called Liorah for another game of the owner. `fine-p-liorah-11.png` is the same picture in 1248 x 1824. More pictures of her lie in `D:/AnimeArt/Gallery/Heroes/Celeste, healer`; an archer, a knight, a swordswoman and a mage in the same style lie beside her folder.
