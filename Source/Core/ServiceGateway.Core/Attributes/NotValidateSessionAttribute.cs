using System;

namespace ServiceGateway.Core.Attributes
{
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public class NotValidateSessionAttribute : Attribute
    {
    }
}