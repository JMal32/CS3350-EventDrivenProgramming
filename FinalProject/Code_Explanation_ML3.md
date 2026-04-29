# ML3 Code Explanation

This document explains the final Mars Lander Episode 3 code in plain language.

The final code is in `ML3_Final.cs`.

## Big Picture

The code follows this sequence:

1. Read the terrain.
2. Find the real landing zone.
3. Calculate an approach point outside the cave entrance.
4. Move toward the approach point.
5. Wait until horizontal speed is controlled.
6. Fly into the cave.
7. Land on the flat landing zone.

The code does not use trigonometry. It uses simple checks involving position, speed, altitude, and landing-zone boundaries.

## Main Classes

## `Player`

`Player` is the program entry point. It:

- creates the `Lander`
- creates the `Reporter`
- subscribes the reporter methods to the lander events
- reads each game turn from CodinGame
- prints the rotation and power command

`Player` also stores shared static values:

- `begx`: left edge of the landing zone
- `endx`: right edge of the landing zone
- `LSheight`: y height of the landing zone
- `maxht`: highest terrain point
- `lzCenter`: center of the landing zone
- `safeY`: safe cruising height
- `approachX`: x target used to line up with the cave entrance
- `clearance`: extra safety height used by the same controller
- `finalApproach`: remembers whether the lander has committed to entering the cave

## `Lander`

`Lander` does the main work. It scans the landscape and chooses the navigation commands.

The two most important methods are:

- `scanLscape()`
- `navigate()`

`scanLscape()` runs once at the start. `navigate()` runs every game turn.

## `Reporter`

`Reporter` prints event messages. It does not control the lander. It just responds when the `Lander` fires an event.

Examples:

- `EVENT: Beginning Approach`
- `EVENT: Say Hi`
- `EVENT: Final Approach`
- `EVENT: Over Landing Zone`
- `EVENT: Landed`

## Landscape Scanning

The method `scanLscape()` reads all terrain points before the game loop starts.

A landing zone is a flat segment, meaning two neighboring terrain points have the same y value. Episode 3 can include other flat-looking areas on the cave shape, so the code chooses the lowest flat segment as the real landing zone.

When it finds that segment, it stores:

```csharp
Player.begx = prevx;
Player.endx = LAND_X;
Player.LSheight = prevy;
```

It also stores the highest terrain point:

```csharp
if (LAND_Y > Player.maxht)
{
    Player.maxht = LAND_Y;
}
```

That value helps the lander avoid terrain while it is lining up with the cave entrance.

## Landing-Zone Center

After scanning the terrain, the code calculates the center of the landing zone:

```csharp
Player.lzCenter = (Player.begx + Player.endx) / 2;
```

This is useful because final approach should aim toward the middle of the landing platform, not one edge.

## Clearance

`clearance` is an extra safety margin:

```csharp
Player.clearance = (Player.lzCenter - 3000) / 4;
```

Then it is clamped:

```csharp
if (Player.clearance < 0)
{
    Player.clearance = 0;
}
if (Player.clearance > 250)
{
    Player.clearance = 250;
}
```

This keeps the value from getting too small or too large.

The important part is that `clearance` is not a separate state. It does not run one code path for one test case and another code path for another test case. It is just a number used by the same navigation logic to decide how much extra height is needed.

## Safe Travel Height

The code calculates a safe cruising height:

```csharp
Player.safeY = Player.maxht + 200 + Player.clearance;
```

This means the lander should normally stay above the highest terrain point, plus a safety margin.

Then the height is capped:

```csharp
int maxSafeY = 2200 + (Player.clearance * 13 / 5);
if (Player.safeY > maxSafeY)
{
    Player.safeY = maxSafeY;
}
```

This prevents the lander from flying too high. That matters because entering the cave from too high can cause the lander to miss the opening and hit non-flat terrain.

## Approach Point

The lander does not aim directly at the landing zone at first. It first aims at an approach point outside the cave entrance:

```csharp
Player.approachX = Player.lzCenter > 3500 ? Player.begx - 650 : Player.endx + 450;
```

