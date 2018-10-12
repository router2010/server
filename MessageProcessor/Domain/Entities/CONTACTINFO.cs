using Dapper.Contrib.Extensions;

namespace Verisoft.CardixNET.TMS.Domain.Entities
{
    [Table("CARDIX.CONTACTINFO")]
    public class CONTACTINFO
    {
        [Key]
        public int CONTACTINFO_ID { get; set; }

        public int CONTACTINFOTYPE_ID { get; set; }

        public int OBJECTTYPE_ID { get; set; }

        public int OBJECT_ID { get; set; }
        public string COUNTRY { get; set; }

        public string CITY { get; set; }

        public string STATE { get; set; }

        public string ADDRESS { get; set; }

        public string ADDRESS2 { get; set; }

        public string POSTCODE { get; set; }

        public string PHONE { get; set; }

        public string MOBILE { get; set; }

        public string FAX { get; set; }

        public string EMAIL { get; set; }

        public string WEB { get; set; }

        public string TAXOFFICE { get; set; }

        public string TAXNUMBER { get; set; }

        public string SUFFIX { get; set; }

        public string FIRSTNAME { get; set; }

        public string LASTNAME { get; set; }

        public string ALTERNATEEMAIL { get; set; }

        public string ALTERNATEPHONE { get; set; }
    }
}