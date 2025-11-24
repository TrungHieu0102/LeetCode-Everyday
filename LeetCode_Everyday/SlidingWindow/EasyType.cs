using System;
using System.Collections.Generic;
using System.Text;

namespace LeetCode_Everyday.SlidingWindow
{
    public class EasyType
    {
        #region Best Time to Buy and Sell Stock

        public static int MaxProfit(int[] prices)
        {
            int left = 0;
            int right = 1;
            int maxProfit = 0;
            while (right < prices.Length)
            {
                if (prices[left] < prices[right])
                {
                    int profit = prices[right] - prices[left];
                    maxProfit = Math.Max(maxProfit, profit);
                }
                else
                {
                    left = right;
                }
                right++;
            }
            return maxProfit;
        }
        #endregion

       
    }
}
