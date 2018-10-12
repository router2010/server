using System;
using Dapper.Contrib.Extensions;

namespace Verisoft.CardixNET.TMS.Domain.Entities
{
    [Table("NOTIFICATION.SMS")]
    public class SMS
    {
        [Key]
        public int SMS_ID { get; set; }

        public int SMSSENDER_ID { get; set; }

        public int DEVICE_TYPE { get; set; }

        public string TERMINAL_CODE { get; set; }

        public int PRIORITY { get; set; }

        public string RECEIVER_GSM { get; set; }

        public string TEXT { get; set; }

        public string TRACE_NO { get; set; }

        public int STATUS { get; set; }

        public string SENDSERVICE { get; set; }

        public string RESULT { get; set; }

        public DateTime INSERTDATE { get; set; }

        public DateTime? SENDDATE { get; set; }

        public string STAN { get; set; }

        public string BATCH_NO { get; set; }

        public string AUTHCODE { get; set; }

        public string TX_DATE { get; set; }

        public string TX_AMOUNT { get; set; }
    }
}