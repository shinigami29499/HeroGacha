# Evamor, second design: names and skill texts

By the UI writer lead, 29 December 2026, from the owner's words (`Teams/confirmed/twins.md`), the Fight lead's rules (`Design/EVAMOR.md` on `claude/evamor-2`, 10f92fc8) and the Story lead's limits. The names are final. The names after `@` are proposals: the Fight lead says which names the code has, and a text whose rule changes is corrected here by its writer.

## Class, element and limits

- Class: **Twinsoul**
- Element: **Spirit** (hers alone)
- Everything the player taps is an ultimate: one for each sister, two for each true form. She has no skill on a cooldown.
- "True form" for what the owner calls the truth form. The two are **the wolf** (Mor) and **the angel** (Eva).
- No "hunt", "prey", "lamb" or "mask" for them; no "dawn" or "morning" for Eva's light; no word on where it comes from. Name Mor only where "more" would make no sense.

## Both sisters

**Shared Breath** (passive)

    [on:When one sister is hurt:] the other takes [n:@bondpart%] of it too.
    [dim:This cannot bring her down.]
    Both have [n:@bondleech%] [leech:life steal].
    [on:On heal or life steal:] the other gets [n:@bondshare%] of it too.
    [on:When one sister falls:] the other takes her true form, with full health.
    [on:On revive:] both are sisters again.

## Mor, the bow

**Follow My Arrow** (passive)

    [on:After every @markevery shots:] the next one marks.
    [on:The marked enemy:] [n:-@markstacks] [defdown:defense stacks] for [n:@marktime s].
    [on:Eva:] break free of every state and dash to it.

**Slip Away** (passive)

    [on:When an enemy reaches her:] dash to the safest place within [n:@slipfar m], [hidden:invisible] and [safe:invulnerable].
    Then [n:+@sliphaste%] [speed:attack speed] for [n:@sliptime s].
    [on:While this dash is ready:] [n:+@slipstacks] [atkup:attack stacks].
    [dim:Once every @sliprest s.]

**Call Her Down** (ultimate)

    Mark a place up to [range:@callfar m] away with a dark arrow. Eva takes the angel's shape, flies up and comes down there.
    [on:On landing:] [n:@calldamage damage] to enemies [area m=@callwide:around the mark]. [push:Push back] and [stun:stun] for [n:@callstun s].
    Then Eva is herself again.

## Eva, the two swords

**Unseen Step** (passive)

    [on:While dashing:] [hidden:invisible], [safe:invulnerable] and [immune:immune] to [cc:crowd control].
    [on:After a dash:] [n:+@stepstacks] [atkup:attack stacks] and [n:+@stephaste%] [speed:attack speed] for [n:@steptime s].

**Turned Blade** (passive)

    [n:@parry%] chance to [parry:parry] a blow by hand.
    [on:After a parry:] [stun:stun] the attacker for [n:@parrystun s]. It gets [n:-@parrystacks] [defdown:defense stacks] for [n:@parrytime s].
    Dash behind it, [safe:invulnerable], for [n:@parrydamage damage] to a [point:weak point], and [down:knock it down].

**Black Veil** (ultimate)

    Dash to the enemy with the most others around it and hold it for [n:@veilhold s].
    Mor is [safe:invulnerable] and [immune:immune] to [cc:crowd control] while she shoots [n:@veilvolleys] volleys there.
    [on:First volley:] black smoke [area m=@veilwide:around it] for [n:@veiltime s]. Enemies in it move [n:@veilslow%] slower and cannot [evade:evade] or [block:block].
    [on:Each later volley:] [n:@veildamage damage] to all enemies in the smoke.

## The wolf (Mor's true form)

**Red Trail** (passive)

    [on:On hit:] add [n:@trailbleed] [bleed:bleed stack].
    [on:Against a bleeding enemy:] [n:@trailleech%] [leech:life steal].

**Made of Smoke** (passive)

    [n:@smokeevade%] [evade:evade] chance, [n:+@smokerise%] for every second since her last evade, at most [n:@smokemost%].
    [on:After an evade:] turn to smoke, [safe:invulnerable], and take shape at the enemy with the [weak:lowest health]. [down:Knock it down] and add [n:@smokebleed] [bleed:bleed stacks].

**Black Fang** (assassin passive): the text of `Gathering Tide`, with the same facts.

**Moonless Night** (ultimate)

    Appear behind each bleeding enemy and strike it once for every [n:@huntper] bleed stacks on it, at least once.
    [on:Each strike:] [n:@huntdamage damage] and [n:@huntbleed] [bleed:bleed stacks].
    Up to [n:@huntmost] strikes. [safe:Invulnerable] until the last one.
    [dim:Needs a bleeding enemy.]

**Howl of Grief** (ultimate)

    [n:@howlbleed] [bleed:bleed stacks] to enemies [area m=@howlwide:around her]. They get [n:-@howlstacks] [atkdown:attack stacks] for [n:@howltime s].
    [on:All heroes:] [n:+@howlleech%] [leech:life steal] for [n:@howltime s].

## The angel (Eva's true form)

**Descent** (passive)

    [on:On taking this shape:] rise high and slam down: [n:@descentdamage damage] and [stun:stun] for [n:@descentstun s] to enemies [area m=@descentwide:around her].
    [on:After @spearfor s:] change to the bow. Dash behind your team, [hidden:invisible] and [safe:invulnerable], and rain [n:@rainvolleys] volleys of [n:@raindamage damage] on the largest group.
    [on:After @bowfor s:] back to the spear.

**Guarding Light** (passive, spear)

    [n:+@guardblock%] [block:block] chance.
    [on:Enemy within @guardfar m, none in reach:] dash in behind the shield: [stun:stun] for [n:@bashstun s]. Enemies [near m=@guardwide:nearby] fight only her for [n:@guardtaunt s].
    [on:After every @guardevery hits:] the next blow hits all enemies before her.

**Far Light** (passive, bow)

    [n:+@farstacks] [atkup:attack stacks].
    [on:After every @farevery hits:] the next is an arrow of light through every enemy in its line.
    Enemies cannot choose her as a target while another hero of the team stands.

**Under Her Wings** (ultimate)

    [on:All heroes:] [safe:invulnerable] for [n:@wingstime s].

**Falling Star** (ultimate)

    A spear of light falls on a place up to [range:@starfar m] away.
    [on:Within @starcore m:] [n:@starcoredamage damage].
    [on:Up to @starwide m:] [n:@stardamage damage].
    [on:Both:] [stun:stun] for [n:@starstun s].

## Two new class passives

`Challenge` and `Keen Eye` stay as they are written. The angel does not use them: with the spear she has the new knight passive, with the bow the new ranger passive.

**Steady Shield** (knight passive)

    [on:After a block:] [n:+@steadystacks] [defup:defense stacks] for [n:@steadytime s].

**Long Aim** (ranger passive)

    [on:On a hit from farther than @aimfar m:] [n:+@aimmore%] damage.

## Two new explanations (`Glossary.cs`)

- `hidden`, name "Invisible": "Enemies cannot choose her as their target."
- `parry`, name "Parry": "Turn a blow aside with a blade, so that it does no damage."

## Still to come

The help book's cards for the Twinsoul class, the playground lines, the lines on the hero page and the patch notes follow with each step that ships.
