using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelLayer
{
    public class NotificationEntity : TransactionEntity
    {
        #region Properties
        public Guid NotificationHashId { get; set; } = Guid.Empty;
        public Int32 NotificationId { get; set; } = 0;
        public Int32 NotificationTypeId { get; set; } = 0;
        public string NotificationTitle { get; set; } = string.Empty;
        public string NotificationDesc { get; set; } = string.Empty;
        public Int16 IsSend { get; set; } = 0;

        public string NotificationType { get; set; } = string.Empty;
        public string NotificationStatus { get; set; } = string.Empty;
        #endregion
    }
}
