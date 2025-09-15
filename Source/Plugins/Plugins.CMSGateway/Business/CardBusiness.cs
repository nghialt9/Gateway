using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;
using Plugins.CMSGateway.Models.Operation;
using Plugins.CMSGateway.Models.RequestModels;
using Plugins.CMSGateway.Models.ReissueCard;
using Plugins.CMSGateway.Providers;
using Plugins.CMSGateway.Services;

using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;

namespace Plugins.CMSGateway.Business
{
    public static class CardBusiness
    {
        private static string PINSecretKey => PluginSetting.Get(PluginSettingEnum.PINSecretKey);
        private static string PINTPK => PluginSetting.Get(PluginSettingEnum.PINTPK);
        private static bool IsEnablePINEncryption => PluginSetting.Get<bool>(PluginSettingEnum.IsEnablePINEncryption);

        public static bool RegisterCard(
            string requestID,
            ApplicationData application,
            out string cardId,
            out string cardNumber,
            out string accountNumber)
        {
            return new CMSSoapService(requestID).RegisterCard(application, out cardId, out cardNumber, out accountNumber);
        }

        public static bool IsPINLock(int pinCount, out string description)
        {
            bool result = pinCount >= 3;

            description = result
                ? PluginResponseEnum.GetDescription(PluginResponseEnum.PINLock)
                : string.Empty;

            return result;
        }

        public static bool ResendPIN(string requestID, string cifNumber, out string description)
        {
            CustomerData customerData = CustomerBusiness.GetCustomerByCIFNumber(cifNumber);
            if (customerData == null ||
                FunctionBase.IsInArray(customerData.CardStatus,
                    CardStatusEnum.Activate,
                    CardStatusEnum.NotActivate,
                    CardStatusEnum.ForcePINChange) == false)
            {
                description = CardResponseEnum.GetDescription(CardResponseEnum.CardStatusInvalid);
                LogController.LogTrace(requestID, $"Card status not valid {customerData?.CardStatus}");
                return false;
            }

            if (IsPINLock(customerData.PINCount.GetValueOrDefault(), out description))
            {
                return false;
            }

            return new CMSSoapService(requestID).ResendPIN(customerData.CardID.GetValueOrDefault(), customerData.PhoneNumber);
        }

        public static bool UpdatePIN(
            string requestID,
            string rawRequestID,
            string accountNumber,
            string pinOld,
            string pinNew,
            out string description)
        {
            CardData card = GetCardByAccountNumber(accountNumber, false);
            if (card == null ||
                FunctionBase.IsInArray(card.CardStatus,
                    CardStatusEnum.Activate,
                    CardStatusEnum.NotActivate,
                    CardStatusEnum.ForcePINChange) == false)
            {
                description = CardResponseEnum.GetDescription(CardResponseEnum.CardStatusInvalid);
                LogController.LogTrace(requestID, $"Card status not valid {card?.CardStatus}");
                return false;
            }

            if (IsPINLock(card.PINCount, out description))
            {
                return false;
            }

            string pinOldClear = GetClearPIN(rawRequestID, pinOld);
            string pinNewClear = GetClearPIN(rawRequestID, pinNew);

            // Validate PIN length
            int pinLength = 4;
            if (pinOldClear.Length != pinLength ||
                pinNewClear.Length != pinLength)
            {
                description = PluginResponseEnum.GetDescription(PluginResponseEnum.PINInvalid);
                return false;
            }

            if (IsEnablePINEncryption)
            {
                string pinOldEncryption = EncryptPIN(PINTPK, FormatPINISO0(pinOldClear, card.FullCardNumber)).Substring(0, 16);
                string pinNewEncryption = EncryptPIN(PINTPK, FormatPINISO0(pinNewClear, card.FullCardNumber)).Substring(0, 16);
                return new CMSSoapService(requestID).UpdatePINEncryption(card.CardID.ToString(), pinOldEncryption, pinNewEncryption, card.MemNumber);
            }
            else
            {
                return new CMSSoapService(requestID).UpdatePIN(card.CardID.ToString(), pinOldClear, pinNewClear);
            }
        }

