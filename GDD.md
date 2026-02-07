🎮 ANIMAL MERGE GAME — MASTER DESIGN DOCUMENT
Premium Mobile Merge Experience | Studio-Grade Architecture

📋 EXECUTIVE SUMMARY
This is the complete design blueprint for a AAA-quality mobile merge game that rivals Candy Crush's progression loop, Royal Match's juice, and Merge Dragons' satisfaction—but with deeper psychological hooks, procedural intelligence, and shader-driven visual feedback.
Core Pillars:

Progression: Level-based structure with 5-life gating (like match-3 giants)
Core Loop: Merge animals with rich visual/audio feedback
Monetization: Ethical, optional, psychologically timed
Retention: Near-miss design, daily hooks, emotional framing
Polish: Every pixel animated, every transition intentional


🧠 SECTION 1: GAME PSYCHOLOGY & RETENTION ARCHITECTURE
1.1 Player Motivation Model
We design around BJ Fogg's Behavior Model and variable reward schedules:
Motivation LayerImplementationPsychological HookAbilitySimple merge = instant dopamineLow barrier to entryTriggerPush notifications, lives refillExternal cue to returnReward UncertaintyRare animals appear randomlySlot-machine dopamineProgress VisibilityCollection book shows "84% complete"Zeigarnik effect (open loops)Social Proof"10M players unlocked Phoenix"FOMO + validation
1.2 Near-Miss Engineering
Critical Design: Players must almost succeed more often than they actually succeed.
Implementation:

