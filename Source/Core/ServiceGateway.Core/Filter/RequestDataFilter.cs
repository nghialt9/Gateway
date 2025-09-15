using System;
using System.Collections.Generic;

using ServiceGateway.Core.Enum;
using ServiceGateway.Core.Global;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Business;
using ServiceGateway.Log.Extension;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

using ServiceStack.Web;

namespace ServiceGateway.Core.Filter
{
    public class RequestDataFilter : BasicRequestFilter
    {
        public override void Execute(IRequest request, IResponse response, object requestObject)
        {
            new DataValidator(EndRequest)
                .Execute(response, requestObject);
        }

        private class DataValidator
        {
            private string Message;
            private string Description;
            private InsensitiveDictionary<string> DataDictionary;
            private readonly Action<IResponse, ResponseData, string> Callback;


            public DataValidator(Action<IResponse, ResponseData, string> callback)
            {
                Callback = callback;
            }


            public void Execute(IResponse response, object requestObject)
            {
                bool result = true;
                RequestData requestInfo = (RequestData) requestObject;
                FunctionData functionInfo = CacheBase.Receive<FunctionData>(requestInfo.Function);
                if (functionInfo == null)
                {
                    result = false;
                    ProcessOnInvalidFieldString(FieldEnum.Function);
                    goto Endpoint;
                }

                // Set Request Culture
                if (string.IsNullOrWhiteSpace(requestInfo.CultureCode))
                {
                    requestInfo.CultureCode = FunctionBase.GetCoalesceString(functionInfo.CultureCode, CultureEnum.English);
                }


                // No Setting Field => By Pass Validation
                List<FieldData> listFields = functionInfo.Fields;
                if (listFields == null || listFields.Count == 0)
                {
                    goto Endpoint;
                }


                // Validate Data Fields
                DataDictionary = FunctionBase.Deserialize(requestInfo.Data, requestInfo.ContentType);
                if (DataDictionary == null || DataDictionary.IsEmpty)
                {
                    result = false;
                    ProcessOnInvalidFieldString(FieldEnum.Data);
                    goto Endpoint;
                }


                // Validate Detail Fields
                foreach (FieldData fieldInfo in listFields)
                {
                    if (fieldInfo.IsRequire == false || IsInvalidField(fieldInfo) == false)
                    {
                        continue;
                    }

                    result = false;
                    break;
                }


                Endpoint:
                if (result == false)
                {
                    EndRequest(response, requestInfo);
                }
            }


            private void EndRequest(IResponse response, RequestData requestInfo)
            {
                // ABORT REQUEST
                ResponseData responseInfo = new ResponseData
                {
                    UserName = requestInfo.ClientUserName,
                    RequestID = requestInfo.RequestID,
                    ResponseCode = ResponseEnum.BadRequest,
                    Data = string.Empty,
                    Description = Description
                };
                Callback(response, responseInfo, requestInfo.ContentType);


                // LOG INFO
                LogTracer logger = new LogTracer(requestInfo.RequestID);
                logger.Trace(requestInfo, responseInfo, Message);
            }


            private string GetFieldValue(string fieldName)
            {
                return DataDictionary.GetValue(fieldName);
            }

            private bool IsInvalidField(FieldData fieldInfo)
            {
                string fieldName = fieldInfo.FieldName;
                string fieldValue = GetFieldValue(fieldName);
                switch (fieldInfo.DataType)
                {
                    case DataTypeEnum.List:
                        return IsInvalidFieldInList(fieldName, fieldValue, fieldInfo.DefaultValue);

                    case DataTypeEnum.Integer:
                    case DataTypeEnum.Megabyte:
                    case DataTypeEnum.Second:
                        return IsInvalidFieldNumber(fieldName, fieldValue, fieldInfo.MinValue, fieldInfo.MaxValue);

                    case DataTypeEnum.Money:
                        return IsInvalidFieldMoney(fieldName, fieldValue, fieldInfo.MinValue, fieldInfo.MaxValue);

                    default:
                        return IsInvalidFieldString(fieldName, fieldValue, fieldInfo.MinValue, fieldInfo.MaxValue);
                }
            }