        public static CardData GetCardByAccountNumber(
            string accountNumber,
            bool isIncludeBalance = true,
            bool isHasFasmo = false,
            bool isProd = false)
        {
            if (long.TryParse(accountNumber, out long value) == false)
            {
                return null;
            }

            CardData card = CardContext.GetCardByAccountNumber(value, isHasFasmo, isProd);
            BindData(card, isIncludeBalance);

            return card;
        }

        public static bool TryGetCardID(string accountNumber, out long cardID)
        {
            CardData card = GetCardByAccountNumber(accountNumber, false);
            cardID = card?.CardID ?? 0;

            return cardID > 0;
        }

        public static bool UpdateCardStatus(
            string requestID,
            CustomerData customer,
            string cardStatus)
        {
            string currentStatus = customer.CardStatus;
            switch (cardStatus)
            {
                case CardStatusEnum.NotActivate:
                    if (currentStatus != CardStatusEnum.PersonificationWaiting)
                    {
                        return false;
                    }
                    break;

                default:
                    return false;
            }

            //return CardContext.UpdateCardStatus(customer.CardID, cardStatus);
            //return new CMSSoapService(requestID).UpdateCardStatus(customer, cardStatus);
            return new CMSSoapService(requestID).UpdateCardStatus(customer.CardID.ToString(), customer.MemNumber.GetValueOrDefault(), cardStatus);
        }

        private static void BindData(CardData card, bool isIncludeBalance = true)
        {
            if (card != null)
            {
                card.FullCardNumber = card.CardNumber;
                card.CardNumber = FunctionBase.MaskCardNumber(card.CardNumber);

                if (isIncludeBalance)
                {
                    BindCurrentBalance(card);
                }
            }
        }

        private static void BindCurrentBalance(CardData card)
        {
            if (card == null)
            {
                return;
            }

            TryQueryBalance(card.AccountNumber, out PaymentData payment);
            if (payment == null)
            {
                card.IsPaid = false;
                card.AvailableBalance = 0;
                card.MinAmountDue = 0;
                card.TotalAmountDue = 0;
                card.DateTimeDue = CalculateDueDate(card.InvoiceDay, out DateTime invoiceDate);
                card.DateTimeStatement = invoiceDate.ToString(PatternEnum.DateTime);
            }
            else
            {
                card.IsPaid = payment.IsMadPaid;
                card.AvailableBalance = payment.AvailableBalance;
                card.MinAmountDue = payment.MinAmountDue;
                card.TotalAmountDue = payment.TotalAmountDue;
                card.DateTimeStatement = payment.InvoiceDateTime;
                card.DateTimeDue = payment.DueDateTime;

                if (card.IsPaid ||
                    card.MinAmountDue == 0)
                {
                    card.MinAmountDue = 0;
                    card.DateTimeDue = CalculateDueDate(card.InvoiceDay, out _);
                }
            }
        }

        private static string CalculateDueDate(string invoiceDay, out DateTime invoiceDate)
        {
            if (int.TryParse(invoiceDay, out int day) == false)
            {
                day = 2;
            }
            invoiceDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, day);
            DateTime dueDate;

            if (DateTime.Now < invoiceDate)
            {
                dueDate = invoiceDate.AddDays(1);
            }
            else
            {
                dueDate = invoiceDate.AddMonths(1).AddDays(1);
            }

            //check is weekend - skip to next working dates.
            if (dueDate.DayOfWeek == DayOfWeek.Saturday)
            {
                dueDate = dueDate.AddDays(2);
            }
            else if (dueDate.DayOfWeek == DayOfWeek.Sunday)
            {
                dueDate = dueDate.AddDays(1);
            }

            return dueDate.ToString(PatternEnum.DateTime);
        }

        private static bool TryQueryBalance(string accountNumber, out PaymentData payment)
        {
            payment = QueryBalance(accountNumber);
            return payment != null;
        }

