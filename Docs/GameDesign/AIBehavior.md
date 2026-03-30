# Call of Duty 3 Remake - Enemy AI Behavior Design

## Overview
Enemy AI uses a Finite State Machine (FSM) with distinct states for different behaviors. Each enemy type may have variations in stats and available states.

## Core FSM States
1. **Idle** - Patrol or guard position
2. **Alert** - Investigating a disturbance
3. **Combat** - Engaging the player
4. **Take Cover** - Seeking cover when under fire
5. **Flank** - Attempting to maneuver around player
6. **Retreat** - Falling back when heavily damaged
7. **Surrender** - Giving up when overwhelmed (rare)
8. **Reinforce** - Calling for help or waiting for backup

## State Transitions
- Idle → Alert: Heard noise, saw movement, took damage
- Alert → Combat: Saw player clearly
- Alert → Idle: Investigation timed out, no threat found
- Combat → Take Cover: Under fire, low health, or suppressed
- Combat → Flank: Have path to flank, not under direct fire
- Flank → Combat: In position to attack
- Combat → Retreat: Health below threshold, overwhelmed
- Retreat → Combat: Reached safe distance, regrouped
- Take Cover → Combat: Flanked or suppressed time expired
- Take Cover → Idle: Safe for extended period
- Retreat → Idle: Safely retreated, will resume patrol
- Any State → Reinforce: Radio call for help (specific enemies)
- Reinforce → Idle/Combat: After calling, resume previous state

## Enemy Types & Variations

### Grunt (Standard Infantry)
- Health: Medium
- Accuracy: Medium
- Aggression: Medium
- Weapons: Rifles, SMGs
- States: All core states
- Special: Can throw grenades when player in cover

### Elite/Veteran
- Health: High
- Accuracy: High
- Aggression: High
- Weapons: Better rifles, sometimes MG
- States: All states, faster transitions
- Special: More tactical, better flanking, less likely to retreat

### Sniper
- Health: Low
- Accuracy: Very High (long range)
- Aggression: Low (prefers to stay hidden)
- Weapons: Sniper rifle, pistol
- States: Idle (camping), Alert, Combat (rarely closes distance)
- Special: Long detection range, takes time to aim, vulnerable when spotted

### Machine Gunner
- Health: Medium-High
- Accuracy: Low-Medium (but high volume)
- Aggression: Medium
- Weapons: LMG or MMG
- States: Idle (setting up), Alert, Combat (suppressing fire)
- Special: High damage suppression, slow to move, vulnerable when relocating

### Officer/Leader
- Health: Medium
- Accuracy: Medium
- Aggression: Low
- Weapons: Pistol or SMG
- States: Similar to grunt but less likely to advance
- Special: Can call reinforcements, boosts nearby enemy morale

### Tank Crewman (when outside vehicle)
- Health: Low
- Accuracy: Medium
- Weapons: SMG or pistol
- States: Idle (near vehicle), Alert, Combat (defensive)
- Special: Will try to return to vehicle if available

### Flamethrower Operator
- Health: Medium
- Accuracy: Short range only
- Aggression: High (likes to close distance)
- Weapons: Flamethrower, pistol backup
- States: Idle, Alert, Combat (aggressive advance)
- Special: Extreme close-range damage, vulnerable to explosive weapons

## State Details

### Idle State
- Patrol along predefined waypoints
- Guard a specific location or object
- May chat with nearby enemies (audio cues)
- Low alertness, slow to react
- Transition to Alert on: hearing gunfire, seeing ally die, taking damage, seeing player

### Alert State
- Move to last known player position or sound source
- Look around cautiously
- Call out to allies ("Is someone there?", "Check it out!")
- Increase accuracy slightly
- Duration: Time-limited (5-15s) or until player confirmed/lost
- Transition to Combat on: seeing player, taking damage
- Transition to Idle on: timer expired with no contact

### Combat State
- Primary state for engaging player
- Use cover intelligently (pop-out shooting)
- Attempt to flank when possible
- Use grenades to flush player from cover
- Communicate with squad ("Flanking left!", "Cover me!")
- Accuracy based on enemy type and difficulty
- Transition to Take Cover when: under effective fire, low health
- Transition to Flank when: opportunity presents
- Transition to Retreat when: health critical or overwhelmed

### Take Cover State
- Move to best available cover
- Peek and shoot when safe
- Wait for suppression to end or reload
- May throw grenades if player close
- Transition to Combat when: suppression ends or flank opportunity
- Transition to Idle when: safe for extended period

### Flank State
- Navigate to position behind or to side of player
- Use concealment when possible (not just cover)
- Once in position, transition to Combat
- High vulnerability during movement
- Transition to Combat when: in flanking position
- Transition to Retreat if: detected and under fire during maneuver

### Retreat State
- Move to predefined safe positions or away from player
- Use smoke grenades if available (higher ranks)
- Do not engage unless necessary
- Transition to Combat when: reached safe area and regrouped
- Transition to Idle when: safely distant and recovered

### Reinforce State
- Specific enemies (officers, radiomen) can call for backup
- Play radio animation and audio
- May reveal position briefly
- After calling, return to previous state
- Reinforcements arrive after delay (scripted spawns)

## Difficulty Effects on AI
- **Easy**: Slower reactions, lower accuracy, less grenade use, more prone to retreat
- **Normal**: Balanced as described above
- **Hard**: Faster reactions, higher accuracy, better grenade tactics, less retreat
- **Veteran**: Near-perfect accuracy, optimal flanking, minimal retreat, smart grenade usage

## Special Behaviors
- **Grenade Use**: Enemies throw grenades when player is in cover, rushing a position, or grouped
- **Squad Communication**: Enemies call out actions (flanking, reloading, suppressing)
- **Morale System**: Squads fight better when leader alive, may retreat if leader killed
- **Vehicle Interaction**: Engineers may repair vehicles, crews abandon destroyed vehicles
- **Environmental Awareness**: React to explosions, fire, collapsing structures