using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zxcvbn;

namespace Services
{
    public class PasswordResult
    {
        public bool IsValid { get; set; }
        public int Score { get; set; }
        public string Message { get; set; } = string.Empty;
    }
    public class PasswordsService : IPasswordsService
    {
        private const int MinimumValidScore = 3;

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

            if (score < MinimumValidScore)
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