# Celestia, Tansy and Anselm: the owner's kit words (1 January 2027)

Answer to Fight lead 155b's questions (`Teams/log/fight-155b.md`), as typed by the owner:

> Celestia is healer class. Yes old old skill but make it better. Ulti buff or revive whole team. Tansy then become supporter class remove revive on ulti, remove straight heal. Now provide damage reduction buf and rejuvinatoon buff. Rejuvination is stackable buff which give 5 heal per sec on every stack. Have their own cd per stack
> All long range can walk only
> Anselm is knight class with ability to taken damage from other hero. Will not counter on block like others tank but have more chance to block. Extremlty tanki with defensive skill. If on field, prevent 1 last ally from dying, immune to damage until he is death

Coordinator's reading:
- Celestia takes the Healer class back (her old five skills in `git show 098da208:Design/celeste/CELESTE.md`, improved); her ultimate buffs or revives the whole team.
- Tansy becomes a Supporter class: no straight heal, no revive on her ultimate; she gives a damage-reduction buff and a Rejuvenation buff. Rejuvenation stacks, each stack heals 5 per second and has its own cooldown.
- All long-range heroes only walk, never run.
- Anselm: Knight class; takes damage for other heroes; does not counter on a block (unlike the other knights) but blocks more often; very tanky with defensive skills. While he is on the field he stops one last ally from dying (immune to damage until he is dead himself).
Open for the Fight lead to settle by itself (predict and go): exact numbers, the wording of "prevent the last ally from dying" (one ally at a time, once per fight?).

## Anselm update (owner, 1 January 2027)

> Anselm update. If celestia on field. Take 100% damage from celetia. Ulti, plug spear on ground. Buff buff ally, call uppon golden warrior to support the battle field. First use call 3 sword and spear, 2n call 5 sword spear mage,3rd call 10 all type include 1 captain. Every after have stronger buff and revive upto 3 sol prio their rank if they r fallen

Coordinator's reading:
- With Celestia on the field, Anselm takes 100% of the damage Celestia would take (he shields her fully).
- Ultimate: he plants his spear in the ground; allies get a buff and he calls golden soldiers (the existing golden soldiers, `claude/golden-soldiers-model`) to the field.
- First use: 3 soldiers (sword, spear). Second use: 5 (sword, spear, mage). Third use: 10 of all types including 1 captain.
- Every use after the third: stronger buff, and he revives up to 3 fallen soldiers, highest rank first.
- Open for the Fight lead (predict and go): "use" counted per fight; soldier stats and duration; the buff numbers.

## Golden soldiers, models, Tansy passive (owner, 1 January 2027)

> Golden soldier can take golden armies bodies for now
> Celestia and Anselm already have art and model
> Tansy new class suppert. Passive is every 3 attack put a random stack on allies. Attack, attack speed, defense. With it own cd

Reading: the called soldiers use the existing golden soldier bodies (the game's golden army); Celestia and Anselm are offered to players now (art and model count as given; where a model is not in `main` yet, the Model lead's branch is joined); Tansy's class is Supporter in code; her passive: every 3rd attack puts one random stack (attack, attack speed or defense) on allies, with its own cooldown per stack.