            private bool IsInvalidFieldInList(string fieldName, string fieldValue, string defaultValue)
            {
                string[] listValues = defaultValue.Split(
                    new[] { CharacterEnum.Comma, CharacterEnum.Semicolon },
                    StringSplitOptions.RemoveEmptyEntries);

                if (FunctionBase.IsInArray(fieldValue, listValues))
                {
                    return false;
                }

                ProcessOnInvalidFieldInList(fieldName, fieldValue, defaultValue);
                return true;
            }

            private bool IsInvalidFieldNumber(string fieldName, string fieldValue, decimal minValue, decimal maxValue)
            {
                int min = minValue <= 0 ? 0 : (int) minValue;
                int max = maxValue <= 0 ? int.MaxValue : (int) maxValue;
                if (FunctionBase.IsInvalidNumber(fieldValue, min, max) == false)
                {
                    return false;
                }

                ProcessOnInvalidFieldNumber(
                    fieldName,
                    fieldValue,
                    min.ToString(PatternEnum.Number),
                    max.ToString(PatternEnum.Number));
                return true;
            }

            private bool IsInvalidFieldMoney(string fieldName, string fieldValue, decimal minValue, decimal maxValue)
            {
                decimal min = minValue <= 0 ? 0 : minValue;
                decimal max = maxValue <= 0 ? decimal.MaxValue : maxValue;
                if (FunctionBase.IsInvalidNumber(fieldValue, min, max) == false)
                {
                    return false;
                }

                ProcessOnInvalidFieldNumber(
                    fieldName,
                    decimal.TryParse(fieldValue, out decimal value) ? FunctionBase.FormatDecimal(value) : fieldValue,
                    FunctionBase.FormatDecimal(min),
                    FunctionBase.FormatDecimal(max));
                return true;
            }

            private bool IsInvalidFieldString(string fieldName, string fieldValue, decimal minValue, decimal maxValue)
            {
                if (string.IsNullOrWhiteSpace(fieldValue))
                {
                    ProcessOnInvalidFieldString(fieldName);
                    return true;
                }

                // Validate Field Length
                int length = fieldValue.Trim().Length;
                int minLength = minValue <= 0 ? 0 : (int) minValue;
                int maxLength = maxValue <= 0 ? int.MaxValue : (int) maxValue;
                if (FunctionBase.IsInvalidNumber(length, minLength, maxLength))
                {
                    ProcessOnInvalidFieldLength(fieldName, length, minLength, maxLength);
                    return true;
                }

                return false;
            }


            private void ProcessOnInvalidFieldInList(string fieldName, string fieldValue, string defaultValue)
            {
                Description = string.Format(ResourceEnum.InvalidValue, fieldName, fieldValue, defaultValue);
                Message = string.Format(
                    ResourceEnum.InvalidValue,
                    LogBusiness.Emboss(fieldName), fieldValue, defaultValue);
            }

            private void ProcessOnInvalidFieldNumber(string fieldName, string fieldValue, string minValue, string maxValue)
            {
                Description = string.Format(ResourceEnum.InvalidNumber, fieldName, fieldValue, minValue, maxValue);
                Message = string.Format(
                    ResourceEnum.InvalidNumber,
                    LogBusiness.Emboss(fieldName), fieldValue, minValue, maxValue);
            }

            private void ProcessOnInvalidFieldString(string fieldName)
            {
                Description = string.Format(ResourceEnum.InvalidField, fieldName);
                Message = string.Format(ResourceEnum.InvalidField, LogBusiness.Emboss(fieldName));
            }

            private void ProcessOnInvalidFieldLength(string fieldName, int length, int minLength, int maxLength)
            {
                Description = string.Format(
                    ResourceEnum.InvalidLength, 
                    fieldName, length, minLength, maxLength);
                Message = string.Format(
                    ResourceEnum.InvalidLength, 
                    LogBusiness.Emboss(fieldName), length, minLength, maxLength);
            }
        }
    }
}