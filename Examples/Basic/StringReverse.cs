using System;
using System.Linq;

namespace CSharpInterviewExamples.Basic
{
    /// <summary>
    /// String manipulation examples commonly asked in interviews
    /// </summary>
    public static class StringReverse
    {
        /// <summary>
        /// Reverses a string using manual character swapping
        /// Time Complexity: O(n)
        /// Space Complexity: O(n)
        /// </summary>
        /// <param name="input">The string to reverse</param>
        /// <returns>The reversed string</returns>
        public static string ReverseString(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;
            
            char[] chars = input.ToCharArray();
            int left = 0;
            int right = chars.Length - 1;
            
            while (left < right)
            {
                char temp = chars[left];
                chars[left] = chars[right];
                chars[right] = temp;
                left++;
                right--;
            }
            
            return new string(chars);
        }

        /// <summary>
        /// Reverses a string using LINQ
        /// Time Complexity: O(n)
        /// Space Complexity: O(n)
        /// </summary>
        /// <param name="input">The string to reverse</param>
        /// <returns>The reversed string</returns>
        public static string ReverseStringLinq(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;
                
            return new string(input.Reverse().ToArray());
        }

        /// <summary>
        /// Reverses words in a sentence while keeping word order
        /// Example: "Hello World" -> "olleH dlroW"
        /// </summary>
        /// <param name="sentence">The sentence to process</param>
        /// <returns>Sentence with reversed words</returns>
        public static string ReverseWords(string sentence)
        {
            if (string.IsNullOrEmpty(sentence))
                return sentence;

            string[] words = sentence.Split(' ');
            for (int i = 0; i < words.Length; i++)
            {
                words[i] = ReverseString(words[i]);
            }
            
            return string.Join(" ", words);
        }

        /// <summary>
        /// Reverses the order of words in a sentence
        /// Example: "Hello World" -> "World Hello"
        /// </summary>
        /// <param name="sentence">The sentence to process</param>
        /// <returns>Sentence with reversed word order</returns>
        public static string ReverseWordOrder(string sentence)
        {
            if (string.IsNullOrEmpty(sentence))
                return sentence;

            string[] words = sentence.Split(' ');
            Array.Reverse(words);
            return string.Join(" ", words);
        }

        /// <summary>
        /// Demo method to test all string reverse functions
        /// </summary>
        public static void Demo()
        {
            Console.WriteLine("=== String Reverse Examples ===");
            
            string testString = "Hello World";
            Console.WriteLine($"Original: {testString}");
            Console.WriteLine($"Reversed: {ReverseString(testString)}");
            Console.WriteLine($"Reversed (LINQ): {ReverseStringLinq(testString)}");
            Console.WriteLine($"Words Reversed: {ReverseWords(testString)}");
            Console.WriteLine($"Word Order Reversed: {ReverseWordOrder(testString)}");
            
            Console.WriteLine();
            
            // Test with palindrome
            string palindrome = "racecar";
            Console.WriteLine($"Palindrome '{palindrome}' reversed: {ReverseString(palindrome)}");
            
            // Test with empty string
            Console.WriteLine($"Empty string reversed: '{ReverseString("")}'");
            
            // Test with single character
            Console.WriteLine($"Single char 'A' reversed: '{ReverseString("A")}'");
        }
    }
} 