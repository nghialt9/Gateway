using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using Newtonsoft.Json;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using Plugins.ApplicationGateway.Providers;
using Plugins.ApplicationGateway.Services;
using ServiceGateway.Core.Controllers;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;


namespace Plugins.ApplicationGateway.Business
{
    public static class CredoLabBusiness
    {
        public static bool GetCredoLabScoring(
            string referenceNumber, out string responseCode,
            out CredoLabGetTokenResponseData responseToken,
            out string responseCredoLab,
            out string message)
        {
            message = "";

            CredoLabService service = new CredoLabService(referenceNumber);
            string token = service.GetCredoLabToken(out responseCode, out responseToken);
            bool createJob = service.GetCredoLabScoring(referenceNumber, token, out responseCode, out responseCredoLab);
            if (createJob)
            {
                // Save CredoLab Scoring to DB
                CredoLabScoringRequestData request = new CredoLabScoringRequestData();
                request.LoanApplicationID = referenceNumber.Split('_')[0];
                request.ReferenceNumber = referenceNumber;              
                request.DatasetInsight = responseCredoLab;
                bool result = CredoLabContext.CreateCredoLabScoring(request);
                if (result)
                {
                    return true;
                }
                else
                {
                    responseCode = ResponseEnum.Conflict;
                    responseToken = null;
                    responseCredoLab = null;
                    return false;
                }
            }
            else
            {
                responseCode = ResponseEnum.BadRequest;
                responseToken = null;
                responseCredoLab = null;
                return false;
            }
        }
    }
}