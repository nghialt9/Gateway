using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Timers;

using Plugins.EContractGateway.Enum;
using Plugins.EContractGateway.Models;
using Plugins.EContractGateway.Providers;

using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;

using Timer = System.Timers.Timer;

namespace Plugins.EContractGateway.Business
{
    public class ScheduleBusiness
    {
        internal static readonly Timer EContractTimer;
        private static readonly Semaphore ScheduleSemaphore;

        static ScheduleBusiness()
        {
            bool isEnable = PluginSetting.Get<bool>(PluginSettingEnum.IsEnableSchedule);

            if (isEnable)
            {
                ScheduleSemaphore = new Semaphore(1, 2, FunctionBase.GetGUID());
                int interval = PluginSetting.Get<int>(PluginSettingEnum.ScheduleInterval);

                EContractTimer = new Timer(UnitEnum.Hour * interval);
                EContractTimer.Elapsed += ProcessOnSync;
                EContractTimer.AutoReset = true;
                EContractTimer.Start();
            }
        }

        public static void Initialize()
        {
        }

        private static Thread SpawnThread(ThreadStart threadStart)
        {
            ScheduleSemaphore.WaitOne();
            return new Thread(threadStart);
        }

        private static void CreateEContract(string cifNumber, string cardType)
        {
            try
            {
                string requestID = FunctionBase.GetGUID();
                EContractBusiness.CreateEContract(requestID, cifNumber, cardType, "", out _, out _);
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
            finally
            {
                ScheduleSemaphore.Release();
            }
        }

        private static void ProcessOnSync(object source, ElapsedEventArgs e)
        {
            EContractTimer.Stop();

            try
            {
                Dictionary<string,string> listCustomers = new Dictionary<string, string>();
                List<NewCardData> listCards = CardContext.QueryNewCard();

                // Find list customers apply EContract
                foreach (NewCardData card in listCards)
                {
                    if (EContractBusiness.IsApplyEContract(card.SourceCode, card.BranchCode, card.CardTypeCode))
                    {
                        listCustomers.Add(card.CIFNumber, card.CardTypeCode);
                    }
                }

                // Find list new customers that haven't create EContract
                listCustomers = EContractContext.FindNewCustomers(listCustomers);
                foreach (var customer in listCustomers)
                {
                    LogController.LogInfo($"ScheduleEContract customerKey: {customer.Key} customerValue: {customer.Value}");

                    Thread thread = SpawnThread(() =>
                    {
                        CreateEContract(customer.Key, customer.Value);
                    });
                    thread.Start();
                }
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
            finally
            {
                EContractTimer.Start();
            }
        }
    }
}