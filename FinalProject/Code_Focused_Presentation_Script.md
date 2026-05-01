# Code-Focused Mars Lander Episode 3 Presentation Script

This version is meant for a 5-10 slide presentation. The slides are short on purpose. Most of the detail should come from what you say while pointing at code screenshots.

## Slide 1: What Changed From ML2?

**Slide bullets**

- Kept `Player`, `Lander`, and `Reporter`
- Added cave-entry targeting
- Added `SayHi`
- Added final approach latch
- Tuned steering around entrance + landing zone

**Suggested code screenshot:** `ML3_Final.cs` lines 3-11

**Script**

For this presentation, I am focusing on the code changes that made Episode 3 work.

The structure stayed the same: `Player` runs the game loop, `Lander` makes decisions, and `Reporter` prints events. The new work is mostly inside `Lander`.

The big change is that Episode 3 is not only a landing problem. It is a cave-entry problem. The lander has to line up with the cave entrance, switch targets once it is ready, and then land inside the cave.

The main additions were `SayHi`, a final approach latch, calculated flight targets, and altitude logic that keeps the lander high enough to clear terrain but low enough to enter the cave. The states are still general mission stages, so there is no separate left-approach or right-approach state.

## Slide 2: State Machine Additions

**Slide bullets**

- `Initialize`
- `GainAltitude`
- `Cruising`
- `SayHi`
- `FinalApproach`
- `OverLZ`
- `Landed`

**Suggested code screenshot:** `ML3_Final.cs` lines 3-11

**Script**

This enum is the state machine. Each name is one possible value for the lander's current state.

The flow is: start in `Initialize`, climb with `GainAltitude` if needed, line up in `Cruising`, optionally enter `SayHi`, commit with `FinalApproach`, slow down in `OverLZ`, and finish with `Landed`.

The most important new states are `SayHi` and `FinalApproach`. `SayHi` handles the required fly-over event in test case 2. `FinalApproach` is the point where the lander stops aiming for the outside approach point and starts aiming for the center of the landing zone.

## Slide 2A: State-Events Diagram

**Slide bullets**

- Same state flow for both test cases
- Red labels are transition conditions/events
- `SayHi` is optional
- No left/right approach states
- Landing flow ends at `ML Landed`

**Suggested visual:** `ML3_State_Events_Diagram.png`

**Script**

This diagram shows the enum as a flow chart. Each bubble is a `LanderState`, and each red label is the condition or event that causes a transition.

The left side is the setup and safety part: `Initialize` moves into either `Cruising` or `GainAltitude`. `GainAltitude` is only there to get the lander above the calculated safe height before lining up with the cave.

`Cruising` is the main lineup state. It moves toward a calculated approach point, not a hard-coded left or right approach state. If the route needs the fly-over event, it briefly moves into `SayHi`, fires the event, and then returns to the main path.

`FinalApproach` is the commitment point. It starts when the lander is close to `approachX` and horizontal speed is controlled. After that, the state is latched so the lander keeps entering the cave instead of switching back to cruising.

The successful path then goes to `ML Over LZ` and `ML Landed`. The key idea is that the diagram reacts to position and speed; it is not picking a separate code path for one exact landscape feature.

## Slide 3: Terrain Scan

**Slide bullets**

- Reads every landscape point once
- Detects flat segments with `LAND_Y == prevy`
- Chooses the lowest flat segment
- Stores `begx`, `endx`, and `LSheight`
- Tracks `maxht`

**Suggested code screenshot:** `ML3_Final.cs` lines 36-75

**Script**

This is `scanLscape()`, which runs once before the game loop starts.

The `-1` values are placeholders. Before the scan, the program does not know the landing zone, safe height, or approach target yet. Since game coordinates are never negative, `-1` is an easy way to mean "unknown for now." `bestFlatY` is different: it starts at `9999` because the code is searching for the lowest flat segment, so the first real flat segment will automatically beat that value.

The loop reads each terrain point, keeps the previous point in `prevx` and `prevy`, and checks for flat ground with `LAND_Y == prevy`. If the current point has the same y-value as the previous point, the segment between them is flat.

