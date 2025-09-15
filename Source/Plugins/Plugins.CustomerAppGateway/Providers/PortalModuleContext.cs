using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Providers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.CustomerAppGateway.Providers
{
    public class PortalModuleContext : DataContext
    {
        protected PortalModuleContext() : base(ConnectionEnum.PortalModule)
        {
        }

        public DbSet<CardRenewData> CardRenew { get; set; }
        public DbSet<InsuranceContractData> InsuranceContract { get; set; }

        public static bool CheckCardRenew(string accountNumber)
        {
            using (PortalModuleContext context = new PortalModuleContext())
            {
                CardRenewData res = context.CardRenew.FirstOrDefault(m => m.AccountNumber == accountNumber && m.DataStatus == RenewCardEnum.RenewProcessing);
                if (res != null)
                {
                    return true;
                }
                return false;
            }
        }

        public static bool SaveInsuranceContractData(InsuranceContractData insuranceData)
        {
            using (PortalModuleContext context = new PortalModuleContext())
            {
                context.InsuranceContract.Add(insuranceData);
                context.SaveChanges();
            }
            return true;
        }

        public static InsuranceContractData GetInsuranceContractData(string identityNumber)
        {
            using (PortalModuleContext context = new PortalModuleContext())
            {
                DateTime date = DateTime.Now.AddYears(-3);
                return context.InsuranceContract
                              .FirstOrDefault(m => m.IdentityNumber == identityNumber
                                                   && m.CreatedAt.HasValue
                                                   && m.CreatedAt.Value >= date);

                //if (result != null)
                //{
                //    AmazonBusiness.GetPreSignedUrl(result.PdfPath, out string preSignedUrlPdf);
                //    result.PdfPath = preSignedUrlPdf;
                //    return result;
                //}
            }
        }

        public static bool UpdateInsuranceContractData(string pdfPath, string identityNumber)
        {
            using (PortalModuleContext context = new PortalModuleContext())
            {
                InsuranceContractData result = context.InsuranceContract
                   .FirstOrDefault(m => m.IdentityNumber == identityNumber);

                if (result == null)
                {
                    return false;
                }

                result.IsSigned = true;
                result.PdfPath = pdfPath;
                result.ModifiedAt = DateTime.Now;
                context.SaveChanges();
                return true;
            }
        }

        public static bool UpdateCardRenewData(string accountNumber)
        {
            using (PortalModuleContext context = new PortalModuleContext())
            {
                CardRenewData result = context.CardRenew
                   .FirstOrDefault(m => m.AccountNumber == accountNumber);

                if (result == null)
                {
                    return false;
                }

                result.RenewalResult = RenewCardEnum.RenewSuccess;
                result.CardStatusChangeResult = RenewCardEnum.RenewSuccess;
                context.SaveChanges();
                return true;
            }
        }
    }
}
