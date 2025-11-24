using System;
using System.Collections.Generic;
using System.Text;

namespace LeetCode_Everyday.SlidingWindow
{
    public class MediumType
    {

        #region LeetCode 3 -  Longest Substring Without Repeating Characters
        public static int LengthOfLongestSubstring(string s)
        {

            HashSet<char> set = new HashSet<char>();
            int l = 0, r = 0, max = 0;
            while (r < s.Length)
            {
                while (set.Contains(s[r]))
                {
                    set.Remove(s[l]);
                    l++;
                }
                set.Add(s[r]);
                max = Math.Max(max, r - l + 1);
                r++;
            }
            return max;
        }
        #endregion

        #region 424 - Longest Repeating Character Replacement
        public static int CharacterReplacement(string s, int k)
        {

            int[] count = new int[26];
            int left = 0;
            int maxCount = 0;
            int maxLength = 0;

            for (int right = 0; right < s.Length; right++)
            {
                count[s[right] - 'A']++;

                maxCount = Math.Max(maxCount, count[s[right] - 'A']);

                while (right - left + 1 - maxCount > k)
                {
                    count[s[left] - 'A']--;
                    left++;
                }

                maxLength = Math.Max(maxLength, right - left + 1);
            }

            return maxLength;

        }
        #endregion
        #region 567 - Permutation in String
        public bool CheckInclusion(string s1, string s2)
        {
            if (s1.Length > s2.Length) return false;
            var dicS1 = new Dictionary<char, int>();
            foreach (var c in s1)
            {
                if (!dicS1.ContainsKey(c)) dicS1[c] = 0;
                dicS1[c]++;
            }
            int l = 0;
            int r = s1.Length - 1;
            Dictionary<char, int> dicS2 = new Dictionary<char, int>();
            for (int i = 0; i < r + 1; i++)
            {
                if (!dicS2.ContainsKey(s2[i])) dicS2[s2[i]] = 0;
                dicS2[s2[i]]++;
            }
            while (r < s2.Length)
            {
                if (IsDicEqual(dicS1, dicS2)) return true;
                if (dicS2[s2[l]] == 1)
                {
                    dicS2.Remove(s2[l]);
                }
                else
                {
                    dicS2[s2[l]]--;
                }
                r++;
                if (r == s2.Length) return false;
                if (!dicS2.ContainsKey(s2[r])) dicS2[s2[r]] = 0;
                dicS2[s2[r]]++;
                l++;

            }
            return false;
        }
        bool IsDicEqual(Dictionary<char, int> d1, Dictionary<char, int> d2)
        {
            if (d1.Count != d2.Count)
                return false;
            foreach (var kv in d1)
            {
                if (!d2.ContainsKey(kv.Key) || d2[kv.Key] != kv.Value)
                    return false;
            }
            return true;
        }

        #endregion

    }
}