The code does not accept the first flat segment it sees. It chooses the lowest flat segment, and if two flat segments have the same height, it keeps the longer one. That is what the `bestFlatY` and `bestFlatLength` checks are doing.

Once the best flat segment is found, the code stores `begx`, `endx`, and `LSheight`. Those are the left side, right side, and height of the landing platform. This is where the earlier unknown values become real values.

The scan also updates `Player.maxht`, which is the tallest terrain height found. That is not the landing zone. It is just a height reference used later to calculate a safe cruising height.

## Slide 4: Calculated Flight Targets

**Slide bullets**

- `lzCenter`: final landing target
- `clearance`: extra safety margin
- `safeY`: cruising height
- `maxSafeY`: cap so it does not miss the cave
- `approachX`: entrance lineup point

**Suggested code screenshot:** `ML3_Final.cs` lines 77-95

**Script**

After the terrain scan, the code calculates the values that guide the flight.

`lzCenter` is the midpoint of the landing zone. That becomes the final target once the lander is inside the cave.

`clearance` is an extra safety buffer. It is calculated from the landing-zone position, then clamped between `0` and `250`, so it can add room without becoming extreme. This is not a test-case flag; it is just a calculated margin.

`safeY` is the cruising height. It uses `Player.maxht + 200 + Player.clearance`, so the lander cruises above the tallest terrain point with a little extra room.

`maxSafeY` caps that height. The reason is that flying too high can make the lander miss the cave entrance. The expression `Player.clearance * 13 / 5` is roughly clearance times `2.6`, but written with integer math. So the cap grows when clearance grows, but `safeY` still cannot become unlimited.

Finally, `approachX` chooses the lineup point outside the cave entrance:

```csharp
Player.approachX = Player.lzCenter > 3500 ? Player.begx - 650 : Player.endx + 450;
```

That is a ternary operator: if the condition before `?` is true, use the first value; otherwise use the value after `:`. So this line chooses which side of the landing zone to line up from, without creating separate left and right states.

## Slide 5: Turn-By-Turn State Selection

**Slide bullets**

- Reads `x`, `y`, `hSpeed`, `vSpeed`
- Checks special states first
- Latches `FinalApproach`
- Falls back to `GainAltitude` or `Cruising`

**Suggested code screenshot:** `ML3_Final.cs`, starting at `if (Player.approachX < Player.begx` and ending at `_state = LanderState.Cruising;`

**Script**

This is the `navigate()` method. It runs every game turn. First it parses the current position and speed:

```csharp
int x = int.Parse(inputs[0]);
int y = int.Parse(inputs[1]);
int hSpeed = int.Parse(inputs[2]);
int vSpeed = int.Parse(inputs[3]);
```

Then it chooses the state for that turn. The checks are ordered from most specific to most general. `SayHi` is first because it is a one-time fly-over event. `OverLZ` comes next because once the lander is low over the platform, landing behavior should take priority.

After that, the code checks whether it is ready to commit to final approach. Final approach can only start if it has not already started, the lander is close to `approachX`, and horizontal speed is controlled:

```csharp
!Player.finalApproach && closeTo(x, Player.approachX, 300) && hSpeed > -28 && hSpeed < 28
```

If those checks pass, `Player.finalApproach` becomes true. The next branch is the latch:

```csharp
else if (Player.finalApproach)
```

This keeps final approach active after it starts, so the lander does not switch back to cruising while entering the cave.

The last two branches are the fallback: if the lander is too low, use `GainAltitude`; otherwise stay in `Cruising` and keep lining up with the current target.

## Slide 6: SayHi + Event Reporting

**Slide bullets**

- Triggers during TC2 fly-over
- Fires only once
- Uses `_sayHiTicks`
- Reporter prints `EVENT: Say Hi`

**Suggested code screenshot:** `ML3_Final.cs` lines 112-115, 138-143, 176-180

**Script**

The `SayHi` state only needs to happen in test case 2, where the lander does a fly-over before reaching the cave entrance.

The trigger checks that the route is the fly-over route, the event has not already fired, the x position is in range, and the y position is high enough:

```csharp
y > Player.LSheight + 900
```

When the state is active, `_sayHiTicks` controls the waggle:

