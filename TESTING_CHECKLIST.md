# TESTING_CHECKLIST.md - Comprehensive Testing Guide

## Overview
This checklist covers all aspects of testing the Animal Merge game. Complete these tests to ensure the game is functional and ready for deployment.

---

## Phase 1: Code Compilation & Initialization

### 1.1 Unity Console Checks
- [ ] Open Gameplay.unity scene
- [ ] Press Play
- [ ] Verify NO compilation errors appear
- [ ] Verify NO missing script reference errors appear
- [ ] Verify all managers initialize (check console logs)

### 1.2 Script Validation
- [ ] All 50 scripts compile without errors
- [ ] No missing using statements
- [ ] No undefined method calls
- [ ] No null reference exceptions on startup

### 1.3 Manager Startup Test
- [ ] GameManager initializes successfully
- [ ] InputManager begins listening for input
- [ ] SaveSystem loads/creates save file
- [ ] AudioManager initializes mixer
- [ ] ObjectPooler prepares pools
- [ ] All progress systems load saved data

---

## Phase 2: Core Systems Testing

### 2.1 Input System
- [ ] Mouse click registers in editor
- [ ] Touch input detected (mobile build)
- [ ] Horizontal/Vertical axes respond to arrow keys
- [ ] Pause input (ESC) works
- [ ] Multi-touch gestures recognized

### 2.2 Save System
- [ ] Game saves successfully
- [ ] Saved data persists after restart
- [ ] SaveSystem creates backup files
- [ ] Corrupted save is recoverable
- [ ] Save file location is accessible

### 2.3 Notification Manager
- [ ] Toast messages display correctly
- [ ] Pop-ups show at correct screen position
- [ ] Notifications queue properly
- [ ] Dismissal works (auto and manual)

### 2.4 Audio System
- [ ] Background music plays
- [ ] Sound effects play correctly
- [ ] Volume controls work
- [ ] Mute functionality works
- [ ] Audio mixer groups respond correctly

### 2.5 Haptic Feedback
- [ ] Vibration triggers on merge
- [ ] Vibration intensity varies
- [ ] Haptics can be disabled
- [ ] No errors on devices without haptics

---

## Phase 3: Merge System Testing

### 3.1 Animal Tile Mechanics
- [ ] Animals load from AnimalDatabase
- [ ] Animal sprites render correctly
- [ ] Animals can be selected
- [ ] Selected animal highlights
- [ ] Animals can be dragged
- [ ] Drag preview shows correctly

### 3.2 Grid System
- [ ] Grid renders with correct dimensions
- [ ] Grid cells are clickable
- [ ] Animals snap to grid cells
- [ ] Grid validates placement
- [ ] Multiple animals occupy different cells
- [ ] Animals don't overlap improperly

### 3.3 Merge Mechanics
- [ ] Same animals can merge
- [ ] Different animals cannot merge
- [ ] Merge target is correct
- [ ] Merged animal appears
- [ ] Original animals disappear
- [ ] New animal is placed correctly
- [ ] Merge animations play

### 3.4 Merge VFX
- [ ] Particle effect triggers on merge
- [ ] VFX duration is appropriate
- [ ] VFX doesn't block interaction
- [ ] Sound effect plays on merge
- [ ] Haptic feedback triggers

### 3.5 Camera System
- [ ] Camera frames entire grid
- [ ] Camera follows focus point
- [ ] Zoom in/out works
- [ ] Pan/drag moves camera
- [ ] Camera bounds respected

---

## Phase 4: Level System Testing

### 4.1 Level Loading
- [ ] Level loads from LevelDatabase
- [ ] Level configuration applies
- [ ] Initial animals spawn correctly
- [ ] Grid size matches configuration
- [ ] Level music plays

### 4.2 Goal Tracking
- [ ] Level objectives display
- [ ] Goal progress updates
- [ ] All goal types work (collect, merge, etc.)
- [ ] Star requirements calculate correctly
- [ ] Goals complete appropriately

### 4.3 Difficulty Progression
- [ ] Levels increase in difficulty
- [ ] Animal variety increases
- [ ] Grid complexity increases
- [ ] Time limits vary appropriately
- [ ] Balanced progression curve

### 4.4 Level Completion
- [ ] Level complete detection works
- [ ] Win condition triggers correctly
- [ ] Completion stats calculate
- [ ] Star rating assigned correctly
- [ ] Reward screen shows
- [ ] Progression saves

---

## Phase 5: UI Testing

### 5.1 Home Screen
- [ ] Home screen displays
- [ ] Navigation buttons present
- [ ] Play button launches level
- [ ] Shop button opens shop
- [ ] Collection button shows animals
- [ ] Settings button opens settings
- [ ] Currency displays correctly

### 5.2 Gameplay HUD
- [ ] Score displays
- [ ] Move counter shows
- [ ] Objective list visible
- [ ] Pause button works
- [ ] Time display updates
- [ ] Life counter shows

