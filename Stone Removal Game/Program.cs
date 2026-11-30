namespace Stone_Removal_Game
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(CanAliceWin(12));
            Console.WriteLine(CanAliceWin(1));
            Console.WriteLine(CanAliceWin(19));
        }

        public static bool CanAliceWin(int n)
        {
            var stonesToRemove = 10;
            var isAliceTurn = true;

            while (stonesToRemove <= n && n > 0)
            {
                isAliceTurn = !isAliceTurn;
                n -= stonesToRemove;
                stonesToRemove--;
            }

            return !isAliceTurn;
        }
    }
}
