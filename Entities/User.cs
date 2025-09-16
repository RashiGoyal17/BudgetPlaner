namespace BudgetPlaner.Entities
{
    public class User
    {
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;  // In prod, use proper hashing (e.g., BCrypt)
        public string Role { get; set; } = "User";  // "User" or "Admin"
    }
}
