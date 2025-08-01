using System;
using System.Linq;
using System.Collections.Generic; // Added for List and HashSet

namespace CSharpInterviewExamples.Basic
{
    /// <summary>
    /// Find missing number in array examples
    /// Problem: Given an array containing n distinct numbers taken from 0 to n, find the missing number
    /// </summary>
    public static class MissingNumber
    {
        /// <summary>
        /// Finds missing number using sum formula
        /// Time Complexity: O(n)
        /// Space Complexity: O(1)
        /// </summary>
        /// <param name="nums">Array of numbers from 0 to n with one missing</param>
        /// <returns>The missing number</returns>
        public static int FindMissingNumber(int[] nums)
        {
            if (nums == null || nums.Length == 0)
                throw new ArgumentException("Array cannot be null or empty");

            int n = nums.Length;
            // Sum of first n natural numbers: n * (n + 1) / 2
            int expectedSum = n * (n + 1) / 2;
            int actualSum = nums.Sum();
            
            return expectedSum - actualSum;
        }

        /// <summary>
        /// Finds missing number using XOR operation
        /// Time Complexity: O(n)
        /// Space Complexity: O(1)
        /// More efficient for large numbers as it avoids overflow
        /// </summary>
        /// <param name="nums">Array of numbers from 0 to n with one missing</param>
        /// <returns>The missing number</returns>
        public static int FindMissingNumberXOR(int[] nums)
        {
            if (nums == null || nums.Length == 0)
                throw new ArgumentException("Array cannot be null or empty");

            int result = nums.Length; // Start with n
            
            for (int i = 0; i < nums.Length; i++)
            {
                result ^= i ^ nums[i];
            }
            
            return result;
        }

        /// <summary>
        /// Finds missing number using sorting approach (less efficient)
        /// Time Complexity: O(n log n)
        /// Space Complexity: O(1)
        /// </summary>
        /// <param name="nums">Array of numbers from 0 to n with one missing</param>
        /// <returns>The missing number</returns>
        public static int FindMissingNumberSort(int[] nums)
        {
            if (nums == null || nums.Length == 0)
                throw new ArgumentException("Array cannot be null or empty");

            Array.Sort(nums);
            
            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[i] != i)
                    return i;
            }
            
            return nums.Length; // If all numbers are present, missing is n
        }

        /// <summary>
        /// Finds multiple missing numbers in an array
        /// </summary>
        /// <param name="nums">Array of numbers</param>
        /// <returns>List of missing numbers</returns>
        public static List<int> FindMultipleMissingNumbers(int[] nums)
        {
            if (nums == null || nums.Length == 0)
                return new List<int>();

            var missing = new List<int>();
            var present = new HashSet<int>(nums);
            
            for (int i = 0; i <= nums.Length; i++)
            {
                if (!present.Contains(i))
                {
                    missing.Add(i);
                }
            }
            
            return missing;
        }

        /// <summary>
        /// Demo method to test all missing number functions
        /// </summary>
        public static void Demo()
        {
            Console.WriteLine("=== Missing Number Examples ===");
            
            // Test case 1: Missing 5
            int[] nums1 = { 0, 1, 2, 3, 4, 6, 7, 8, 9 };
            Console.WriteLine($"Array: [{string.Join(", ", nums1)}]");
            Console.WriteLine($"Missing (Sum): {FindMissingNumber(nums1)}");
            Console.WriteLine($"Missing (XOR): {FindMissingNumberXOR(nums1)}");
            Console.WriteLine($"Missing (Sort): {FindMissingNumberSort(nums1)}");
            
            Console.WriteLine();
            
            // Test case 2: Missing 0
            int[] nums2 = { 1, 2, 3, 4, 5 };
            Console.WriteLine($"Array: [{string.Join(", ", nums2)}]");
            Console.WriteLine($"Missing (Sum): {FindMissingNumber(nums2)}");
            Console.WriteLine($"Missing (XOR): {FindMissingNumberXOR(nums2)}");
            
            Console.WriteLine();
            
            // Test case 3: Multiple missing numbers
            int[] nums3 = { 0, 2, 4, 6, 8 };
            Console.WriteLine($"Array: [{string.Join(", ", nums3)}]");
            var missing = FindMultipleMissingNumbers(nums3);
            Console.WriteLine($"Multiple missing: [{string.Join(", ", missing)}]");
            
            Console.WriteLine();
            
            // Test edge cases
            try
            {
                FindMissingNumber(null);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Null array test: {ex.Message}");
            }
            
            try
            {
                FindMissingNumber(new int[0]);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Empty array test: {ex.Message}");
            }
        }
    }
} 