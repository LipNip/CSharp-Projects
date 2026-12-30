namespace LoginEvents
{
    public class User
    {
        public User(string login, string password)
        {
            Login = login;
            Password = password;
        }

        public string Login { get; set; }
        public string Password { get; set; }

        public event EventHandler<LoginEventArgs>? LoginEvent;

        public void TryLogin()
        {
            LoginEvent?.Invoke(this, new LoginEventArgs(Login, Password));
        }
    }
}
