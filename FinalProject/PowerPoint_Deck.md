% Mars Lander Episode 3
% Justin Malone
% CS3350 Event Driven Programming

# Mars Lander Episode 3

- State Machine Final Project
- Justin Malone
- CS3350 Event Driven Programming

---

# Starting Point

- Started from Episode 2 solution
- Kept the same class structure
- `Player`: input, output, subscriptions
- `Lander`: terrain scan and navigation
- `Reporter`: event messages

---

# Episode 3 Challenge

- Landing zone is inside a cave
- Both test cases use C-shaped terrain
- The route cannot be a direct drop
- The code must handle the cases dynamically

---

# Main Strategy

1. Find the real landing zone
2. Detect the cave entrance side
3. Line up with the entrance
4. Fly into the cave
5. Land on the flat zone

---

# State Machine

- `Initialize`
- `GainAltitude`
- `Cruising`
- `SayHi`
- `FinalApproach`
- `OverLZ`
- `Landed`

---

# State Flow

```text
Initialize -> GainAltitude -> Cruising
Cruising -> SayHi -> FinalApproach
Cruising -> FinalApproach
FinalApproach -> OverLZ -> Landed
```

---

# Terrain Scanning

- Reads all terrain points
- Finds the lowest flat segment
- Stores landing-zone start and end
- Stores landing-zone height
- Calculates landing-zone center

---

# Approach Point

- `approachX` lines up with the cave entrance
- Lander targets `approachX` first
- After lineup, target changes to landing-zone center
- Avoids separate left/right approach states

---

# Clearance

- `clearance` adds safety height
- `safeY` is the cruising height
- `maxSafeY` prevents climbing too high
- Same logic is used for both test cases

---

# SayHi State

- Required by final project
- Only triggers once
- Used in Test Case 2
- Performs one short waggle
- Event printed to stderr

---

# Landing Logic

- No trigonometry
- Uses fixed thresholds
- Checks:
  - x position
  - y position
  - horizontal speed
  - vertical speed
  - landing-zone bounds

---

# Results

- Test Case 1: Passed
- Test Case 2: Passed
- TC1 replay: `PASTE_REPLAY_LINK_HERE`
- TC2 replay: `PASTE_REPLAY_LINK_HERE`

---

# Conclusion

- Extended the Episode 2 state-machine solution
- Added cave approach behavior
- Added required `SayHi` state
- Avoided separate left/right approach states
- Avoided trig functions
