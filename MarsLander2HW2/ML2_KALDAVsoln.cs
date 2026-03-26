using System;
using System.Linq;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;

public class Lander
{
    public void scanLscape(int surfaceN)
    {
        string[] inputs;
        bool found = false;

        for (int i = 0; i < surfaceN; i++)
        {
            inputs = Console.ReadLine().Split(' ');
            int landX = int.Parse(inputs[0]); // X coordinate of a surface point. (0 to 6999)
            int landY = int.Parse(inputs[1]); // Y coordinate of a surface point. By linking all the points together in a sequential fashion, you form the surface of Mars.

            if (found)
                continue;
            if (Player.landingHeight == landY)
            {
                Player.landingEnd = landX;
                found = true;
            }
            else
            {
                Player.landingStart = landX;
                Player.landingHeight = landY;
            }
        }
        Console.Error.WriteLine("START:" + Player.landingStart + ", end:" + Player.landingEnd + ", height:" + Player.landingHeight);
    }

    public (int, int) navigate(string input)
    {
        string[] inputs = input.Split(' ');
        int X = int.Parse(inputs[0]);
        int Y = int.Parse(inputs[1]);
        int hSpeed = int.Parse(inputs[2]);
        int vSpeed = int.Parse(inputs[3]);
        int fuel = int.Parse(inputs[4]);
        int rotate = int.Parse(inputs[5]);
        int power = int.Parse(inputs[6]);

        if (isOverLandingArea(X, Player.landingStart, Player.landingEnd))
        {
            if (isLanding(Y, Player.landingHeight))
            { //if the lander is close to the ground
                rotate = 0;
                power = (vSpeed > -35 ? 3 : 4);
                Console.Error.WriteLine("OVER_LANDING - LANDING");
            }
            else if (isSpeedBetweenLimits(hSpeed, vSpeed))
            { // if the lander goes with good speed
                rotate = 0;
                power = (vSpeed > -35 ? 3 : 4);
                Console.Error.WriteLine("OVER_LANDING - SPEED IS OK - HOLD");
            }
            else
            {
                rotate = calculateRotationToSlowDown(hSpeed); //slowdown the lander
                power = 4;
                Console.Error.WriteLine("OVER_LANDING - SPEED IS WRONG - SLOWDOWN");
            }
        }
        else
        {
            if (isFlyingWrongDirection(X, hSpeed, Player.landingStart, Player.landingEnd))
            {
                rotate = calculateRotationToReverseCourse(hSpeed);
                power = 4;
                Console.Error.WriteLine("ANYWHERE - WRONG DIRECTION ");
            }
            else if (isFlyingTooFast(hSpeed))
            {
                rotate = calculateRotationToSlowDown(hSpeed);
                power = 4;
                Console.Error.WriteLine("ANYWHERE - FLYING FAST");
            }
            else if (isFlyingTooSlow(hSpeed))
            {
                rotate = calculateRotationToSpeedUp(X, Player.landingStart, Player.landingEnd);
                power = 4;
                Console.Error.WriteLine("ANYWHERE - SPEED IS SLOW - SPEED UP");
            }
            else
            { //speed is ok, play with just power
                rotate = 0;
                power = calculatePowerToDescend(vSpeed);
                Console.Error.WriteLine("ANYWHERE - SPEED IS OK - ROTATE 0 AND TRY TO decrease vertical speed to 0");
            }
        }

        return (rotate, power);
    }

    static bool isOverLandingArea(int X, int landingStart, int landingEnd)
    {
        return X >= landingStart && X <= landingEnd;
    }

    static bool isLanding(int Y, int landingHeight)
    {
        return Y < landingHeight + 50;
    }

    static bool isSpeedBetweenLimits(int hSpeed, int vSpeed)
    {
        return Math.Abs(hSpeed) <= (Player.MAX_HORIZONTAL_SPEED / 2) && Math.Abs(vSpeed) <= (Player.MAX_VERTICAL_SPEED - 5);
    }

    static int calculateRotationToSlowDown(int hSpeed)
    {
        int v = hSpeed;
        if (Math.Abs(v) > 45)
        {
            v = Math.Sign(v) * 60;
        }

        return v;
    }

    static int calculateRotationToReverseCourse(int hSpeed)
    {
        return Math.Sign(hSpeed) * 45;
    }

    static bool isFlyingWrongDirection(int X, int hSpeed, int landingStart, int landingEnd)
    {
        if ((X < landingStart && hSpeed < 0) || (X > landingEnd && hSpeed > 0))
        {
            return true;
        }
        return false;
    }

    static bool isFlyingTooFast(int marsLanderHorizontalSpeed)
    {
        return Math.Abs(marsLanderHorizontalSpeed) > (Player.MAX_HORIZONTAL_SPEED * 4);
    }

    static bool isFlyingTooSlow(int marsLanderHorizontalSpeed)
    {
        return Math.Abs(marsLanderHorizontalSpeed) < (Player.MAX_HORIZONTAL_SPEED * 2);
    }

    static int calculateRotationToSpeedUp(int X, int landingStart, int landingEnd) //hold vertical speed
    {
        if (X < landingStart)
        {
            return -45;
        }
        else if (X > landingEnd)
        {
            return 45;
        }

        return 0;
    }

    static int calculatePowerToDescend(int vSpeed)
    {
        if (vSpeed >= 0)
        {
            return 3;
        }
        else
        {
            return 4;
        }
    }
}

class Player
{
    public static int MAX_VERTICAL_SPEED = 40;
    public static int MAX_HORIZONTAL_SPEED = 20;
    public static int landingHeight = 0;
    public static int landingEnd = 0;
    public static int landingStart = 0;

    static void Main(string[] args)
    {
        Lander lander = new Lander();
        Reporter reporter = new Reporter();

        int surfaceN = int.Parse(Console.ReadLine()); // the number of points used to draw the surface of Mars.
        int r, p;

        lander.scanLscape(surfaceN);

        // game loop
        while (true)
        {
            (r, p) = lander.navigate(Console.ReadLine());
            Console.WriteLine(r + " " + p);
        }
    }
}

class Reporter
{

}
