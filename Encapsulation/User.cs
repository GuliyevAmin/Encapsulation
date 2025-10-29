namespace Encapsulation
{
    internal class User
    {
        private static int _idCounter = 0;
        private int _id;
        private string _fullname;
        private string _email;
        private string _password;
        private int _age;
        public int Id
        {
            get { return _id; }

            private set { _id = value; }
        }
        public string FullName 
        {
            get
            {
                return _fullname;
            }
            set
            {
                while (string.IsNullOrWhiteSpace(value) || value.Length < 5)
                {
                    Console.WriteLine("Fullname en azi 5 simvoldan ibaret olmalidir, yeniden cehd edin:");
                    value = Console.ReadLine();
                }
                _fullname = value;
            }
        }
        public string Email
        {
            get { return _email; }
            set
            {
                while(string.IsNullOrWhiteSpace(value) || !value.Contains("@"))
                {
                    Console.WriteLine("Email duzgun formatda deyil, yeniden cehd edin:");
                    value = Console.ReadLine();
                }
                _email = value;
            }
        }
        public string Password
        {
            get { return _password; }
            set
            {
                if (!PasswordChecker(value))
                    Console.WriteLine("Password sertleri odenmedi");
                else
                    _password = value;
            }
        }
        public int Age
        {
            get { return _age; }
            set
            {
                while (value <= 0 || value > 65)
                {
                    Console.WriteLine("Yas uygun deyil, yeniden cehd edin:");
                    value = int.Parse(Console.ReadLine());
                }
                _age = value;
            }
        }
        public User(string email, string password)
        {
            Id = ++_idCounter;
            Email = email;
            Password = password;
        }
        public static bool PasswordChecker(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                return false;
            }
            bool length = password.Length >= 8;
            bool hasUpper = false;
            bool hasLower = false;
            bool hasDigit = false;
            foreach (char c in password)
            {
                if (char.IsUpper(c))
                    hasUpper = true;
                else if (char.IsLower(c))
                    hasLower = true;
                else if (char.IsDigit(c))
                    hasDigit = true;
            }
            return length && hasUpper && hasLower && hasDigit;
        }
        public void GetInfo()
        {
            Console.WriteLine($"ID: {Id}\n Fullname: {FullName}\n Email: {Email}\n Password: {Password}\n Age: {Age}");
        }
        public static void Menu(User[] users)
        {
            int choice;
            while (true)
            {
                Console.WriteLine($"===Menu===\n 1. Show All users\n 2. Get Info by ID\n 0. Quit");
                string input = Console.ReadLine();
                if (!int.TryParse(input, out choice))
                {
                    Console.WriteLine("Yanlis secim, yeniden cehd edin.");
                    continue;
                }
                switch (choice)
                {
                    case 1:
                        foreach (User user in users)
                        {
                            user.GetInfo();
                            Console.WriteLine("==================");
                        }
                        break;
                    case 2:
                        Console.WriteLine("ID daxil edin:");
                        if (int.TryParse(Console.ReadLine(), out int id))
                        {
                            bool search = false;
                            foreach (User user in users)
                            {
                                if (user.Id == id)
                                {
                                    user.GetInfo();
                                    Console.WriteLine("==================");
                                    search = true;
                                    break;
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("Yanlis ID daxil edildi.");
                        }
                        break;
                    case 0:
                        return;
                    default:
                        Console.WriteLine("Yanlis secim, yeniden cehd edin.");
                        break;



                }
            }

        }
        public static void CreateUsers(User[] users)
        {
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"User {i + 1} daxil edin:");
                Console.Write("Fullname: ");
                string fullname = Console.ReadLine();
                Console.Write("Email: ");
                string email = Console.ReadLine();
                string password;
                while (true)
                {
                    Console.Write("Password: ");
                    password = (Console.ReadLine());
                    if (User.PasswordChecker(password))
                        break;
                    else
                        Console.WriteLine("Password sertleri odemir, yeniden cehd edin.");
                }
                Console.Write("Age: ");
                int age = int.Parse(Console.ReadLine());
                users[i] = new User(email, password);
                users[i].FullName = fullname;
                users[i].Age = age;
            }
        }
    }
}
