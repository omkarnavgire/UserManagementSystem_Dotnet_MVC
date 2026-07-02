namespace UserMangementSystem.Services
{
    public class PasswordService
    {
        public string GeneratePassword()
        {
            Random random = new Random();

            string upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string lower = "abcdefghijklmnopqrstuvwxyz";
            string numbers = "0123456789";
            string special = "@#$%&*";

            string all = upper + lower + numbers + special;

            string password = "";

            password += upper[random.Next(upper.Length)];
            password += lower[random.Next(lower.Length)];
            password += numbers[random.Next(numbers.Length)];
            password += special[random.Next(special.Length)];

            for (int i = 0; i < 4; i++)
            {
                password += all[random.Next(all.Length)];
            }

            return new string(password.OrderBy(x => random.Next()).ToArray());
        }
    }
}