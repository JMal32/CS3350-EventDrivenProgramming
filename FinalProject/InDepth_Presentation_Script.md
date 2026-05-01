# Mars Lander Episode 3 In-Depth Presentation Script

This script is meant to be read alongside `Mars_Lander_Episode3_InDepth_Presentation.pptx`. The slides are intentionally short. The script is where the detailed explanation goes.

## Slide 1: Mars Lander Episode 3

**Slide bullets**

- Goal: enter the cave and land safely
- Approach: line up first, then commit
- Same state machine handles both test cases

**Script**

For this project I extended my Mars Lander Episode 2 solution so it could solve Episode 3. The big difference in Episode 3 is that the landing zone is not open from above. It is inside a C-shaped cave, so a direct descent will crash into terrain.

The main idea of my solution is staged movement. The lander first finds the real landing zone. Then it calculates an approach point outside the cave entrance. It flies toward that approach point, waits until its horizontal speed is controlled, and only then commits to the final approach into the cave.

The important part is that both test cases use the same state machine. I did not create a `left_approach` state and a `right_approach` state. Instead, the code calculates target values from the terrain and lets the same states handle the movement.

**Code or visual to show**

No code screenshot needed here. A replay screenshot of the cave layout would work well.

## Slide 2: Why Episode 3 Is Different

**Slide bullets**

- A direct descent hits terrain
- The lander must find an entrance path
- The controller must react to position and speed every turn

**Script**

In Episode 2, the main challenge was usually controlling vertical and horizontal speed over a flat landing zone. Episode 3 adds terrain that blocks the obvious path. The landing zone is inside the cave, so the lander has to enter from the side instead of falling straight down.

That changes the logic. The lander needs to care about where the cave entrance is, how high it is, and whether it is lined up before it starts descending. If it starts final approach too early, it can hit the wall. If it stays too high for too long, it can miss the opening. If it moves too fast horizontally, it can reach the landing zone but still crash.

So the solution is not just "go to the landing zone." It is "line up with the entrance, enter the cave, then land."

**Code or visual to show**

Use a replay screenshot or hand-drawn diagram of the C-shaped cave.

## Slide 3: Assignment Rules I Had To Respect

**Slide bullets**

- No Math.Sin, Math.Cos, or Math.Tan
- No left_approach or right_approach states
- One state diagram should work for both test cases

**Script**

There were two important restrictions. First, the solution should avoid trigonometry. So instead of calculating a smooth angle or trajectory, I used simple threshold checks: current x position, current y position, horizontal speed, vertical speed, and whether the lander is inside the landing-zone boundaries.

Second, the solution should not use specific landscape features to choose between two separate code sets. That means I should not create states like `left_approach` and `right_approach`. My final code keeps one state list: `Initialize`, `GainAltitude`, `Cruising`, `SayHi`, `FinalApproach`, `OverLZ`, and `Landed`.

The code still detects which side the entrance is on, because that is necessary for navigation. But it only uses that information to calculate an approach target. It does not switch to a totally separate state machine.

**Code or visual to show**

Screenshot `ML3_Final.cs` lines 3-11, showing the enum state list.

## Slide 4: Program Structure

**Slide bullets**

- Player: input, output, shared values
- Lander: scanning, state choice, navigation
- Reporter: event messages

**Script**

The program has three classes. `Player` is the main entry point. It reads the CodinGame input, creates the `Lander` and `Reporter`, subscribes the event handlers, and prints the final rotation and power commands.

`Lander` is where the actual decision-making happens. It scans the landscape at the start, stores important terrain values, decides the current state each turn, and chooses the rotation and power.

`Reporter` is separate from the navigation logic. It only prints event messages like "Beginning Approach", "Final Approach", and "Landed". This keeps event reporting separate from flight control.

**Code or visual to show**

Screenshot `ML3_Final.cs` lines 300-376. This shows the `Player` shared values, the main loop, event subscriptions, and the `Reporter` methods.

## Slide 5: State Flow

**Slide bullets**

- Initialize -> GainAltitude -> Cruising
- Cruising can optionally trigger SayHi
- FinalApproach -> OverLZ -> Landed

**Script**

The state flow is designed around the physical steps of the landing. `Initialize` happens first, before the game loop has really started. It scans the terrain and calculates the landing zone and approach values.

After that, the lander usually needs to reach a safe altitude, so it may enter `GainAltitude`. Once it has enough height, it moves into `Cruising`, where it travels toward the approach point outside the cave entrance.

`SayHi` is optional. It only happens during the fly-over route, which appears in the second test case. After lining up, the lander enters `FinalApproach`, then `OverLZ`, then `Landed`.

The key point is that the state flow describes the mission: prepare, line up, enter, land.

**Code or visual to show**

Screenshot `ML3_Final.cs` lines 3-11 again if you want the state enum visible.

## Slide 6: Finding The Real Landing Zone

**Slide bullets**

