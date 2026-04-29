# PowerPoint Slides and Presentation Script

## Slide 1: Title

**Slide Content**

- Mars Lander Episode 3
- State Machine Final Project
- Justin Malone
- CS3350 Event Driven Programming

**Script**

For my final project, I extended my Mars Lander Episode 2 solution so it could solve Mars Lander Episode 3. The main challenge is that the landing zone is inside a C-shaped cave. The lander has to line up with the cave entrance before it can safely land.

## Slide 2: Starting Point

**Slide Content**

- Started from Episode 2 code
- Kept the same class structure
- `Player`
- `Lander`
- `Reporter`
- Kept event-driven reporting

**Script**

I started with my previous Episode 2 code. I kept the same main structure. `Player` handles input and output. `Lander` makes the navigation decisions. `Reporter` prints event messages when important states happen. This let me focus on adding the Episode 3 cave behavior instead of rewriting everything from scratch.

## Slide 3: Episode 3 Challenge

**Slide Content**

- Landing zone is inside a cave
- Both test cases use C-shaped terrain
- The route cannot be a direct drop
- The code must handle the cases dynamically

**Script**

Episode 3 is harder because the lander cannot just fall toward the landing zone. The cave blocks a direct path. The solution needs to use the landscape to figure out where to line up, then enter the cave and land. I also avoided making separate left-approach and right-approach states, because the state machine should handle the test cases naturally.

## Slide 4: Main Strategy

**Slide Content**

1. Find the real landing zone
2. Detect the cave entrance side
3. Line up with the entrance
4. Fly into the cave
5. Land on the flat zone

**Script**

The main strategy is: find the landing zone, choose an approach point outside the cave, fly toward that point, then switch to final approach once the lander is lined up and moving slowly enough. After that, the target becomes the center of the landing zone.

## Slide 5: State Machine

**Slide Content**

- `Initialize`
- `GainAltitude`
- `Cruising`
- `SayHi`
- `FinalApproach`
- `OverLZ`
- `Landed`

**Script**

These are the states in my final solution. `Initialize` scans the terrain. `GainAltitude` makes sure the lander has enough clearance. `Cruising` moves toward the approach point. `SayHi` handles the required fly-over event. `FinalApproach` sends the lander into the cave. `OverLZ` handles landing behavior, and `Landed` is the final state.

## Slide 6: State Flow

**Slide Content**

```text
Initialize -> GainAltitude -> Cruising
Cruising -> SayHi -> FinalApproach
Cruising -> FinalApproach
FinalApproach -> OverLZ -> Landed
```

**Script**

The same state flow is used for both test cases. `SayHi` is optional because it only triggers on the fly-over route. The important part is that the program does not switch to an entirely different state machine for each test case. It uses the same states and changes only the calculated target points and height thresholds.

## Slide 7: Terrain Scanning

**Slide Content**

- Reads all terrain points
- Finds the lowest flat segment
- Stores:
  - landing-zone start
  - landing-zone end
  - landing-zone height
  - landing-zone center

**Script**

At the start, the code scans every terrain point. A flat segment is found when two neighboring points have the same y value. Since the cave can include other flat-looking areas, the code chooses the lowest flat segment as the real landing zone.

## Slide 8: Approach Point

**Slide Content**

- `approachX` lines up with the cave entrance
- Lander targets `approachX` first
- After lineup, target changes to landing-zone center
- Avoids separate left/right states

**Script**

The approach point is the key to the cave navigation. The lander does not start by aiming at the landing zone. It first aims at `approachX`, which is outside the cave entrance. Once it is close enough and horizontal speed is controlled, it switches into final approach and targets the center of the landing zone.

## Slide 9: Clearance

**Slide Content**

- `clearance` adds safety height
- `safeY` is the cruising height
- `maxSafeY` prevents climbing too high
- Same logic is used for both test cases

**Script**

The code uses `clearance` as a safety buffer. It raises the cruising height when the landing-zone position means the route needs more space. `maxSafeY` keeps the lander from climbing too high and missing the cave entrance. These are not separate states. They are just height calculations used by the same navigation logic.

## Slide 10: SayHi State

**Slide Content**

- Required by project
- Only triggers once
- Used in Test Case 2
- Short waggle
- Event printed to stderr

**Script**

The `SayHi` state is required by the project. In this solution it triggers during the fly-over route, which happens in the second test case. The event fires once and causes a short waggle. Other rotation changes in the replay are normal steering corrections, not extra `SayHi` events.

## Slide 11: Landing Logic

**Slide Content**

- No trigonometry
- Uses fixed thresholds
- Controls:
  - horizontal speed
  - vertical speed
  - altitude
  - landing-zone bounds

**Script**

The landing logic is based on simple thresholds. The code checks position, altitude, horizontal speed, and vertical speed. It uses fixed rotations like negative 20, zero, positive 20, and stronger braking angles during landing. This keeps the solution understandable and close to the original Episode 2 style.

## Slide 12: Results

**Slide Content**

- Test Case 1: Passed
- Test Case 2: Passed
- Replay links:
  - TC1: `PASTE_REPLAY_LINK_HERE`
  - TC2: `PASTE_REPLAY_LINK_HERE`

**Script**

The final version passes both Episode 3 test cases. Test Case 1 uses the lower cave entrance path. Test Case 2 uses the fly-over route and triggers `SayHi`. Both cases use the same state machine and the same general navigation rules.

## Slide 13: Conclusion

**Slide Content**

- Extended Episode 2 solution
- Added cave approach behavior
- Added required `SayHi` state
- Avoided split approach states
- Avoided trig functions

**Script**

In conclusion, this project extended my Episode 2 Mars Lander solution into Episode 3. The final solution uses a state machine, event reporting, simple threshold navigation, and a calculated approach point to enter the cave. It avoids trigonometry and avoids separate left-approach or right-approach states.