### 5.3 Collection Screen
- [ ] Collection loads
- [ ] Animals display with icons
- [ ] Unlock status shows
- [ ] Rarity colors distinguish
- [ ] Collection progress shown
- [ ] Animal details display on click

### 5.4 Shop Screen
- [ ] Shop items list displays
- [ ] Prices show correctly
- [ ] Icons render
- [ ] Purchase buttons functional
- [ ] Currency deduction works
- [ ] Items add to inventory
- [ ] Insufficient currency handled

### 5.5 Settings Screen
- [ ] Settings open correctly
- [ ] Volume slider works
- [ ] Sound toggle works
- [ ] Haptics toggle works
- [ ] Language selection works
- [ ] Graphics quality options work
- [ ] Save settings persists

### 5.6 Quest Screen
- [ ] Quests display
- [ ] Quest progress updates
- [ ] Reward preview shows
- [ ] Claim button works
- [ ] Completed quests remove
- [ ] New quests generate

### 5.7 Lucky Wheel
- [ ] Wheel displays
- [ ] Spin button functional
- [ ] Wheel animation plays
- [ ] Result is random
- [ ] Reward appears
- [ ] Daily reset works

### 5.8 Pause Menu
- [ ] Pause overlay appears
- [ ] Game freezes
- [ ] Resume button unpauses
- [ ] Restart button resets level
- [ ] Quit button returns to menu
- [ ] Settings accessible from pause

### 5.9 Level Complete Screen
- [ ] Shows on level win
- [ ] Star rating displays
- [ ] Reward summary shows
- [ ] Continue button advances
- [ ] Replay button restarts level

### 5.10 Level Failed Screen
- [ ] Shows on level failure
- [ ] Failure reason displays
- [ ] Retry button available
- [ ] Continue (use item) available
- [ ] Quit button works

---

## Phase 6: Progression Systems Testing

### 6.1 Life System
- [ ] Life regeneration works
- [ ] Timer counts down
- [ ] Max life limits enforced
- [ ] Life purchase works
- [ ] Life loss on level fail
- [ ] Display updates correctly

### 6.2 Daily Reward System
- [ ] Daily reward available
- [ ] Reward collection works
- [ ] Timer resets properly
- [ ] Streak tracking works
- [ ] Reward amounts increase
- [ ] Calendar display accurate

### 6.3 Collection Manager
- [ ] Animals unlock correctly
- [ ] Unlock conditions check
- [ ] Collection progress calculates
- [ ] Collection bonuses apply
- [ ] Achievements trigger

### 6.4 Powerup System
- [ ] Powerups available in shop
- [ ] Powerups purchasable
- [ ] Powerups activate in game
- [ ] Bomb clears nearby area
- [ ] Line clear removes row/column
- [ ] Hammer merges two animals
- [ ] Lightning effects correct
- [ ] Powerup animations play

---

## Phase 7: Monetization Testing

### 7.1 Ads System
- [ ] Ad availability checks
- [ ] Ad load triggers
- [ ] Ad display works
- [ ] Ad callbacks (success/failure)
- [ ] Reward ads give rewards
- [ ] Interstitial ads don't break game
- [ ] Banner ads don't overlap UI

### 7.2 IAP System
- [ ] IAP products initialize
- [ ] Purchase dialog shows
- [ ] Purchase process completes
- [ ] Items add to inventory
- [ ] Receipt validation works
- [ ] Restore purchases function
- [ ] Transaction history saves

### 7.3 Currency System
- [ ] Coins display correctly
- [ ] Gems display correctly
- [ ] Currency adds on purchase
- [ ] Currency deducts on spend
- [ ] Balance updates immediately
- [ ] Overflow handling (max currency)
- [ ] Currency save/restore works

---

## Phase 8: Performance Testing

### 8.1 Frame Rate
- [ ] Gameplay maintains 60 FPS
- [ ] Menus maintain 60 FPS
- [ ] VFX doesn't cause stutters
- [ ] No frame drops on merge
- [ ] Level transitions smooth

### 8.2 Memory Usage
- [ ] Memory usage under 500MB
- [ ] No memory leaks detected
- [ ] Object pooling works
- [ ] Unused assets unload
- [ ] Save file reasonable size

### 8.3 Load Times
- [ ] Level load < 2 seconds
- [ ] Menu transitions < 1 second
- [ ] Scene changes smooth
- [ ] Save/load < 500ms

---

## Phase 9: Platform-Specific Testing

### 9.1 Android Testing
- [ ] Builds without errors
- [ ] Installs on device
- [ ] App launches
- [ ] Touch input works
- [ ] Back button functions
- [ ] Orientation portrait locked
- [ ] Permissions granted
- [ ] Ads initialize (requires test ads)

### 9.2 iOS Testing
- [ ] Builds without errors
- [ ] Installs via TestFlight
- [ ] App launches
- [ ] Touch input works
- [ ] Home gesture works
- [ ] Orientation portrait locked
- [ ] Haptics work (iPhone only)

