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
    }
}
