using System;
using System.Collections.Generic;

using ServiceGateway.Library.Global;

namespace Plugins.EContractGateway.Models
{
    [Serializable]
    public class SavisEContractQueryResponseData : SavisResponseData<EContractQueryData>
    {
    }

    public class EContractQueryData
    {
        public string DocumentTypeCode { get; set; }

        public string DocumentTypeName { get; set; }

        public string IdentityNumber { get; set; }

        public string UserFullName { get; set; }

        public string DocumentName { get; set; }

        public string DocumentCode { get; set; }

        public string FilePreviewUrl { get; set; }

        public string[] ListImagePreview { get; set; }

        public int DocumentStatus { get; set; }
        public string DocumentStatusName { get; set; }

        public string State { get; set; }

        public string StateName { get; set; }

        public string LastReasonReject { get; set; }

        public string SignExpireAtDate { get; set; }

        public long SignExpireDateTime =>
            FunctionBase.ConvertToLong(SignExpireAtDate.ToDateTime().FormatDateTime());

        public List<MetaKeyValueData> ListMetaData { get; set; }
    }
}