### 9.3 Device Compatibility
- [ ] Works on phone (5"-6.5")
- [ ] Works on tablet (7"-12")
- [ ] Responsive to different resolutions
- [ ] Works on low-end devices
- [ ] Works on high-end devices

---

## Phase 10: Gameplay Balance Testing

### 10.1 Level Difficulty
- [ ] Difficulty curve smooth
- [ ] Early levels tutorial-friendly
- [ ] Mid-game introduces challenge
- [ ] Late-game rewarding
- [ ] No impossible levels
- [ ] Win rates reasonable (40-70%)

### 10.2 Economy Balance
- [ ] Coin acquisition reasonable
- [ ] Gem value appropriate
- [ ] Shop prices balanced
- [ ] Powerup costs fair
- [ ] Premium currency earn rate good
- [ ] No pay-to-win feeling

### 10.3 Progression Pacing
- [ ] New features unlock regularly
- [ ] Content keeps player engaged
- [ ] Collection feels achievable
- [ ] Quests provide goals
- [ ] Rewards feel meaningful

---

## Phase 11: Bug & Crash Testing

### 11.1 Crash Scenarios
- [ ] App doesn't crash on startup
- [ ] App doesn't crash on level loss
- [ ] App doesn't crash on merge
- [ ] App doesn't crash on menu navigation
- [ ] App handles memory pressure gracefully
- [ ] No crash logs in console

### 11.2 Edge Cases
- [ ] Grid fills completely
- [ ] Running out of lives
- [ ] Purchasing with insufficient currency
- [ ] Disconnecting during ad
- [ ] Rapid repeated actions
- [ ] Pause/resume transitions

### 11.3 Save Data Edge Cases
- [ ] Data corrupts gracefully
- [ ] Multiple save slots work
- [ ] Clear save data works
- [ ] Export/import saves work

---

## Phase 12: Analytics & Data Tracking

### 12.1 Event Tracking
- [ ] Level start events logged
- [ ] Level complete events logged
- [ ] Purchase events logged
- [ ] Merge events logged
- [ ] Session tracking works
- [ ] Retention metrics trackable

### 12.2 Data Integrity
- [ ] Analytics data sends correctly
- [ ] No PII in analytics
- [ ] GDPR compliance checked
- [ ] User consent tracked

---

## Phase 13: User Experience Testing

### 13.1 Onboarding
- [ ] Tutorial clear and helpful
- [ ] Game mechanics explained
- [ ] New players don't get lost
- [ ] Skip tutorial option works
- [ ] Progression after tutorial smooth

### 13.2 Feedback
- [ ] User actions have feedback
- [ ] Merge has satisfying effect
- [ ] Level complete feels rewarding
- [ ] Failures are clear
- [ ] UI responsive to touches

### 13.3 Accessibility
- [ ] Text readable at distance
- [ ] Colors distinguishable
- [ ] Font sizes appropriate
- [ ] Buttons large enough
- [ ] Color blind mode optional

---

## Phase 14: Final Validation

### 14.1 Complete Playthrough
- [ ] Start new game
- [ ] Complete first 5 levels
- [ ] Visit all screens
- [ ] Make purchases
- [ ] Collect daily reward
- [ ] Spin lucky wheel
- [ ] Change settings
- [ ] Complete collection challenge

### 14.2 Regression Testing
- [ ] No regressions from previous build
- [ ] All previously working features still work
- [ ] No new bugs introduced
- [ ] No performance degradation

### 14.3 Store Readiness
- [ ] All art assets present
- [ ] No placeholder content
- [ ] No debug text visible
- [ ] No console warnings
- [ ] Icons and screenshots ready
- [ ] Description accurate

---

## Checklist Summary

**Total Tests:** 150+

- [ ] Phase 1: Code Compilation (5 tests)
- [ ] Phase 2: Core Systems (15 tests)
- [ ] Phase 3: Merge System (15 tests)
- [ ] Phase 4: Level System (10 tests)
- [ ] Phase 5: UI Testing (20 tests)
- [ ] Phase 6: Progression Systems (10 tests)
- [ ] Phase 7: Monetization (10 tests)
- [ ] Phase 8: Performance (10 tests)
- [ ] Phase 9: Platform Testing (15 tests)
- [ ] Phase 10: Balance Testing (10 tests)
- [ ] Phase 11: Crash Testing (10 tests)
- [ ] Phase 12: Analytics (5 tests)
- [ ] Phase 13: UX Testing (10 tests)
- [ ] Phase 14: Final Validation (5 tests)

---

## Test Execution Notes

- Record failures with: Feature, Steps to Reproduce, Expected Result, Actual Result
- Note environment: Device, OS Version, Build Number
- Prioritize critical path tests (core gameplay)
- Retest after any fixes
- Document all deviations from expected behavior

---

## Known Issues Template

| Feature | Issue | Severity | Status |
|---------|-------|----------|--------|
| Example | Example description | High | Open |

---

## Sign-Off

- [ ] Tester: _________________ Date: _______
- [ ] Lead: _________________ Date: _______

All required tests passed and game is ready for release.
