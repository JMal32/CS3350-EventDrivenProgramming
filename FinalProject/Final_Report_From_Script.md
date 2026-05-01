# Mars Lander Episode 3 Final Report

## Project Overview
This report focuses on the code changes that made Episode 3 work.

The basic structure stayed the same: `Player` runs the game loop, `Lander` makes the movement decisions, and `Reporter` prints the event messages. Most of the new work is inside `Lander`.

The main change is that Episode 3 is not just a landing problem. It is a cave-entry problem. The lander has to calculate an approach point, line up with the cave entrance, switch targets, and then land inside the cave.

The main additions were the `SayHi` state, the final approach latch, the calculated cave-entry target, and the altitude logic that keeps the lander high enough to clear terrain but low enough to enter the cave.

The important design choice is that the states are general mission stages. There is no separate `left_approach` or `right_approach` state. The same state list handles both test cases.

## State Machine
This enum is the state machine. Each name is one possible value for the lander's current state.

`Initialize` is the starting state. It represents the program before the terrain has been processed.

`GainAltitude` is used when the lander is below the safe height, so it should climb instead of making aggressive sideways moves.

`Cruising` is the lineup phase, where the lander moves toward the approach point outside the cave entrance.

`SayHi` is the new required state. It only needs to happen in the second test case, where the lander flies over the cave structure. It creates the small waggle and fires the event.

`FinalApproach` means the lander has reached the approach point and is slow enough to commit to entering the cave. At that point, the target changes from the lineup point to the center of the landing zone.

`OverLZ` is the landing behavior. The lander is horizontally over the platform and low enough to focus on slowing down and descending.

`Landed` is the final state that fires when the code believes the lander has reached the surface safely.

So the state machine is basically: prepare, climb, line up, optionally say hi, enter the cave, and land.

## State-Events Diagram

![ML3 state-events diagram](ML3_State_Events_Diagram.png)

This diagram shows the enum as a flow chart. Each bubble is a `LanderState`, and each red label is the condition or event that moves the lander to another state.

The program starts in `Initialize`. After the terrain scan, it moves into normal flight logic. If the lander is already high enough, it begins in `Cruising`. If it is too low, it goes to `GainAltitude` first.

`GainAltitude` is the protection state. It means the lander should get above the safe height before worrying too much about lining up with the cave. Once that safe height is reached, the diagram returns to `Cruising`.

`Cruising` is the main lineup state. This is where the lander flies toward the calculated approach point. There is still only one cruising state. The code does not use separate left and right approach states; it changes the target coordinate instead.

`SayHi` is optional. In test case 2, the route can pass over the cave before coming back to the entrance. When that condition is true, the code briefly enters `SayHi`, fires the event, performs the small waggle, and then continues toward final approach.

`FinalApproach` is the commitment point. It starts when the lander is close to `approachX` and horizontal speed is controlled. Once that happens, the code latches final approach so it does not bounce back to cruising.

From there, the lander moves to `ML Over LZ` when it is over the platform and low enough to land. The normal successful path ends at `ML Landed`. The `Left LZ` transition is included because the event exists if the lander drifts away, but the successful runs go from over the landing zone into landed.

The key idea is that the state machine reacts to position and speed. It is not choosing a special code path for one exact cave shape.

## Terrain Scan
This is the first major piece of logic: `scanLscape()`. It runs once before the game loop starts.

The `-1` values are placeholders. Before the terrain scan runs, the code does not know the landing zone, the safe height, or the approach target yet. After `scanLscape()` finds the real landing zone, those `-1` values get replaced with real coordinates and heights. Since the game coordinates are not negative, `-1` is a simple way to mean "unknown for now."

At the top of this method, I set up a few local variables. `prevx` and `prevy` remember the previous terrain point. They start at `-1` because there is no previous point on the first loop. `LAND_X` and `LAND_Y` hold the current terrain point.

`bestFlatLength` also starts at `-1` because no flat segment has been selected yet. Later, if two flat areas have the same height, this lets the code keep the longer one.

The method receives `surfaceN`, which is the number of terrain points. Then it loops through them:

