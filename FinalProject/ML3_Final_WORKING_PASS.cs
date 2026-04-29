// SEE_ML2: KsitoKid, g-raffiti, ConstMi, [SG]Sebastien, Ailko, Schizzle, ben27

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

/**
 * Auto-generated code below aims at helping you parse
 * the standard input according to the problem statement.
 **/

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
            int landX = int.Parse(inputs[0]); // X coordinate of a surface point. (0 to 6999)
            int landY = int.Parse(inputs[1]); // Y coordinate of a surface point. By linking
            // all the points together in a sequential
            // fashion, you form the surface of Mars.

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
        Player.highOverhang = Player.lzCenter > 3500;
        Player.safeY = Player.maxht + (Player.highOverhang ? 450 : 200);
        int maxSafeY = Player.highOverhang ? 2850 : 2400;
        if (Player.safeY > maxSafeY)
        {
            Player.safeY = maxSafeY;
        }

        // If the landing zone is under a right wall, the entrance is on the west side.
        Player.needsFlyOver = Player.endx > 3500;
        Player.approachX = Player.needsFlyOver ? Player.begx - 650 : Player.endx + 450;
    }

    public (int, int) navigate(string crl)
    {
        LanderState previousState = _state;
        string[] inputs;

        inputs = crl.Split(' ');
        int x = int.Parse(inputs[0]);
        int y = int.Parse(inputs[1]);
        int hSpeed = int.Parse(inputs[2]); // the horizontal speed (in m/s), can be negative.
        int vSpeed = int.Parse(inputs[3]); // the vertical speed (in m/s), can be negative.
        int fuel = int.Parse(inputs[4]); // the quantity of remaining fuel in liters.
        int rotate = int.Parse(inputs[5]); // the rotation angle in degrees (-90 to 90).
        int power = int.Parse(inputs[6]); // the thrust power (0 to 4).

        int myr = 0;
        int myp = 0;

        if (Player.needsFlyOver && !_hasFiredSayHi && x < Player.endx + 700 && y > Player.LSheight + 900)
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
            int minY = Player.finalApproach
                ? Player.LSheight + (Player.highOverhang ? 700 : 450)
                : Player.safeY;

            myr = travelRotation(x, hSpeed, targetX, y, minY);
            myp = (y < minY + 150 || vSpeed < -25) ? 4 : 3;
        }

        // Event firing: fire the entry event for the current state.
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

        // Fire BeginningApproach on first tick (we were in Initialize
        // before the classifier replaced it with a real state)
        if (previousState == LanderState.Initialize && !_hasFiredBeginningApproach)
        {
            _hasFiredBeginningApproach = true;
            BeginningApproach?.Invoke();
        }

        // Fire LeftLZ when transitioning OUT of OverLZ (unless we landed)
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
    public static bool needsFlyOver = false;
    public static bool highOverhang = false;
    public static bool finalApproach = false;

    static void Main(string[] args)
    {
        Lander lander = new Lander();
        Reporter reporter = new Reporter();

        int surfaceN = int.Parse(Console.ReadLine()); // the number of points used to draw the
        // surface of Mars.
        int r,
            p;

        lander.scanLscape(surfaceN);

        // subscribing reporters to lander events
        lander.BeginningApproach += reporter.OnBeginningApproach;
        lander.Cruising += reporter.OnCruising;
        lander.SayHi += reporter.OnSayHi;
        lander.FinalApproach += reporter.OnFinalApproach;
        lander.OverLZ += reporter.OnOverLZ;
        lander.LeftLZ += reporter.OnLeftLZ;
        lander.Landed += reporter.OnLanded;

        // game loop
        while (true)
        {
            (r, p) = lander.navigate(Console.ReadLine());

            // Write an action using Console.WriteLine()
            // To debug: Console.Error.WriteLine("Debug messages...");

            Console.WriteLine(r.ToString() + " " + p.ToString()); // rotate power. rotate is the desired rotation angle.
            // power is the desired thrust power.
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
