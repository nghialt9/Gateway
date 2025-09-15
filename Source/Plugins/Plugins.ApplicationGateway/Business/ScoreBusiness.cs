using System.Collections.Generic;
using System.Globalization;

using Plugins.ApplicationGateway.Models;
using Plugins.ApplicationGateway.Providers;
using Plugins.ApplicationGateway.Services;

namespace Plugins.ApplicationGateway.Business
{
    public static class ScoreBusiness
    {
        public static bool Scoring(LeadImportData request, string pcbResult, out string message)
        {
            ScoringResponseData scoringResponse =
                new ScoringSoapService(request.RequestID).Scoring(request, pcbResult);

            if (scoringResponse == null)
            {
                message = "Scoring failure.";
                return false;
            }

            request.ScoreCategory = scoringResponse.ScoreCategory;
            request.ScoreValue = scoringResponse.Score.ToString(CultureInfo.InvariantCulture);


            if (scoringResponse.ScoreCreditLimit <= 0)
            {
                message = "Scoring failure.";
                return false;
            }

            if (int.TryParse(scoringResponse.SchemeCode, out int schemeCode) == false)
            {
                message = "Scoring failure, Scheme Code empty.";
                return false;
            }

            message = string.Empty;
            request.ApproveLimit = (long) scoringResponse.ScoreCreditLimit;
            request.SchemeCode = schemeCode;
            return true;
        }

        public static List<PCBReportData> GetScoreReport(List<string> applications)
        {
            return ScoreContext.GetPCBReport(applications);
        }
    }
}