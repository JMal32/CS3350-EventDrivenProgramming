using System;
using System.Linq;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;

/**
 * Auto-generated code below aims at helping you parse
 * the standard input according to the problem statement.
 **/
class Player
{
    static void Main(string[] args)
    {
        string[] inputs;
        int surfaceN = int.Parse(Console.ReadLine()); // the number of points used to draw the surface of Mars.

        int landStartX = 0;
        int landStartY = 0;
        int landEndX = 0;
        int landCenter = 0;

        int prevX = 0;
        int prevY = 0;

        for (int i = 0; i < surfaceN; i++)
        {
            inputs = Console.ReadLine().Split(' ');
            int landX = int.Parse(inputs[0]); // X coordinate of a surface point. (0 to 6999)
            int landY = int.Parse(inputs[1]); // Y coordinate of a surface point. By linking all the points together in a sequential fashion, you form the surface of Mars.

            if (i > 0 && landY == prevY)
            {
                landStartX = prevX;
                landStartY = prevY;
                landEndX = landX;
                landCenter = (landStartX + landEndX) / 2;
            }

            prevX = landX;
            prevY = landY;

        }



        // game loop
        while (true)
        {
            inputs = Console.ReadLine().Split(' ');
            int X = int.Parse(inputs[0]);
            int Y = int.Parse(inputs[1]);
            int hSpeed = int.Parse(inputs[2]); // the horizontal speed (in m/s), can be negative.
            int vSpeed = int.Parse(inputs[3]); // the vertical speed (in m/s), can be negative.
            int fuel = int.Parse(inputs[4]); // the quantity of remaining fuel in liters.
            int rotate = int.Parse(inputs[5]); // the rotation angle in degrees (-90 to 90).
            int power = int.Parse(inputs[6]); // the thrust power (0 to 4).


            int newRotate = 0;
            int newPower = 4;

            // Check where we are relative to landing zone
            // Check where we are relative to landing zone
            if (X < landStartX - 100) // Far left of zone
            {
                // Do NOT tilt if falling fast
                if (vSpeed < -30)
                    newRotate = 0;
                else
                    newRotate = -15;

                newPower = 4;
            }
            else if (X > landEndX + 100) // Far right of zone
            {
                if (vSpeed < -30)
                    newRotate = 0;
                else
                    newRotate = 15;

                newPower = 4;
            }
            else // We're near or in the landing zone
            {
                // Always vertical near the pad
                newRotate = 0;

                if (vSpeed < -35)
                    newPower = 4;
                else
                    newPower = 3;
            }

            Console.WriteLine($"{newRotate} {newPower}");
        }
    }
}
