using System;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Config
{
    public abstract class FieldAttribute : Attribute
    {
        public int Seq { get; set; }
        public virtual FieldFormat FieldType { get; set; }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class PropertyFieldAttribute : FieldAttribute, IDisposable
    {
        public int MinLength { get; set; }

        public int MaxLength { get; set; }

        public PropertyType PropertyType { get; set; }

        public PropertyCondition Condition { get; set; }

        public FieldStringFormat Format { get; set; }

        public string DatabaseColumnName { get; set; }
         
        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}