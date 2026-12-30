namespace LoginEvents
{
    public class LoginEventArgs : EventArgs
    {
        public LoginEventArgs(string login, string password)
        {
            Login = login;
            Password = password;
        }
        public string Login { get; }
        public string Password { get; }
    }
}