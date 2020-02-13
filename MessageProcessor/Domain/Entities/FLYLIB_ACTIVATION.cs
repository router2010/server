using System;
using Dapper.Contrib.Extensions;

namespace Verisoft.CardixNET.TMS.Domain.Entities
{
    [Serializable]
    [Table("CARDIX.FLYLIB_ACTIVATION")]
    public class FLYLIB_ACTIVATION
    {
        [Key]
        public int FLYLIB_ACTIVATION_ID { get; set; }

        public string TERMINAL_CODE { get; set; }

        public string ANDROID_DEVICE_SERIAL_NO { get; set; }

        public string TERMINAL_SERIAL_NO { get; set; }

        public string LIBRARY_VERSION { get; set; }

        public string ANDROID_VERSION { get; set; }

        public string ANDROID_DEVICE_MODEL { get; set; }

        public DateTime INSERTDATE { get; set; }
    }
}