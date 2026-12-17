using System;
using VideoRentLib.Core.Models;
using VideoRentLib.Core.Repositories;
//DEPRECATED IDEA

using VideoRentLib.Core.Security;

namespace VideoRentLib.Core.Services
{
    public class AuthService
    {
        private readonly WebAccountRepository _repository;

        public AuthService(WebAccountRepository repository)
        {
            _repository = repository;
        }

        public int Register(
            string name,
            string address,
            string phone,
            string username,
            string password)
        {
            if (String.IsNullOrEmpty(name) || name.Trim().Length == 0)
                throw new ArgumentException("Name is required.");

            if (String.IsNullOrEmpty(username) || username.Trim().Length == 0)
                throw new ArgumentException("Username is required.");

            username = username.Trim();

            if (String.IsNullOrEmpty(password) || password.Length < 8)
                throw new ArgumentException("Password is too short.");

            if (name.Length > 50 || username.Length > 50 ||
                (address != null && address.Length > 100) ||
                (phone != null && phone.Length > 20))
                throw new ArgumentException("Input is too long.");

            if (_repository.GetByUsername(username) != null)
                throw new InvalidOperationException(
                    "Username already exists.");

            byte[] salt = PasswordHasher.GenerateSalt();

            byte[] hash = PasswordHasher.HashPassword(
                password,
                salt,
                PasswordHasher.Iterations);

            WebAccount account = new WebAccount
            {
                Username = username,
                PasswordHash = hash,
                PasswordSalt = salt,
                PasswordIterations = PasswordHasher.Iterations
            };

            return _repository.CreateAccount(
                name,
                address,
                phone,
                account);
        }

        public WebAccount Login(string username, string password)
        {
            if (String.IsNullOrEmpty(username) ||
                String.IsNullOrEmpty(password))
                return null;

            WebAccount account =
                _repository.GetByUsername(username.Trim());

            if (account == null)
                return null;

            bool valid = PasswordHasher.VerifyPassword(
                password,
                account.PasswordSalt,
                account.PasswordHash,
                account.PasswordIterations);

            if (!valid)
                return null;

            return account;
        }
    }
}