This chooses an x position on the side of the cave entrance. It is not a separate `leftApproach` or `rightApproach` state. The same state machine still runs. Only the target x value changes.

## State Selection

Every game turn, `navigate()` reads:

- x position
- y position
- horizontal speed
- vertical speed

The code then chooses the current state.

## `SayHi`

`SayHi` triggers once during the fly-over route:

```csharp
if (Player.approachX < Player.begx && !_hasFiredSayHi && x < Player.endx + 700 && y > Player.LSheight + 900)
```

This condition means:

- the approach point is on the left side of the landing zone
- `SayHi` has not already happened
- the lander is in the correct area
- the lander is high enough for the fly-over

The waggle command is:

```csharp
myr = _sayHiTicks <= 2 ? 15 : -15;
myp = 4;
```

The logs may show many other rotation changes, but those are normal steering corrections. The actual `SayHi` event only fires once.

## `OverLZ`

The lander enters `OverLZ` when it is horizontally over the real landing zone and low enough:

```csharp
else if (x >= Player.begx && x <= Player.endx && y < Player.LSheight + 1200)
```

This prevents the lander from treating the cave roof as the landing zone while it is still too high.

In this state, the code focuses on landing:

```csharp
myr = landingRotation(hSpeed);
myp = (vSpeed < -30 || y < Player.LSheight + 650) ? 4 : 3;
```

If vertical speed is too fast or the lander is close to the ground, it uses power `4`.

## `FinalApproach`

The lander enters `FinalApproach` after it reaches the approach point and horizontal speed is controlled:

```csharp
else if (!Player.finalApproach && closeTo(x, Player.approachX, 300) && hSpeed > -28 && hSpeed < 28)
```

Once this happens:

```csharp
Player.finalApproach = true;
```

That changes the target:

```csharp
int targetX = Player.finalApproach ? Player.lzCenter : Player.approachX;
```

Before final approach, the target is `approachX`. After final approach begins, the target is the center of the landing zone.

## `GainAltitude` and `Cruising`

If the lander is too low, it enters `GainAltitude`:

```csharp
else if (y < Player.safeY - 100)
```

Otherwise, it stays in `Cruising` while it moves toward the approach point.

Both states use the same rotation helper. The difference is just the current altitude and target.

## `Landed`

The code marks the `Landed` state when the lander is close to the ground and descending at a survivable speed:

```csharp
if (y <= Player.LSheight + 25 && vSpeed > -40)
```

CodinGame still decides the final success or crash result based on all landing rules, but this event shows that the program reached the end of the state flow.

## Rotation Logic

The code has two helper methods:

- `travelRotation()`
- `landingRotation()`

## `travelRotation()`

`travelRotation()` is used while traveling toward either the approach point or the landing-zone center.

It returns fixed rotation values:

- `-20`
- `-15`
- `-8`
- `0`
- `8`
- `15`
- `20`

The basic idea is:

- if the lander is too low, keep it from diving into terrain
- if horizontal speed is too high, brake
- if it is far from the target, tilt toward the target
- if it is close enough, reduce tilt

The rotation changes can look like a lot of movement in the replay. Most of that is normal steering correction, not the `SayHi` state.

## `landingRotation()`

`landingRotation()` is used when the lander is over the landing zone.

```csharp
if (hSpeed > 10)
{
    return 30;
}
if (hSpeed < -10)
{
    return -30;
}
return 0;
```

If horizontal speed is positive, the lander tilts to slow it down. If horizontal speed is negative, it tilts the other direction. If horizontal speed is already small, it stays vertical.

## Power Logic

Power is usually `3` or `4`.

Power `4` is used when:

- the lander is too low
- vertical speed is too fast
- the lander is near the ground
- the lander needs to keep clearance over terrain

Power `3` is used when the lander has enough height and can descend more naturally.

## Why The Final Version Works

The final version works because it breaks the cave problem into stages:

```text
find landing zone -> line up -> enter cave -> land
```

The lander does not directly dive toward the landing zone. It first moves to an approach point, waits until horizontal speed is controlled, and then commits to final approach.

The same state machine handles both Episode 3 test cases. The code calculates different target values from the terrain, but it does not use separate left-approach and right-approach states.
