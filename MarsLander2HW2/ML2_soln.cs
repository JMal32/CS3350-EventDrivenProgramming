using System;
using System.Collections.Generic;
using System.Linq;

/**
 * Auto-generated code below aims at helping you parse
 * the standard input according to the problem statement.
 **/
class Player
{

    static void Main(string[] args)
    {
        int begx = -1;
        int endx = -1;
        int prevx = -1;
        int prevy = -1;
        int LAND_X = 0;
        int LAND_Y = 0;
        int LSheight = -1;
        int maxht = -1;

        string line = Console.ReadLine();
        int N = int.Parse(line); // the number of points used to draw the surface of Mars.

        for (int i = 0; i < N; i++)
        {
            if (i > 0)
            {
                prevx = LAND_X;
                prevy = LAND_Y;
            }

            string[] inputs = Console.ReadLine().Split(' ');
            LAND_X = int.Parse(inputs[0]); // X coordinate of a surface point. (0 to 6999)
            LAND_Y = int.Parse(inputs[1]); // Y coordinate of a surface point.

            if ((i > 0) && (LAND_Y == prevy))
            {
                begx = prevx;
                endx = LAND_X;
                LSheight = prevy;
            }
            if (LAND_Y > maxht)
            {
                maxht = LAND_Y;
            }
        }

        // game loop
        while (true)
        {
            string[] inputs = Console.ReadLine().Split(' ');
            int X = int.Parse(inputs[0]);
            int Y = int.Parse(inputs[1]);
            int HS = int.Parse(inputs[2]); // the horizontal speed (in m/s), can be negative.
            int VS = int.Parse(inputs[3]); // the vertical speed (in m/s), can be negative.
            int F = int.Parse(inputs[4]); // the quantity of remaining fuel in liters.
            int R = int.Parse(inputs[5]); // the rotation angle in degrees (-90 to 90).
            int P = int.Parse(inputs[6]); // the thrust power (0 to 4).

            bool blnHighLS = (LSheight > 1500) && (Y < maxht + 200);
            int myr = 0;
            int myp = 0;

            // Determine R (rotation)
            if (X < begx)
            {
                if (HS > 35)
                { // moving R too fast!!!
                    if (begx - X < 500)
                    {
                        myr = 45;
                    }
                    else
                    {
                        if (HS > 25)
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
            else if (X > endx)
            {      // if R of LZ
                if (HS < -35)
                {  // moving L too fast!!!
                    if (X - endx < 500)
                    {
                        myr = -45;
                    }
                    else
                    {
                        if (HS < -25)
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
            {            // if *OVER* LZ
                if (HS > 5)
                {
                    myr = 45;
                }
                else if (HS < -5)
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
                if (Y > 2750)
                {
                    myp = 3;
                }
            }
            else
            {
                if ((Y < 500 || VS < -35) && Y < 2750)
                {
                    myp = 4;
                }
                else
                {
                    myp = 3;
                }
            }

            // To debug: Console.Error.WriteLine("Debug messages...");

            Console.WriteLine(myr + " " + myp); // R P. R is the desired rotation angle. P is the desired thrust power.
        }
    }
}

