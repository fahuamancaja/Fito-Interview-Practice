using System;
using System.Linq;

namespace CSharpInterviewExamples.Basic
{
    /// <summary>
    /// Palindrome checking examples
    /// Problem: Determine if a string is a palindrome (reads the same forwards and backwards)
    /// </summary>
    public static class Palindrome
    {
        /// <summary>
        /// Checks if a string is a palindrome (case-insensitive, ignores non-alphanumeric)
        /// Time Complexity: O(n)
        /// Space Complexity: O(n)
        /// </summary>
        /// <param name="input">The string to check</param>
        /// <returns>True if palindrome, false otherwise</returns>
        public static bool IsPalindrome(string input)
        {
            if (string.IsNullOrEmpty(input))
                return true;
            
            // Clean the string: remove non-alphanumeric characters and convert to lowercase
            string cleaned = new string(input.Where(char.IsLetterOrDigit).ToArray()).ToLower();
            
            int left = 0;
            int right = cleaned.Length - 1;
            
            while (left < right)
            {
                if (cleaned[left] != cleaned[right])
                    return false;
                left++;
                right--;
            }
            
            return true;
        }

        /// <summary>
        /// Checks if a string is a palindrome using recursion
        /// Time Complexity: O(n)
        /// Space Complexity: O(n) due to recursion stack
        /// </summary>
        /// <param name="input">The string to check</param>
        /// <returns>True if palindrome, false otherwise</returns>
        public static bool IsPalindromeRecursive(string input)
        {
            if (string.IsNullOrEmpty(input))
                return true;
            
            string cleaned = new string(input.Where(char.IsLetterOrDigit).ToArray()).ToLower();
            return IsPalindromeRecursiveHelper(cleaned, 0, cleaned.Length - 1);
        }

        private static bool IsPalindromeRecursiveHelper(string str, int left, int right)
        {
            if (left >= right)
                return true;
            
            if (str[left] != str[right])
                return false;
            
            return IsPalindromeRecursiveHelper(str, left + 1, right - 1);
        }

        /// <summary>
        /// Checks if a string is a palindrome using LINQ
        /// Time Complexity: O(n)
        /// Space Complexity: O(n)
        /// </summary>
        /// <param name="input">The string to check</param>
        /// <returns>True if palindrome, false otherwise</returns>
        public static bool IsPalindromeLinq(string input)
        {
            if (string.IsNullOrEmpty(input))
                return true;
            
            string cleaned = new string(input.Where(char.IsLetterOrDigit).ToArray()).ToLower();
            return cleaned.SequenceEqual(cleaned.Reverse());
        }

        /// <summary>
        /// Finds the longest palindromic substring in a string
        /// Time Complexity: O(n²)
        /// Space Complexity: O(1)
        /// </summary>
        /// <param name="s">The input string</param>
        /// <returns>The longest palindromic substring</returns>
        public static string LongestPalindrome(string s)
        {
            if (string.IsNullOrEmpty(s) || s.Length < 2)
                return s;

            int start = 0;
            int maxLength = 1;

            for (int i = 0; i < s.Length; i++)
            {
                // Check for odd length palindromes
                int len1 = ExpandAroundCenter(s, i, i);
                
                // Check for even length palindromes
                int len2 = ExpandAroundCenter(s, i, i + 1);
                
                int maxLen = Math.Max(len1, len2);
                
                if (maxLen > maxLength)
                {
                    start = i - (maxLen - 1) / 2;
                    maxLength = maxLen;
                }
            }

            return s.Substring(start, maxLength);
        }

        private static int ExpandAroundCenter(string s, int left, int right)
        {
            while (left >= 0 && right < s.Length && s[left] == s[right])
            {
                left--;
                right++;
            }
            
            return right - left - 1;
        }

        /// <summary>
        /// Checks if a number is a palindrome
        /// </summary>
        /// <param name="num">The number to check</param>
        /// <returns>True if palindrome, false otherwise</returns>
        public static bool IsNumberPalindrome(int num)
        {
            if (num < 0)
                return false;
            
            int original = num;
            int reversed = 0;
            
            while (num > 0)
            {
                int digit = num % 10;
                reversed = reversed * 10 + digit;
                num /= 10;
            }
            
            return original == reversed;
        }

        /// <summary>
        /// Demo method to test all palindrome functions
        /// </summary>
        public static void Demo()
        {
            Console.WriteLine("=== Palindrome Examples ===");
            
            // Test cases
            string[] testCases = {
                "racecar",
                "A man a plan a canal Panama",
                "race a car",
                "Was it a car or a cat I saw?",
                "hello",
                "",
                "a",
                "aa",
                "ab"
            };
            
            foreach (string test in testCases)
            {
                bool isPal = IsPalindrome(test);
                bool isPalRec = IsPalindromeRecursive(test);
                bool isPalLinq = IsPalindromeLinq(test);
                
                Console.WriteLine($"'{test}' -> Palindrome: {isPal} (Rec: {isPalRec}, Linq: {isPalLinq})");
            }
            
            Console.WriteLine();
            
            // Test longest palindrome
            string testString = "babad";
            string longest = LongestPalindrome(testString);
            Console.WriteLine($"Longest palindrome in '{testString}': '{longest}'");
            
            // Test number palindrome
            int[] numbers = { 121, 12321, 12345, 123321, -121 };
            foreach (int num in numbers)
            {
                Console.WriteLine($"{num} is palindrome: {IsNumberPalindrome(num)}");
            }
        }
    }
} 