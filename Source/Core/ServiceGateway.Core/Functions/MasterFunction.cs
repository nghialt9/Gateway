using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using ServiceGateway.Library.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace ServiceGateway.Core.Functions
{
    public abstract class MasterFunction
    {
        private static readonly MethodInfo MethodDeserialize;


        protected RequestData Request { get; private set; }

        protected string RequestID { get; private set; }

        protected string ContentType { get; private set;  }

        protected InsensitiveDictionary<string> RequestContent = new InsensitiveDictionary<string>();


        protected object Content { get; set; }

        protected string Data
            => Content == null || ResponseCode != ResponseEnum.Success
                ? string.Empty
                : Serialize();

        protected string ResponseCode = ResponseEnum.BadRequest;

        protected string Description = string.Empty;


        static MasterFunction()
        {
            MethodDeserialize = typeof(FunctionBase)
                .GetMethods()
                .FirstOrDefault(method => method.IsGenericMethod && method.Name == "Deserialize");
        }


        public abstract void Execute();


        public void Initialize(RequestData request)
        {
            Request = request;
            RequestID = request.RequestID;
            ContentType = request.ContentType ?? ContentEnum.JSON;
            Deserialize(request.Data, ContentType);
        }


        private void Deserialize(string data, string contentType)
        {
            FieldInfo fieldInfo = GetType().GetField(
                nameof(RequestContent),
                BindingFlags.Instance | BindingFlags.NonPublic);

            if (fieldInfo == null)
            {
                return;
            }

            Type type = fieldInfo.FieldType;
            object value = MethodDeserialize
                ?.MakeGenericMethod(type)
                .Invoke(null, new object[] { data, contentType });
            fieldInfo.SetValue(this, value);
        }


        private string Serialize()
        {
            Type type = Content.GetType();
            if (type.IsPrimitive
                || type == typeof(string)
                || type == typeof(StringBuilder))
            {
                return Content.ToString();
            }

            return ContentType == ContentEnum.XML && Content is IDictionary<string, object> dictionary
                ? FunctionBase.GetCDataSection(FunctionBase.SerializeToXML(dictionary))
                : FunctionBase.Serialize(Content, ContentType);
        }


        protected string GetFieldValue(string field)
        {
            FieldInfo fieldInfo = GetType().GetField(
                nameof(RequestContent),
                BindingFlags.Instance | BindingFlags.NonPublic);

            if (fieldInfo == null)
            {
                return string.Empty;
            }

            Type type = fieldInfo.FieldType;
            if (type == typeof(InsensitiveDictionary<string>))
            {
                return (RequestContent.GetValue(field) + string.Empty).Trim();
            }

            object instance = fieldInfo.GetValue(this);
            return FunctionBase.GetCoalesceString(
                type.GetProperty(field)?.GetValue(instance) + string.Empty,
                type.GetField(field)?.GetValue(instance) + string.Empty);
        }


        public void GetResponse(ResponseData responseInfo)
        {
            responseInfo.Data = Data;
            responseInfo.Description = Description;
            responseInfo.ResponseCode = FunctionBase.GetCoalesceString(ResponseCode, ResponseEnum.BadRequest);
        }


        protected void SetDescription(string value)
        {
            Description = value;
        }
    }
}