using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using Plugins.CustomerAppGateway.Providers;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Models;

namespace Plugins.CustomerAppGateway.Business
{
    public static class ContactBusiness
    {
        private static readonly bool IsVerifyChipWithBCA = PluginSetting.Get<bool>(PluginSettingEnum.IsVerifyChipWithBCA);

        public static bool SaveChipIDData(string requestID, ChipIDData chipData)
        {
            chipData.Channel = "vAPP";
            bool result = ContactContext.SaveChipIDData(chipData);

            if (result == true && IsVerifyChipWithBCA == true)
            {
                RequestData requestInfo = new RequestData();
                requestInfo.RequestID = requestID;
                requestInfo.Function = FunctionAPIEnum.VerifyChipIDWithBCA;

                VerifyChipWithBCARequestData data = new VerifyChipWithBCARequestData();
                data.IDNumber = chipData.IDNumber;
                data.DOB = chipData.DateOfBirth;
                data.DOE = chipData.DateOfExpiry;
                data.ChipID = chipData.ChipID;
                requestInfo.Data = FunctionBase.Serialize(data);

                CoreBusiness.Execute(requestInfo);
            }
            return result;
        }

        public static bool UpdateLoanApplicationIDToChipIDData(string loanApplicationID, int accountID)
        {
            return ContactContext.UpdateLoanApplicationIDToChipIDData(loanApplicationID, accountID);
        }

        public static bool UpdateIsNFCSuccessToLoanApplication(Guid loanApplication, int customerID, bool isNFC)
        {
            bool IsNFCSuccess = false;
            //Get CusChipData
            ChipIDData chipData = ContactContext.GetChipIDDataHasLoanID(customerID);
            if (chipData != null && chipData.IDNumber != null)
            {
                IsNFCSuccess = true;
            }

            if (chipData != null && chipData.IDNumber == null)
            {
               IsNFCSuccess = false;
            }

            return isNFC && LoanApplicationContext.UpdateIsNFCSuccessLoanApplication(loanApplication, IsNFCSuccess);
        }

        public static bool SaveContacts(string cifNumber, ContactData contactData)
        {
            long dateCreate = FunctionBase.ConvertToLong(DateTime.Now.ToString("yyyyMMddHHmmss"));
            bool res = ContactContext.SaveContacts(dateCreate, cifNumber, contactData, out long contactId);

            if (res)
            {
                SaveContactPhones(dateCreate, contactId, contactData.Phones);
            }
            else
            {
                bool phones = ContactContext.GetContactPhones(contactId, out List<string> phoneNumbers);
                contactData.Phones = contactData.Phones.Where(m => !phoneNumbers.Contains(m.PhoneNumber)).ToList();
                SaveContactPhones(dateCreate, contactId, contactData.Phones);
            }
            return true;
        }

        private static void SaveContactPhones(long dateCreate, long contactId, List<ContactPhoneData> datas)
        {
            try
            {
                ContactContext.SaveContactPhones(dateCreate, contactId, datas);
            }
            catch (Exception ex)
            {
                LogController.LogError("Insert data to ContactPhones error:" + ex);
            }
        }
    }
}