- Flat segment: two neighboring y values match
- Lowest flat segment avoids cave-roof confusion
- Stores left edge, right edge, and height

**Script**

The terrain is given as a list of points. A flat landing zone is found when the current point has the same y value as the previous point. In simpler Mars Lander levels, finding a flat segment is enough. In Episode 3, the cave shape can include flat-looking terrain that is not the real landing zone.

To handle that, the code chooses the lowest flat segment. This works because the real platform is at the bottom of the cave. When the code finds a better flat segment, it stores the left edge in `begx`, the right edge in `endx`, and the height in `LSheight`.

The code also tracks `maxht`, the highest terrain point. That helps calculate a safe cruising altitude later.

**Code or visual to show**

Screenshot `ML3_Final.cs` lines 36-75.

## Slide 7: Computed Terrain Values

**Slide bullets**

- lzCenter points at the middle of the platform
- safeY controls cruising altitude
- approachX gives the entrance lineup target

**Script**

After scanning the terrain, the code calculates several values that guide the rest of the flight.

`lzCenter` is the center of the landing zone. This is important because final approach should aim at the center, not one edge.

`safeY` is the altitude the lander tries to maintain while cruising toward the cave entrance. It starts from the highest terrain point plus a margin.

`approachX` is the x coordinate used to line up with the cave entrance. Before final approach, the lander targets `approachX`. After final approach begins, it targets `lzCenter`.

**Code or visual to show**

Screenshot `ML3_Final.cs` lines 77-95.

## Slide 8: Why Clearance Is Not A Forbidden Shortcut

**Slide bullets**

- clearance is one numeric buffer
- maxSafeY caps altitude so the lander does not miss the cave
- No special state is created for either test case

**Script**

This is the part I want to be careful explaining. The assignment says not to use a specific landscape feature to choose between two different code sets. My earlier version was too close to that because it had variables that acted like labels for a specific cave shape.

The final version does not do that. It uses `clearance`, which is just a continuous number. It is calculated from the landing-zone center, clamped between zero and 250, and then added into the safe height calculation.

`maxSafeY` is also not a separate route. It is a cap on altitude. Without it, the lander can climb too high and miss the cave opening. With it, the lander stays in a useful altitude range. Both test cases still use the same state machine and the same methods.

So the explanation is: `clearance` is a tuning buffer used by one controller. It is not a `case1` or `case2` flag, and it is not a separate left/right state.

**Code or visual to show**

Screenshot `ML3_Final.cs` lines 78-93.

## Slide 9: Entrance Lineup Logic

**Slide bullets**

- approachX is outside the cave entrance
- The lander aims there before aiming at the platform
- Only the target value changes, not the state machine

**Script**

The approach point is what makes the cave route work. If the lander aimed directly at the landing-zone center from the start, it would likely hit the cave wall or enter at the wrong angle. Instead, `approachX` places a target outside the cave entrance.

The line uses the landing-zone center to decide which side of the cave to line up on. This is allowed because detecting the entrance side is part of the navigation problem. The important difference is that this does not create a new state. It only changes a target coordinate.

Once the lander gets near `approachX` and slows down enough horizontally, it switches into final approach.

**Code or visual to show**

Screenshot `ML3_Final.cs` line 95.

## Slide 10: What Happens Every Turn

**Slide bullets**

- Reads x, y, horizontal speed, vertical speed
- Selects a state from current conditions
- Returns rotate and power

**Script**

Every turn, CodinGame gives the lander its current position and speed. The code reads x position, y position, horizontal speed, and vertical speed.

Then it classifies the situation into a state. For example, if the lander is over the landing zone and low enough, it enters `OverLZ`. If it is near the approach point and horizontal speed is controlled, it starts `FinalApproach`. If it is too low while cruising, it uses `GainAltitude`.

After deciding the state, the code chooses `myr`, the desired rotation, and `myp`, the desired power. Those two numbers are printed as the command for the next turn.

**Code or visual to show**

Screenshot `ML3_Final.cs` lines 98-160.

## Slide 11: State Selection Priority

**Slide bullets**

- SayHi and OverLZ are checked before general cruising
- FinalApproach latches once it starts
- GainAltitude handles low-altitude safety

**Script**

The order of the if statements matters. The code checks for special situations before general movement.

`SayHi` comes first because it is a one-time event. `OverLZ` comes before cruising because once the lander is above the platform and low enough, landing is more important than continuing toward the approach point.

`FinalApproach` also has a latch. Once `Player.finalApproach` becomes true, the code keeps using `FinalApproach`. That prevents the lander from switching back and forth between lining up and entering the cave.

Only after those checks does the code decide whether it needs `GainAltitude` or regular `Cruising`.

**Code or visual to show**

Screenshot `ML3_Final.cs` lines 112-136.

## Slide 12: SayHi State

**Slide bullets**

- Triggers once when the fly-over route is active
- Uses a short two-direction rotation
- Other visible wiggling is steering correction

**Script**

