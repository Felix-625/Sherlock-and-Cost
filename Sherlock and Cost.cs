using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Text;
using System;

class Result
{

    /*
     * Complete the 'cost' function below.
     *
     * The function is expected to return an INTEGER.
     * The function accepts INTEGER_ARRAY B as parameter.
     */

    public static int cost(List<int> B)
    {
        int n = B.Count;
    if (n <= 1) return 0;
    
    // dp[i][0] - max cost up to i when we choose A[i] = 1
    // dp[i][1] - max cost up to i when we choose A[i] = B[i]
    int[,] dp = new int[n, 2];
    
    for (int i = 1; i < n; i++)
    {
        // If current element is 1 and previous was 1
        dp[i, 0] = Math.Max(dp[i - 1, 0] + Math.Abs(1 - 1), 
                            dp[i - 1, 1] + Math.Abs(1 - B[i - 1]));
        
        // If current element is B[i] and previous was 1
        dp[i, 1] = Math.Max(dp[i - 1, 0] + Math.Abs(B[i] - 1), 
                            dp[i - 1, 1] + Math.Abs(B[i] - B[i - 1]));
    }
    
    return Math.Max(dp[n - 1, 0], dp[n - 1, 1]);
    }

}

class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        int t = Convert.ToInt32(Console.ReadLine().Trim());

        for (int tItr = 0; tItr < t; tItr++)
        {
            int n = Convert.ToInt32(Console.ReadLine().Trim());

            List<int> B = Console.ReadLine().TrimEnd().Split(' ').ToList().Select(BTemp => Convert.ToInt32(BTemp)).ToList();

            int result = Result.cost(B);

            textWriter.WriteLine(result);
        }

        textWriter.Flush();
        textWriter.Close();
    }
}
