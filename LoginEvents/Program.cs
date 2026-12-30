namespace LoginEvents
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Register register = new Register();

            User user1 = new User("John", "pass123");
            User user2 = new User("Ann", "qwerty");
            User user3 = new User("Tim", "qqqqq1234567890");

            register.AddUser(user1);
            register.AddUser(user2);
            register.AddUser(new User("Tim", "qqqqq123"));

            user1.LoginEvent += register.Authenticate;
            user2.LoginEvent += register.Authenticate;
            user3.LoginEvent += register.Authenticate;

            user1.TryLogin();
            user2.TryLogin();
            user3.TryLogin();
        }
    }
}