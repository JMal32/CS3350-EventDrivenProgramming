% Mars Lander Episode 3
% Justin Malone
% CS3350 Event Driven Programming

# Mars Lander Episode 3

State-machine solution for cave navigation

- Enter the cave and land safely
- Line up first, then commit
- Same state machine handles both test cases

---

# Why Episode 3 Is Different

The landing zone is inside a C-shaped cave

- A direct descent hits terrain
- The lander must find an entrance path
- Position and speed matter every turn

**Visual to add:** replay screenshot of the cave layout

---

# Assignment Rules

No trig, no separate approach state machines

- No `Math.Sin`, `Math.Cos`, or `Math.Tan`
- No `left_approach` / `right_approach` states
- One state diagram handles both test cases

**Code screenshot:** `ML3_Final.cs` lines 3-11

---

# Program Structure

Three classes with clear jobs

- `Player`: input, output, shared values
- `Lander`: terrain scan and navigation logic
- `Reporter`: event messages

**Code screenshot:** `ML3_Final.cs` lines 300-376

---

# State Flow

Same states for both test cases

- `Initialize -> GainAltitude -> Cruising`
- `Cruising -> SayHi -> FinalApproach`
- `Cruising -> FinalApproach`
- `FinalApproach -> OverLZ -> Landed`

**Code screenshot:** `ML3_Final.cs` lines 3-11

---

# Finding The Real Landing Zone

Lowest flat segment becomes the target

- Flat segment: neighboring y values match
- Lowest flat segment avoids cave-roof confusion
- Stores left edge, right edge, and height

**Code screenshot:** `ML3_Final.cs` lines 36-75

---

# Computed Terrain Values

Calculated once, reused every turn

- `lzCenter`: middle of landing platform
- `safeY`: cruising altitude
- `approachX`: entrance lineup target

**Code screenshot:** `ML3_Final.cs` lines 77-95

---

# Clearance Logic

Continuous buffer, not a forbidden shortcut

- `clearance` is one numeric safety margin
- `maxSafeY` prevents climbing too high
- No special state is created for either test case

**Code screenshot:** `ML3_Final.cs` lines 78-93

---

# Entrance Lineup

Aim outside the cave before aiming at the platform

- `approachX` is outside the cave entrance
- The lander targets `approachX` first
- Only the target changes, not the state machine

**Code screenshot:** `ML3_Final.cs` line 95

---

# Turn-By-Turn Logic

Read telemetry, choose state, output command

- Reads `x`, `y`, `hSpeed`, `vSpeed`
- Selects a state from current conditions
- Returns rotation and power

**Code screenshot:** `ML3_Final.cs` lines 98-160

---

# State Selection Priority

Order matters

- `SayHi` and `OverLZ` happen before general cruising
- `FinalApproach` latches once it starts
- `GainAltitude` protects against low-altitude danger

**Code screenshot:** `ML3_Final.cs` lines 112-136

---

# SayHi State

Required fly-over event for Test Case 2

- Triggers once
- Short two-direction waggle
- Other visible movement is steering correction

**Code screenshot:** `ML3_Final.cs` lines 112-115 and 138-143

---

# Committing To Final Approach

The lander only enters the cave after lineup is controlled

- Must be near `approachX`
- Horizontal speed must be between `-28` and `28`
- Target changes from `approachX` to `lzCenter`

**Code screenshot:** `ML3_Final.cs` lines 120-123 and 155-159

---

# Travel Rotation Logic

Threshold steering instead of trig

- Low altitude: prioritize safety and braking
- High speed: tilt opposite movement
- Position error: tilt toward target

**Code screenshot:** `ML3_Final.cs` lines 233-283

---

# Landing Zone Behavior

Slow down and descend once over the platform

- `OverLZ` starts only when low and inside bounds
- `landingRotation()` reduces horizontal speed
- Power `4` protects against fast vertical descent

**Code screenshot:** `ML3_Final.cs` lines 144-150 and 286-297

---

# Event-Driven Reporting

Logs prove the state transitions happened

- Each event has a boolean guard
- `Reporter` writes messages to stderr
- Events fire only once

**Code screenshot:** `ML3_Final.cs` lines 162-224 and 340-376

---

# Test Results

Both final project cases pass

- Test Case 1: lower entrance route passed
- Test Case 2: fly-over route passed
- `SayHi` fires in Test Case 2 as required

**Visual to add:** success messages from both replay logs

---

# Final Takeaway

A staged controller solved the cave problem

- Find platform
- Line up with entrance
- Enter cave
- Land with controlled speed
