% Mars Lander Episode 3 Code Walkthrough
% Justin Malone
% CS3350 Event Driven Programming

# What Changed From ML2?

From open landing to cave entry

- Kept `Player`, `Lander`, and `Reporter`
- Added cave-entry targeting
- Added `SayHi`
- Added final approach latch
- Tuned steering around entrance + landing zone

**Add code screenshot:** `ML3_Final.cs` lines 3-11

---

# 1. State Machine Additions

The code is organized around mission stages

- `Initialize`
- `GainAltitude`
- `Cruising`
- `SayHi`
- `FinalApproach`
- `OverLZ`
- `Landed`

**Add code screenshot:** `ML3_Final.cs` lines 3-11

---

# 2. State-Events Diagram

How the enum turns into the flight flow

- Same state flow for both test cases
- Red labels show transition conditions/events
- `SayHi` is optional
- No left/right approach states
- Ends at `ML Landed`

**Add image:** `ML3_State_Events_Diagram.png`

---

# 3. Terrain Scan

Finding the real landing zone

- Reads every landscape point once
- Detects flat segments with `LAND_Y == prevy`
- Chooses the lowest flat segment
- Stores `begx`, `endx`, and `LSheight`
- Tracks `maxht`

**Add code screenshot:** `ML3_Final.cs` lines 36-75

---

# 4. Calculated Flight Targets

Values that guide the rest of the flight

- `lzCenter`: final landing target
- `clearance`: extra safety margin
- `safeY`: cruising height
- `maxSafeY`: cap so it does not miss the cave
- `approachX`: entrance lineup point

**Add code screenshot:** `ML3_Final.cs` lines 77-95

---

# 5. Turn-By-Turn State Selection

How `navigate()` decides what mode it is in

- Reads `x`, `y`, `hSpeed`, `vSpeed`
- Checks special states first
- Latches `FinalApproach`
- Falls back to `GainAltitude` or `Cruising`

**Add code screenshot:** state-selection block from `if (Player.approachX < Player.begx` through `_state = LanderState.Cruising;`

---

# 6. SayHi + Event Reporting

Required fly-over event

- Triggers during TC2 fly-over
- Fires only once
- Uses `_sayHiTicks`
- Reporter prints `EVENT: Say Hi`

**Add code screenshot:** `ML3_Final.cs` lines 112-115, 138-143, 176-180

---

# 7. Final Approach Logic

Switching from lineup to cave entry

- Must be close to `approachX`
- Horizontal speed must be controlled
- `finalApproach` becomes true
- Target changes from `approachX` to `lzCenter`

**Add code screenshot:** `ML3_Final.cs` lines 120-123 and 155-159

---

# 8. Steering And Power

How the rotation and thrust are chosen

- `travelRotation()` handles approach movement
- Brakes when horizontal speed is too high
- Tilts toward the target when lined up enough
- `landingRotation()` slows speed over the platform
- Power `4` protects altitude and vertical speed

**Add code screenshot:** `ML3_Final.cs` lines 233-297

---

# 9. Why It Passes Both Cases

Same controller, different calculated targets

- Case 1 uses lower entrance behavior
- Case 2 uses fly-over and `SayHi`
- No separate approach states
- Same sequence: scan -> line up -> enter -> land
- Both replay logs end in success

**Add visual:** success messages from both logs
