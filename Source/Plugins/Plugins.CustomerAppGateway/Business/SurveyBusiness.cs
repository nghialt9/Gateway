using System;
using System.Collections.Generic;

using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using Plugins.CustomerAppGateway.Providers;

using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;

namespace Plugins.CustomerAppGateway.Business
{
    public static class SurveyBusiness
    {
        private static readonly string SurveyLink;

        static SurveyBusiness()
        {
            SurveyLink = PluginSetting.Get(PluginSettingEnum.SurveyLink);
        }

        public static string GetSurveyLink()
        {
            return SurveyLink;
        }

        public static bool SaveResult(string code, int color, out string url)
        {
            //SurveyResultData surveyResult = new SurveyResultData();
            //surveyResult.SurveyCode = code;
            //surveyResult.SurveyColor = color;
            //surveyResult.CreatedAt = DateTime.Now;

            //url = string.Format(ResultUrl, code, color);
            //SurveyContext.Insert(surveyResult);

            url = string.Empty;
            return true;
        }
    }
}