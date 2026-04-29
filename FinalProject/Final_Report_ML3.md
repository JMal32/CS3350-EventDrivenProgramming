# Mars Lander Episode 3 Final Report

**Student:** Justin Malone  
**Course:** CS3350 Event Driven Programming  
**Project:** Mars Lander Episode 3 State Machine  

## Project Goal

The goal of this project was to extend my Mars Lander Episode 2 solution so it could solve Mars Lander Episode 3. Episode 3 places the landing zone inside a C-shaped cave. Because of that, the lander cannot just aim directly at the landing zone. It has to find the cave entrance, line up with the entrance, enter the cave, and then land safely.

The final solution keeps the same basic structure from the earlier assignments:

- `Player` handles input, output, and event subscriptions.
- `Lander` scans the landscape and chooses the navigation commands.
- `Reporter` reacts to events and prints event messages.

The solution does not use trigonometry.

## Test Case Observations

Both Episode 3 test cases use C-shaped cave layouts. The lander starts on the right side of the screen, but the cave entrance and landing-zone layout require different movement. One case can be approached from a lower entrance path. The other case requires flying over/past the landing-zone area and coming back through the cave opening.

The important rule is that the solution should not use separate states such as `left_approach` or `right_approach`. My solution keeps one state diagram. It uses the landing-zone position to choose an approach point, then uses the same navigation states for both test cases.

## State Machine

The final state list is:

- `Initialize`
- `GainAltitude`
- `Cruising`
- `SayHi`
- `FinalApproach`
- `OverLZ`
- `Landed`

## State Diagram

```text
Initialize
    |
    v
GainAltitude
    |
    v
Cruising
    |
    +-------> SayHi
    |           |
    |           v
    +------> FinalApproach
                |
                v
              OverLZ
                |
                v
              Landed
```

## State Descriptions

### Initialize

**Precondition:** The program has started and the terrain has not been scanned yet.

**Postcondition:** The terrain has been scanned. The real landing zone, the safe travel height, and the cave approach point have been calculated.

### GainAltitude

**Precondition:** The lander is below the safe travel height.

**Postcondition:** The lander climbs high enough to begin moving toward the cave approach point.

### Cruising

**Precondition:** The lander is not lined up with the cave entrance yet.

**Postcondition:** The lander moves toward the approach point while keeping horizontal speed under control.

### SayHi

**Precondition:** The lander is on the fly-over route required by the second test case, and the `SayHi` event has not already fired.

**Postcondition:** The lander performs a short waggle and returns to the normal navigation flow.

### FinalApproach

**Precondition:** The lander is near the approach point and its horizontal speed is controlled.

**Postcondition:** The lander moves from the entrance lineup point toward the center of the landing zone.

### OverLZ

**Precondition:** The lander is horizontally over the real landing zone and low enough to begin landing behavior.

**Postcondition:** The lander reduces horizontal speed and controls vertical speed for touchdown.

### Landed

**Precondition:** The lander is close to the landing surface and descending at a survivable speed.

**Postcondition:** The CodinGame engine reports a successful landing.

## Events

The `Lander` class uses events to show important state changes:

- `BeginningApproach`
- `Cruising`
- `SayHi`
- `FinalApproach`
- `OverLZ`
- `LeftLZ`
- `Landed`

The `Reporter` class subscribes to these events and prints messages with `Console.Error.WriteLine()`. Each event has a boolean flag so it only fires once.

## Navigation Strategy

The final navigation strategy is:

1. Scan the terrain.
2. Find the lowest flat segment as the real landing zone.
3. Calculate the center of the landing zone.
4. Choose an approach point on the side of the cave entrance.
5. Calculate a safe travel height.
6. Cruise toward the approach point.
7. Enter `FinalApproach` only after horizontal speed is controlled.
8. Move toward the center of the landing zone.
9. Switch to landing behavior when over the landing zone.
10. Land with low horizontal speed and survivable vertical speed.

The code uses fixed rotation values such as `-30`, `-20`, `0`, `20`, and `30`. Power is usually `3` or `4`.

## Clearance Logic

The code uses a variable named `clearance` to add extra safety height when the landing zone position suggests the cave route needs more room. This is not a separate state and it does not switch between two different code sets. It is one continuous safety margin used by the same navigation logic.

The code also uses `maxSafeY` to cap the cruising height. This keeps the lander from climbing too high and missing the cave entrance. The cap still changes through the same `clearance` value, so both test cases follow the same state machine.

## SayHi Behavior

The required `SayHi` behavior only appears in the second test case. The event fires once and produces a short rotation change. The logs may show other rotation changes before and after this, but those are normal steering corrections from the navigation logic, not additional `SayHi` events.

## No Trigonometry

The solution avoids trigonometric functions. It does not use `Math.Sin`, `Math.Cos`, or `Math.Tan`. The navigation decisions are based on:

- x position
- y position
- horizontal speed
- vertical speed
- landing-zone boundaries
- approach point
- safe height thresholds

## Results

The final version passes both Episode 3 test cases.

- Test Case 1: Passed
- Test Case 2: Passed

Replay links:

- Test Case 1: `PASTE_REPLAY_LINK_HERE`
- Test Case 2: `PASTE_REPLAY_LINK_HERE`

## Final Code

The final code is in `ML3_Final.cs`.
