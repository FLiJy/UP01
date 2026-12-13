using System;
using System.Linq;
using System.Net.Mail;
using System.Data.Entity;

namespace AutoService.Core
{
    public static class AuthService
    {
        public static users CurrentUser { get; private set; }

        public static string Login(string login, string password)
        {
            if (string.IsNullOrWhiteSpace(login))
                return "Введите логин.";

            if (string.IsNullOrWhiteSpace(password))
                return "Введите пароль.";

            var user = Core.Context.users
                .FirstOrDefault(x => x.login == login);

            if (user == null)
                return "Неверный логин или пароль.";

            if (!PasswordService.VerifyPassword(
                password, user.password_hash))
            {
                return "Неверный логин или пароль.";
            }

            CurrentUser = user;
            return "";
        }

        public static string Register(
            string firstName,
            string lastName,
            string phone,
            string email,
            string login,
            string password,
            string repeatPassword)
        {
            // Проверка обязательных полей
            if (string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(password))
            {
                return "Заполните все обязательные поля.";
            }

            firstName = firstName.Trim();
            lastName = lastName.Trim();
            phone = phone.Trim();
            email = string.IsNullOrWhiteSpace(email)
                ? null
                : email.Trim();
            login = login.Trim();

            // Проверка длины
            if (firstName.Length > 100 || lastName.Length > 100)
                return "Имя и фамилия не должны превышать 100 символов.";

            if (phone.Length > 20)
                return "Номер телефона слишком длинный.";

            if (email != null && email.Length > 100)
                return "Электронная почта слишком длинная.";

            if (login.Length > 50)
                return "Логин не должен превышать 50 символов.";

            // Проверка телефона
            string digits = new string(
                phone.Where(char.IsDigit).ToArray());

            if (digits.Length < 10 || digits.Length > 15)
                return "Введите корректный номер телефона.";

            foreach (char symbol in phone)
            {
                if (!char.IsDigit(symbol) &&
                    symbol != '+' &&
                    symbol != '-' &&
                    symbol != '(' &&
                    symbol != ')' &&
                    symbol != ' ')
                {
                    return "Номер телефона содержит недопустимые символы.";
                }
            }

            // Проверка почты
            if (email != null)
            {
                try
                {
                    var address = new MailAddress(email);

                    if (address.Address != email)
                        return "Введите корректную электронную почту.";
                }
                catch
                {
                    return "Введите корректную электронную почту.";
                }
            }

            // Проверка пароля
            if (password != repeatPassword)
                return "Пароли не совпадают.";

            if (password.Length < 6)
                return "Пароль должен содержать минимум 6 символов.";

            // Проверка логина
            if (Core.Context.users.Any(x => x.login == login))
                return "Пользователь с таким логином уже существует.";

            // Создание клиента и пользователя в одной транзакции
            using (var transaction =
                Core.Context.Database.BeginTransaction())
            {
                try
                {
                    var client = new clients
                    {
                        first_name = firstName,
                        last_name = lastName,
                        phone = phone,
                        email = email,
                        created_at = DateTime.Now
                    };

                    Core.Context.clients.Add(client);
                    Core.Context.SaveChanges();

                    var user = new users
                    {
                        login = login,
                        password_hash =
                            PasswordService.HashPassword(password),
                        first_name = firstName,
                        last_name = lastName,
                        role = "Пользователь",
                        client_id = client.client_id,
                        created_at = DateTime.Now
                    };

                    Core.Context.users.Add(user);
                    Core.Context.SaveChanges();

                    transaction.Commit();

                    return "";
                }
                catch (Exception ex)
                {
                    transaction.Rollback();

                    return "Ошибка регистрации: " + ex.Message;
                }
            }
        }

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}
