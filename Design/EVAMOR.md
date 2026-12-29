# Evamor, second design

Fight lead, 29 December 2026. The owner's words stand in `D:/AnimeArt/HeroGacha/work/briefs/evamor-2-words.md` and in `Teams/confirmed/twins.md`; they beat everything older. This page says how they are built. **Every number is a starting value** until the section "Measured" says otherwise. All of them have a name in `Assets/Game/HeroTwins.cs` (the sisters) or `Assets/Game/HeroForms.cs` (the true forms), or stand in their line of `Kit.cs`, so a change is one number. The rules of 1.27 (Tipping Scale, Full Circle, In Her Shadow, The Other Half and the skills of the one who was left alone) are gone; they are in Git.

**The owner's correction, the same evening:** "Syster have 2 skill which is 2 ultimste. No cd skjll", "Truth form have 1 ultimate. Maybr u inveted another for each". So Evamor has no skill with a cooldown at all: each sister has one ultimate, and each true form has two, the owner's and one of ours.

One hero, one place in the team, two bodies: **Eva**, the black sister, and **Mor**, the white one. While both stand they are the two sisters. When one falls, the other takes her true form: Mor is a dark wolf, Eva an angel of light.

## The two sisters

| | Eva | Mor |
|---|---|---|
| Fights like | assassin: hand to hand, goes for whom an assassin goes for | ranger: 5 m |
| Weapons | two white swords | a black bow |
| Health | 85 | 35. The split decides who falls first, so that the player meets both true forms (see "Measured") |
| Passive 1 | **Dash.** While she dashes nobody sees her, and nothing can hurt or hold her. After every dash: +25 % attack speed and 20 attack stacks for 3 s | **Mark shot.** After every 4 shots the next one marks: 20 defense stacks less for 5 s. Eva at once shakes off every state and dashes to that enemy |
| Passive 2 | **Parry.** 20 % chance against a blow by hand. The enemy is stunned for 1.5 s and has 20 defense stacks less for 4 s; she goes round behind it, untouchable, hits a weak point for 24 damage and knocks it down | **Way out.** Every 8 s, when an enemy is on her: she dashes to the safest place within 4 m, unseen and untouchable, then +30 % attack speed for 3 s. While it is ready: 15 attack stacks |
| Ultimate, 50 s | **Black Veil.** She dashes to the enemy with the most others around it and holds it in place for 3 s. Nothing can hurt or hold Mor while she shoots three volleys there. The first leaves a black smoke on the ground, 2.6 m, 5 s: whoever is in it is 40 % slower and can neither evade nor block. The second and the third hit everybody in it for 16 damage each | **Call Her Down.** Mor's dark arrow marks a place up to 8 m away, 3 m around it. Eva becomes the angel, flies up and comes down there: 30 damage, knocked back, stunned for 1.5 s. Then she is herself again |

**Both together, always:**
- When one is hurt, the other loses 20 % of the same damage as well. That part never brings her down.
- Both steal 12 % of the damage they deal by hits as life.
- Of all healing and stolen life one of them gets, the other gets 30 % on top. What was passed on is not passed on again, in both rules.
- Each sister fills her own mana and spends it on her own ultimate. The one who takes her true form begins it with the mana of the one who had more.
- When one falls, the other takes her true form with full health.
- If the fallen one is raised, both are sisters again.

**AUTO** uses each ultimate when it is worth it, as for every hero: three enemies near the place, a giant, or somebody badly hurt. Without AUTO they wait for the player.

## Mor's true form: the wolf (assassin)

Health 130, attack and defense of the assassin.

- **Passive 1:** every basic hit adds 1 bleed stack. Against an enemy that bleeds, 20 % of the damage comes back as health.
- **Passive 2:** 30 % chance to evade, and 4 % more for every second since the last evade, at most 60 %. After an evade there is no step aside: the wolf falls apart into smoke and forms again at the enemy with the least health, knocks it down and adds 2 bleed stacks. It cannot be hurt on the way.
- **Class passive of the assassin (Black Fang):** more critical hits, and every hit that is not critical makes the next critical one stronger (as Lielle has it).
One bar of mana for both ultimates, full after 40 s; whichever is used spends it.