Levels algorithmically designed to leave 1-2 merges incomplete
"You were SO close!" UI with visual emphasis on what was missing
Offer: "Try again? Watch ad for +5 moves"
Show silhouette of next rare animal in collection (95% unlocked → you're ONE MERGE away)

Why it works: Near-misses activate the same brain regions as actual wins (research: Clark et al., 2009, Nature Neuroscience)
1.3 Emotional Framing System
Every system message is emotionally charged:
Standard MessageEmotional Reframe"Out of lives""Your animals need rest! ⏰ Back in 15 min""Level failed""So close! The Golden Dragon is waiting...""Daily reward""Your animals missed you! Here's a gift 🎁""Ad offer""Watch this to give your animals energy!"
Tone: Warm, encouraging, never punishing. Like a friend, not a casino.

🎯 SECTION 2: LEVEL SYSTEM ARCHITECTURE
2.1 Life System (Match-3 Style)
Configuration:

Starting Lives: 5
Regeneration: 1 life every 30 minutes
Max Cap: 5 (prevents hoarding)
Grace Period: If at 0 lives, first retry is free (reduces frustration)

Life Loss Triggers:

Fail a level (don't meet merge goal)
Quit mid-level (prevents abuse)

Refill Options:

Wait: Natural regeneration (timer shown with breathing animation)
Watch Ad: +3 lives instantly
Soft Currency: 100 gems = 5 lives
Hard Currency: $0.99 = unlimited lives for 30 min

2.2 Procedural Level Generation System
We do NOT hand-craft 1000 levels. Instead:
Template-Based Generation
Level Templates (15-20 archetypes):

Classic Grid (7x7, symmetric, beginner-friendly)
Narrow Corridor (3x9, forces strategy)
Island Clusters (3 separate 4x4 grids, multi-front thinking)
Spiral (animals unlock inward)
Diamond (center is premium space)
Hexagonal (different merge adjacency rules)

Template Metadata:
Template: "Spiral"
Difficulty Base: Medium
Merge Spaces: 30
Blocker Slots: 8
Special Tile Slots: 4
Boss Animal Slots: 2
Procedural Rule Engine
Each level is generated via:
1. Difficulty Curve Algorithm
Difficulty(level) = BASE + (level / 10) * SCALE_FACTOR

Where:
- Moves available = inversely proportional to difficulty
- Blocker density = proportional to difficulty
- Rare animal frequency = proportional to difficulty (reward)
Example Progression:

Levels 1-10: 40 moves, 2 blockers, 0 special tiles
Levels 11-30: 35 moves, 5 blockers, 1 special tile
Levels 31-60: 30 moves, 8 blockers, 2 special tiles, 1 boss animal
Levels 61+: 25 moves, 10 blockers, 3 special tiles, dynamic hazards

2. Solvability Validation
Before presenting a level:

Simulation: AI solver runs 1000 attempts
Acceptance Criteria: 30-60% AI win rate
If too hard: Reduce blockers or add moves
If too easy: Reduce moves or add constraints

3. Dynamic Difficulty Adjustment (DDA)
Invisible difficulty tuning based on player performance:
If player fails same level 3+ times:
  → Reduce blockers by 10%
  → Add +2 moves
  → Increase rare animal spawn chance
  
If player wins 10 levels in a row:
  → Next 3 levels: +15% difficulty spike
  → Introduce new mechanics (keeps things fresh)
Player never sees this. It feels organic.
2.3 Level Goals & Variety
Goal Types (rotated to prevent monotony):

Merge to Target: "Create 3 Golden Eagles"
Collection: "Collect 50 animals of any type"
Rescue: "Free 10 animals from ice blocks"
Boss Battle: "Defeat the Dragon (merge 5 phoenixes near it)"
Time Trial: "Merge 30 animals in 60 seconds"
Combo Chain: "Achieve 5 merges in a row without gaps"

Visual Goal Display:

Top of screen: Animated goal tracker
Goal icons bounce when progress made
Completion: Explosion of confetti + slow-motion camera zoom


🐾 SECTION 3: MERGE MECHANICS — THE HEART OF THE GAME
3.1 Merge Rules
Core Mechanic:

3 of the same animal merge into the next tier
Animals must be adjacent (orthogonal or diagonal, configurable per level)
Merge chain reaction: If merge creates new adjacent triplets, they auto-merge (with escalating VFX)

Merge Tiers:
Tier 1: Mouse → Tier 2: Rabbit → Tier 3: Fox → Tier 4: Wolf → Tier 5: Bear → Tier 6: Lion → Tier 7: Dragon → Tier 8: Phoenix (Ultra-Rare)
Each tier jump = exponentially more satisfying VFX.
3.2 Visual Feedback System (THE JUICE)
This is where we separate from amateur implementations.
Pre-Merge Anticipation (0.3 seconds)
When player drags 3rd animal into position:

Shader: Outline Pulse

All 3 animals get glowing outline (gold for common, rainbow for rare)
Outline pulses 2x rapidly
Shader: Fresnel glow + HDR bloom


Animation: Hover Levitation

Animals lift 10px off grid
Gentle float animation (sine wave)
Drop shadow intensifies


Audio: Rising Chime

Layered pitch rise (like charging a spell)
Subtle sub-bass rumble (haptic feedback on supported devices)


Particle Prep:

Golden sparkles orbit the trio
Grid cells beneath glow softly



The Merge Moment (0.6 seconds)
Frame-by-frame choreography:
Frames 0-10 (0.0-0.16s):

All 3 animals squash inward (scale to 0.8x)
White flash shader overlay (additive blend)
Camera: Micro zoom-in (1.0x → 1.05x)

Frames 11-20 (0.16-0.33s):

Animals fade to white silhouettes
Particle explosion: 50+ golden sparkles burst outward
Screen shake: 2px oscillation (only if rare merge)
Audio: Crystalline "TING!" + whoosh

Frames 21-36 (0.33-0.6s):

New animal spawns from center (scale from 0 → 1.2 → 1.0, elastic ease)
Shader: Chromatic aberration on new animal (RGB split, quickly resolves)
Glow shader: Soft god-rays emanate for 0.3s
Landing impact: Small shockwave ripple (shader ring that expands)

Post-Merge Aftermath (0.4 seconds)

Camera: Ease back to 1.0x scale
New animal does idle bounce (subtle breathe animation)
If rare: Spotlight effect (radial gradient darkens rest of board, highlights new animal)
If ultra-rare: Slow-motion (Time.timeScale = 0.3 for 0.5s)

Shader Breakdown (Unity Shader Graph)
Shaders Needed:

Outline Glow Shader

Fresnel node + HDR color
Animatable glow intensity (controlled by script)


Squash-Stretch Shader

Vertex displacement (non-uniform scale on Y-axis)


Dissolve Shader

Noise texture + cutoff threshold
Used when animals are "consumed" in merge


Particle Shader

Additive blending
Alpha fade over lifetime
Soft particles (depth fade)


Radial Glow Shader

Post-process effect
Temporary vignette with inverse gradient


Chromatic Aberration Shader

RGB channel split (offset red/blue slightly)
Auto-resolve over 0.2s



All shaders are GPU-instanced for performance.
3.3 Merge Sound Design
Layered Audio System:
Each merge plays 3-5 simultaneous sounds:

Base Merge: "Plop" (varies by tier—higher tier = deeper pitch)
Material Layer: Fabric rustle (animals are plush/soft)
Magic Layer: Sparkle chime (varies by rarity)
Impact Layer: Soft thud (physicality)
Reward Layer: (Rare only) Angelic choir stinger

Adaptive Music:

Merge combos (3+ in a row) trigger music intensity boost
Rare merges add melodic flourish to background track
Boss levels have unique battle music


⚡ SECTION 4: POWERUPS & BOOSTERS
4.1 Powerup Design Philosophy
Goal: Powerups should feel OVERPOWERED but be SCARCE.
Acquisition Methods:

Level Rewards: Every 10 levels = 1 random powerup
Daily Login: Day 7 = guaranteed legendary powerup
Ad Reward: Watch ad = choose 1 of 3 powerups
Purchase: Gem store bundles
Lucky Spin: Daily wheel (psychological anchor)

4.2 Powerup Roster
Tier 1: Common Powerups
1. Extra Moves (+5)

VFX: Clock icon spins, green "+5" flies to move counter
Use Case: Extend close games

2. Shuffle Board

VFX: Board "shakes," animals hop and land in new spots
Use Case: Escape deadlock states

3. Reveal Hint

VFX: Golden arrow points to best merge for 3 seconds
Use Case: Help struggling players

Tier 2: Rare Powerups
4. Animal Bomb

Effect: Removes all animals of selected type
VFX: Selected animals glow red, then explode in sequence (0.1s delay each, creates satisfying cascade)
Audio: Fireworks + bass boom

5. Tier Skip

Effect: Instantly upgrades one animal by +2 tiers
VFX: Animal spins in whirlwind, emerges as higher tier
Use Case: Shortcut to boss animals

6. Golden Merge

Effect: Next merge gives 2x the normal reward
VFX: Entire board gets golden tint, selected animals have pulsing crowns

Tier 3: Legendary Powerups
7. Phoenix Rebirth

Effect: If you fail a level, auto-resurrect with +10 moves
VFX: Screen goes white, phoenix silhouette flies across, board resets with golden glow
Use Case: Save a near-win (generates "OMG I ALMOST LOST" relief)

8. Time Freeze

Effect: (Time-trial levels) Pause timer for 30 seconds
VFX: Everything turns blue-tinted, clock on fire

9. Chain Reactor

Effect: Next 3 merges auto-trigger adjacent merges (even if not 3-match)
VFX: Merges create shockwaves that force nearby animals together
Use Case: Insane combo potential (makes players feel godlike)

4.3 Powerup UI/UX
Activation Flow:

Pre-Level Selection:

Before starting level, show powerup slots (3 max)
Drag powerups from inventory into slots
Empty slots pulse gently ("You could use a booster here...")


In-Level Activation:

Powerup icons at bottom, glowing when available
Tap to activate:

Screen darkens (vignette)
Powerup icon enlarges to center (elastic scale)
Instruction tooltip appears ("Tap an animal to bomb it")
Board highlights valid targets


After use:

Icon shatters (glass break shader)
Particles scatter
Slot goes dark





Psychological Trick:

Show "Used: 0/3 powerups" at end screen
Players who didn't use powerups feel wasteful → more likely to use next time
Creates sunk-cost mentality


🎨 SECTION 5: UI/UX DESIGN SYSTEM
5.1 Design Principles
Every UI element must:

Breathe: Idle animations (scale 0.98x ↔ 1.02x, 2-second loop)
Respond: Tap feedback (scale down 0.9x for 0.1s, haptic tick)
Guide: Motion directs eye (e.g., "Play" button subtly bounces)
Delight: Micro-interactions (stars twinkle when you hover buttons)

Forbidden:

Static UI elements
Instant transitions (always ease)
Harsh cuts (always crossfade or slide)

5.2 Home Screen Design
Layout Hierarchy (Top to Bottom):

Header Bar

Soft Currency (Gems): Animated coin icon, count ticks up/down
Lives Counter: Heart icons (filled/empty), refill timer beneath
Settings Gear: Subtle rotate on hover


Hero Section

Current Level: Giant "Level 47" text with embossed shader
Progress Bar: "Chapter 2: Forest Realm" (fills as you complete chapters)
Featured Animal: Rotating 3D model of newest unlocked animal (lit with rim light)


Play Button (THE STAR)

Size: 30% of screen width
Animation Loop:

0.0-1.0s: Scale 1.0 → 1.05 (ease-out)
1.0-2.0s: Scale 1.05 → 1.0 (ease-in)
Continuous: Soft glow pulse (shader)


Tap Response:

Squash: Scale to 0.85 in 0.1s
Particle burst: Confetti from edges
Audio: Triumphant horn
Transition: Screen slides down (play button expands to fill screen, becomes level grid)




Secondary Actions (Horizontal Carousel)

Collection Book: "84/120 Animals"

Icon bounces when new animal available


Daily Rewards: "Day 4/7" with gift box icon
Shop: Gem icon with red notification dot
Events: Rotating banners (timed challenges)



Background:

Parallax Layers (4 total):

Sky: Slow gradient shift (day/night cycle over 10 min)
Clouds: Drift right at 5px/s
Mountains: Drift right at 2px/s (parallax depth)
Foreground Trees: Drift right at 10px/s, sway slightly


Ambient Particles: Fireflies, leaves, gentle snow (depending on chapter theme)

5.3 Level Start Transition
Sequence (2.5 seconds):
0.0-0.5s: Zoom Out

Home screen scales down to 0.0x (center point)
Circular wipe shader (iris close)
Audio: Whoosh

0.5-1.0s: Theme Reveal

Background fades in (e.g., forest scene)
Ambient sounds start (birds, wind)

1.0-1.5s: Grid Build

Grid tiles fall from top, one column at a time (0.1s delay between columns)
Each tile "lands" with bounce (scale 1.0 → 1.2 → 1.0)
Audio: Xylophone notes (ascending scale)

1.5-2.0s: Animals Populate

Animals fade in with pop (scale 0 → 1.1 → 1.0)
Random stagger (each animal +0.05s delay from last)

2.0-2.5s: UI Elements Enter

Move Counter: Slides from top
Goal Display: Slides from left
Powerup Slots: Slide from bottom
Play Area Glow: Subtle vignette focuses on grid

2.5s: Control Unlocked

Gentle pulse on grid ("Go ahead, start merging!")

5.4 Level Complete Celebration
Sequence (5 seconds):
Victory Fanfare (Audio):

3-note trumpet flourish
Crowd cheer (subtle, not obnoxious)

0.0-0.5s: Freeze Frame

Gameplay freezes
Screen flashes white (0.1s)
"LEVEL COMPLETE!" text scales from 0 → 1.5 → 1.0 (elastic)

0.5-1.5s: Star Rating

3 star outlines appear
Stars fill one-by-one based on score:

Each star:

Scales from 0 → 1.2 → 1.0
Golden sparkle explosion
"Ding!" sound (pitch increases per star)




If 3 stars: Extra confetti cannon

1.5-3.0s: Reward Shower

Gems Earned: Count ticks up rapidly (with tick sounds)
Animals unlocked: Fly from grid to collection book icon
Powerups earned: Chest opens, powerup flies out

3.0-4.0s: Next Level Tease

Silhouette of next level's boss animal appears
Text: "Next: Unlock the Golden Phoenix!"
Subtle zoom on silhouette (curiosity hook)

4.0-5.0s: CTA Buttons Appear

"Next Level" (primary, glowing)
"Replay for 3 Stars" (secondary, if < 3 stars)
"Quit" (tertiary, small, bottom-left)

5.5 Monetization UI (The Gentle Nudge)
Out of Lives Screen:
Instead of:

"Out of Lives. Buy more or wait."

We show:
Visual:

Cute animals sleeping in hammock (animated idle)
Thought bubble above them: "Zzz... 💤"

Text:

"Your animals are tired!"
Subtext: "They'll be ready in 18 minutes, or..."

Options (Presented as "Treats"):

"Give them energy!" (Watch ad icon)

Button glows gently


"Magic potion" (100 gems icon)

Sparkles around icon


"Wait" (hour glass icon)

Calm, blue button



Psychological Framing:

NOT punitive ("You failed, pay up")
Framed as caring for animals (emotional bond)
Player feels like generous caretaker, not wallet


💰 SECTION 6: MONETIZATION ARCHITECTURE
6.1 Revenue Streams
Primary:

Rewarded Video Ads (50% of revenue)
In-App Purchases (35%)
Banner Ads (10%)
Interstitial Ads (5%)

Goal: $0.40 ARPDAU (Average Revenue Per Daily Active User)
6.2 Ad Integration Strategy
Rewarded Ads (The Hero)
Placement Points (Psychologically Optimized):

After Level Failure (Retry Offer)

Timing: Immediately after loss screen
Frame: "Try again with +5 moves! Watch this quick ad"
Acceptance Rate Target: 60%+
Why it works: Player just invested effort, sunk cost kicks in


Lives Refill

Timing: When at 0 lives
Frame: "Get 3 lives instantly!"
Acceptance Rate Target: 40%+
Why it works: Removes wait friction


Double Rewards

Timing: After level complete screen
Frame: "Double your gems! (250 → 500)"
Acceptance Rate Target: 70%+
Why it works: Pure upside, no downside


Daily Bonus Chest

Timing: Once per day, when player logs in
Frame: "Your daily gift is here! Watch to unlock"
Acceptance Rate Target: 80%+
Why it works: FOMO + routine


Lucky Wheel Spin

Timing: Accessible from home screen, cooldown 4 hours
Frame: "Free spin! Watch ad to try"
Why it works: Gambling psychology



Banner Ads (The Background)
Placement:

Home screen only (bottom 10% of screen)
Animated entrance: Slides up from bottom after 3s on home screen
Collapsible: Tap X to hide (doesn't remove, just minimizes)

Forbidden:

NEVER during active gameplay
NEVER during level transitions
NEVER during celebration screens

Interstitial Ads (The Rare Guest)
Trigger Conditions:

After every 10 levels completed
After 20 minutes of continuous play (cooldown)
After voluntary quit from home screen (exit interstitial)

Psychological Pacing:

Only show when player has just completed a goal (they feel satisfied, less resentment)
Never show after a loss (would feel punishing)

Frequency Cap:

Max 1 interstitial per 15-minute session
Max 4 interstitials per day

6.3 In-App Purchases (IAP) Design
Gem Packs (Soft Currency):
PackGemsPrice$ per GemBonusTiny100$0.99$0.0099-Small500$4.99$0.0100+50 gemsMedium1,200$9.99$0.0083+200 gemsLarge2,500$19.99$0.0080+500 gemsMega6,500$49.99$0.0077+1,500 gems
Value Anchoring:

Display "Best Value!" tag on $19.99 pack
Show "Most Popular!" tag on $9.99 pack
Limited-time offer: "Double gems on first purchase!"

Powerup Bundles:
BundleContentsPriceStarter Kit3 common powerups + 500 gems$2.99Pro Kit2 rare powerups + 1,200 gems$9.99Legend Kit1 legendary + 3 rare + 2,500 gems$19.99
VIP Pass (Subscription):
$4.99/month:

Unlimited lives (no waiting)
2x gem earnings
Exclusive VIP animals
No banner ads
Daily legendary powerup

Framing:

"VIP Club Membership"
Icon: Golden crown next to player name
Trial: 7 days free (automatic conversion hook)

6.4 Ethical Monetization Safeguards
Children Protection:

Parental gate on all purchases (solve simple math problem)
No loot boxes (all purchases show exact contents)
No dark patterns (e.g., "Buy now or lose discount!" timers)

Addiction Prevention:

Spending Limit: After $50 in 24 hours, show "Take a break?" prompt
Time Played Warning: After 2 hours continuous, suggest break
Transparency: "You've spent $X this month" shown in settings

Goal: Players feel respected, not exploited.

📊 SECTION 7: PROGRESSION & ECONOMY DESIGN
7.1 Soft Currency (Gems) Economy
Earning Gems:
SourceAmountFrequencyLevel complete50-150 (scales with difficulty)Per level3-star level+100 bonusPer perfect levelDaily login100 (Day 1) → 500 (Day 7)DailyDaily quest200Once per dayAd reward50Unlimited (1 per ad)Collection milestone500Per 10 animals unlockedEvent participation1,000Weekly event
Spending Gems:
SinkCostPsychological Value5 Lives100 gems"Keep playing NOW"Common powerup150 gemsTacticalRare powerup500 gemsStrategicLegendary powerup1,500 gemsEmergencySkip level300 gemsFrustration relief valveCosmetic skins (animals)800-2,000 gemsPersonalization
Daily Gem Flow Target:

F2P Player: 300-500 gems/day (via play + ads)
Light Spender: 1,000+ gems/day (via play + small IAP)
Whale: Unlimited (via IAP)

7.2 Hard Currency (Real Money) Exclusives
Items ONLY Buyable with Real Money:

VIP Pass ($4.99/month)
Premium Animal Skins ($0.99-$2.99 each)
Seasonal Bundles ($9.99, limited-time)

Why Separate?

Creates perceived value for hard currency
F2P players never feel "paywalled" from core gameplay
Cosmetics = status symbol (social proof)

7.3 Animal Collection System (The Long Game)
Collection Book UI:
Structure:

8 Chapters (Forest, Ocean, Desert, Arctic, Jungle, Sky, Mythical, Legendary)
15 animals per chapter = 120 total animals
Rarity Distribution:

70 Common (easy to get)
30 Rare (medium challenge)
15 Epic (hard to unlock)
5 Legendary (ultra-rare, requires specific achievements)



Unlock Mechanisms:

Merge-Based: Most animals unlocked via gameplay
Achievement-Based: "Complete 50 levels without powerups → Unlock Stoic Owl"
Event-Based: Seasonal animals (e.g., "Halloween Ghost Cat")
IAP-Based: Premium skins (cosmetic only, doesn't affect gameplay)

Collection Book VFX:

Locked animals: Show silhouette + glowing lock icon
Newly unlocked: Animal "breaks free" from lock (shatter effect)
Viewing unlocked animal: 3D model viewer (swipe to rotate, pinch to zoom)
Completion milestone: Every 10 animals = fireworks + gem reward

Psychological Hook:

"87% Complete" prominently displayed
Zeigarnik effect: Open loops compel completion
Social Sharing: "I just unlocked Phoenix! 🔥" → Auto-generate shareable image


🧪 SECTION 8: RETENTION SYSTEMS
8.1 Daily Rewards Calendar
7-Day Cycle:
DayRewardVisual1100 gemsCoin pile21 common powerupGift box3200 gemsLarger coin pile41 rare powerupGolden gift box5300 gemsTreasure chest61 legendary powerupEpic chest7500 gems + exclusive animalRainbow explosion
UI Design:

Calendar grid shows all 7 days
Past days: Greyed out, checkmarked
Today: Glowing, bouncing
Future days: Subtle, enticing
Miss a day: "Streak broken! Start over at Day 1"

Psychological Trick:

Day 7 is SO valuable that missing it feels terrible
Creates daily habit loop

8.2 Daily Quests
3 Quests Per Day (Refresh at Midnight Local Time):
Quest Examples:

"Complete 5 levels" → 150 gems
"Merge 30 animals" → 100 gems
"Use 2 powerups" → 1 random powerup
"Achieve a 3-star rating" → 200 gems
"Unlock 1 new animal" → 1 rare powerup

UI:

Quest Panel: Slides in from left when tapped
Progress Bars: Animate in real-time (e.g., "5/30 animals merged")
Completion: Quest card flips over, reward flies to currency counter

8.3 Events (Limited-Time Hooks)
Event Types:
1. Leaderboard Challenges (Weekly)

"Merge the most animals this week!"
Prizes:

Top 1%: 5,000 gems + legendary powerup
Top 10%: 2,000 gems + rare powerup
Top 50%: 500 gems
Everyone else: Participation reward



Psychological Driver: Competition + social proof
2. Themed Chapters (Seasonal)

"Winter Wonderland" (December): Ice-themed animals, snow VFX
"Spooky Season" (October): Ghost animals, haunted forest
"Ocean Depths" (Summer): Underwater levels

Limited-time animals (FOMO)
3. Community Challenges (Global)

"All players combined: Merge 1 billion animals!"
Reward: If goal hit, everyone gets 1,000 gems

Psychological Driver: Collective effort, us-vs-the-game
8.4 Push Notifications (The Gentle Reminder)
Triggers:

Lives Full: "Your animals are ready to play! 🐾"

Sent when lives refill to 5/5
Open rate target: 15%


Daily Reward Unclaimed: "Don't forget your gift! 🎁"

Sent if user hasn't logged in today (1x per day, 6 PM local)
Open rate target: 20%


Event Ending Soon: "Last chance to unlock Ghost Cat! 👻"

Sent 6 hours before event ends
Open rate target: 25%


New Level Unlocked: "Level 51 awaits! Ready to merge? 🔥"

Sent 24 hours after last session
Open rate target: 10%



Tone:

Friendly, never spammy
Emojis for warmth
Max 2 notifications per day


🎨 SECTION 9: VISUAL IDENTITY & ANIMATION PHILOSOPHY
9.1 Art Style
Aesthetic: Modern Soft Realism

Animals: Slightly stylized (Pixar-esque), expressive eyes, soft fur shaders
Environments: Painterly backgrounds (hand-painted textures), depth via parallax
UI: Flat design with depth cues (subtle drop shadows, gradient overlays)

Color Palette:
Primary:

Warm Gold (#FFD700) → Rewards, highlights
Soft Blue (#4A90E2) → Calm, background
Vibrant Green (#7ED321) → Success, progress

Accent:

Purple (#9013FE) → Rare/legendary items
Red-Orange (#FF6B6B) → Alerts, powerups

Neutral:

Off-White (#F5F5F5) → Backgrounds
Charcoal (#2C3E50) → Text

9.2 Animation Timing (Disney Principles)
Every animation follows:

Squash & Stretch: Animals compress/expand (subtle, not cartoony)
Anticipation: Before action, slight wind-up (e.g., before merge, animals lean in)
Staging: Clear visual hierarchy (one focal point at a time)
Ease In/Out: No linear motion (always use easing curves)
Arcs: Natural motion follows curves, not straight lines
Secondary Action: E.g., ears wiggle after animal lands
Exaggeration: Just enough to feel premium (10% over realistic)

Timing Standards:
ActionDurationEasingButton press0.1sEase-out-backMenu transition0.4sEase-in-out-cubicParticle burst0.6sEase-out-quadCelebration1.5-3.0sElastic
9.3 Camera Work
Dynamic Camera (Subtle):

Idle: Very slow drift (pan 50px over 30s)
Merge: Micro zoom-in (1.05x) during rare merges
Celebration: Zoom out slightly (0.95x) to show full board confetti
Boss Battle: Subtle shake on boss actions

Implementation:

Cinemachine (Unity)
Noise-based shake (Perlin noise)
Smooth damping (no jarring cuts)


🛠️ SECTION 10: TECHNICAL ARCHITECTURE (UNITY)
10.1 Project Structure
Assets/
├── _Project/
│   ├── Scripts/
│   │   ├── Core/
│   │   │   ├── GameManager.cs (Singleton, orchestrates everything)
│   │   │   ├── LevelManager.cs (Level loading, goal tracking)
│   │   │   ├── InputManager.cs (Touch/click handling)
│   │   ├── Merge/
│   │   │   ├── MergeController.cs (Merge logic)
│   │   │   ├── Animal.cs (Animal data + behavior)
│   │   │   ├── GridCell.cs (Grid slot logic)
│   │   ├── UI/
│   │   │   ├── UIManager.cs (All UI orchestration)
│   │   │   ├── HomeScreen.cs
│   │   │   ├── LevelCompleteScreen.cs
│   │   ├── Powerups/
│   │   │   ├── PowerupBase.cs (Abstract class)
│   │   │   ├── BombPowerup.cs
│   │   │   ├── ShufflePowerup.cs
│   │   ├── Progression/
│   │   │   ├── LevelGenerator.cs (Procedural levels)
│   │   │   ├── DifficultyScaler.cs
│   │   │   ├── CollectionManager.cs
│   │   ├── Monetization/
│   │   │   ├── AdManager.cs (Unity Ads integration)
│   │   │   ├── IAPManager.cs (Unity IAP)
│   │   │   ├── RewardedAdHandler.cs
│   │   ├── Audio/
│   │   │   ├── AudioManager.cs (FMOD or Unity Audio)
│   │   │   ├── MusicController.cs
│   ├── ScriptableObjects/
│   │   ├── LevelTemplates/ (Template configs)
│   │   ├── AnimalData/ (Stats, rarity, visuals)
│   │   ├── PowerupData/
│   ├── Prefabs/
│   │   ├── Animals/
│   │   ├── UI/
│   │   ├── VFX/
│   ├── Shaders/
│   │   ├── OutlineGlow.shadergraph
│   │   ├── Dissolve.shadergraph
│   │   ├── ChromaticAberration.shadergraph
│   ├── Art/
│   │   ├── Sprites/
│   │   ├── Textures/
│   │   ├── Animations/
│   ├── Audio/
│   │   ├── SFX/
│   │   ├── Music/
│   ├── Scenes/
│   │   ├── Home.unity
│   │   ├── Gameplay.unity
│   │   ├── Loading.unity
10.2 Core Systems
A. GameManager (Singleton)
Responsibilities:

Game state management (Home, Playing, Paused, Complete)
Scene transitions
Save/load data
Analytics tracking

Key Methods:
csharppublic void StartLevel(int levelIndex)
public void CompleteLevel(int stars, int gemsEarned)
public void FailLevel()
public void PauseGame()
public void QuitToHome()
B. LevelManager
Responsibilities:

Load level configuration (from ScriptableObject or generated)
Track goal progress
Validate moves
Trigger level complete/fail

Key Data:
csharppublic class Level
{
    public int levelID;
    public LevelTemplate template;
    public GoalType goalType;
    public int goalTarget;
    public int movesAllowed;
    public List<Animal> startingAnimals;
}
C. MergeController
Responsibilities:

Detect merge conditions
Execute merge sequence (VFX + animation)
Handle chain reactions
Validate merge rules

Merge Logic:
csharpprivate IEnumerator ExecuteMerge(List<Animal> animals)
{
    // 1. Anticipation phase
    foreach (var animal in animals)
        animal.PlayAnticipationAnim();
    yield return new WaitForSeconds(0.3f);
    
    // 2. Merge phase
    SpawnVFX(mergePosition);
    AudioManager.Play("Merge_Tier" + tierLevel);
    CameraShake(intensity: 0.1f);
    yield return new WaitForSeconds(0.6f);
    
    // 3. Spawn new animal
    Animal newAnimal = SpawnAnimal(nextTier, mergePosition);
    newAnimal.PlaySpawnAnim();
    
    // 4. Check for chain reactions
    CheckAdjacentMerges(newAnimal.gridPosition);
}
D. UIManager
Responsibilities:

Orchestrate all UI screens
Handle transitions
Update currency displays
Show popups

UI Transition System:
csharppublic void ShowScreen(UIScreen screen, float duration = 0.4f)
{
    // Hide current
    currentScreen.Hide(duration);
    
    // Show new
    screen.Show(duration);
    currentScreen = screen;
}
E. LevelGenerator (Procedural)
Responsibilities:

Generate levels on-the-fly
Apply difficulty scaling
Validate solvability

Generation Pipeline:
csharppublic Level GenerateLevel(int levelIndex)
{
    // 1. Select template
    LevelTemplate template = SelectTemplate(levelIndex);
    
    // 2. Scale difficulty
    int moves = CalculateMoves(levelIndex);
    int blockers = CalculateBlockers(levelIndex);
    
    // 3. Populate grid
    List<Animal> animals = PopulateGrid(template, levelIndex);
    
    // 4. Validate
    if (!IsSolvable(animals, moves))
        return GenerateLevel(levelIndex); // Retry
    
    return new Level(template, animals, moves);
}
10.3 Data Persistence
Save System (JSON):
Save File Structure:
json{
  "playerID": "uuid-1234",
  "currentLevel": 47,
  "gems": 2450,
  "lives": 3,
  "livesRefillTime": "2026-02-06T14:30:00Z",
  "unlockedAnimals": [1, 2, 3, 5, 8, 13, 21],
  "powerups": {
    "bomb": 2,
    "shuffle": 1,
    "tierSkip": 0
  },
  "dailyRewardStreak": 4,
  "lastLoginDate": "2026-02-06",
  "settings": {
    "musicVolume": 0.7,
    "sfxVolume": 0.9,
    "notifications": true
  }
}
Save Triggers:

After every level complete
After every purchase
When app goes to background
Every 5 minutes (auto-save)

Cloud Save:

Integrate Unity Cloud Save or PlayFab
Allow cross-device progression

10.4 Performance Optimization
Target:

60 FPS on mid-range devices (2019+)
30 FPS minimum on low-end (2017)

Strategies:

Object Pooling:

Animals, VFX particles, UI popups
Pre-instantiate pools on game start


Texture Atlasing:

All animal sprites in 2-3 atlases
Reduces draw calls


Shader LOD:

High-end: Full shader effects
Mid-range: Reduced particles
Low-end: Simplified shaders (no glow)


Addressables:

Load assets on-demand
Reduce initial app size


GPU Instancing:

All animal sprites use same material
Batch rendering



Profiling:

Unity Profiler (CPU, GPU, memory)
Test on actual low-end devices (not just editor)


🎵 SECTION 11: AUDIO DESIGN
11.1 Music System
Adaptive Music Layers:
Base Layer (Always Playing):

Soft piano melody
Ambient pads
Gentle percussion

Intensity Layer (Triggered by Combos):

Strings swell
Faster percussion
Builds tension

Celebration Layer (Rare Merges):

Brass fanfare
Choir stinger
Triumphant melody

Implementation:

FMOD or Wwise (adaptive audio middleware)
Crossfade layers based on game state
Smooth transitions (no harsh cuts)

Music Variety:

Home Screen: Uplifting, welcoming
Gameplay: Focused, rhythmic
Boss Levels: Epic, intense
Victory: Triumphant, celebratory

11.2 SFX Design
Categories:
1. Merge Sounds (Tiered):

Tier 1-2: Soft "plop" (high pitch)
Tier 3-4: Deeper "bloop" (mid pitch)
Tier 5-6: Rich "chime" (low pitch)
Tier 7-8: Magical "shimmer" (layered)

2. UI Sounds:

Button Tap: Crisp click
Menu Open: Whoosh + chime
Currency Earned: Coin jingle
Powerup Activate: Electric zap

3. Ambient:

Forest Level: Birds, wind rustling
Ocean Level: Waves, seagulls
Boss Level: Ominous rumble

Audio Principles:

Layered: Each action = 2-3 simultaneous sounds
Pitched: Vary pitch ±10% per instance (prevents repetition fatigue)
Spatialized: (If 3D animals) Slight panning based on position


📈 SECTION 12: ANALYTICS & KPIs
12.1 Key Metrics to Track
Retention:

D1 Retention: % of players who return after 1 day (Target: 40%+)
D7 Retention: % who return after 7 days (Target: 20%+)
D30 Retention: % who return after 30 days (Target: 10%+)

Engagement:

Session Length: Average time per session (Target: 8-12 min)
Sessions Per Day: (Target: 3-4)
Levels Completed Per Session: (Target: 5-7)

Monetization:

ARPDAU: Average revenue per daily active user (Target: $0.30-$0.50)
Conversion Rate: % of players who make IAP (Target: 3-5%)
Ad Fill Rate: % of ad requests filled (Target: 95%+)
Ad eCPM: Effective cost per 1000 impressions (Target: $10-$15)

Progression:

Level 10 Completion Rate: (Target: 80%+)
Level 50 Completion Rate: (Target: 40%+)
Average Level Attempts: (Target: 1.3-1.5)

12.2 Analytics Implementation
Tools:

Unity Analytics (basic)
GameAnalytics or Firebase (advanced)
AppsFlyer (attribution)

Events to Track:
csharp// Level events
Analytics.CustomEvent("level_start", new Dictionary<string, object> {
    { "level", levelIndex },
    { "lives", playerLives }
});

Analytics.CustomEvent("level_complete", new Dictionary<string, object> {
    { "level", levelIndex },
    { "stars", stars },
    { "attempts", attempts },
    { "powerups_used", powerupsUsed }
});

// Monetization events
Analytics.CustomEvent("rewarded_ad_shown", new Dictionary<string, object> {
    { "placement", "lives_refill" },
    { "currency_earned", 0 }
});

Analytics.CustomEvent("iap_purchase", new Dictionary<string, object> {
    { "product_id", "gem_pack_medium" },
    { "price", 9.99 }
});
12.3 A/B Testing Framework
Test Ideas:

Lives Regeneration Time:

A: 30 min per life
B: 20 min per life
Metric: D1 retention


Rewarded Ad Placement:

A: Offer ad after every loss
B: Offer ad only after 2nd consecutive loss
Metric: Ad watch rate


Starting Gems:

A: 500 gems
B: 1,000 gems
Metric: D7 retention + conversion rate



Tool: Firebase Remote Config or custom solution

🚀 SECTION 13: VIRAL & SOCIAL FEATURES
13.1 Shareable Moments
Auto-Generate Social Images:
When player unlocks rare animal:

Screenshot: Animal in spotlight + player name + "I unlocked Phoenix!"
One-Tap Share: To Instagram, Facebook, Twitter
Incentive: Share → get 100 gems

Celebration Replays:

Screen Recording: Last 5 seconds of rare merge (with VFX)
Slow-Motion Highlight: Auto-generated, shareable
Caption Template: "Just merged 3 Golden Eagles! 🦅 #AnimalMerge"

13.2 Friend Systems (Optional, Advanced)
If we add social:

Friend List:

Connect via Facebook or unique code
See friends' progress (current level, animals unlocked)


Gifting:

Send 1 life per friend per day
Send/receive gems (max 50/day)


Leaderboards:

Global + friends-only
Weekly reset


Co-op Events:

"You and your friends: Merge 10,000 animals together this week!"
Shared reward pool




🎨 SECTION 14: SEASONAL & LIVE OPS STRATEGY
14.1 Content Calendar
Monthly Themes:
MonthThemeNew AnimalsEventJanWinter WonderlandIce Wolf, Snow OwlIce Merge ChallengeFebValentine'sLove Birds, Heart FoxCouples LeaderboardMarSpring BloomFlower Bunny, ButterflyGarden EventAprEasterEaster Chick, Chocolate BunnyEgg Hunt Mini-GameMayOcean DepthsDolphin, OctopusUnderwater LevelsJunSummer SafariLion, GiraffeSafari ExpeditionJulFireworksPhoenix, FireflyIndependence EventAugTropicalParrot, ToucanBeach PartySepBack to SchoolWise Owl, BookwormStudy ChallengeOctHalloweenGhost Cat, Pumpkin DogSpooky LevelsNovThanksgivingTurkey, Harvest MouseGratitude EventDecChristmasReindeer, SnowmanHoliday Spectacular
Benefits:

Fresh content every month
Re-engagement triggers (push notification: "New animals!")
Collection completionism (gotta catch 'em all)

14.2 Live Events
Event Structure (Weekly):
Monday-Sunday:

Special Levels: 10 event-exclusive levels
Event Currency: "Ice Shards" (earned via event levels)
Event Shop: Trade Ice Shards for exclusive animals, powerups

Leaderboard:

Top 100 players get exclusive legendary animal
Top 1000 get rare powerup bundle

Event UI:

Dedicated tab on home screen
Countdown timer (creates urgency)
Progress tracker


🧪 SECTION 15: TESTING & QUALITY ASSURANCE
15.1 Testing Checklist
Pre-Launch:
Functional Testing:

 All levels 1-100 playable and solvable
 Merge logic works in all edge cases
 Powerups function correctly
 IAPs process successfully (sandbox)
 Ads load and reward properly
 Save/load system reliable
 UI responsive on all screen sizes

Performance Testing:

 60 FPS on target devices
 No memory leaks (play for 1+ hour)
 Battery drain acceptable (<5% per 30 min)
 App size under 200 MB

Usability Testing:

 First-time user experience (FTUE) clear
 Tutorial skippable
 UI intuitive (no confusion)

Monetization Testing:

 Ad frequency not annoying
 IAP prices feel fair
 Rewarded ads provide value

15.2 Beta Testing
Closed Beta (50-100 testers):

Friends, family, dev community
Focus on bugs, crashes

Open Beta (Soft Launch):

Regions: Canada, Australia, Philippines (English-speaking, smaller markets)
Duration: 4-6 weeks
Goals:

Validate retention targets
Test monetization (hit $0.30+ ARPDAU?)
Collect qualitative feedback



Iterate based on data.

🎯 SECTION 16: LAUNCH STRATEGY
16.1 Pre-Launch
App Store Optimization (ASO):
Title: "Animal Merge: Puzzle Adventure"
Keywords:

merge, animal, puzzle, match, cute, casual, relaxing, addictive

Description (First 3 Lines):

Merge adorable animals in this relaxing puzzle adventure! 🐾
Combine cute creatures, unlock rare species, and build your collection.
Thousands of levels, endless fun!

Screenshots (5):

Gameplay (mid-merge, VFX visible)
Rare animal unlock celebration
Collection book (80% full, enticing)
Home screen (shows lives, gems, daily rewards)
Event screen (limited-time urgency)

Video Preview (30s):

0-5s: Logo + tagline
5-15s: Gameplay montage (merges, VFX)
15-25s: Rare unlock celebration
25-30s: CTA "Download now!"

16.2 Launch Day
Soft Launch → Hard Launch:
After 4-6 weeks of soft launch, if metrics hit targets:

D1 Retention > 35%
ARPDAU > $0.25
Crash Rate < 1%

→ Global Launch
Launch Tactics:

Press Release: Target mobile gaming sites (Pocket Gamer, TouchArcade)
Influencer Campaign: Send early access to YouTube/TikTok creators
Paid UA: Facebook Ads, Google UAC (App Campaigns)

Initial budget: $10,000-$50,000
Target: CPI < $1.50


App Store Feature: Submit for "New Games We Love" (requires quality + timing luck)

16.3 Post-Launch
First 30 Days:

Daily monitoring of analytics
Rapid bug fixing
Respond to reviews (show you care)
Weekly content drops (new animals, events)

Months 2-6:

Optimize monetization (A/B test ad placements, IAP prices)
Add features (guilds, PvP, new game modes)
Expand to new markets (localize to Spanish, Portuguese, etc.)

Year 1+:

Sustain with live ops
Consider sequels or spin-offs


🎨 SECTION 17: ADVANCED POLISH ELEMENTS
17.1 Haptic Feedback (iOS/Android)
Trigger Haptics On:

Button taps (light impact)
Merge completion (medium impact)
Rare merge (heavy impact)
Level complete (success notification)
Powerup activation (selection feedback)

Implementation:
csharpusing UnityEngine.XR;

void TriggerHaptic(HapticIntensity intensity)
{
    #if UNITY_IOS
    Handheld.Vibrate(); // Basic iOS
    #elif UNITY_ANDROID
    Vibration.Vibrate(intensity); // Custom Android plugin
    #endif
}
17.2 Accessibility Features
Colorblind Mode:

Option in settings
Adds symbols to animals (not just color-coding)
Adjusts UI colors for deuteranopia, protanopia

Font Scaling:

Small / Medium / Large text options

Auto-Play Mode:

For users with motor disabilities
AI suggests best merges (optional)

Sound Subtitles:

Visual indicators for audio cues (e.g., "Rare merge sound played")

17.3 Easter Eggs
Hidden Delights:

Secret Animal: If player completes 100 levels without using powerups → Unlock "Ascetic Monk Cat"
Developer Room: Tap logo 10x on home screen → Hidden level with dev team animals
Konami Code: Enter touch sequence → Rainbow mode (all animals glow)

Why?

Builds community (players share discoveries)
Rewards dedicated players
Creates "wow, the devs care" moments


📊 SECTION 18: COMPETITIVE ANALYSIS
18.1 What We're Competing Against
Genre Leaders:
GameStrengthWeaknessHow We DifferentiateMerge DragonsDeep merge metaCluttered UI, slow pacingCleaner UI, faster core loopCandy CrushAddictive levels, polishNot merge-basedWe combine merge + levelsRoyal MatchJuice, VFXMatch-3, not mergeMerge is more strategicEverMergeStory, charactersSlow progressionFaster dopamine hits
Our Unique Value Proposition:

"The polish and progression of Candy Crush meets the satisfaction of Merge Dragons—with 10x the juice."

18.2 Market Positioning
Target Audience:

Primary: Women, 25-45, casual gamers
Secondary: Men, 18-35, puzzle enthusiasts
Tertiary: Families (kids + parents)

Psychographic:

Seeks relaxation, not stress
Enjoys collection/completion
Plays during commute, before bed, while watching TV

Monetization Profile:

95% F2P (ad-supported)
3-5% light spenders ($5-$20/month)
0.5-1% whales ($50+/month)


✅ SECTION 19: FINAL PRODUCTION ROADMAP
19.1 Development Phases
Phase 1: Pre-Production (4 weeks)
Week 1-2:

Finalize game design document (this doc)
Create art style guide
Build core prototypes (merge mechanic, grid system)

Week 3-4:

Lock down UI/UX flows
Create asset list (animals, VFX, sounds)
Set up Unity project structure

Phase 2: Vertical Slice (8 weeks)
Goal: Playable demo of 10 levels with full polish
Week 1-3:

Implement merge logic
Build 10 hand-crafted levels
Basic UI (home, gameplay, complete screens)

Week 4-6:

Shaders + VFX (merge effects, particles)
Animation system (animal idles, UI transitions)
Audio integration

Week 7-8:

Polish vertical slice
Internal playtesting
Iterate based on feedback

Phase 3: Production (16 weeks)
Week 1-6:

Procedural level generator
100+ levels (generated + validated)
Powerup system

Week 7-10:

Progression systems (collection, dailies, events)
Monetization integration (ads, IAP)
Analytics setup

Week 11-14:

UI polish (all screens, transitions)
Full audio pass
Localization (5+ languages)

Week 15-16:

Performance optimization
Bug fixing
QA testing

Phase 4: Soft Launch (6 weeks)
Week 1-2:

Submit to app stores (test regions)
Monitor analytics
Fix critical bugs

Week 3-4:

A/B testing (lives timing, ad placements, IAP prices)
Iterate based on data

Week 5-6:

Finalize for global launch
Prepare marketing assets

Phase 5: Global Launch (Ongoing)

Hard launch in all regions
Live ops (weekly events, monthly themes)
Continuous optimization

Total Timeline: ~9 months from start to global launch
19.2 Team Structure
Minimum Team:

1 Game Designer (this vision keeper)
2 Unity Developers (gameplay, systems)
1 UI/UX Designer (interface, flows)
1 2D Artist (animals, UI assets)
1 VFX Artist (shaders, particles)
1 Audio Designer (SFX, music)
1 QA Tester (part-time, ramp up to full-time)
1 Producer (keeps everyone on track)

Optional:

1 Backend Engineer (if adding social features)
1 Marketing Manager (ASO, UA campaigns)


🎯 CONCLUSION: THE VISION
This is not just another merge game.
This is a meticulously crafted experience where every merge feels like magic, every level feels fresh, and every session leaves players thinking, "Just one more..."
We achieve this through:

Psychological Design: Near-misses, variable rewards, emotional framing
Procedural Intelligence: Infinite levels that feel hand-crafted
Premium Polish: Shader-driven VFX, intentional animation, audio-visual sync
Ethical Monetization: Respect players, monetize joy (not frustration)
Retention Systems: Daily hooks, collection loops, live events

When a player opens this game, they should feel:

Welcomed (warm UI, friendly tone)
Empowered (merge feels satisfying, not frustrating)
Curious (what's the next rare animal?)
Respected (not bombarded with ads, not paywalled)


📚 APPENDIX: RESOURCE RECOMMENDATIONS
Unity Assets (Recommended)
Shaders:

Shader Graph (built-in)
Amplify Shader Editor (advanced)

Animation:

DOTween (UI animations, easings)
Spine (2D skeletal animation for animals)

VFX:

Particle System (Unity built-in)
VFX Graph (GPU-based particles)

Audio:

FMOD or Wwise (adaptive audio)

Monetization:

Unity Ads (rewarded, interstitial)
Unity IAP (cross-platform purchases)

Analytics:

Firebase Analytics (free, robust)
GameAnalytics (gaming-focused)

Inspiration Sources
Games to Study:

Candy Crush Saga (progression, lives system)
Royal Match (VFX, juice)
Merge Dragons (merge core loop)
Monument Valley (animation, polish)
Alto's Adventure (zen aesthetic)

Design Reads:

Hooked by Nir Eyal (habit loops)
The Art of Game Design by Jesse Schell
Game Feel by Steve Swink (juice, polish)