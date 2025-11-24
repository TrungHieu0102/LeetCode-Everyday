using System;
using System.Collections.Generic;
using System.Text;

namespace LeetCode_Everyday.BinarySearch
{
    public class EasyType
    {
        #region 704 - Binary Search

        public static int Search(int[] nums, int target)
        {
            int left = 0;
            int right = nums.Length - 1;
            while (left < right)
            {
                int mid = left + (right - left) / 2;
                if (nums[mid] == target) return mid;
                if (nums[mid] > target)
                {
                    right = mid;
                }
                if (nums[mid] > target) left = mid;
            }
            return 0;
        }
        #endregion

    }
   
}
