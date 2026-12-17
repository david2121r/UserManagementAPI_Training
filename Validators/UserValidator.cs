namespace UserManagementAPI.Validators
{
    public class UserValidator
    {
        public bool IsValidName(string? name) {
            return !string.IsNullOrWhiteSpace(name) && name.Length >= 3 && name.Length <= 24;
        }

        public bool IsValidPassword(string? password) { 
            return !string.IsNullOrWhiteSpace(password) && password.Length >= 8 && password.Length <= 128;
        }

        public bool IsValidEmail(string? email)
        {
            return !string.IsNullOrWhiteSpace(email) && email.Contains("@") && email.Contains(".");
        }
    }
}
