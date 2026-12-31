# Evamor, second design

Fight lead, 29 December 2026. The owner's words stand in `D:/AnimeArt/HeroGacha/work/briefs/evamor-2-words.md` and in `Teams/confirmed/twins.md`; they beat everything older. This page says how they are built. **Every number is a starting value** until the section "Measured" says otherwise. All of them have a name in `Assets/Game/HeroTwins.cs` (the sisters) or `Assets/Game/HeroForms.cs` (the true forms), or stand in their line of `Kit.cs`, so a change is one number. The rules of 1.27 (Tipping Scale, Full Circle, In Her Shadow, The Other Half and the skills of the one who was left alone) are gone; they are in Git.

**The owner's correction, the same evening:** "Syster have 2 skill which is 2 ultimste. No cd skjll", "Truth form have 1 ultimate. Maybr u inveted another for each". So Evamor has no skill with a cooldown at all: each sister has one ultimate, and each true form has two, the owner's and one of ours. **Changed the same night, see the next paragraph.**

**The owner, later the same night:** Howl of Grief is a skill with a waiting time, Falling Star too and only with the bow, and the spear gets a new skill: "dash to allies with lowest hp and in combat, buff defense + barrier for all in area then taunt all enemy in area". Shared Breath stands where other heroes have the class passive. So the sisters still have no skill with a waiting time, and each true form has one skill and one ultimate (`Teams/confirmed/twins.md`).

One hero to pick, two places in the team, two bodies with their own health (owner, 1 January 2027: "twin count as 2 hero. their stats is boosted and display separtedly"): **Eva**, the black sister, and **Mor**, the white one. While both stand they are the two sisters. When one falls, the other takes her true form: Mor is a dark wolf, Eva an angel of light.

## The two sisters

Since 1 January 2027 the weapons follow the owner's new art (`Teams/confirmed/twins.md`): the first two skills, class, reach and health belong to the weapon and changed hands; the ultimates and the true forms belong to the sister and stayed. Texts further down that were written before this day may still name the other sister with a weapon.

| | Eva, black | Mor, white |
|---|---|---|
| Fights like | ranger: 5 m | assassin: hand to hand, goes for whom an assassin goes for |
| Weapon | a black bow | a white scythe; two blades of light until her new body is there |
| Health | 75 | 165. The split decides who falls first, so that the player meets both true forms (see "Measured") |
| Passive 1 | **Follow My Arrow.** Every hit takes attack stacks from the enemy. After every 4 shots the next one marks: 2 defense stacks less for 5 s. Mor at once shakes off every state and dashes to that enemy | **Unseen Step.** Every hit takes defense stacks from the enemy. While she dashes nobody sees her, and nothing can hurt or hold her |
| Passive 2 | **Slip Away.** Every 8 s, when an enemy is on her: she dashes to the safest place within 4 m, unseen and untouchable, then +30 % attack speed for 3 s. While it is ready: 2 attack stacks | **Turned Blade.** 20 % chance against a blow by hand. The enemy is stunned for 1.5 s and has 2 defense stacks less for 4 s; she goes round behind it, untouchable, hits a weak point and knocks it down |
| Ultimate, 50 s | **Black Veil.** Mor dashes to the enemy with the most others around it and holds it in place for 3 s. Nothing can hurt or hold Eva while she shoots three volleys there. The first leaves a black smoke on the ground, 5 s: whoever is in it is 40 % slower and can neither evade nor block. The second and the third hit everybody in it for 16 damage each | **Call Her Down.** She points at a place up to 8 m away and Eva's dark arrow marks it. Eva becomes the angel, flies up and comes down there: 30 damage, knocked back, stunned for 1.5 s. Then she is herself again |

**Both together, always:**
- Since 1 January 2027 Mor, by hand, has 165 health and Eva, with the bow, 75; both have the full attack of their class, the wolf has 150 health and the angel 180. Before, as one hero in one place, they had 85 by hand and 35 with the bow and attacked at 80 %.
- When one is hurt, the other loses 20 % of the same damage as well. That part never brings her down.
- Both steal 8 % of the damage they deal by hits as life.
- Of all healing and stolen life one of them gets, the other gets 30 % on top. What was passed on is not passed on again, in both rules.
- Each sister fills her own mana and spends it on her own ultimate. The one who takes her true form begins it with the mana of the one who had more.
- When one falls, the other takes her true form with full health.
- If the fallen one is raised, both are sisters again.

**The skills of the true forms** come by themselves, also without AUTO, like the skill of every hero: Howl of Grief and Falling Star for two enemies, a giant or the last enemy; the skill of the spear when the hero in combat with the lowest health is below 75 % or has three enemies around. The player can also tap them, and send Falling Star by dragging.

