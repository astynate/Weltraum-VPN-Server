using CSharpFunctionalExtensions;
using Instend.Core.Dependencies.Services.Internal.Services;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.RegularExpressions;

namespace Instend.Core.Models.Account
{
    [Table("accounts")]
    public class Account
    {
        [Column("id")][Key] public Guid Id { get; private set; } = Guid.NewGuid();

        [Column("name")] public string FullName { get; private set; } = null!;

        [Column("email")] public string Email { get; private set; } = null!;

        [Column("avatar")] public string Avatar { get; set; } = string.Empty;

        [Column("password")] public string Password { get; set; } = string.Empty;

        [Column("is_confirmed")] public bool IsConfirmed { get; set; } = false;

        [Column("creation_datetime")] public DateTime RegistrationDate { get; private set; } = DateTime.Now;

        private Account() { }

        public static Result<Account> Create (string name, string surname, string nickname, string email, string password, DateOnly dateOfBirth)
        {
            Func<string, bool> ValidateVarchar = (x)
                => !(string.IsNullOrEmpty(x) || x.Length > 45 || string.IsNullOrWhiteSpace(x));

            if (Regex.IsMatch(email, @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$") == false)
                return Result.Failure<Account>("Invalid email address");

            if (ValidateVarchar(name) == false)
                return Result.Failure<Account>("Invalid name");

            if (ValidateVarchar(surname) == false)
                return Result.Failure<Account>("Invalid surname");

            if (ValidateVarchar(nickname) == false)
                return Result.Failure<Account>("Invalid nickname");

            if (ValidateVarchar(password) == false || password.Length < 8)
                return Result.Failure<Account>("Invalid nickname");

            if (DateTime.Now.Year - dateOfBirth.Year < 5)
                return Result.Failure<Account>("To register an account in Instend you should be more than 5 years old.");

            var account = new Account();

            account.FullName = name;
            account.Email = email;

            return Result.Success(account);
        }

        public void HashPassword(IEncryptionService encryptionService) 
            => Password = encryptionService.HashUsingSHA256(Password);

        public Result RecoverPassword(IEncryptionService encryptionService, string password)
        {
            if (password.Length < 8 || string.IsNullOrWhiteSpace(password))
                return Result.Failure("Invalid password");

            Password = password;
            HashPassword(encryptionService);

            return Result.Success();
        }

        public Result UpdateData(string name, string surname, string nickname)
        {
            if (string.IsNullOrEmpty(name) || string.IsNullOrWhiteSpace(name))
                return Result.Failure("Name required");

            if (string.IsNullOrEmpty(surname) || string.IsNullOrWhiteSpace(surname))
                return Result.Failure("Surname required");

            if (string.IsNullOrEmpty(nickname) || string.IsNullOrWhiteSpace(nickname))
                return Result.Failure("Nickname required");

            FullName = name;
            return Result.Success();
        }
    }
}