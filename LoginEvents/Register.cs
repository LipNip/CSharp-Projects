namespace LoginEvents
{
    public class Register
    {
        private List<User> users = new List<User>();

        public void AddUser(User user)
        {
            users.Add(user);
        }

        public void Authenticate(object? sender, LoginEventArgs e)
        {
            bool isValid = false;
            foreach (User user in users)
            {
                if(user.Login == e.Login && user.Password == e.Password)
                {
                    isValid = true;
                }
            }

            if (isValid)
            {
                Console.WriteLine("Welcome to the website!");
            }
            else
            {
                Console.WriteLine("Incorrect login or password");
            }
        }
    }
}