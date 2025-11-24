using System;
using System.Collections.Generic;
using System.Text;

namespace LeetCode_Everyday.BinarySearch
{
    public class MediumType
    {
        #region 33 Search in Rotated Sorted Array
        public static int Search(int[] nums, int target)
        {
            int l = 0;
            int r = nums.Length - 1;

            while (l <= r)
            {
                int mid = l + (r - l) / 2;

                if (nums[mid] == target) return mid;

                // Check if left half is sorted
                if (nums[l] <= nums[mid])
                {
                    // Target is in the sorted left half
                    if (target >= nums[l] && target < nums[mid])
                    {
                        r = mid - 1;
                    }
                    else
                    {
                        l = mid + 1;
                    }
                }
                // Right half is sorted
                else
                {
                    // Target is in the sorted right half
                    if (target > nums[mid] && target <= nums[r])
                    {
                        l = mid + 1;
                    }
                    else
                    {
                        r = mid - 1;
                    }
                }
            }

            return -1;
        }
        #endregion

        #region 153 Find Minimum in Rotated Sorted Array
        public static int FindMin(int[] nums)
        {
            int l = 0;
            int r = nums.Length - 1;
            int result = nums[l];
            while (l <= r)
            {
                if (nums[l] < nums[r])
                {
                    result = Math.Min(result, nums[l]);
                    break;
                }
                int middle = l + (r - l) / 2;
                result = Math.Min(result, nums[middle]);
                if (nums[l] <= nums[middle])
                {
                    l = middle + 1;
                }
                else
                {
                    r = middle - 1;
                }
            }
            return result;
        }
        #endregion

        #region 875 Koko Eating Bananas
        public static int MinEatingSpeed(int[] piles, int h)
        {
            int left = 1;
            int right = piles.Max();
            int answer = right;
            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                int hours = 0;
                foreach (var pile in piles)
                {
                    hours += (pile + mid - 1) / mid;

                }
                if (hours <= h)
                {
                    answer = mid;
                    right = mid - 1;
                }
                else
                {
                    left = mid + 1;
                }
            }
            return answer;
        }
        #endregion

        #region 74 - Search a 2D Matrix
        public static bool SearchMatrix(int[][] matrix, int target)
        {
            bool result = false;
            for (int row = 0; row < matrix.Length; row++)
            {
                if (matrix[row][matrix[row].Length - 1] < target) continue;
                int left = 0;
                int right = matrix[row].Length - 1;
                while (left <= right)
                {
                    int mid = left + (right - left) / 2;
                    if (matrix[row][mid] == target) return true;
                    else if (matrix[row][mid] < target) left = mid + 1;
                    else right = mid - 1;
                }
            }
            return result;
        }
        #endregion
    }
    #region 981 - Time Based Key-Value Store

    public class TimeMap
    {

        public Dictionary<string, List<(string, int)>> dic;

        public TimeMap()
        {
            dic = [];
        }

        public void Set(string key, string value, int timestamp)
        {
            if (!dic.TryGetValue(key, out List<(string, int)>? value1))
            {
                value1 = [];
                dic[key] = value1;
            }

            value1.Add((value, timestamp));
        }

        public string Get(string key, int timestamp)
        {
            if (!dic.TryGetValue(key, out List<(string, int)>? list) || dic.Count == 0) return "";
            int left = 0;
            int right = list.Count - 1;
            string result = "";
            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                if (list[mid].Item2 == timestamp) return list[mid].Item1;
                if (list[mid].Item2 < timestamp)
                {
                    result = list[mid].Item1;
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
                }
            }
            return result;
        }
    }
    #endregion
}
