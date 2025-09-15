using System;

namespace Plugins.PaymentGateway.Attributes
{
    public class FieldIndexAttribute : Attribute
    {
        public int Index { get; set; }
        public int Length { get; set; }

        public FieldIndexAttribute(int index, int length)
        {
            Index = index;
            Length = length;
        }
    }
}