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
class Solution
{
    static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        string[] inputs = Console.ReadLine().Split(' ');

        int maxSoFar = 0;
        int worstLoss = 0;

        for (int i = 0; i < n; i++)
        {
            int v = int.Parse(inputs[i]);
            if (i == 0)
            {
                maxSoFar = v;
            }
            else
            {
                int lossToday = v - maxSoFar;
                if (lossToday < worstLoss)
                {
                    worstLoss = lossToday;
                }

                if (v > maxSoFar)
                {
                    maxSoFar = v;
                }
            }
        }


        Console.WriteLine(worstLoss);
    }
}
