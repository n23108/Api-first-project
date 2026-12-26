using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Zxcvbn;

namespace Services
{
    public class PasswordsService : IPasswordsService
    {
        private readonly int _minimumValidScore;

        public PasswordsService(IConfiguration configuration)
        {
            _minimumValidScore = int.Parse(configuration["PasswordSettings:MinimumScore"] ?? "3");
        }

        public PasswordResult EvaluatePassword(string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                return new PasswordResult
                {
                    IsValid = false,
                    Score = 0,
                    Message = "הסיסמה לא יכולה להיות ריקה"
                };
            }

            var result = Core.EvaluatePassword(password);
            int score = result.Score;

            if (score < _minimumValidScore)
            {
                return new PasswordResult
                {
                    IsValid = false,
                    Score = score,
                    Message = "הסיסמה חלשה מדי"
                };
            }

            return new PasswordResult
            {
                IsValid = true,
                Score = score,
                Message = "הסיסמה חזקה מספיק"
            };
        }
    }
}