namespace Guess_Number_Higher_or_Lower
{
    internal class Program
    {
        private static int staticIntValueFromApi = 0;
        static void Main(string[] args)
        {
            staticIntValueFromApi = 6;
            Console.WriteLine(GuessNumber(10));
            staticIntValueFromApi = 1;
            Console.WriteLine(GuessNumber(1));
            staticIntValueFromApi = 1;
            Console.WriteLine(GuessNumber(2));
            staticIntValueFromApi = 2;
            Console.WriteLine(GuessNumber(2));
        }

        public static int GuessNumber(int n)
        {
            if (n == 1)
            {
                return 1;
            }

            var min = 1l;
            var max = (long)n;

            while (true)
            {
                var guessNumber = (long)(max + min) / 2;
                var guessResult = guess((int)guessNumber);
                if (guessResult == -1)
                {
                    max = guessNumber - 1;
                }
                else if (guessResult == 1)
                {
                    min = guessNumber + 1;
                }
                else
                {
                    return (int)guessNumber;
                }
            }
        }

        private static int guess(int number)
        {
            return number > staticIntValueFromApi ? -1 :
                   number < staticIntValueFromApi ? 1 :
                   0;
        }
    }
}