        private static PaymentData QueryBalance(string accountNumber)
        {
            string result = CardContext.QueryBalance(accountNumber);
            PaymentData payment = FunctionBase.Deserialize<PaymentData>(result);
            return payment.ResponseCode == "00" ? payment : null;
        }

        private static string GetClearPIN(string rawRequestID, string pin)
        {
            int keyLength = CryptographyBase.AesKeySizeEnum.Length256 / 8;
            string masterKey = FunctionBase.ExtractLeft(CardBusiness.PINSecretKey + rawRequestID, keyLength);
            masterKey = FunctionBase.ConvertToBase64String(masterKey);

            return CryptographyBase.DecryptSymmetric(masterKey, pin);
        }

        public static string EncryptPIN(string hexSecretKey, string hexPlainText)
        {
            var tripleDES = new TripleDESCryptoServiceProvider();
            tripleDES.Key = HexToByteArray(hexSecretKey);
            tripleDES.Mode = CipherMode.ECB;
            tripleDES.Padding = PaddingMode.PKCS7;
            var encryptor = tripleDES.CreateEncryptor();
            byte[] plainText = HexToByteArray(hexPlainText);
            byte[] cipherText = encryptor.TransformFinalBlock(plainText, 0, plainText.Length);
            tripleDES.Clear();
            return ByteArrayToHex(cipherText).ToUpper();
        }

        private static string FormatPINISO0(string pin, string pan)
        {
            byte[] pinFormat = new byte[8];
            pin = ("0" + pin.Length.ToString() + pin).PadRight(16, 'F');
            pan = pan.Substring(3, 12).PadLeft(16, '0');
            byte[] bpin = HexToByteArray(pin);
            byte[] bpan = HexToByteArray(pan);
            for (int i = 0; i < 8; i++)
            {
                pinFormat[i] = (byte)(bpin[i] ^ bpan[i]);
            }
            return ByteArrayToHex(pinFormat);
        }

        private static byte[] HexToByteArray(string h)
        {
            byte[] ba = new byte[h.Length / 2];
            for (int i = 0; i < h.Length; i += 2)
                ba[i / 2] = Convert.ToByte(h.Substring(i, 2), 16);
            return ba;
        }

        private static string ByteArrayToHex(byte[] ba)
        {
            StringBuilder h = new StringBuilder(ba.Length * 2);
            foreach (byte b in ba)
                h.AppendFormat("{0:x2}", b);
            return h.ToString().ToUpper();
        }

        public static bool ChangeCardStatus(
            string requestID,
            string cardID,
            string cardStatus,
            int memNumber)
        {
            return new CMSSoapService(requestID).UpdateCardStatus(cardID, memNumber, cardStatus);
        }

        public static bool ActivateCard(
            string requestID,
            string cardID,
            int memNumber)
        {
            return new CMSSoapService(requestID).ActivateCard(cardID, memNumber);
        }

        public static bool ResetPINCount(
            string requestID,
            string cardID,
            int memNumber)
        {
            return new CMSSoapService(requestID).ResetPINCount(cardID, memNumber);
        }

        public static List<CardData> GetListCardByAccountNumber(long accountNumber)
        {
            List<CardData> cards = CardContext.GetListCardByAccountNumber(accountNumber);
            //BindData(cards, isIncludeBalance);

            return cards;
        }

        public static bool CMSUpdateCardStatus(
            string requestID,
            string cardid,
            int memNumber,
            string cardStatus)
        {
            return new CMSSoapService(requestID).UpdateCardStatus(cardid, memNumber, cardStatus);
        }

        public static bool PurchaseReversal(
            string requestID,
            PurchaseRequestData purchaseData,
            out PurchaseResponseData purchaseResponse)
        {
            return new CMSSoapService(requestID).PurchaseReversal(purchaseData, out purchaseResponse);
        }

