using System;
using System.Data.Entity;

using Plugins.CustomerAppGateway.Models;

namespace Plugins.CustomerAppGateway.Providers
{
    public class SurveyContext : PluginContext
    {
        public DbSet<SurveyResultData> SurveyResults { get; set; }

        public static bool Insert(SurveyResultData surveyResult)
        {
            using (SurveyContext context = new SurveyContext())
            {
                context.SurveyResults.Add(surveyResult);
                context.SaveChanges();
            }

            return true;
        }
    }
}