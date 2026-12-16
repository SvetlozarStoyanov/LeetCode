namespace Is_Subsequence
{
    internal class Program
    {
        static void Main(string[] args)
        {

        }

        public static bool IsSubsequence(string s, string t)
        {
            var tIndex = 0;

            foreach (var character in s)
            {
                var foundChar = false;
                while (tIndex < t.Length)
                {
                    if (t[tIndex++] == character)
                    {
                        foundChar = true;
                        break;
                    }
                }
                if (!foundChar)
                {
                    return false;                    
                }
            }

            return true;
        }
    }
}
