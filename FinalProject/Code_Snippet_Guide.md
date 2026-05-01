# Code Snippet Guide For Presentation Slides

Use this file when adding code screenshots into the PowerPoint. The slide should stay simple; use the script to explain the details.

## Slide 3: Assignment Rules

**Screenshot:** `ML3_Final.cs` lines 3-11  
**Shows:** the full state enum.

Use this to point out that there are no `left_approach` or `right_approach` states. The state machine is general.

## Slide 4: Program Structure

**Screenshot:** `ML3_Final.cs` lines 300-376  
**Shows:** `Player` shared fields, event subscriptions, main loop, and `Reporter`.

This is where you explain the three-class structure.

## Slide 6: Finding The Real Landing Zone

**Screenshot:** `ML3_Final.cs` lines 36-75  
**Shows:** the terrain scan and lowest flat segment selection.

Point out the flat segment check: `LAND_Y == prevy`.

## Slide 7: Computed Terrain Values

**Screenshot:** `ML3_Final.cs` lines 77-95  
**Shows:** `lzCenter`, `clearance`, `safeY`, `maxSafeY`, and `approachX`.

This is one of the most important snippets. Use it to explain the calculated values.

## Slide 8: Clearance

**Screenshot:** `ML3_Final.cs` lines 78-93  
**Shows:** the continuous `clearance` calculation and `maxSafeY` cap.

Explain that this is a numeric buffer used by one controller, not a separate test-case state.

## Slide 9: Approach Point

**Screenshot:** `ML3_Final.cs` line 95  
**Shows:** `approachX`.

Explain that the code chooses a target coordinate outside the cave entrance. It does not create a separate state.

## Slide 10: Turn-By-Turn Logic

**Screenshot:** `ML3_Final.cs` lines 98-160  
**Shows:** reading telemetry, selecting state, and choosing rotate/power.

Use this to explain what happens each game loop.

## Slide 11: State Selection Priority

**Screenshot:** `ML3_Final.cs` lines 112-136  
**Shows:** the if/else state selector.

Explain why the order matters: one-time events, landing behavior, final approach latch, low-altitude safety, then cruising.

## Slide 12: SayHi

**Screenshot:** `ML3_Final.cs` lines 112-115 and 138-143  
**Shows:** the condition and the waggle output.

Explain that `SayHi` only fires once and mainly appears in Test Case 2.

## Slide 13: Final Approach

**Screenshot:** `ML3_Final.cs` lines 120-123 and 155-159  
**Shows:** the final approach condition and target change.

Explain that the lander must be near `approachX` and slow enough before aiming at `lzCenter`.

## Slide 14: Travel Rotation

**Screenshot:** `ML3_Final.cs` lines 233-283  
**Shows:** threshold-based steering.

Explain why this causes visible correction movements but avoids trig.

## Slide 15: Landing Zone Behavior

**Screenshot:** `ML3_Final.cs` lines 144-150 and 286-297  
**Shows:** `OverLZ` commands and `landingRotation()`.

Explain how horizontal speed gets reduced before touchdown.

## Slide 16: Event Reporting

**Screenshot:** `ML3_Final.cs` lines 162-224 and 340-376  
**Shows:** event firing and reporter methods.

Use this to connect the code to the logs.