```csharp
myr = _sayHiTicks <= 2 ? 15 : -15;
```

That means the lander rotates one way for two turns, then the other way.

The event part happens later in the switch statement. If `_hasFiredSayHi` is still false, the code sets it to true and invokes the event:

```csharp
SayHi?.Invoke();
```

The question mark means the event is only invoked if something is subscribed to it. Here, `Reporter.OnSayHi` is subscribed, so the reporter prints `EVENT: Say Hi`.

## Slide 7: Final Approach Logic

**Slide bullets**

- Must be close to `approachX`
- Horizontal speed must be controlled
- `finalApproach` becomes true
- Target changes from `approachX` to `lzCenter`

**Suggested code screenshot:** `ML3_Final.cs` lines 120-123 and 155-159

**Script**

This is the logic that turns lineup into cave entry.

The lander does not enter final approach just because it is near the cave. It also checks horizontal speed:

```csharp
hSpeed > -28 && hSpeed < 28
```

That means the lander must be moving slowly enough sideways. Once that passes, the code sets:

```csharp
Player.finalApproach = true;
```

That boolean works like a latch. Once it becomes true, it stays true.

Then the target changes here:

```csharp
int targetX = Player.finalApproach ? Player.lzCenter : Player.approachX;
```

This is another ternary operator. In plain English, it means: if final approach has started, aim for `lzCenter`; otherwise, keep aiming for `approachX`. This is what makes the lander line up outside the cave first, then switch targets when it is ready to enter.

The next line also changes the minimum desired height:

```csharp
int minY = Player.finalApproach ? Player.LSheight + 450 + Player.clearance : Player.safeY;
```

During final approach, the lander also stops using the high cruising altitude and uses a height based on the landing zone. That lets it enter the cave instead of staying too high.

## Slide 8: Steering And Power

**Slide bullets**

- `travelRotation()` handles approach movement
- Brakes when horizontal speed is too high
- Tilts toward the target when lined up enough
- `landingRotation()` slows speed over the platform
- Power `4` protects altitude and vertical speed

**Suggested code screenshot:** `ML3_Final.cs` lines 233-297

**Script**

Steering is handled by `travelRotation()` and `landingRotation()`.

`travelRotation()` is used while moving toward `approachX` or `lzCenter`. It checks three things in order: protect altitude, brake horizontal speed, then steer toward the target. Its return values are rotation angles, not speeds. So `20`, `-20`, `8`, or `-8` are angle requests for the next turn.

The `150` checks create a small dead zone around the target. If the lander is already close enough, it stops correcting tiny x-errors, which helps reduce back-and-forth movement.

At the end of `travelRotation()`, if no travel rule needs to take over, it calls:

```csharp
return landingRotation(hSpeed);
```

That means once the lander is close enough to the target and not in an altitude emergency, it uses the simpler landing correction.

`landingRotation()` is used when the lander should be landing. If horizontal speed is greater than `10`, it returns `30`. If speed is less than `-10`, it returns `-30`. Otherwise, it returns `0`. The goal there is not to travel sideways anymore; it is to kill sideways speed and get vertical.

Power is chosen in the main navigation method. The important line is:

```csharp
myp = (y < minY + 150 || vSpeed < -25) ? 4 : 3;
```

This means use power 4 if the lander is too close to the minimum height or falling too fast. Otherwise, use power 3. That keeps the descent controlled without always using maximum thrust.

## Slide 9: Why It Passes Both Cases

**Slide bullets**

- Case 1 uses lower entrance behavior
- Case 2 uses fly-over and `SayHi`
- No separate approach states
- Same sequence: scan -> line up -> enter -> land
- Both replay logs end in success

**Suggested visual:** success messages from both logs

**Script**

This version passes both cases because the logic is staged.

First, it scans the terrain and finds the real landing zone. Then it calculates `lzCenter`, `safeY`, `clearance`, and `approachX`. The lander lines up outside the cave, waits until horizontal speed is controlled, latches into final approach, and switches its target to the landing-zone center.

Case 1 and case 2 take different paths, but the code is not two separate state machines. The sequence is the same: scan, line up, enter the cave, and land. Case 2 also triggers `SayHi`, and both logs end with successful landings.
