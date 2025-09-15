using System;

namespace Plugins.EContractGateway.Attributes
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
    public class MetaAttribute : Attribute
    {
        public readonly string Key;

        public MetaAttribute(string key)
        {
            Key = key;
        }
    }
}