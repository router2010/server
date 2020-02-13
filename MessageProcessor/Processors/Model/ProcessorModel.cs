using System;
using Verisoft.CardixNET.TMS.Model;

namespace Verisoft.CardixNET.TMS.Processors.Model
{
    public class ProcessorModel
    {
        public string ResponseMTI { get; set; }
        public ResponseModel ResponseModel { get; set; }
        public byte[] ResponseData { get; set; }


       
    }
}