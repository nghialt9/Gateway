using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using ConnectionEnum = Plugins.ApplicationGateway.Enum.ConnectionEnum;

namespace Plugins.ApplicationGateway.Providers
{
    public class CredoLabContext : DataContext
    {
        private CredoLabContext() : base(ConnectionEnum.Application)
        {
            this.Database.CommandTimeout = 60;
        }

        public DbSet<CredoLabScoringData> CredoLabScorings { get; set; }

        public static bool CreateCredoLabScoring(CredoLabScoringRequestData request)
        {
            using (CredoLabContext context = new CredoLabContext())
            {
                CredoLabScoringData source = context.CredoLabScorings
                    .FirstOrDefault(item => item.LoanApplicationID == request.LoanApplicationID);
                if (source != null)
                {
                    return false;
                }
                source = new CredoLabScoringData();
                source.LoanApplicationID = request.LoanApplicationID;
                source.ReferenceNumber = request.ReferenceNumber;
                source.DatasetInsight = request.DatasetInsight;
                source.CreatedAt = FunctionBase.GetDateTimeModify();
                source.UpdatedAt = FunctionBase.GetDateTimeModify();
                context.CredoLabScorings.Add(source);
                context.SaveChanges();
                return true;
            }
        }
    }  
}