- **Ultimate 1, Moonless Night:** appears behind every bleeding enemy and strikes: one strike for every 2 bleed stacks it had, at least one, 14 damage and 2 bleed stacks each. At most 12 strikes in all. Without a bleeding enemy it cannot be used. It cannot be hurt until the last strike.
- **Ultimate 2, Howl of Grief (ours):** everybody within 5 m gets 4 bleed stacks and has 25 attack stacks less for 6 s. For the same time every hero steals 10 % of the damage they deal as life. So it prepares the hunt, and it helps the team when there is nothing to hunt yet.

All real stuns of the game last 1.5 s, and a mini stun 0.35 s, whatever skill they come from; so these do too.

## Eva's true form: the angel (spear and shield, or bow)

Health 170 in both roles. Attack and defense follow the role.

- **Passive 1:** she takes the form by rising high into the sky and slamming down: 28 damage and 1.5 s stun within 3.2 m. She begins with spear and shield. After 10 s she changes to the bow: unseen and untouchable she dashes to the safest place behind the team, and two volleys rain onto the largest group (2.4 m, 14 damage each). After 8 s she changes back to the spear.
- **Passive 2, spear (knight's place):** 20 % more block chance. When nobody is within her reach but somebody within 6 m, she dashes in behind the shield: a mini stun of 0.35 s, and everybody within 3 m fights only her for 3 s. After every 2 hits the next blow hits everybody in front of her within 2.8 m.
- **Passive 2, bow (long range, 8 m):** 20 attack stacks. After every 2 hits the next shot is an arrow of light that goes through everybody in a line. Nobody chooses her as a target while another hero of the team stands.
- **Class passive of her role:** knight (Steady Shield): every block gives 15 defense stacks for 4 s. Ranger (Long Aim): hits from farther than 5 m deal 10 % more damage. Knight and ranger had none; these two are ours.

One bar of mana for both ultimates, full after 45 s; whichever is used spends it.

- **Ultimate 1, Under Her Wings:** nothing can hurt any hero for 3 s.
- **Ultimate 2, Falling Star (ours):** a spear of light falls on a place up to 8 m away: 80 damage within 1 m, 35 up to 2.8 m, stunned for 1.5 s. It breaks off a crushing blow like every ultimate. So she has one ultimate that saves and one that strikes.

## Measured

Simulator, 29 December 2026, AUTO, usual columns (1, 1, 1, 2, 3), heroes at the level of the chapter. "With a Lin" is the usual team of four Lins and Celestia; "with Evamor" has her in the place of the fourth Lin.

| Chapter | With a Lin | With Evamor as she is now |
|---|---|---|
| 5 | 73 % of 64 | 73 % of 64 |
| 8 | 62 % of 64 | 78 % of 64 |
| both | 68 % of 128 | 76 % of 128 |

Read a value of 64 fights as give or take 11, one of 128 as give or take 8. On the same 128 seeds she wins 33 fights that the Lin loses, and loses 23 that the Lin wins. So she is at least as strong as a Lin; whether she is a little stronger is not certain.

**Who falls first** decides which true form the player sees:

| Health of Eva and Mor | Eva fell first | Mor fell first |
|---|---|---|
| 75 and 75 | 13 | 0 |
| 95 and 55 | 19 | 4 |
| 95 and 55, and enemies who strike from afar, and assassins, go for Mor first | 18 | 7 |
| 85 and 35 with the same rule (now) | 18 | 20 |

- The last line counts only seeds that were not used to choose the values. 95 and 40, and 95 and 30, did about as well as 85 and 35 in the first trial, so the exact split matters little as long as Mor is frail.
- The win rate with 95 and 55 was 81 % of 64, but it was measured before the new moves were joined, so it cannot be compared directly.
- **Damage a second:** both sisters together about 34, the wolf about 34, of which more than half is bleed, the angel about 13 with the spear and 25 with the bow. The angel's values come from few fights.
- **AUTO hunts from 2 strikes on.** With 4 and with 3 it hardly ever used Moonless Night, because Howl of Grief came first. With 2 it uses both about equally often, each once in about five minutes of fight. The win rates above were measured with 3.
- **Seldom seen under AUTO:** Under Her Wings (once in about seven minutes) and Falling Star.

## How the owner's words were read

- "b2" is "behind", "vile" is "veil". "Sword instantly break all state and dash to the enemy": Eva, the sister with the swords, breaks free of every state.
- "Cant not be target qwhile other alive" (bow of the angel): while another hero of the team stands.
- "when not evade hit increase x percen per sec": the chance grows every second until she evades, then begins again.
- "Always walk together" (28 December) holds between the rounds. In the fight Eva goes where an assassin goes, because the new words send her there by dash after dash.
- "Per 2 bleed they have minimum 1 strike": the stacks count at the moment the ultimate begins. Otherwise the 2 new stacks of each strike would feed the next one without end.

## Names in the code

For the leads who read the rules. These names stay as they are while the numbers move.

- `Form` is an enum of its own, not inside `Hero`: `None` (every other hero), `Sister`, `Wolf`, `Spear`, `Bow`.
- `Hero.half` (`Eva`, `Mor`), `Hero.Twin`, `Hero.Joined`: both sisters stand.
- `Hero.Form`: what she is now. `Hero.Borrowed`: Mor has called Eva down, so she looks like the angel for this one blow while her form stays `Sister`. `Hero.Formed`: a static event (hero, old form, new form).
- `Hero.SwapLeft`, `Hero.SwapFull`: seconds until the angel changes her role, and the whole time.
- Ultimates, for each body on its own: `Hero.Greats` says how many she has now (1 for every other hero and for a sister, 2 in a true form). `n` is 0 or 1: `ReadyFor(n)` (mana full, and there is reason: the hunt needs somebody who bleeds), `GreatOf(n)` (the `Skill` with name and text), `AimsOf(n)`, `AimSizeOf(n)`, `Aimed_(n, finger, out at, out who)`, `Ask(n)`, `Ask(n, Vector3 finger)`. Without `n` everything means the first one, as before. `Hero.Called` says which one was called last. Mana is `Power` of the body.
- `Hero.Passed` (from, to, damage) and `Hero.Shared` (from, to, health): static events.
- `Fighter.Untargeted`: nobody can choose this one now. `Fighter.Unseen`: this one is invisible now (dash, smoke, change of role).
- Kits, readable without a fight: `Kit.EvaPair`, `Kit.MorPair`, `Kit.Wolf`, `Kit.Spear`, `Kit.Bow`. `skills` holds four as in every kit: passive, Shared Breath or the class passive, passive, first ultimate. `Kit.Own` stays empty for her. `Kit.Ultimate2` is the second ultimate, null for everybody else. `Kit.Cools` is false where the second place is no skill with a waiting time.

## Pictures until the new bodies are there

The sisters keep today's bodies and weapons. The angel is Eva's body with her white sword and ring, the wolf is Mor's body. Every place that needs a pose, an effect or a body is one named call, listed below. `Hero.Formed` is the moment to change the body.

**Names of the moves** (agreed with the Motion lead). A blow carries its name in `Strike.pose`; what is no blow is told by `Hero.Acts(name, seconds)`, which sets `Hero.Act`, `Hero.ActFor` (seconds until the blow falls or the dash arrives), `Hero.ActedAt`, `Hero.ActAt` (the place) and `Hero.ActOn` (the enemy, or null) and calls the static event `Hero.Acted`.

- Eva: `parry`, `behind`, `doom`, `dash`. Mor: `marked`, `away`, `dark`, `volley1`, `volley2`, `volley3`.
- Angel: `leap`, `slam`, `bash`, `cone`, `swap`, `rain`, `beam`, `heaven`, `spear`.
- Wolf: `bite`, `claw`, `maul`, `smoke`, `rend`, `howl`. The rules keep running on the ordinary body, which is not drawn; the Motion lead's component draws the wolf in its place.