The `SayHi` state is required by the assignment, but it only needs to happen in the second test case. The condition checks that the approach point is on the left side of the landing zone, that `SayHi` has not already fired, and that the lander is in the correct fly-over region.

When `SayHi` happens, `_sayHiTicks` increments. For the first two ticks, it outputs rotation 15. After that, it outputs -15. Power stays at 4. This creates a small visible waggle.

In the logs and replay, there are many other rotations before and after `SayHi`. Those are not extra `SayHi` events. They are normal steering corrections from `travelRotation()`.

**Code or visual to show**

Screenshot `ML3_Final.cs` lines 112-115 and 138-143.

## Slide 13: Committing To The Cave Entrance

**Slide bullets**

- Must be near approachX
- Horizontal speed must be between -28 and 28
- Target changes from approachX to lzCenter

**Script**

Final approach should not start just because the lander is somewhere near the cave. It also needs to be moving slowly enough horizontally. That is why the code checks both position and speed.

The condition says the lander must be close to `approachX`, within 300 meters, and the horizontal speed must be between -28 and 28. If those conditions are true, `Player.finalApproach` becomes true.

After that, the target changes. Before final approach, `targetX` is `approachX`. During final approach, `targetX` is `lzCenter`. That is the moment where the lander stops lining up outside the cave and starts flying into the cave.

**Code or visual to show**

Screenshot `ML3_Final.cs` lines 120-123 and 155-159.

## Slide 14: Travel Rotation Logic

**Slide bullets**

- Low altitude: prioritize safety and braking
- High speed: tilt opposite movement
- Position error: tilt toward target

**Script**

`travelRotation()` is the main steering helper. It does not use a calculated trajectory. It uses thresholds.

If the lander is too low compared to `minY`, the code focuses on safety. It tries to slow horizontal speed and avoid diving into terrain.

If the lander has too much horizontal speed, it tilts against the direction of motion. For example, if horizontal speed is too negative, the lander is moving left too fast, so the function returns a negative rotation to slow that movement.

If speed is acceptable but the lander is far from the target x position, the function tilts toward the target. This creates the visible steering corrections in the replay.

**Code or visual to show**

Screenshot `ML3_Final.cs` lines 233-283.

## Slide 15: Landing Zone Behavior

**Slide bullets**

- OverLZ starts only when low and inside bounds
- landingRotation reduces horizontal speed
- Power 4 protects against fast vertical descent

**Script**

`OverLZ` is the landing state. The lander only enters it when x is between the landing-zone boundaries and y is close enough to the landing-zone height. This avoids treating the cave roof as the landing zone.

In `OverLZ`, the code uses `landingRotation()`. This helper looks only at horizontal speed. If horizontal speed is greater than 10, it returns 30. If horizontal speed is less than -10, it returns -30. If horizontal speed is already small, it returns 0.

Power is 4 when vertical speed is too fast or when the lander is near the ground. Otherwise, power can be 3.

**Code or visual to show**

Screenshot `ML3_Final.cs` lines 144-150 and 286-297.

## Slide 16: Event-Driven Reporting

**Slide bullets**

- Each event has a boolean guard
- Reporter writes messages to stderr
- Logs prove the state transitions happened

**Script**

The project uses event-driven programming, so the state changes are connected to events. The `Lander` class exposes events like `SayHi`, `FinalApproach`, `OverLZ`, and `Landed`.

Each event has a boolean guard. For example, `_hasFiredSayHi` prevents the `SayHi` event from printing repeatedly. This is why the logs show each event only once.

The `Reporter` class subscribes to those events and writes messages to standard error. That is why the CodinGame logs show lines like `EVENT: Final Approach` and `EVENT: Landed`.

**Code or visual to show**

Screenshot `ML3_Final.cs` lines 162-224 and 340-376.

## Slide 17: Test Results

**Slide bullets**

- Test Case 1: lower entrance route passed
- Test Case 2: fly-over route passed
- SayHi fires in Test Case 2 as required

**Script**

The final version passed both Episode 3 test cases. Test Case 1 follows the lower cave entrance route. Test Case 2 follows the fly-over route, triggers `SayHi`, then comes back into the cave and lands.

One thing visible in the replay is that the lander makes several small rotation corrections. That is expected from the threshold-based steering. The important result is that it enters the cave safely and lands with acceptable speed.

**Code or visual to show**

Use screenshots of the two success messages from the replay logs.

## Slide 18: Final Takeaway

**Slide bullets**

- Find platform
- Line up with entrance
- Enter cave
- Land with controlled speed

**Script**

The final takeaway is that Episode 3 becomes manageable when it is broken into stages. The code first finds the landing platform, then lines up with the cave entrance, then enters the cave, then lands.

The solution avoids trig functions and avoids separate left/right approach states. It uses one state machine, event-driven reporting, and simple threshold logic. The terrain calculations provide target values, but the same controller handles both test cases.

**Code or visual to show**

No code screenshot needed. This is a summary slide.
