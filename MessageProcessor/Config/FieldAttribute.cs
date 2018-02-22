using System;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Config
{
    public abstract class FieldAttribute : Attribute
    {
        public int Seq { get; set; }
        public virtual Enums.FieldFormat FieldType { get; set; }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class PropertyFieldAttribute : FieldAttribute, IDisposable
    {
        public int MinLength { get; set; }

        public int MaxLength { get; set; }

        public Enums.PropertyType PropertyType { get; set; }

        public Enums.PropertyCondition Condition { get; set; }

        public Enums.FieldStringFormat Format { get; set; }

        public string DatabaseColumnName { get; set; }
         
        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}