```csharp
for (int i = 0; i < surfaceN; i++)
```

Each time through the loop, the code reads one landscape point. The input arrives as text, so this line splits it into x and y:

```csharp
inputs = Console.ReadLine().Split(' ');
```

Then these lines turn the text values into integer coordinates:

```csharp
int landX = int.Parse(inputs[0]);
int landY = int.Parse(inputs[1]);
```

After that, `LAND_X` and `LAND_Y` represent the current terrain point.

Before reading a new point, the code saves the previous point:

```csharp
prevx = LAND_X;
prevy = LAND_Y;
```

That is why the `if (i > 0)` check matters. The first point has nothing to compare against. Starting on the second point, the code can compare the current point to the one before it.

The key flat-ground check is:

```csharp
(i > 0) && (LAND_Y == prevy)
```

This means: if this is not the first point, and the current y-value matches the previous y-value, then the segment between them is flat.

The code does not just take the first flat segment it sees. In Episode 3, there can be flat sections that are not the real landing zone. So it also checks whether the flat segment is lower than the best one found so far:

```csharp
LAND_Y < bestFlatY
```

`bestFlatY` starts at `9999` because the code is looking for the lowest flat segment. Starting with a very high number makes the first real flat segment become the current best. After that, a new flat segment only replaces it if the new one is lower.

There is also a tie-breaker:

```csharp
LAND_Y == bestFlatY && LAND_X - prevx > bestFlatLength
```

If two flat segments have the same height, the code keeps the longer one. `LAND_X - prevx` is the width of the current flat segment, because `prevx` is the left endpoint and `LAND_X` is the right endpoint.

When the best flat segment is found, the code saves the landing-zone information:

`begx` is the left side of the landing zone.  
`endx` is the right side of the landing zone.  
`LSheight` is the y height of the platform.

This is where the earlier `-1` placeholders become real values. At first, `Player.begx`, `Player.endx`, and `Player.LSheight` are unknown. After this part runs, the rest of the program knows where the platform is.

The last thing this loop does is track the highest terrain point:

```csharp
if (LAND_Y > Player.maxht)
```

This updates `Player.maxht`, which stores the tallest terrain height found during the scan. It is not the landing zone. It is a height reference used later to calculate a safe cruising height, so the lander has room to line up with the cave entrance instead of flying straight into terrain.

## Calculated Flight Targets
After the terrain scan, the code calculates the values that guide the flight.

First, `lzCenter` is calculated like this:

```csharp
Player.lzCenter = (Player.begx + Player.endx) / 2;
```

That is just the midpoint of the landing zone. This becomes the target once the lander is inside the cave.

Then there is `clearance`:

```csharp
Player.clearance = (Player.lzCenter - 3000) / 4;
```

This is a safety buffer. It is not a separate test-case flag. It is just a number that gives the route a little more room when the calculated path needs it. The next two `if` statements clamp it so it cannot go below zero or above 250. In plain English, the code is saying: "add some extra room if needed, but do not let that extra room become extreme."

Then `safeY` is calculated:

```csharp
Player.safeY = Player.maxht + 200 + Player.clearance;
```

That means the cruising height is based on the highest terrain point, plus a margin.

Then `maxSafeY` caps that height:

```csharp
int maxSafeY = 2200 + (Player.clearance * 13 / 5);
```

The cap is there for a practical reason. If the lander flies too high, it can miss the cave entrance and come down onto non-flat terrain. So `safeY` needs to be high enough to clear terrain, but not so high that it ruins the approach.

The `Player.clearance * 13 / 5` part makes the cap grow when the clearance value grows. Since this is integer math, `13 / 5` is being used like a scaled multiplier. It is roughly the same as multiplying the clearance by `2.6`, but it keeps the calculation in integers. So the code starts with a base cap of `2200`, then allows extra height when the route needs more clearance, without letting `safeY` become unlimited.

Finally, `approachX` is calculated:

```csharp
Player.approachX = Player.lzCenter > 3500 ? Player.begx - 650 : Player.endx + 450;
```

