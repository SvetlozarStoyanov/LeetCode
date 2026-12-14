namespace Power_of_Four
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(IsPowerOfFour(88));
        }

        public static bool IsPowerOfFour(int n)
        {
            if (n < 1)
            {
                return false;
            }

            while (n > 1)
            {
                if (n % 4 != 0)
                {
                    return false;
                }
                n /= 4;
            }
            return true;
        }
    }
}