**AUTO** uses each ultimate when it is worth it, as for every hero: three enemies near the place, a giant, or somebody badly hurt. Without AUTO they wait for the player.

## Mor's true form: the wolf (assassin)

Health 120, attack and defense of the assassin.

- **Passive 1:** every basic hit adds 1 bleed stack. Against an enemy that bleeds, 20 % of the damage comes back as health.
- **Passive 2:** 30 % chance to evade, and 4 % more for every second since the last evade, at most 60 %. After an evade there is no step aside: the wolf falls apart into smoke and forms again at the enemy with the least health, knocks it down and adds 2 bleed stacks. It cannot be hurt on the way.
- **Class passive of the assassin (Black Fang):** more critical hits, and every hit that is not critical makes the next critical one stronger (as Lielle has it).
- **Ultimate, Moonless Night** (mana full after 40 s)**:** appears behind every bleeding enemy and strikes: one strike for every 2 bleed stacks it had, at least one, 14 damage and 2 bleed stacks each. At most 12 strikes in all. Without a bleeding enemy it cannot be used. It cannot be hurt until the last strike.
- **Skill, Howl of Grief, every 12 s:** everybody within 5 m gets 2 bleed stacks and has 2 attack stacks less for 6 s (as an ultimate it was 4 and 3). For the same time every hero steals 10 % of the damage they deal as life. So it prepares the hunt, and it helps the team when there is nothing to hunt yet.

All real stuns of the game last 1.5 s, and a mini stun 0.35 s, whatever skill they come from; so these do too.

## Eva's true form: the angel (spear and shield, or bow)

Health 150 in both roles. Attack and defense follow the role.

