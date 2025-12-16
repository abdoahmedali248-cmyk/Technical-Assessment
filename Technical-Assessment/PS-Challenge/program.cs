namespace PS_Challenge
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("the short word is :");
            Console.WriteLine(getShortestString());
        }
        static string getShortestString()
        {
            string[] names = { "Ali", "Mohamed", "Omar", "Abdo", "Youssef" };
            string shortword = names[0];

            for (int i = 0; i < names.Length; i++)
            {
                if (names[i].Length < shortword.Length)
                {
                    shortword = names[i];
                }

            }
            return shortword;
        }
    }
}