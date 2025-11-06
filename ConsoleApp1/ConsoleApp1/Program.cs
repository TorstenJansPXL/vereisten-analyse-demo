namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const string user = "Admin",password = "password";
            int tries = 0;

            while (tries < 3) {
                Console.Write("Voer je naam in: ");
                string InputName = Console.ReadLine();
                Console.Write("Voer je passwoord in: ");
                string InputPassword = Console.ReadLine();
                if (user == InputName && password == InputPassword)
                {
                    Console.WriteLine($"Welkom {user}!");
                    return;
                }
                tries++;
                Console.WriteLine($"Foutieve login.\n{3 - tries} pogingen over.");
            }
        }
    }
}