- **Passive 1:** she takes the form by rising high into the sky and slamming down: 28 damage and 1.5 s stun within 3.2 m. She begins with spear and shield. After 10 s she changes to the bow: unseen and untouchable she dashes to the safest place behind the team, and two volleys rain onto the largest group (2.4 m, 14 damage each). After 8 s she changes back to the spear.
- **Passive 2, spear (knight's place):** 20 % more block chance. When nobody is within her reach but somebody within 6 m, she dashes in behind the shield: a mini stun of 0.35 s, and everybody within 3 m fights only her for 3 s. After every 2 hits the next blow hits everybody in front of her within 2.8 m.
- **Passive 2, bow (long range, 8 m):** 20 attack stacks. After every 2 hits the next shot is an arrow of light that goes through everybody in a line. Nobody chooses her as a target while another hero of the team stands.
- **Class passive of her role:** knight (Steady Shield): every block gives 3 defense stacks for 4 s. Ranger (Long Aim): hits from farther than 5 m deal 10 % more damage. Knight and ranger had none; these two are ours.

- **Ultimate, Under Her Wings** (mana full after 45 s)**:** nothing can hurt any hero for 2 s.
- **Skill of the spear, At Your Side, every 12 s:** she dashes to the hero in combat with the lowest health; if nobody is in combat, to the one with the lowest health of all; if nobody else stands, she stays where she is. 0.35 s later every hero within 4 m, herself included, has 3 defense stacks and a barrier of 15 % of their own full health for 5 s. 0.4 s after that every enemy within the same 4 m fights only her for 3 s. She cannot be hurt until then.
- **Skill of the bow, Falling Star, every 12 s:** a spear of light falls on a place up to 8 m away: 44 damage within 1 m, 22 up to 2.8 m, stunned for 1.5 s (as an ultimate it was 80 and 35). It no longer breaks off a crushing blow: only ultimates do that, and this one comes by itself.
- The waiting time of each role goes on while she is in the other one.

## Measured

**30 December 2026, with her skills as they are now and a stack worth 10 %:** in the fourth place of the usual team she wins 84 % of 288 fights in chapters 4, 5, 7 and 8, Lielle 78 %, Isveig 62 %, a Lin 60 %. None of her three newest skills makes the difference by itself. No number was changed; the table is in `Teams/fight.md`.

Everything below was measured before Howl of Grief and Falling Star became skills and before a stack was worth 10 %.

Simulator, 29 December 2026, AUTO, usual columns (1, 1, 1, 2, 3), heroes at the level of the chapter. "With a Lin" is the usual team of four Lins and Celestia; "with Evamor" has her in the place of the fourth Lin.

| Chapter | With a Lin | With Evamor as she is now |
|---|---|---|
| 5 | 73 % of 64 | 73 % of 64 |
| 8 | 62 % of 64 | 78 % of 64 |
| both | 68 % of 128 | 76 % of 128 |

Read a value of 64 fights as give or take 11, one of 128 as give or take 8. On the same 128 seeds she wins 33 fights that the Lin loses, and loses 23 that the Lin wins. So she is at least as strong as a Lin; whether she is a little stronger is not certain.

**Who falls first** decides which true form the player sees. In this table Eva is the one who fights by hand, as it was until 1 January 2027:

| Health of Eva and Mor | Eva fell first | Mor fell first |
|---|---|---|
| 75 and 75 | 13 | 0 |
| 95 and 55 | 19 | 4 |
| 95 and 55, and enemies who strike from afar, and assassins, go for Mor first | 18 | 7 |
| 85 and 35 with the same rule (until 1 January 2027) | 18 | 20 |

As two heroes (1 January 2027, true forms 150 and 180): with 120 and 120 Eva fell first 15 times and Mor 2, with 160 and 80 it was 11 to 7, with 170 and 70 7 to 13, and with 165 and 75 8 to 4. **Now, with the weapons changed round** (Mor 165 by hand, Eva 75 with the bow): Eva fell first 28 times and Mor 37 times in 48 fights, so both true forms are met about equally often.

- The last line counts only seeds that were not used to choose the values. 95 and 40, and 95 and 30, did about as well as 85 and 35 in the first trial, so the exact split matters little as long as Mor is frail.
- The win rate with 95 and 55 was 81 % of 64, but it was measured before the new moves were joined, so it cannot be compared directly.
- **Damage a second:** both sisters together about 35, the wolf about 34, of which more than half is bleed, the angel about 16 with the spear and 33 with the bow. The angel's values come from few fights.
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
- `Hero.half` (`Eva`, `Mor`), `Hero.Twin`, `Hero.Joined`: both sisters stand. `Hero.Cutter`: the one who fights by hand, `Hero.Bows`: the one who shoots; whatever belongs to a weapon asks these. `Hero.Darkly`: she is black now (Eva as a sister, Mor as the wolf), else white.
- `Hero.Form`: what she is now. `Hero.Borrowed`: Mor has called Eva down, so she looks like the angel for this one blow while her form stays `Sister`. `Hero.Formed`: a static event (hero, old form, new form).
- `Hero.SwapLeft`, `Hero.SwapFull`: seconds until the angel changes her role, and the whole time.
- Ultimates, for each body on its own: `Hero.Greats` says how many she has now (1 for every other hero and for a sister, 2 in a true form). `n` is 0 or 1: `ReadyFor(n)` (mana full, and there is reason: the hunt needs somebody who bleeds), `GreatOf(n)` (the `Skill` with name and text), `AimsOf(n)`, `AimSizeOf(n)`, `Aimed_(n, finger, out at, out who)`, `Ask(n)`, `Ask(n, Vector3 finger)`. Without `n` everything means the first one, as before. `Hero.Called` says which one was called last. Mana is `Power` of the body.
- `Hero.Passed` (from, to, damage) and `Hero.Shared` (from, to, health): static events.
- `Fighter.Untargeted`: nobody can choose this one now. `Fighter.Unseen`: this one is invisible now (dash, smoke, change of role).
- Kits, readable without a fight: `Kit.EvaPair`, `Kit.MorPair`, `Kit.Wolf`, `Kit.Spear`, `Kit.Bow`. `skills` holds four as in every kit in a true form: passive, skill, passive, ultimate; `Kit.Own` is the class passive. The two sisters have three (passive, passive, ultimate), `Kit.Own` is Shared Breath, `Kit.Active` is null and `Kit.Cools` false. What the player calls is `Hero.CallGreat` or `Hero.CallOwn`.

## Pictures until the new bodies are there

Each sister keeps her own older body; the weapon follows the sister and lies in her hands without a bone until the body brings one (`SpiritHand.cs`). In `EvamorMoves.cs` the poses keep the names of the older bodies: `Eva...` are those by hand, `Mor...` those with the bow. Every place that needs a pose, an effect or a body is one named call, listed below. `Hero.Formed` is the moment to change the body.

**Names of the moves** (agreed with the Motion lead). A blow carries its name in `Strike.pose`; what is no blow is told by `Hero.Acts(name, seconds)`, which sets `Hero.Act`, `Hero.ActFor` (seconds until the blow falls or the dash arrives), `Hero.ActedAt`, `Hero.ActAt` (the place) and `Hero.ActOn` (the enemy, or null) and calls the static event `Hero.Acted`.

- By hand (Mor): `parry`, `behind`, `doom`, `dash`. With the bow (Eva): `marked`, `away`, `dark`, `volley1`, `volley2`, `volley3`.
- Angel: `rally` (the dash to the hero in need), `shelter` (the barrier stands), `taunt`, `leap`, `slam`, `bash`, `cone`, `swap`, `rain`, `beam`, `heaven`, `spear`.
- Wolf: `bite`, `claw`, `maul`, `smoke`, `rend`, `howl`. The rules keep running on the ordinary body, which is not drawn; the Motion lead's component draws the wolf in its place.
