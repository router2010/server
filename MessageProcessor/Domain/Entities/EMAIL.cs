using Dapper.Contrib.Extensions;
using System;

namespace Verisoft.CardixNET.TMS.Domain.Entities
{
    [Table("NOTIFICATION.EMAIL")]
    public class EMAIL
    {
        [Key]
        public long EMAIL_ID { get; set; }

        public int EMAILSENDER_ID { get; set; }

        public int DEVICE_TYPE { get; set; }

        public int TERMINAL_ID { get; set; }

        public int PRIORITY { get; set; }

        public string SENDER { get; set; }

        public string RECEIVER { get; set; }

        public string CC { get; set; }

        public string BCC { get; set; }

        public string SUBJECT { get; set; }

        public string CONTENT { get; set; }

        public string TRACE_NO { get; set; }

        public string SECURITY_CODE { get; set; }
        public int STATUS { get; set; }

        public string SENDSERVICE { get; set; }

        public DateTime? SENDDATE { get; set; }

        public string RESULT { get; set; }

        public DateTime INSERTDATE { get; set; }
    }
}