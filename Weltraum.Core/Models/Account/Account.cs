using CSharpFunctionalExtensions;
using Weltraum.Core.Dependencies.Services.Internal.Services;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.RegularExpressions;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;
using System.Text.Json.Serialization;

namespace Weltraum.Core.Models.Account
{
    [Table("accounts")]
    public class Account
    {
        [Column("id")][Key] public Guid Id { get; private set; } = Guid.NewGuid();
        [Column("fullname")] public string FullName { get; private set; } = null!;
        [Column("email")] public string Email { get; private set; } = null!;
        [Column("avatar")] public string Avatar { get; set; } = string.Empty;
        [Column("password")][JsonIgnore] public string Password { get; set; } = string.Empty;
        [Column("is_confirmed")] public bool IsConfirmed { get; set; } = false;
        [Column("registration_date")] public DateTime RegistrationDate { get; private set; } = DateTime.Now;

        private Account() { }

        public static Result<Account> Create(string fullname, string email, string? password, string? avatarPath)
        {
            Func<string, bool> ValidateVarchar = (x)
                => !(string.IsNullOrEmpty(x) || x.Length > 45 || string.IsNullOrWhiteSpace(x));

            bool isPasswordNullOrEmpthy = password.IsNullOrEmpty();

            if (isPasswordNullOrEmpthy)
                password = GenerateSecurePassword(12);

            if (Regex.IsMatch(email, @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$") == false)
                return Result.Failure<Account>("Invalid email address");

            if (ValidateVarchar(fullname) == false)
                return Result.Failure<Account>("Invalid fullname");

            if (password.IsNullOrEmpty() == false && (ValidateVarchar(password) == false || password.Length < 8))
                return Result.Failure<Account>("Invalid password");

            var account = new Account();

            account.FullName = fullname;
            account.Email = email;
            account.IsConfirmed = isPasswordNullOrEmpthy;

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

        private static string GenerateSecurePassword(int length)
        {
            const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*()";
            var bytes = new byte[length];
            
            RandomNumberGenerator.Fill(bytes);

            var result = new char[length];
            for (int i = 0; i < length; i++)
                result[i] = chars[bytes[i] % chars.Length];

            return new string(result);
        }
    }
}