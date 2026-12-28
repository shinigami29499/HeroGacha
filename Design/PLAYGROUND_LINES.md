# Playground: one line for each move

Written by the UI writer for the Interface lead's list with a play button (owner: "detail list with play button like epic seven"). At most 60 letters each. Checked against `Playground.cs`, `PlayMoves.cs` and the skill texts on `claude/next-join`.

Tabs: Skills, Actions, Defense, Poses. The heading for what happens to a hero who is hit: Reactions (the help book's name), not "When struck".

| Board | Name | Line |
| --- | --- | --- |
| Lin | Fire Dome | Raise a barrier before a hit. If it breaks, burn enemies. |
| Lin | Ember Step | Block or evade a hit, then strike back with fire. |
| Lin | Dragon Flame | Leap into the biggest group to knock down, stun and burn. |
| Lin | Rising Flame | Each hit adds speed and damage. Some hits also burn. |
| Lin | Attack 1 | Throw three punches at the nearest enemy. |
| Lin | Attack 2 | Throw three kicks at the nearest enemy. |
| Lin | Flying knee | Jump at the nearest enemy and strike with her knee. |
| Lin | Dash | Rush low to the nearest enemy, then run back. |
| Lin | Only block | Block a blow and do not strike back. |
| Lin | Block a shot | Block a thrown star and do not strike back. |
| Lin | Deflect a shot | Raise the dome and send a thrown star back. |
| Lin | Dome breaks | Break the dome to burn the enemies nearby. |
| Lin | Only evade | Step aside from a blow and do not strike back. |
| Lin | Evade a shot | Step aside from a thrown star. |
| Lin | All in front | Block a blow, then hit and burn all enemies in front. |
| Lin | Weak point | Evade a blow, then hit and burn a weak point nearby. |
| Lin | Light hit | Take a light blow in her own way. |
| Lin | Threat | Turn to each enemy that becomes the greatest threat. |
| Lin | Idle | Stand ready. |
| Lin | Victory | Celebrate a win. |
| Lin | Defeated | Lose all health and fall. |
| Celestia | Third Light | In place of every third attack, heal the weakest ally. |
| Celestia | Sanctuary | Guard herself and an ally, and throw nearby enemies back. |
| Celestia | Unbroken Vow | Stop a hit as health falls and turn invulnerable. |
| Celestia | Return to Light | Revive a fallen ally, or cleanse and heal a hurt one. |
| Celestia | Holy shot | Shoot light from afar to weaken the enemy it hits. |
| Celestia | Staff push | Strike an enemy up close with her staff. |
| Celestia | Heal an ally | Cleanse a hurt ally, heal them and give them a barrier. |
| Celestia | Cleanse | Cleanse burn and poison from herself and an ally. |
| Celestia | Gentle Flame | Heal herself over time, and weaken the enemies she hits. |
| Celestia | Walk | Walk away and back with her staff. She never runs. |
| Celestia | Light hit | Take a light blow in her own way. |
| Celestia | Push back | Move back without falling, in her own way. |
| Celestia | Stun | Stand unable to act, in her own way. |
| Celestia | Idle | Stand ready. |
| Celestia | Victory | Celebrate a win. |
| Celestia | Defeated | Lose all health and fall. |
| Everyone | Idle | Stand and wait. |
| Everyone | Walk | Walk a few steps away and back. |
| Everyone | Run | Run a few steps away and back. |
| Everyone | Light hit | Flinch at a light blow. |
| Everyone | Heavy hit | Take a heavy blow. |
| Everyone | Shot | Take a hit from a thrown star. |
| Everyone | Push back | Move back without falling. |
| Everyone | Drag | Move by force to one point. |
| Everyone | Knockdown | Fall to the ground, then get up. |
| Everyone | Push back + knockdown | Move back, fall to the ground, then get up. |
| Everyone | Stun | Stand unable to act. |
| Everyone | Burn | Take burn damage every second. |
| Everyone | Poison | Take poison damage every second. |
| Everyone | Lightning | Take a lightning strike. |
| Everyone | Low health | Go down to a fifth of full health. |
| Everyone | Down | Lie dizzy on the floor, then struggle back up. |
| Everyone | Get up | Fall flat and get up at once. |
| Everyone | Launch | Fly up into the air and come down. |
| Everyone | Defeated | Lose all health and fall. |

The hero boards in `Playground.cs` have Victory as their only pose: Idle and Defeated are on the Everyone board. If the list shows them for Lin and Celestia, the Fight lead has to add them there.
