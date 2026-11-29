using System;
using System.Collections.Generic;
using System.Text;

namespace CodeFundamentals;

public class HashMapSolutions
{
    public static Dictionary<int, int> CountNumberOfEachelement(int[] input)
    {
        var freq = new Dictionary<int, int>();

        foreach(int n in input)
        {
            //if n is not in the dictionary freq, then add it as a new element
            if (!freq.ContainsKey(n))
            {
                freq[n] = 0;
            }

            //if n is already in the dictionary the add to its count
            freq[n]++;
        }

        return freq;
    }

    public static int[] TwoSum_UsingDict(int[] input, int target)
    {
        int[] solution = new int[2];
        var seen = new Dictionary<int, int>();

        for (int i = 0; i < input.Length; i++)
        {
            int diff = target - input[i];

            if (seen.ContainsKey(diff))
            {
                solution[0] = seen[diff];
                solution[1] = i;
                return solution;
            }

            seen[input[i]] = i;
        }


        return solution;
    }

    public static bool CheckDuplicate(int[] nums)
    {
        var seen = new HashSet<int>();

        foreach (int num in nums)
        {
            if (seen.Contains(num))
            {
                return true;
            }

            seen.Add(num);
        }

        return false;
    }


    public static IList<IList<string>> GroupAnag(string[] strs)
    {
        var groups = new Dictionary<string, List<string>>();

        foreach (string word in strs)
        {
            //convert word to character array
            char[] chars = word.ToCharArray();
            
            //sort array in order
            //create a string key using this char array
            //this creates a key for each word/anagram
            Array.Sort(chars);
            string key = new string(chars);

            //if the key is not yet in the dict, then add it and create a new List entry for it
            if (!groups.ContainsKey(key))
            {
                groups[key] = new List<string>();
            }
            
            //if key already present, then add the word as a value
            groups[key].Add(word);
        }

        return new List<IList<string>>(groups.Values);
    }

    /// <summary>
    /// Given a list of words, group together the words that are anagrams of each other.
    /// For example words = ["eat", "tea", "tan", "nat"] -> [["eat","tea"], ["tan, "nat"]]
    /// </summary>
    /// <param name="inputString"></param>
    /// <returns></returns>
    public static Dictionary<string, List<string>> GroupDictionary(string[] wordArray)
    {
        var groups = new Dictionary<string, List<string>>();

        foreach (string word in wordArray)
        {
            char[] chars = word.ToCharArray();

            //You sort it so that the char array is in an identical order to the already stored array.
            //This means if the array is already in the dictionary, then it will be found.
            Array.Sort(chars);

            //turn it back to a string so it can be used as the key for that array.
            string key = new string(chars);

            //If the dictionary does not contain the key, then add the key to the dictionary
            if (!groups.ContainsKey(key))
            {
                groups[key] = new List<string>();
            }

            //add the word to it's matching key so "tea" will be added under "aet" -> { "aet", ["tea"]} ,etc.
            groups[key].Add(word);
        }

        return groups;
    }


    public static bool CheckContainsDup(int[] nums)
    {
        var seen = new HashSet<int>();

        foreach (int num in nums)
        {
            if (seen.Contains(num))
            {
                return true;
            }

            seen.Add(num);
        }

        return false;
    }

    public static bool ReturnTrueIfAnag(string word1, string word2)
    {
        string[] wordArray = {word1, word2};

        var dict = new Dictionary<string, List<string>>();

        foreach (string word in wordArray)
        {
            char[] chars = word.ToCharArray();
            Array.Sort(chars);

            //change back to string to be used as a key
            string key = new string(chars);

            if (!dict.ContainsKey(key))
            {
                dict[key] = new List<string>();
            }
        }

        return false;
    }

    public static int ReturnIndexOfFirstUniqueChar(string word)
    {
        //first pass is to find the frequency of each
        var freq = new Dictionary<char,int>();

        foreach(char c in word)
        {
            if(!freq.ContainsKey(c))
            {
                freq[c] = 1;
            }
            else
            {
                freq[c]++;
            }
        }

        for (int i = 0; i < word.Length - 1; i++)
        {
            if (freq[word[i]] == 1)
            {
                return i;
            }
        }

        return -1;
    }
}