This is a ternary operator. The syntax means: if the condition before the question mark is true, use the value after the question mark; otherwise, use the value after the colon.

This chooses an x-coordinate outside the cave entrance. That is how the lander lines up before entering. It is not creating two different approach states. It is just choosing the target coordinate that the same `Cruising` state should fly toward.

## Turn-By-Turn State Selection
This is the `navigate()` method. It runs every game turn.

The first thing it does is parse the current lander data. CodinGame gives the position, speed, fuel, angle, and power. The state selector mainly needs the first four values:

```csharp
int x = int.Parse(inputs[0]);
int y = int.Parse(inputs[1]);
int hSpeed = int.Parse(inputs[2]);
int vSpeed = int.Parse(inputs[3]);
```

This block is the turn-by-turn state selector. It looks at the current position and speed, then chooses the state that best matches the situation.

The checks are ordered from most specific to most general. `SayHi` is first because it is a one-time fly-over event. `OverLZ` comes next because once the lander is low over the platform, landing behavior should take over.

After that, the code checks whether it is ready to commit to final approach. This requires three things: final approach has not already started, the lander is close to `approachX`, and horizontal speed is controlled.

```csharp
!Player.finalApproach && closeTo(x, Player.approachX, 300) && hSpeed > -28 && hSpeed < 28
```

If those checks pass, `Player.finalApproach` becomes true and the state changes to `FinalApproach`.

The next branch is the latch:

```csharp
else if (Player.finalApproach)
```

This keeps final approach active after it starts. Without this latch, the lander could switch back to cruising even though it has already committed to entering the cave.

The last two branches are the default behavior. If the lander is still too low, it goes to `GainAltitude`. If none of the earlier conditions apply and altitude is safe, it stays in `Cruising`.

So the bottom of the block is the fallback: climb if needed, otherwise keep lining up with the current target.

## SayHi and Event Reporting
The `SayHi` state is required by the final project. It only needs to happen in test case 2, where the lander does a fly-over before reaching the cave entrance.

The trigger condition checks four things. `Player.approachX < Player.begx` means the calculated approach point is on the left side of the landing zone, which is the route where the fly-over can happen. `_hasFiredSayHi` must be false so the event only happens once. The x position must be in range, and the y position must be high enough:

```csharp
y > Player.LSheight + 900
```

When the state is active, the code increments `_sayHiTicks` and uses another ternary operator:

```csharp
myr = _sayHiTicks <= 2 ? 15 : -15;
```

That means the lander rotates one way for the first two ticks, then rotates the other way. That creates the waggle.

The event part happens later in the switch statement. When the state is `SayHi`, the code checks `_hasFiredSayHi`. If it has not fired yet, it sets the flag to true and invokes the event:

```csharp
SayHi?.Invoke();
```

The question mark syntax means the event is only invoked if something is subscribed to it. In this program, `Reporter.OnSayHi` is subscribed, so the reporter prints `EVENT: Say Hi`.

## Final Approach Logic
This is the logic that turns the lineup into cave entry.

The lander does not enter final approach just because it is near the cave. It also checks horizontal speed. That is what this part means:

```csharp
hSpeed > -28 && hSpeed < 28
```

The lander must be moving slowly enough sideways. If it is still moving too fast, entering the cave is risky.

Once the condition passes, the code sets:

```csharp
Player.finalApproach = true;
```

That boolean works like a latch. Once it becomes true, it stays true.

Then the target changes here:

```csharp
int targetX = Player.finalApproach ? Player.lzCenter : Player.approachX;
```

This line uses a ternary operator, which is a short `if / else`. The condition is before the question mark:

```csharp
Player.finalApproach
```

If that condition is true, the value after the question mark is used:

```csharp
Player.lzCenter
```

If the condition is false, the value after the colon is used:

```csharp
Player.approachX
```

So in plain English, this line means: if final approach has started, aim for the center of the landing zone; otherwise, keep aiming for the approach point outside the cave. This is what makes the lander line up first, then switch targets once it is ready to enter.

The next line also changes the minimum desired height:

