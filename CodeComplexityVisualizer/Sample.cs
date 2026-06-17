using System;
using System.Collections.Generic;

public class SampleProblems
{
    // 1. Two Sum
    public int[] TwoSum(int[] nums, int target)
    {
        Dictionary<int, int> map = new Dictionary<int, int>();

        for (int i = 0; i < nums.Length; i++)
        {
            int diff = target - nums[i];
            if (map.ContainsKey(diff))
                return new int[] { map[diff], i };

            map[nums[i]] = i;
        }

        return Array.Empty<int>();
    }

    // 2. Contains Duplicate
    public bool ContainsDuplicate(int[] nums)
    {
        HashSet<int> set = new HashSet<int>();

        foreach (var n in nums)
        {
            if (set.Contains(n))
                return true;

            set.Add(n);
        }

        return false;
    }

    // 3. Reverse String
    public void ReverseString(char[] s)
    {
        int left = 0, right = s.Length - 1;

        while (left < right)
        {
            char temp = s[left];
            s[left] = s[right];
            s[right] = temp;

            left++;
            right--;
        }
    }

    // 4. Valid Palindrome
    public bool IsPalindrome(string s)
    {
        int left = 0, right = s.Length - 1;

        while (left < right)
        {
            while (left < right && !char.IsLetterOrDigit(s[left])) left++;
            while (left < right && !char.IsLetterOrDigit(s[right])) right--;

            if (char.ToLower(s[left]) != char.ToLower(s[right]))
                return false;

            left++;
            right--;
        }

        return true;
    }

    // 5. Valid Anagram
    public bool IsAnagram(string s, string t)
    {
        if (s.Length != t.Length)
            return false;

        int[] freq = new int[26];

        foreach (var c in s)
            freq[c - 'a']++;

        foreach (var c in t)
        {
            freq[c - 'a']--;
            if (freq[c - 'a'] < 0)
                return false;
        }

        return true;
    }

    // 6. Linked List Cycle
    public class ListNode
    {
        public int val;
        public ListNode next;
        public ListNode(int v) { val = v; }
    }

    public bool HasCycle(ListNode head)
    {
        if (head == null) return false;

        ListNode slow = head;
        ListNode fast = head;

        while (fast != null && fast.next != null)
        {
            slow = slow.next;
            fast = fast.next.next;

            if (slow == fast)
                return true;
        }

        return false;
    }

    // 7. Reverse Linked List
    public ListNode ReverseList(ListNode head)
    {
        ListNode prev = null;
        ListNode curr = head;

        while (curr != null)
        {
            ListNode nextTemp = curr.next;
            curr.next = prev;
            prev = curr;
            curr = nextTemp;
        }

        return prev;
    }

    // 8. Maximum Subarray
    public int MaxSubArray(int[] nums)
    {
        int maxSum = nums[0];
        int current = nums[0];

        for (int i = 1; i < nums.Length; i++)
        {
            current = Math.Max(nums[i], current + nums[i]);
            maxSum = Math.Max(maxSum, current);
        }

        return maxSum;
    }

    // 9. Buy/Sell Stock
    public int MaxProfit(int[] prices)
    {
        int minPrice = int.MaxValue;
        int maxProfit = 0;

        foreach (var p in prices)
        {
            if (p < minPrice)
                minPrice = p;
            else
                maxProfit = Math.Max(maxProfit, p - minPrice);
        }

        return maxProfit;
    }
    // 10. Simple Switch Example
    public string GetDayName(int day)
    {
        switch (day)
        {
            case 1: return "Monday";
            case 2: return "Tuesday";
            case 3: return "Wednesday";
            case 4: return "Thursday";
            case 5: return "Friday";
            case 6: return "Saturday";
            case 7: return "Sunday";
            default: return "Invalid Day";
        }
    }

}
