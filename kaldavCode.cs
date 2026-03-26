using System;
using System.Linq;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;

class Player
{
	static int MAX_VERTICAL_SPEED = 40;
	static int MAX_HORIZONTAL_SPEED = 20;
	static double GRAVITY = 3.711;
    
    static void Main(string[] args)
    {
        string[] inputs;
        int surfaceN = int.Parse(Console.ReadLine()); // the number of points used to draw the surface of Mars.
        
        int landingHeight = 0;
        int landingEnd=0;
        int landingStart=0;
        bool found =false;
        
        for (int i = 0; i < surfaceN; i++)
        {
            inputs = Console.ReadLine().Split(' ');
            int landX = int.Parse(inputs[0]); // X coordinate of a surface point. (0 to 6999)
            int landY = int.Parse(inputs[1]); // Y coordinate of a surface point. By linking all the points together in a sequential fashion, you form the surface of Mars.
            
            if (found)
                continue;
            if (landingHeight == landY)
            {
                landingEnd=landX;
                found = true;
            }
            else
            {
                landingStart = landX;
                landingHeight=landY;
            }
        }
        Console.Error.WriteLine("START:"+landingStart+", end:"+landingEnd + ", height:"+landingHeight);

        // game loop
        while (true)
        {
            inputs = Console.ReadLine().Split(' ');
            int X = int.Parse(inputs[0]);
            int Y = int.Parse(inputs[1]);
            int hSpeed = int.Parse(inputs[2]);
            int vSpeed = int.Parse(inputs[3]);
            int fuel = int.Parse(inputs[4]);
            int rotate = int.Parse(inputs[5]);
            int power = int.Parse(inputs[6]);

            if (isOverLandingArea(X, landingStart, landingEnd)) 
            {
            	if (isLanding(Y, landingHeight)) 
            	{ //if the lander is close to the ground
            		rotate = 0;
            		power = 3;
            		Console.Error.WriteLine("OVER_LANDING - LANDING");
            	} 
            	else if (isSpeedBetweenLimits(hSpeed, vSpeed)) 
            	{ // if the lander goes with good speed
            		rotate = 0;
            		power = 3;
            		Console.Error.WriteLine("OVER_LANDING - SPEED IS OK - HOLD");
            	} 
            	else 
            	{
            		rotate = calculateRotationToSlowDown(hSpeed, vSpeed); //slowdown the lander
            		power = 4;
            		Console.Error.WriteLine("OVER_LANDING - SPEED IS WRONG - SLOWDOWN");
            	}
            
            } 
            else 
            {
            	
            	if (isFlyingWrongDirection(X, hSpeed, landingStart, landingEnd) || isFlyingTooFast(hSpeed)) 
            	{
            		rotate = calculateRotationToSlowDown(hSpeed, vSpeed);
            		power = 4;
            		Console.Error.WriteLine("ANYWHERE - WRONG DIRECTION OR FLYING FAST");
            	} 
            	else if (isFlyingTooSlow(hSpeed)) 
            	{
            		rotate = calculateRotationToSpeedUp(X, landingStart, landingEnd);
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
                        
            Console.WriteLine(rotate+" "+power);
            
            
        }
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
		return Math.Abs(hSpeed) <= (MAX_HORIZONTAL_SPEED - 5) && Math.Abs(vSpeed) <= (MAX_VERTICAL_SPEED - 5);
	}
	
	static int calculateRotationToSlowDown(int hSpeed, int vSpeed) 
	{
		double speed = Math.Sqrt(Math.Pow(hSpeed, 2) + Math.Pow(vSpeed, 2));
		double rotationAsRadians = Math.Asin((double) hSpeed / speed);
		return (int) RadianToDegree(rotationAsRadians);
	}
	
	static double RadianToDegree(double angle)
    {
       return angle * (180.0 / Math.PI);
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
		return Math.Abs(marsLanderHorizontalSpeed) > (MAX_HORIZONTAL_SPEED * 4);
	}
	
	static bool isFlyingTooSlow(int marsLanderHorizontalSpeed) 
	{
		return Math.Abs(marsLanderHorizontalSpeed) < (MAX_HORIZONTAL_SPEED * 2);
	}
	
	static int calculateRotationToSpeedUp(int X, int landingStart, int landingEnd) //hold vertical speed
	{
		if (X < landingStart)
		{
			return -22;
		}
		else if (X > landingEnd) 
		{
			return 22;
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
