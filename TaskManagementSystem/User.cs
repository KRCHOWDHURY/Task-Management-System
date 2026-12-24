namespace TaskManagementSystem
{
    // The signed-in user. The password is never kept here.
    public class User
    {
        public int UserId { get; private set; }
        public string Username { get; private set; }

        public User(int userId, string username)
        {
            UserId = userId;
            Username = username;
        }
    }
}