        public static bool Purchase(
            string requestID,
            PurchaseRequestData purchaseData,
            out PurchaseResponseData purchaseResponse)
        {
            return new CMSSoapService(requestID).Purchase(purchaseData, out purchaseResponse);
        }

        public static bool SyncDataFromBOToFE(
            string requestID,
            string cardID)
        {
            long cardId = FunctionBase.ConvertToLong(cardID);
            if (new CMSSoapService(requestID).UnloadCardData(cardId, out string accountInfo, out string cardInfo))
            {
                return new CMSSoapService(requestID).UploadCardData(accountInfo, cardInfo);
            }

            return false;
        }

        public static RenewCardResponse GetRenewCardByPhoneNumber(string phoneNumber)
        {
            return CardContext.GetRenewCardByPhoneNumber(phoneNumber);
        }

        public static bool CreatePromotion(
            string requestID,
            PromotionRequestData promotionRequest)
        {
            return new CMSSoapService(requestID).CreatePromotion(promotionRequest);
        }

        public static bool PINCheck(string requestId, string rawRequestId, string accountNumber, string pin, out string description)
        {
            string pinOldClear = GetClearPIN(rawRequestId, pin);

            CardData card = GetCardByAccountNumber(accountNumber, false);
            if (card == null ||
                FunctionBase.IsInArray(card.CardStatus,
                    CardStatusEnum.Activate) == false)
            {
                description = CardResponseEnum.GetDescription(CardResponseEnum.CardStatusInvalid);
                LogController.LogTrace(requestId, $"Card status not valid {card?.CardStatus}");
                return false;
            }

            if (IsPINLock(card.PINCount, out description))
            {
                return false;
            }

            int pinLength = 4;
            if (pinOldClear.Length != pinLength)
            {
                description = PluginResponseEnum.GetDescription(PluginResponseEnum.PINInvalid);
                return false;
            }

            string pinOldEncryption = EncryptPIN(PINTPK, FormatPINISO0(pinOldClear, card.FullCardNumber)).Substring(0, 16);

            return new CMSSoapService(requestId).CheckPIN(card.FullCardNumber, card.MemNumber, pinOldEncryption, out description);
        }

        public static bool ProcessDeliveryAddress(string requestID, CmsIssuePlasticCardRequest req)
        {
            try
            {
                CMSSoapService CmsSoapService = new CMSSoapService(requestID);
                CardData card = GetCardByAccountNumber(req.AccountNumber, false);
                if (card != null)
                {
                    req.FullCardNumber = card.FullCardNumber;
                }
                return CmsSoapService.UpdateDeliveryAddress(req);

            }
            catch (Exception e)
            {
                LogController.LogTrace(requestID, $"Card not valid - AccountNumber: {req.AccountNumber} - {e.Message}");
                return false;

            }
        }

        public static Dictionary<string, string> SplitAddress(string address)
        {
            var result = new Dictionary<string, string>();

            if (string.IsNullOrWhiteSpace(address))
            {
                return result;
            }

            // Tách bằng dấu phẩy và bỏ khoảng trắng
            string[] parts = address.Split(',').Select(p => p.Trim()).ToArray();

            // Gán lần lượt: House, Ward, District, City
            if (parts.Length > 0) result["House"] = parts[0];
            if (parts.Length > 1) result["Ward"] = parts[1];
            if (parts.Length > 2) result["District"] = parts[2];
            if (parts.Length > 3) result["City"] = parts[parts.Length - 1]; // Lấy phần cuối làm City

            return result;
        }

        public static bool ReissueCard(string requestID, ReissueCardRequest request, out string reissueCardID)
        {
            return new CMSSoapService(requestID).ReissueCard(request, out reissueCardID);
        }

        public static bool PaymentRequest(string requestID, OperationRequest requestContent, out string operId)
        {
            return new CMSSoapService(requestID).OperationRequest(requestContent, out operId);
        }

        public static bool WithDraw(string requestID, string cardNumber, int amount, out string operId)
        {
            return new CMSSoapService(requestID).WithDraw(cardNumber, amount, out operId);
        }
    }
}