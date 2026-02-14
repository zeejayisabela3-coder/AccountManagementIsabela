namespace AccountManagementIsabela
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Account Management System");

            string username = "zeejay";
            string password = "pogiko21";

            Console.WriteLine("Enter Username: ");
            string usernameinput = Console.ReadLine();
            Console.WriteLine("Enter Password: ");
            string passwordinput = Console.ReadLine();

            if (usernameinput == username && passwordinput == password)
            {
                Console.WriteLine("Log in Successfull!");
            }
            else
            {
                Console.WriteLine("incorrect username or password");

            }
        }
    }
}
