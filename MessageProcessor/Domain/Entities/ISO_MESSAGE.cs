using System;
using Dapper.Contrib.Extensions;

namespace Verisoft.CardixNET.TMS.Domain.Entities
{
    [Table("CARDIX.[ISO_MESSAGE]")]
    public class ISO_MESSAGE
    {
        [Key]
        public long ISO_MESSAGE_ID { get; set; }
        public string MESSAGE { get; set; }
        public DateTime INSERTDATE { get; set; }
    }
}