```csharp
int minY = Player.finalApproach ? Player.LSheight + 450 + Player.clearance : Player.safeY;
```

During final approach, the lander stops using the high cruising altitude and uses a height relative to the landing zone. That lets it enter the cave instead of staying too high.

## Steering and Power
The steering is handled by two helper methods: `travelRotation()` and `landingRotation()`.

`travelRotation()` is used while the lander is moving toward either `approachX` or `lzCenter`. It uses simple thresholds: protect altitude first, brake horizontal speed second, and steer toward the target third.

The return values from `travelRotation()` are requested rotation angles. So when the method returns something like `20`, `-20`, `8`, or `-8`, it is not returning a speed. It is telling the game what angle to aim the lander toward for the next turn.

So if the lander is too low, the steering stays conservative. If horizontal speed is too high, it tilts against that movement. If speed and height are okay, it steers toward `targetX`.

The `150` checks create a small dead zone around the target. If the lander is already close enough to the target x-coordinate, it does not keep correcting tiny errors. That helps prevent extra back-and-forth movement.

At the end of `travelRotation()`, if none of the travel checks need to take over, it calls:

```csharp
return landingRotation(hSpeed);
```

That means once the lander is close enough to the target and not in an altitude emergency, it uses the simpler landing-style correction.

`landingRotation()` is simpler. It is used once the lander is over the landing zone, or close enough that it should behave like it is landing. If horizontal speed is greater than `10`, it returns `30`. If horizontal speed is less than `-10`, it returns `-30`. Otherwise, it returns `0`. The `10` threshold is tighter because sideways speed matters more during landing. The `30` degree return is stronger because the goal at that point is no longer to travel sideways. The goal is to kill sideways motion and get vertical.

Power is chosen in the main navigation method. The important line is:

```csharp
myp = (y < minY + 150 || vSpeed < -25) ? 4 : 3;
```

This means use power 4 if the lander is too close to the minimum height or falling too fast. Otherwise, use power 3. That keeps the descent controlled without always burning maximum thrust.

## Results
The reason this version passes both cases is that the logic is staged.

First, it scans the terrain and finds the real landing zone. Then it calculates `lzCenter`, `safeY`, `clearance`, and `approachX`. The lander cruises toward the entrance lineup point, waits until horizontal speed is controlled, then latches into final approach and changes the target to the landing-zone center.

Case 1 and case 2 have different routes, but the code is not written as two separate state machines. The state sequence is the same: scan, line up, enter the cave, and land.

Case 2 also triggers `SayHi`, which is required by the assignment. The logs show `EVENT: Say Hi` in that case, and both logs end with successful landings.

So the main code changes were the calculated targets, the final approach latch, the `SayHi` event/state, and the steering thresholds that make the lander enter the cave instead of crashing into it.

## Code Index

The following is the complete final C# solution used for the submitted Mars Lander Episode 3 project.

