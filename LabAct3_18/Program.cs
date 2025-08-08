using System;

class Activity18
{
    static void Main()
    {
        string[] passwords = new string[5];

        for (int i = 0; i < passwords.Length; i++)
        {
            Console.Write($"Enter password #{i + 1}: ");
            passwords[i] = Console.ReadLine();
        }

        foreach (string pwd in passwords)
        {
            bool hasUpper = false, hasDigit = false, hasSpecial = false;

            foreach (char c in pwd)
            {
                if (char.IsUpper(c)) hasUpper = true;
                else if (char.IsDigit(c)) hasDigit = true;
                else if (!char.IsLetterOrDigit(c)) hasSpecial = true;
            }

            if (pwd.Length >= 8 && hasUpper && hasDigit && hasSpecial)
                Console.WriteLine($"{pwd} → Strong");
            else if (pwd.Length >= 8)
                Console.WriteLine($"{pwd} → Weak");
            else
                Console.WriteLine($"{pwd} → Invalid");
        }
    }
}
