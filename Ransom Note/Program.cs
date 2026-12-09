namespace Ransom_Note
{
    internal class Program
    {
        static void Main(string[] args)
        {

        }

        public static bool CanConstruct(string ransomNote, string magazine)
        {
            var dictionary = new Dictionary<char, int>();

            foreach (var letter in magazine)
            {
                if (!dictionary.ContainsKey(letter))
                {
                    dictionary.Add(letter, 0);
                }

                dictionary[letter]++;
            }

            foreach (var letter in ransomNote)
            {
                if (!dictionary.ContainsKey(letter))
                {
                    return false;
                }
                dictionary[letter]--;
                if (dictionary[letter] == 0)
                {
                    dictionary.Remove(letter);
                }
            }

            return true;
        }
    }
}
