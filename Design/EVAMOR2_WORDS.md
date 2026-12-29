# Evamor, second design: names and skill texts

By the UI writer lead, 29 December 2026, from the owner's words (`Teams/confirmed/twins.md`). The names are final. The texts are written before the rules exist: the names after `@` are proposals, the Fight lead adds them to `Glossary.Fact` (or tells the UI writer the names used), and a text whose rule turns out different is corrected here by its writer.

## Class and element

- Class: **Twinsoul**
- Element: **Spirit** (hers alone)
- Evamor has no skill on a cooldown: everything the player taps is an ultimate, two for the sisters and two for each true form, and every text calls them ultimates.
- "True form" for what the owner calls the truth form. The two are **the wolf** (Mor) and **the angel** (Eva).

## Both sisters

**Shared Breath** (passive)

    [on:When one sister is hit:] the other takes [n:@bondpart%] of the damage too.
    Both have [n:@bondleech%] [leech:life steal].
    [on:On heal or life steal:] the other gets [n:@bondshare%] of it.
    [on:When one sister falls:] the other takes her true form, with full health.

## Mor, the bow

**Follow My Arrow** (passive)

    [on:Every @markevery basic hits:] the next is a marking arrow.
    The marked enemy takes [n:+@markmore%] damage for [n:@marktime s].
    [on:Eva:] [cleanse:cleanse] herself and dash to it.

**Slip Away** (passive)

    [on:Enemy in melee:] dash up to [n:@slipfar m] to a safe spot and be [hidden:invisible] on the way.
    [n:+@sliphaste%] [speed:attack speed] for [n:@sliptime s] after it.
    [on:While this dash is ready:] [n:+@slipmore%] damage.
    [dim:Once every @sliprest s.]

**Call Her Down** (ultimate)

    Shoot a dark arrow that marks a place. Eva takes the angel's shape, flies up and dives there.
    [on:On landing:] [n:@calldamage damage], [push:push back] and [stun:stun] for [n:@callstun s] to all enemies [area m=@callwide:in the marked place].
    Then she is herself again.

## Eva, the two swords

**Unseen Step** (passive)

    [on:While dashing:] [hidden:invisible] and [immune:immune] to damage and [cc:crowd control].
    [on:After a dash:] [n:+@stepstacks] [atkup:attack stacks] and [n:+@stephaste%] [speed:attack speed] for [n:@steptime s].

**Turned Blade** (passive)

    [n:@parry%] [parry:parry] chance.
    [on:After a parry:] [stun:stun] the attacker. It takes [n:+@parrymore%] damage for [n:@parrytime s].
    Dash behind it, untouchable on the way, hit a [point:weak point] and [down:knock it down].

**Black Veil** (ultimate)

    Dash to the enemy with the most of its own side around it and hold it in place for [n:@veilhold s].
    Mor is [immune:immune] to everything and shoots [n:@veilvolleys] volleys.
    [on:First volley:] a black veil on the ground for [n:@veiltime s]. Enemies in it move [n:@veilslow%] slower and cannot [evade:evade].
    [on:Each later volley:] [n:@veildamage damage].

## The wolf (Mor's true form)

**Red Trail** (passive)

    [on:On hit:] add [n:@trailbleed] [bleed:bleed stack].
    [on:On a hit against a bleeding enemy:] [leech:life steal] of [n:@trailleech%].

**Made of Smoke** (passive)

    [n:+@smokeevade%] [evade:evade] chance.
    [on:After a hit on her:] [n:+@smokerise%] evade chance per second, until her next evade.
    [on:After an evade:] turn to smoke and take shape at the enemy with the [weak:lowest health]. [down:Knock it down] and add [n:@smokebleed] [bleed:bleed stacks].

**Night Hunt** (ultimate)

    Appear behind each bleeding enemy and strike it, once for every [n:@huntper] bleed stacks, and at least once.
    [on:Each strike:] [n:@huntdamage damage] and [n:@huntbleed] [bleed:bleed stacks].
    [dim:Only bleeding enemies can be chosen.]

**Hunter's Moon** (assassin passive): the text of `Gathering Tide`, with the same facts or her own.

## The angel (Eva's true form)

**From Heaven** (passive)

    [on:On taking this shape:] spring high into the sky and slam down with the spear: [stun:stun] enemies [area m=@heavenwide:around her] for [n:@heavenstun s].
    [on:Every @swapevery s:] change between spear and bow.
    [on:On the change to the bow:] be [hidden:invisible], dash to a safe spot at the back and rain [n:@heavenvolleys] volleys on the enemies.
    [dim:Her health stays. Only attack and defense change.]

**Guarding Light** (passive, spear)

    [n:+@guardblock%] [block:block] chance.
    [on:When she is free and sees an enemy:] dash in with the shield: [mini:mini stun], and it fights only her for [n:@guardtaunt s].
    [on:Every @guardevery hits:] the next strikes all enemies in a cone before her.

**Far Light** (passive, bow)

    [n:+@farmore%] damage.
    [on:Every @farevery hits:] a light arrow flies straight ahead: [n:@fardamage damage] to every enemy in its line.
    Enemies cannot choose her as a target while another hero of the team stands.

**Under Her Wings** (ultimate)

    [on:All heroes:] [safe:invulnerable] for [n:@wingstime s].

**Class passives:** with the spear `Challenge`, with the bow `Keen Eye`, as they are written for those classes.

**The second ultimate of the wolf and of the angel:** the Fight lead makes the rules; the name and the text are written here when they stand.

## Two new explanations (`Glossary.cs`)

- `hidden`, name "Invisible": "Enemies cannot choose her as their target."
- `parry`, name "Parry": "Turn a blow aside with a blade, so that it does no damage."

## Still to come

The help book's cards for the Twinsoul class, the playground lines, the lines on the hero page and the patch notes follow with each step that ships.
