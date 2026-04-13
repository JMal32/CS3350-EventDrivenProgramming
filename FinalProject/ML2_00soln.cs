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
    OverLZ,
    Landed,
}

public class Lander
{
    public event Action BeginningApproach;
    public event Action Cruising;
    public event Action OverLZ;
    public event Action LeftLZ;
    public event Action Landed;

    private bool _hasFiredBeginningApproach = false;

    private bool _hasFiredCruising = false;
    private bool _hasFiredOverLZ = false;
    private bool _hasFiredLeftLZ = false;
    private bool _hasFiredLanded = false;

    private LanderState _state = LanderState.Initialize;

    public void scanLscape(int surfaceN)
    {
        // int begx = -1;
        // int endx = -1;
        int prevx = -1;
        int prevy = -1;
        int LAND_X = 0;
        int LAND_Y = 0;
        // int LSheight = -1;
        // int maxht = -1;
        string[] inputs;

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
            if ((i > 0) && (LAND_Y == prevy))
            {
                Player.begx = prevx;
                Player.endx = LAND_X;
                Player.LSheight = prevy;
            }
            if (LAND_Y > Player.maxht)
            {
                Player.maxht = LAND_Y;
            }
        }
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

        bool blnHighLS = (Player.LSheight > 1500) && (y < Player.maxht + 200);
        int myr = 0;
        int myp = 0;

        // Determine R (rotation)
        if (x < Player.begx)
        { // if L of LS
            if (hSpeed > 35)
            { // moving R too fast
                if (Player.begx - x < 500)
                {
                    myr = 45;
                }
                else
                {
                    if (hSpeed > 25)
                    {
                        myr = 20;
                    }
                    else
                    {
                        myr = -12;
                    }
                }
            }
            else
            {
                if (blnHighLS)
                {
                    myr = -12;
                }
                else
                {
                    myr = -45;
                }
            }
        }
        else if (x > Player.endx)
        { // if R of LS
            if (hSpeed < -35)
            {
                if (x - Player.endx < 500)
                {
                    myr = -45;
                }
                else
                {
                    if (hSpeed < -25)
                    {
                        myr = -20;
                    }
                    else
                    {
                        myr = 12;
                    }
                }
            }
            else
            {
                if (blnHighLS)
                {
                    myr = 12;
                }
                else
                {
                    myr = 45;
                }
            }
        }
        else
        { // if *OVER* LS
            if (hSpeed > 5)
            {
                myr = 45;
            }
            else if (hSpeed < -5)
            {
                myr = -45;
            }
            else
            {
                myr = 0;
            }
        }

        // Determine P (thrust power)
        if (myr != 0)
        {
            myp = 4;
            if (y > 2750)
            {
                myp = 3;
            }
        }
        else
        {
            if ((y < 500 || vSpeed < -35) && y < 2750)
            {
                myp = 4;
            }
            else
            {
                myp = 3;
            }
        }

        // State classification: decide which state the lander is in RIGHT NOW
        // based on current sensor readings. Most specific condition first.
        if (_hasFiredOverLZ && y <= Player.LSheight + 20 && vSpeed > -10)
        {
            _state = LanderState.Landed;
        }
        else if (x >= Player.begx && x <= Player.endx)
        {
            _state = LanderState.OverLZ;
        }
        else if (blnHighLS)
        {
            _state = LanderState.GainAltitude;
        }
        else
        {
            _state = LanderState.Cruising;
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
}

class Player
{
    public static int begx = -1;
    public static int endx = -1;
    public static int LSheight = -1;
    public static int maxht = -1;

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
