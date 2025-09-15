using System;
using System.Collections.Generic;

using ServiceGateway.Library.Global;

namespace Plugins.EContractGateway.Models
{
    [Serializable]
    public class SavisEContractCreateResponseData : SavisResponseData<SavisEContractCreateData>
    {
    }

    [Serializable]
    public class SavisEContractCreateData
    {
        public string DocumentBatch3rdId { get; set; }

        public string DocumentBatchCode { get; set; }

        public List<SavisDocumentResponse> ListDocument { get; set; }
    }

    public class SavisDocumentResponse
    {
        public string Document3rdId { get; set; }
        public string DocumentCode { get; set; }
        public string SignExpireAtDate { get; set; }

        public long SignExpireDateTime =>
            FunctionBase.ConvertToLong(SignExpireAtDate.ToDateTime().FormatDateTime());

        /// <summary>
        ///     SAVIS create eContract have no respsonse this data, so set this string to default
        /// </summary>
        public string EContractStatusName => "Chờ khách hàng ký";

        public string State { get; set; }
    }
}