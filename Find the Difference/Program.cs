namespace Find_the_Difference
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(FindTheDifference("", "y"));
            Console.WriteLine(FindTheDifference("abcd", "abcde"));
        }

        public static char FindTheDifference(string s, string t)
        {
            var dictionaryForS = new Dictionary<char, int>();

            foreach (var character in s)
            {
                if (!dictionaryForS.ContainsKey(character))
                {
                    dictionaryForS.Add(character, 0);
                }
                dictionaryForS[character]++;
            }

            foreach (var character in t)
            {
                if (dictionaryForS.ContainsKey(character))
                {
                    dictionaryForS[character]--;
                    if (dictionaryForS[character] == 0)
                    {
                        dictionaryForS.Remove(character);
                    }
                }
                else
                {
                    return character;
                }
            }

            return dictionaryForS.First().Key;
        }
    }
}
