using Plugins.PaymentGateway.Enum;
using Plugins.PaymentGateway.Models.DebtConversion;
using ServiceGateway.Core.Providers;
using ServiceGateway.Log.Controllers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace Plugins.PaymentGateway.Providers
{
    public class DebtConversionContext : DataContext
    {
        public DebtConversionContext() : base(ConnectionEnum.PaymentGateway)
        {
        }

        public DbSet<DebtConversionData> DebtConversionDB { get; set; }

        public static List<DebtConversionData> GetListDebtConversionByStatus(List<long> ids, DebtConversionStatusEnum status,
                                                                            bool isRetry = false)
        {
            try
            {
                using (DebtConversionContext provider = new DebtConversionContext())
                {
                    return provider.DebtConversionDB
                          .Where(x => ids.Contains(x.Id) &&
                              x.Status == status.ToString() &&
                              x.IsRetry == isRetry)
                          .ToList();
                }
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return new List<DebtConversionData>();
            }
        }

        public static bool UpdateRange(List<DebtConversionData> datas)
        {
            try
            {
                using (DebtConversionContext context = new DebtConversionContext())
                {
                    foreach (DebtConversionData data in datas)
                    {
                        SetValues(data, context);
                    }
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return false;
            }
        }

        public static bool Update(DebtConversionData data)
        {
            try
            {
                using (DebtConversionContext context = new DebtConversionContext())
                {
                    SetValues(data, context);
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return false;
            }
        }

        private static void SetValues(DebtConversionData data, DebtConversionContext context)
        {
            DebtConversionData record = context.DebtConversionDB.Find(data.Id);
            if (record == null)
            {
                LogController.LogError($"Id {data.Id} not found");
                return;
            }

            #region SET VALUES

            record.LastUpdatedAt = DateTime.Now;

            if (string.IsNullOrEmpty(record.MerchantId))
            {
                record.MerchantId = data.MerchantId;
            }

            if (string.IsNullOrEmpty(record.TerminalId))
            {
                record.TerminalId = data.TerminalId;
            }

            if (record.ProductId != data.ProductId)
            {
                record.ProductId = data.ProductId;
            }

            if (string.IsNullOrEmpty(record.AccountFasmoNumber))
            {
                record.AccountFasmoNumber = data.AccountFasmoNumber;
            }

            if (string.IsNullOrEmpty(record.CustomerNumber))
            {
                record.CustomerNumber = data.CustomerNumber;
            }


            if (string.IsNullOrEmpty(record.ApplicationNumber))
            {
                record.ApplicationNumber = data.ApplicationNumber;
            }

            if (record.IdentifyNumber != data.IdentifyNumber)
            {
                record.IdentifyNumber = data.IdentifyNumber;
            }

            if (record.AccountStatus != data.AccountStatus)
            {
                record.AccountStatus = data.AccountStatus;
            }

            if (record.AccountStatusAfter != data.AccountStatusAfter)
            {
                record.AccountStatusAfter = data.AccountStatusAfter;
            }

            if (record.AgingBucket != data.AgingBucket)
            {
                record.AgingBucket = data.AgingBucket;
            }

            if (record.OverDraftAmount != data.OverDraftAmount)
            {
                record.OverDraftAmount = data.OverDraftAmount;
            }

            if (record.OverDraftAmountAfter != data.OverDraftAmountAfter)
            {
                record.OverDraftAmountAfter = data.OverDraftAmountAfter;
            }

            if (record.OverdueAmount != data.OverdueAmount)
            {
                record.OverdueAmount = data.OverdueAmount;
            }

            if (record.FeeAmount != data.FeeAmount)
            {
                record.FeeAmount = data.FeeAmount;
            }

            if (record.Interest != data.Interest)
            {
                record.Interest = data.Interest;
            }

            if (record.Status != data.Status)
            {
                record.Status = data.Status;
            }

            if (record.ProcessName != data.ProcessName)
            {
                record.ProcessName = data.ProcessName;
            }

            if (record.ProcessStatus != data.ProcessStatus)
            {
                record.ProcessStatus = data.ProcessStatus;
            }

            if (record.IsRetry != data.IsRetry)
            {
                record.IsRetry = data.IsRetry;
            }

            #endregion

        }

    }
}