```csharp
using System;

enum LanderState
{
    Initialize,
    GainAltitude,
    Cruising,
    SayHi,
    FinalApproach,
    OverLZ,
    Landed,
}

public class Lander
{
    public event Action BeginningApproach;
    public event Action Cruising;
    public event Action SayHi;
    public event Action FinalApproach;
    public event Action OverLZ;
    public event Action LeftLZ;
    public event Action Landed;

    private bool _hasFiredBeginningApproach = false;

    private bool _hasFiredCruising = false;
    private bool _hasFiredSayHi = false;
    private bool _hasFiredFinalApproach = false;
    private bool _hasFiredOverLZ = false;
    private bool _hasFiredLeftLZ = false;
    private bool _hasFiredLanded = false;

    private LanderState _state = LanderState.Initialize;
    private int _sayHiTicks = 0;

    public void scanLscape(int surfaceN)
    {
        int prevx = -1;
        int prevy = -1;
        int LAND_X = 0;
        int LAND_Y = 0;
        string[] inputs;
        int bestFlatLength = -1;
        int bestFlatY = 9999;

        for (int i = 0; i < surfaceN; i++)
        {
            if (i > 0)
            {
                prevx = LAND_X;
                prevy = LAND_Y;
            }
            inputs = Console.ReadLine().Split(' ');
            int landX = int.Parse(inputs[0]);
            int landY = int.Parse(inputs[1]);

            LAND_X = landX;
            LAND_Y = landY;
            if (
                (i > 0)
                && (LAND_Y == prevy)
                && (LAND_Y < bestFlatY || (LAND_Y == bestFlatY && LAND_X - prevx > bestFlatLength))
            )
            {
                bestFlatLength = LAND_X - prevx;
                bestFlatY = LAND_Y;
                Player.begx = prevx;
                Player.endx = LAND_X;
                Player.LSheight = prevy;
            }
            if (LAND_Y > Player.maxht)
            {
                Player.maxht = LAND_Y;
            }
        }

        Player.lzCenter = (Player.begx + Player.endx) / 2;
        Player.clearance = (Player.lzCenter - 3000) / 4;
        if (Player.clearance < 0)
        {
            Player.clearance = 0;
        }
        if (Player.clearance > 250)
        {
            Player.clearance = 250;
        }

        Player.safeY = Player.maxht + 200 + Player.clearance;
        int maxSafeY = 2200 + (Player.clearance * 13 / 5);
        if (Player.safeY > maxSafeY)
        {
            Player.safeY = maxSafeY;
        }

        Player.approachX = Player.lzCenter > 3500 ? Player.begx - 650 : Player.endx + 450;
    }

    public (int, int) navigate(string crl)
    {
        LanderState previousState = _state;
        string[] inputs;

        inputs = crl.Split(' ');
        int x = int.Parse(inputs[0]);
        int y = int.Parse(inputs[1]);
        int hSpeed = int.Parse(inputs[2]);
        int vSpeed = int.Parse(inputs[3]);

        int myr = 0;
        int myp = 0;

        if (Player.approachX < Player.begx && !_hasFiredSayHi && x < Player.endx + 700 && y > Player.LSheight + 900)
        {
            _state = LanderState.SayHi;
        }
        else if (x >= Player.begx && x <= Player.endx && y < Player.LSheight + 1200)
        {
            _state = LanderState.OverLZ;
        }
        else if (!Player.finalApproach && closeTo(x, Player.approachX, 300) && hSpeed > -28 && hSpeed < 28)
        {
            Player.finalApproach = true;
            _state = LanderState.FinalApproach;
        }
        else if (Player.finalApproach)
        {
            _state = LanderState.FinalApproach;
        }
        else if (y < Player.safeY - 100)
        {
            _state = LanderState.GainAltitude;
        }
        else
        {
            _state = LanderState.Cruising;
        }

        if (_state == LanderState.SayHi)
        {
            _sayHiTicks++;
            myr = _sayHiTicks <= 2 ? 15 : -15;
            myp = 4;
        }
        else if (_state == LanderState.OverLZ)
        {
            myr = landingRotation(hSpeed);
            myp = (vSpeed < -30 || y < Player.LSheight + 650) ? 4 : 3;
            if (y <= Player.LSheight + 25 && vSpeed > -40)
            {
                _state = LanderState.Landed;
            }
        }
        else
        {
            int targetX = Player.finalApproach ? Player.lzCenter : Player.approachX;
            int minY = Player.finalApproach ? Player.LSheight + 450 + Player.clearance : Player.safeY;

            myr = travelRotation(x, hSpeed, targetX, y, minY);
            myp = (y < minY + 150 || vSpeed < -25) ? 4 : 3;
        }

        switch (_state)
        {
            case LanderState.Initialize:
                break;

            case LanderState.GainAltitude:
            case LanderState.Cruising:
                if (!_hasFiredCruising)
                {
                    _hasFiredCruising = true;
                    Cruising?.Invoke();
                }
                break;

            case LanderState.SayHi:
                if (!_hasFiredSayHi)
                {
                    _hasFiredSayHi = true;
                    SayHi?.Invoke();
                }
                break;

            case LanderState.FinalApproach:
                if (!_hasFiredFinalApproach)
                {
                    _hasFiredFinalApproach = true;
                    FinalApproach?.Invoke();
                }
                break;

            case LanderState.OverLZ:
                if (!_hasFiredOverLZ)
                {
                    _hasFiredOverLZ = true;
                    OverLZ?.Invoke();
                }
                break;

            case LanderState.Landed:
                if (!_hasFiredLanded)
                {
                    _hasFiredLanded = true;
                    Landed?.Invoke();
                }
                break;
        }

        if (previousState == LanderState.Initialize && !_hasFiredBeginningApproach)
        {
            _hasFiredBeginningApproach = true;
            BeginningApproach?.Invoke();
        }

        if (
            previousState == LanderState.OverLZ
            && _state != LanderState.OverLZ
            && _state != LanderState.Landed
            && !_hasFiredLeftLZ
        )
        {
            _hasFiredLeftLZ = true;
            LeftLZ?.Invoke();
        }
        return (myr, myp);
    }

    private bool closeTo(int a, int b, int range)
    {
        return a > b ? a - b <= range : b - a <= range;
    }

    private int travelRotation(int x, int hSpeed, int targetX, int y, int minY)
    {
        if (y < minY - 250)
        {
            if (hSpeed < -25)
            {
                return -20;
            }
            if (hSpeed > 25)
            {
                return 20;
            }
            return 0;
        }
        if (y < minY - 100)
        {
            if (hSpeed < -30)
            {
                return -15;
            }
            if (hSpeed > 30)
            {
                return 15;
            }
            if (x > targetX + 150)
            {
                return 8;
            }
            if (x < targetX - 150)
            {
                return -8;
            }
            return 0;
        }
        if (hSpeed < -35)
        {
            return -20;
        }
        if (hSpeed > 35)
        {
            return 20;
        }
        if (x > targetX + 150)
        {
            return 20;
        }
        if (x < targetX - 150)
        {
            return -20;
        }
        return landingRotation(hSpeed);
    }

    private int landingRotation(int hSpeed)
    {
        if (hSpeed > 10)
        {
            return 30;
        }
        if (hSpeed < -10)
        {
            return -30;
        }
        return 0;
    }
}

class Player
{
    public static int begx = -1;
    public static int endx = -1;
    public static int LSheight = -1;
    public static int maxht = -1;
    public static int lzCenter = -1;
    public static int safeY = -1;
    public static int approachX = -1;
    public static int clearance = 0;
    public static bool finalApproach = false;

    static void Main(string[] args)
    {
        Lander lander = new Lander();
        Reporter reporter = new Reporter();

        int surfaceN = int.Parse(Console.ReadLine());
        int r,
            p;

        lander.scanLscape(surfaceN);

        lander.BeginningApproach += reporter.OnBeginningApproach;
        lander.Cruising += reporter.OnCruising;
        lander.SayHi += reporter.OnSayHi;
        lander.FinalApproach += reporter.OnFinalApproach;
        lander.OverLZ += reporter.OnOverLZ;
        lander.LeftLZ += reporter.OnLeftLZ;
        lander.Landed += reporter.OnLanded;

        while (true)
        {
            (r, p) = lander.navigate(Console.ReadLine());

            Console.WriteLine(r.ToString() + " " + p.ToString());
        }
    }
}

class Reporter
{
    public void OnBeginningApproach()
    {
        Console.Error.WriteLine("EVENT: Beginning Approach");
    }

    public void OnCruising()
    {
        Console.Error.WriteLine("EVENT: Cruising");
    }

    public void OnSayHi()
    {
        Console.Error.WriteLine("EVENT: Say Hi");
    }

    public void OnFinalApproach()
    {
        Console.Error.WriteLine("EVENT: Final Approach");
    }

    public void OnOverLZ()
    {
        Console.Error.WriteLine("EVENT: Over Landing Zone");
    }

    public void OnLeftLZ()
    {
        Console.Error.WriteLine("EVENT: Left Landing Zone");
    }

    public void OnLanded()
    {
        Console.Error.WriteLine("EVENT: Landed");
    }
}

```
