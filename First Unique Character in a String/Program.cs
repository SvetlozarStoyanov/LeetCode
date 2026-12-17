namespace First_Unique_Character_in_a_String
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }

        public static int FirstUniqChar(string s)
        {
            var checkedChars = new HashSet<char>();

            for (int i = 0; i < s.Length; i++)
            {
                if (checkedChars.Add(s[i]))
                {
                    var substring = s.Substring(i + 1);
                    if (substring.IndexOf(s[i]) == -1)
                    {
                        return i;
                    }
                }
            }

            return -1;
        }
    }
}
