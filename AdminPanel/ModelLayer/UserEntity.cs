using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ModelLayer
{
    public class UserEntity : TransactionEntity
    {
        #region Properties
        public Guid UserHashId { get; set; } = Guid.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Mobile { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string DesiredPassword { get; set; } = string.Empty;
        public string ProfileImage { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        #endregion
    }

    public class AuthEntity
    {
        #region Properties
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool RememberMe { get; set; } = false;
        public string ActionType { get; set; } = string.Empty;
        #endregion
    }
}
