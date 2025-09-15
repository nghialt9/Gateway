using Plugins.CMSGateway.CMSCardSoap;
using Plugins.CMSGateway.CMSPaymentSoap;
using Plugins.CMSGateway.CMSPostFeeSMSSoap;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.EpinSoap;
using Plugins.CMSGateway.Models;
using Plugins.CMSGateway.Models.Disbursement;
using Plugins.CMSGateway.Models.Operation;
using Plugins.CMSGateway.Models.ReissueCard;
using Plugins.CMSGateway.Models.RequestModels;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.ServiceModel;
using System.Xml;
using doAddTransactionRestrictionRequest = Plugins.CMSGateway.CMSPaymentSoap.doAddTransactionRestrictionRequest;
using doAddTransactionRestrictionRequest1 = Plugins.CMSGateway.CMSPaymentSoap.doAddTransactionRestrictionRequest1;
using doAddTransactionRestrictionResponse = Plugins.CMSGateway.CMSPaymentSoap.doAddTransactionRestrictionResponse;
using doPinChangeRequest = Plugins.CMSGateway.CMSCardSoap.doPinChangeRequest;
using doPinChangeRequest1 = Plugins.CMSGateway.CMSCardSoap.doPinChangeRequest1;
using doPinChangeResponse = Plugins.CMSGateway.CMSCardSoap.doPinChangeResponse;
using doPinEncryptionChangeRequest = Plugins.CMSGateway.CMSPaymentSoap.doPinChangeRequest;
using doPinEncryptionChangeRequest1 = Plugins.CMSGateway.CMSPaymentSoap.doPinChangeRequest1;
using doPinEncryptionChangeResponse = Plugins.CMSGateway.CMSPaymentSoap.doPinChangeResponse;
using doPurchaseRequest = Plugins.CMSGateway.CMSPaymentSoap.doPurchaseRequest;
using doPurchaseRequest1 = Plugins.CMSGateway.CMSPaymentSoap.doPurchaseRequest1;
using doPurchaseResponse = Plugins.CMSGateway.CMSPaymentSoap.doPurchaseResponse;
using doPurchaseReversalRequest = Plugins.CMSGateway.CMSPaymentSoap.doPurchaseReversalRequest;
using doPurchaseReversalRequest1 = Plugins.CMSGateway.CMSPaymentSoap.doPurchaseReversalRequest1;
using doPurchaseReversalResponse = Plugins.CMSGateway.CMSPaymentSoap.doPurchaseReversalResponse;
using doRemoveTransactionRestrictionRequest = Plugins.CMSGateway.CMSPaymentSoap.doRemoveTransactionRestrictionRequest;
using doRemoveTransactionRestrictionRequest1 = Plugins.CMSGateway.CMSPaymentSoap.doRemoveTransactionRestrictionRequest1;
using doRemoveTransactionRestrictionResponse = Plugins.CMSGateway.CMSPaymentSoap.doRemoveTransactionRestrictionResponse;
using doResetPinCountRequest = Plugins.CMSGateway.CMSPaymentSoap.doResetPinCountRequest;
using doResetPinCountRequest1 = Plugins.CMSGateway.CMSPaymentSoap.doResetPinCountRequest1;
using doResetPinCountResponse = Plugins.CMSGateway.CMSPaymentSoap.doResetPinCountResponse;
using errorCodeType = Plugins.CMSGateway.CMSPaymentSoap.errorCodeType;
using getCardInfoRequest = Plugins.CMSGateway.CMSPaymentSoap.getCardInfoRequest;
using getCardInfoRequest1 = Plugins.CMSGateway.CMSPaymentSoap.getCardInfoRequest1;
using getCardInfoResponse = Plugins.CMSGateway.CMSPaymentSoap.getCardInfoResponse;
using getRestrictionsHistoryRequest = Plugins.CMSGateway.CMSPaymentSoap.getRestrictionsHistoryRequest;
using getRestrictionsHistoryRequest1 = Plugins.CMSGateway.CMSPaymentSoap.getRestrictionsHistoryRequest1;
using getRestrictionsHistoryResponse = Plugins.CMSGateway.CMSPaymentSoap.getRestrictionsHistoryResponse;
using getTransactionRestrictionsRequest = Plugins.CMSGateway.CMSPaymentSoap.getTransactionRestrictionsRequest;
using getTransactionRestrictionsRequest1 = Plugins.CMSGateway.CMSPaymentSoap.getTransactionRestrictionsRequest1;
using getTransactionRestrictionsResponse = Plugins.CMSGateway.CMSPaymentSoap.getTransactionRestrictionsResponse;

namespace Plugins.CMSGateway.Services
{
    public class CMSSoapService : SoapService
    {
        private static string ApplicationServiceURL => PluginSetting.Get(PluginSettingEnum.CMSApplicationServiceURL);
        private static string CardServiceURL => PluginSetting.Get(PluginSettingEnum.CMSCardServiceURL);

        private static string PaymentServiceURL => PluginSetting.Get(PluginSettingEnum.CMSPaymentServiceURL);
        private static string PaymentServiceUsername => PluginSetting.Get(PluginSettingEnum.CMSPaymentServiceUsername);
        private static string PaymentServicePassword => PluginSetting.Get(PluginSettingEnum.CMSPaymentServicePassword);

        private static string PINServiceURL => PluginSetting.Get(PluginSettingEnum.CMSPINServiceURL);
        private static string PINServiceUsername => PluginSetting.Get(PluginSettingEnum.CMSPINServiceUsername);
        private static string PINServicePassword => PluginSetting.Get(PluginSettingEnum.CMSPINServicePassword);

        private static string PostFeeSMSServiceURL => PluginSetting.Get(PluginSettingEnum.CMSPostFeeSMSServiceURL);
        private static int FeeSMS => PluginSetting.Get<int>(PluginSettingEnum.CMSFeeSMS);

        public static List<restrictionTransType> ATMPOS = new List<restrictionTransType>
        {
            restrictionTransType.ATMCASH,
            restrictionTransType.POS,
            restrictionTransType.ECOM
        };

        private static InsensitiveList ListCardFasmo => PluginSetting.Get<InsensitiveList>(PluginSettingEnum.ListCardFasmo);

        private static readonly Dictionary<ReissueCardEnum, string> ReissueReasonDict = new Dictionary<ReissueCardEnum, string>
        {
            { ReissueCardEnum.NoFee, "EVNT5335" },
            { ReissueCardEnum.HasFee, "EVNT5336" },
        };

        public CMSSoapService(string requestID) : base(requestID)
        {
            IsLogMessage = true;
        }

        #region PIN Process

        public bool ResendPIN(long cardID, string phoneNumber)
        {
            EpinChannel client = CreateChannel<EpinChannel>(PINServiceURL, BasicHttpSecurityMode.None);
            if (client == null)
            {
                return false;
            }

            OperationContext context = new OperationContext(client);
            SoapSecurityHeader soapSecurityHeader = new SoapSecurityHeader(PINServiceUsername, PINServicePassword);
            context.OutgoingMessageHeaders.Add(soapSecurityHeader);
            OperationContext.Current = context;

            doAssignPinRequest request = new doAssignPinRequest();
            request.cardId = cardID.ToString();
            request.phoneNumber = phoneNumber;

            doAssignPinResponse response = client.doAssignPin(new doAssignPinRequest1(request)).doAssignPinResponse;
            LogController.LogTrace(RequestID, $"Response {response.errorCode}:{response.errorDesc}:{response.encPin}");
            return response.status == 0 && string.IsNullOrWhiteSpace(response.encPin) == false;
        }

        public bool UpdatePIN(
            string cardID,
            string pinOld,
            string pinNew)
        {
            CmsChannel client = CreateChannel<CmsChannel>(CardServiceURL, BasicHttpSecurityMode.None);
            if (client == null)
            {
                return false;
            }

            OperationContext context = new OperationContext(client);
            SoapSecurityHeader soapSecurityHeader = new SoapSecurityHeader(PaymentServiceUsername, PaymentServicePassword);
            context.OutgoingMessageHeaders.Add(soapSecurityHeader);
            OperationContext.Current = context;

            doPinChangeRequest request = new doPinChangeRequest();
            request.cardId = cardID;
            request.oldPin = pinOld;
            request.newPin = pinNew;

            doPinChangeResponse response = client.doPinChange(new doPinChangeRequest1(request)).doPinChangeResponse;
            LogController.LogTrace(RequestID, $"Response {response.errorCode}:{response.errorDesc}");
            return response.status == 0;
        }

        public bool UpdatePINEncryption(
            string cardID,
            string pinOld,
            string pinNew,
            int memNumber)
        {
            CmsSvngChannel client = CreateChannel<CmsSvngChannel>(PaymentServiceURL, BasicHttpSecurityMode.None);
            if (client == null)
            {
                return false;
            }

            OperationContext context = new OperationContext(client);
            SoapSecurityHeader soapSecurityHeader = new SoapSecurityHeader(PaymentServiceUsername, PaymentServicePassword);
            context.OutgoingMessageHeaders.Add(soapSecurityHeader);
            OperationContext.Current = context;

            doPinEncryptionChangeRequest request = new doPinEncryptionChangeRequest();
            request.Item = cardID;
            request.ItemElementName = ItemChoiceType12.cardId;
            request.memNumber = memNumber;
            request.oldEncPinBlock = pinOld;
            request.newEncPinBlock = pinNew;

            doPinEncryptionChangeResponse response = client
                .doPinChange(new doPinEncryptionChangeRequest1(request))
                .doPinChangeResponse;

            LogController.LogTrace(RequestID, $"Response {response.errorCode}:{response.errorDesc}");
            return response.status == 0;
        }

        public bool ResetPINCount(string cardID, int memNumber)
        {
            CmsSvngChannel client = CreateChannel<CmsSvngChannel>(PaymentServiceURL, BasicHttpSecurityMode.None);
            if (client == null)
            {
                return false;
            }

            OperationContext context = new OperationContext(client);
            SoapSecurityHeader soapSecurityHeader = new SoapSecurityHeader(PaymentServiceUsername, PaymentServicePassword);
            context.OutgoingMessageHeaders.Add(soapSecurityHeader);
            OperationContext.Current = context;

            doResetPinCountRequest request = new doResetPinCountRequest();
            request.cardId = cardID;
            request.memNumber = memNumber;

            doResetPinCountResponse response = client.doResetPinCount(new doResetPinCountRequest1(request)).doResetPinCountResponse;
            LogController.LogTrace(RequestID, $"Response {response.errorCode}:{response.errorDesc}");
            return response.status == 0;
        }

        public bool CheckPIN(string cardId, int memNumber, string encryptedPIN, out string description)
        {
            CmsSvngChannel client = CreateChannel<CmsSvngChannel>(PaymentServiceURL, BasicHttpSecurityMode.None);
            if (client == null)
            {
                description = "CmsSvngChannel Client invalid";
                return false;
            }
            OperationContext context = new OperationContext(client);

            SoapSecurityHeader soapSecurityHeader = new SoapSecurityHeader(PaymentServiceUsername, PaymentServicePassword);
            context.OutgoingMessageHeaders.Add(soapSecurityHeader);
            OperationContext.Current = context;
            //request
            doPinCheckRequest request = new doPinCheckRequest();
            request.Item = cardId;
            request.ItemElementName = ItemChoiceType13.cardNumber;
            request.memNumber = memNumber;
            request.encPinBlock = encryptedPIN;

            doPinCheckResponse response = client.doPinCheck(new doPinCheckRequest1(request)).doPinCheckResponse;
            description = response.errorDesc;
            return response.status == 0;
        }

        #endregion PIN Process

        #region Card Process

        public bool RegisterCard(
            ApplicationData application,
            out string cardId,
            out string cardNumber,
            out string accountNumber)
        {
            cardId = string.Empty;
            cardNumber = string.Empty;
            accountNumber = string.Empty;

            applicationIssRequest request;
            IsLogMessage = false;

            bool isFasmo = ListCardFasmo.Contains(application.CardType);
            if (isFasmo)
            {
                request = CreateFasmoRequest(application);
            }
            else
            {
                request = CreateRequest(application);
            }

            if (ToXML(request, out string content) == false)
            {
                return false;
            }

            // Log Request
            if (IsLog)
            {
                LogTrace("Send request to CMS", content);
            }

            string result = Post(ApplicationServiceURL, content, ContentEnum.SOAP);
            if (IsLog)
            {
                LogTrace("Receive response from CMS", result);
            }

            if (FromXML(result, out XmlDocument document) == false)
            {
                LogController.LogTrace(RequestID, "Response XML not well form.");
                return false;
            }

            if (!isFasmo)
            {
                if (application.IsNew)
                {
                    XmlNodeList listCardIds = document.GetElementsByTagName("card_id");
                    if (listCardIds.Count == 0)
                    {
                        LogController.LogTrace(RequestID, "Response XML don't have cardId.");
                        return false;
                    }

                    cardId = listCardIds[0].InnerText;
                }

                XmlNodeList listCards = document.GetElementsByTagName("card_number");
                if (listCards.Count == 0)
                {
                    LogController.LogTrace(RequestID, "Response XML don't have cardNumber");
                    return false;
                }

                cardNumber = FunctionBase.MaskCardNumber(listCards[0].InnerText);
            }

            XmlNodeList listAccounts = document.GetElementsByTagName("account_number");
            if (listAccounts.Count == 0)
            {
                LogController.LogTrace(RequestID, "Response XML don't have accountNumber");
                return false;
            }

            accountNumber = listAccounts[0].InnerText;

            return true;
        }

        public bool UpdateCardStatus(string cardID, int memNumber, string cardStatus)
        {
            CmsSvngChannel client = CreateChannel<CmsSvngChannel>(PaymentServiceURL, BasicHttpSecurityMode.None);
            if (client == null)
            {
                return false;
            }

            OperationContext context = new OperationContext(client);
            SoapSecurityHeader soapSecurityHeader = new SoapSecurityHeader(PaymentServiceUsername, PaymentServicePassword);
            context.OutgoingMessageHeaders.Add(soapSecurityHeader);
            OperationContext.Current = context;

            doChangeCardStatusRequest request = new doChangeCardStatusRequest();
            request.cardId = cardID;
            request.memNumber = memNumber;
            request.cardStatus = cardStatus;

            doChangeCardStatusResponse response = client
                .doChangeCardStatus(new doChangeCardStatusRequest1(request))
                .doChangeCardStatusResponse;

            LogController.LogTrace(RequestID, new
            {
                api = "doChangeCardStatus",
                req = request,
                res = response,
            }, ContentEnum.JSON);
            return response.status == 0 && response.errorCode == errorCodeType.SUCCESS;
        }

        public bool ActivateCard(string cardID, int memNumber)
        {
            CmsSvngChannel client = CreateChannel<CmsSvngChannel>(PaymentServiceURL, BasicHttpSecurityMode.None);
            if (client == null)
            {
                return false;
            }

            OperationContext context = new OperationContext(client);
            SoapSecurityHeader soapSecurityHeader = new SoapSecurityHeader(PaymentServiceUsername, PaymentServicePassword);
            context.OutgoingMessageHeaders.Add(soapSecurityHeader);
            OperationContext.Current = context;

            doActivateCardRequest request = new doActivateCardRequest();
            request.cardId = cardID;
            request.memNumber = memNumber;

            doActivateCardResponse response = client
                .doActivateCard(new doActivateCardRequest1(request))
                .doActivateCardResponse;

            LogController.LogTrace(RequestID, new
            {
                api = "doActivateCard",
                req = request,
                res = response,
            }, ContentEnum.JSON);
            return response.status == 0 && response.errorCode == errorCodeType.SUCCESS;
        }

        public bool CreatePromotion(
            PromotionRequestData promotionRequest)
        {
            applicationIssRequest request = CreatePromotionRequest(promotionRequest);
            if (ToXML(request, out string content) == false)
            {
                return false;
            }

            // Log Request
            if (IsLog)
            {
                LogTrace("Send request to CMS", content);
            }

            string result = Post(ApplicationServiceURL, content, ContentEnum.SOAP);
            if (IsLog)
            {
                LogTrace("Receive response from CMS", result);
            }

            if (FromXML(result, out XmlDocument document) == false)
            {
                LogController.LogTrace(RequestID, "Response XML not well form.");
                return false;
            }

            XmlNodeList cusNumbers = document.GetElementsByTagName("customer_number");
            XmlNodeList accounts = document.GetElementsByTagName("account_number");
            if (cusNumbers.Count == 0 ||
                accounts.Count == 0)
            {
                LogController.LogTrace(RequestID, "Response XML don't have card info.");
                return false;
            }

            return true;
        }

        private static applicationIssRequest CreatePromotionRequest(PromotionRequestData promotionRequest)
        {
            #region ACCOUNTS

            account account = new account();
            account.id = "account_1";
            account.commandSpecified = true;
            account.command = accountCommand.CMMDCRUP;
            account.account_number = promotionRequest.AccountNumber;

            #endregion ACCOUNTS

            #region SERVICES

            attribute_fee fee = new attribute_fee();
            fee.value = 10000378;
            fee.fee_rate_calc = attribute_feeFee_rate_calc.FEEM0001;
            fee.fee_base_calc = attribute_feeFee_base_calc.FEEB0001; ;
            fee.fee_percent_valueSpecified = true;
            fee.fee_percent_value = 0;
            fee.currency = "704";
            fee.start_dateSpecified = true;
            fee.start_date = promotionRequest.StartDate;
            fee.end_dateSpecified = true;
            fee.end_date = promotionRequest.EndDate;
            fee.cycle_length_typeSpecified = true;
            fee.cycle_length_type = attribute_feeCycle_length_type.LNGT0005;
            fee.mod_idSpecified = true;
            fee.mod_id = promotionRequest.ModId;

            service_object serviceObject = new service_object();
            serviceObject.ref_id = "account_1";
            serviceObject.attribute_fee = new[] { fee };

            service servicePromotion = new service();
            servicePromotion.value = 70000018;   // Credit service
            servicePromotion.service_object = new[] { serviceObject };

            #endregion SERVICES

            #region CONTRACT

            contract contract = new contract();
            contract.commandSpecified = true;
            contract.command = contractCommand.CMMDEXPR;
            contract.contract_typeSpecified = true;
            contract.contract_type = contractContract_type.CNTPBANK;
            contract.service = new[]
            {
                servicePromotion
            };
            contract.account = new[] { account };

            #endregion CONTRACT

            customer customer = new customer();
            customer.id = "customer_1";
            customer.command = customerCommand.CMMDEXPR;
            customer.customer_number = promotionRequest.CIFNumber;
            customer.contract = contract;

            applicationType application = new applicationType();

            application.application_type = applicationTypeApplication_type.APTPISSA;
            application.application_flow_id = 1014;
            application.application_status = applicationTypeApplication_status.APST0006;
            application.operator_id = "QLRR2";
            application.institution_id = 1001;
            application.agent_idSpecified = true;
            application.agent_id = 70000010;
            application.customer_typeSpecified = true;
            application.customer_type = applicationTypeCustomer_type.ENTTPERS;
            application.customer = customer;

            applicationIssRequest request = new applicationIssRequest(application);
            return request;
        }

        private static applicationIssRequest CreateRequest(ApplicationData applicationRequest)
        {
            #region CARDS

            sec_word word = new sec_word();
            word.secret_question = "SEQUWORD";
            word.secret_answer = "CCDE";

            notification notification = new notification();
            notification.command = notificationCommand.CMMDCRUP;
            notification.delivery_channel = 3;  // SMS
            notification.delivery_address = !string.IsNullOrEmpty(applicationRequest.DeliveryAddress) ? applicationRequest.DeliveryAddress : "..";
            notification.is_active = 1;

            address_name cardHolderAddressName = new address_name();
            cardHolderAddressName.region = !string.IsNullOrEmpty(applicationRequest.AddressRegion) ? applicationRequest.AddressRegion : "..";
            cardHolderAddressName.city = !string.IsNullOrEmpty(applicationRequest.AddressCity) ? applicationRequest.AddressCity : "..";
            cardHolderAddressName.street = !string.IsNullOrEmpty(applicationRequest.AddressStreet) ? applicationRequest.AddressStreet : "..";
            cardHolderAddressName.language = address_nameLanguage.LANGVNM;

            address cardHolderAddress = new address();
            cardHolderAddress.commandSpecified = true;
            cardHolderAddress.command = addressCommand.CMMDCRUP;
            cardHolderAddress.address_type = applicationRequest.AddressType;

            cardHolderAddress.country = "704";
            cardHolderAddress.postal_code = !string.IsNullOrEmpty(applicationRequest.CardDeliveryAddressPostalCode) ? applicationRequest.CardDeliveryAddressPostalCode : "....";
            cardHolderAddress.region_code = !string.IsNullOrEmpty(applicationRequest.CardDeliveryAddressRegionCode) ? applicationRequest.CardDeliveryAddressRegionCode : "....";
            cardHolderAddress.address_name = new[] { cardHolderAddressName };

            cardholder cardholder = new cardholder();
            cardholder.commandSpecified = true;
            cardholder.command = cardholderCommand.CMMDCRUP;
            cardholder.cardholder_name = FunctionBase.GetEmbossingName(applicationRequest.FullName);
            cardholder.sec_word = new[] { word };
            cardholder.notification = new[] { notification };
            cardholder.address = new[] { cardHolderAddress };

            card card = new card();
            card.id = "card_1";
            card.commandSpecified = true;
            card.command = cardCommand.CMMDCRUP;
            card.card_typeSpecified = true;
            card.card_type = 8017;  // CFC CREDIT CARD
            card.card_delivery_channelSpecified = true;
            card.card_delivery_channel = cardCard_delivery_channel.CRDC5003;
            card.category = "CRCG0800"; // Primary
            if (applicationRequest.IsNew)
            {
                card.card_status = "CSTS0018"; // Personification waiting
            }
            else
            {
                card.card_number = applicationRequest.CardNumber; //--add
            }
            card.cardholder = cardholder;

            if (!applicationRequest.IsNew)
            {
                card.card_number = applicationRequest.CardNumber; //--add
            }
            card.cardholder = cardholder;

            #endregion CARDS

            #region ACCOUNTS

            account_object accountObject = new account_object();
            accountObject.ref_id = "card_1";
            accountObject.account_link_flag = 1;
            accountObject.is_atm_defaultSpecified = true;
            accountObject.is_atm_default = 1;
            accountObject.is_pos_defaultSpecified = true;
            accountObject.is_pos_default = 1;

            account account = new account();
            account.id = "account_1";
            account.commandSpecified = true;
            account.command = applicationRequest.IsNew ? accountCommand.CMMDCRPR : accountCommand.CMMDCRUP;
            account.currency = "704";
            account.account_type = "ACTP0130";  // Credit account
            account.account_object = new[] { accountObject };
            if (!applicationRequest.IsNew)
            {
                account.account_number = applicationRequest.AccountNumber; //--add
            }

            #region Thêm payment_order và flexible_field

            payment_order paymentOrder = new payment_order();
            paymentOrder.id = "payment_order_1";
            paymentOrder.command = payment_orderCommand.CMMDCRUP;
            paymentOrder.payment_purpose_id = 70000001;
            paymentOrder.payment_date = DateTime.Now;
            paymentOrder.is_payment_order_template = 1;

            payment_parameter paramTransferBankName = new payment_parameter();
            paramTransferBankName.id = "payment_parameter_1";
            paramTransferBankName.payment_parameter_name = "CBS_TRANSFER_BANK_NAME";
            paramTransferBankName.payment_parameter_value = "None";

            payment_parameter paramTransferBankBranchName = new payment_parameter();
            paramTransferBankBranchName.id = "payment_parameter_2";
            paramTransferBankBranchName.payment_parameter_name = "CBS_TRANSFER_BANK_BRANCH_NAME";
            paramTransferBankBranchName.payment_parameter_value = "None";

            payment_parameter paramTransferRecipientAccount = new payment_parameter();
            paramTransferRecipientAccount.id = "payment_parameter_3";
            paramTransferRecipientAccount.payment_parameter_name = "CBS_TRANSFER_RECIPIENT_ACCOUNT";
            paramTransferRecipientAccount.payment_parameter_value = "None";

            payment_parameter paramCardHolderName = new payment_parameter();
            paramCardHolderName.id = "payment_parameter_4";
            paramCardHolderName.payment_parameter_name = "CARDHOLDER_NAME";
            paramCardHolderName.payment_parameter_value = !string.IsNullOrEmpty(applicationRequest.PaymentParameter) ? applicationRequest.PaymentParameter : "\"\"";

            paymentOrder.payment_parameter = new[] { paramTransferBankName, paramTransferBankBranchName, paramTransferRecipientAccount, paramCardHolderName };
            account.payment_order = new[] { paymentOrder };

            flexible_field flexiblePayType = new flexible_field();
            flexiblePayType.flexible_field_name = "CST_MAD_PAY_TYPE";
            flexiblePayType.flexible_field_value = "None";

            flexible_field flexibleDirectDebit = new flexible_field();
            flexibleDirectDebit.flexible_field_name = "CST_DIRECT_DEBIT_DATE";
            flexibleDirectDebit.flexible_field_value = DateTime.ParseExact(applicationRequest.DirectDebitDate, "yyyyMMdd", null).ToString("yyyy-MM-dd");
            account.flexible = new[] { flexiblePayType, flexibleDirectDebit };

            #endregion Thêm payment_order và flexible_field

            #endregion ACCOUNTS

            #region SERVICES

            attribute_char attributeChar = new attribute_char();
            attributeChar.value = 10002287;
            attributeChar.attribute_value_char = "STDM5003";

            attribute_fee fee = new attribute_fee();
            fee.value = 10000395;   // Limit value
            fee.fee_base_calc = attribute_feeFee_base_calc.FEEB0001;
            fee.fee_rate_calc = attribute_feeFee_rate_calc.FEEM0002;
            fee.fee_fixed_valueSpecified = true;
            fee.fee_fixed_value = applicationRequest.ApproveLimit.ToString(CultureInfo.InvariantCulture); // Credit Limit
            fee.currency = "704";

            shift shiftDay = new shift();
            shiftDay.shift_type = "CSHTMDAY";
            shiftDay.shift_priority = 10;
            shiftDay.shift_sign = 1;
            shiftDay.shift_length_type = "LNGT0002";
            shiftDay.shift_length = applicationRequest.ShiftLength;    // Account Billing Cycle

            shift shiftMonth = new shift();
            shiftMonth.shift_type = "CSHTPERD";
            shiftMonth.shift_priority = 20;
            shiftMonth.shift_sign = -1; // Add 1, sub -1
            shiftMonth.shift_length_type = "LNGT0002";
            shiftMonth.shift_length = applicationRequest.IsDigitalCard ? 0 : 1; //IsDigital Card is 0, else 1

            attribute_cycle attributeCycle = new attribute_cycle();
            attributeCycle.value = 10000381;   // Invoicing period
            attributeCycle.cycle_start_dateSpecified = true;
            attributeCycle.cycle_start_date = DateTime.Now;    // Account Open Date
            attributeCycle.cycle_lengthSpecified = true;
            attributeCycle.cycle_length = 1;
            attributeCycle.cycle_length_typeSpecified = true;
            attributeCycle.cycle_length_type = attribute_cycleCycle_length_type.LNGT0002;
            attributeCycle.shift = new[] { shiftDay, shiftMonth };

            service_object serviceObject = new service_object();
            serviceObject.ref_id = "account_1";
            serviceObject.attribute_char = new[] { attributeChar };
            serviceObject.attribute_fee = new[] { fee };
            serviceObject.attribute_cycle = new[] { attributeCycle };

            service serviceAccountCredit = new service();
            serviceAccountCredit.value = 70000018;   // Credit service
            serviceAccountCredit.service_object = new[] { serviceObject };

            service serviceAccountMaintenance = new service();
            serviceAccountMaintenance.value = 70000001; // Account Maintenance
            serviceAccountMaintenance.service_object = new[]
            {
                new service_object { ref_id = "account_1" }
            };

            service serviceCardMaintenance = new service();
            serviceCardMaintenance.value = 70000002; // Card Maintenance
            serviceCardMaintenance.service_object = new[]
            {
                new service_object { ref_id = "card_1" }
            };

            service serviceCardSMSNotification = new service();
            serviceCardSMSNotification.value = 70000003; // Card SMS Notification
            serviceCardSMSNotification.service_object = new[]
            {
                new service_object { ref_id = "card_1" }
            };

            service serviceCustomerSMSNotification = new service();
            serviceCustomerSMSNotification.value = 70000008; // Customer SMS Notification
            serviceCustomerSMSNotification.service_object = new[]
            {
                new service_object { ref_id = "customer_1" }
            };

            service serviceDigitalCard = new service();
            serviceDigitalCard.value = 70000142; // Digitalcard
            serviceDigitalCard.service_object = new[]
            {
                new service_object { ref_id = "account_1" }
            };

            #endregion SERVICES

            #region CONTRACT

            contract contract = new contract();
            contract.commandSpecified = true;
            contract.command = contractCommand.CMMDCREX;
            contract.contract_typeSpecified = true;
            contract.contract_type = contractContract_type.CNTPBANK;
            contract.product_idSpecified = true;
            contract.product_id = applicationRequest.SchemeCode; // Scheme Credit Code
            contract.card = new[] { card };
            contract.account = new[] { account };
            contract.service = new[]
            {
                serviceAccountCredit,
                serviceAccountMaintenance,
                //serviceAccountDPP,
                serviceCardMaintenance,
                serviceCardSMSNotification,
                serviceCustomerSMSNotification
            };

            if (applicationRequest.IsDigitalCard)
            {
                contract.service = contract.service.Concat(new[] { serviceDigitalCard }).ToArray();
            }

            #endregion CONTRACT

            #region PERSON

            person_name personName = new person_name();
            personName.language = person_nameLanguage.LANGENG;
            personName.surname = applicationRequest.SurName;
            personName.first_name = applicationRequest.FirstName;

            identity_card identityCard = new identity_card();
            identityCard.command = identity_cardCommand.CMMDCRUP;
            identityCard.id_type = identity_cardId_type.IDTP0045;
            identityCard.id_number = applicationRequest.IdNumber;
            identityCard.id_issue_dateSpecified = true;
            identityCard.id_issue_date = applicationRequest.IssueDatetime;

            person person = new person();
            person.command = personCommand.CMMDCRUP;
            person.birthdaySpecified = true;
            person.birthday = applicationRequest.BirthDatetime;
            person.genderSpecified = true;
            person.gender = applicationRequest.Gender;
            person.person_name = new[] { personName };
            person.identity_card = new[] { identityCard };

            #endregion PERSON

            #region CONTACTS

            contact_data contactDataPrimary = new contact_data();
            contactDataPrimary.commun_method = contact_dataCommun_method.CMNM0001; // Phone Number
            contactDataPrimary.commun_address = !string.IsNullOrEmpty(applicationRequest.MobileNoCnttprmc) ? applicationRequest.MobileNoCnttprmc : "\"\"";

            contact_data contactEmailNotification = new contact_data();
            contactEmailNotification.commun_method = contact_dataCommun_method.CMNM0002; // Email
            contactEmailNotification.commun_address = !string.IsNullOrEmpty(applicationRequest.Email) ? applicationRequest.Email : "\"\"";

            contact contactPrimary = new contact();
            contactPrimary.command = contactCommand.CMMDCRUP;
            contactPrimary.contact_type = contactContact_type.CNTTPRMC; // Primary
            contactPrimary.preferred_langSpecified = true;
            contactPrimary.preferred_lang = contactPreferred_lang.LANGENG;
            contactPrimary.contact_data = new[] { contactDataPrimary, contactEmailNotification };

            contact_data contactPhoneNotification = new contact_data();
            contactPhoneNotification.commun_method = contact_dataCommun_method.CMNM0001; // Phone Number
            contactPhoneNotification.commun_address = !string.IsNullOrEmpty(applicationRequest.MobileNoCnttntfc) ? applicationRequest.MobileNoCnttntfc : "\"\"";

            contact contactNotification = new contact();
            contactNotification.command = contactCommand.CMMDCRUP;
            contactNotification.contact_type = contactContact_type.CNTTNTFC;    // Notification
            contactNotification.preferred_langSpecified = true;
            contactNotification.preferred_lang = contactPreferred_lang.LANGENG;
            contactNotification.contact_data = new[] { contactPhoneNotification, contactEmailNotification };

            #endregion CONTACTS

            #region ADDRESS

            address_name addressName = new address_name();
            addressName.region = !string.IsNullOrEmpty(applicationRequest.RegionAdtphome) ? applicationRequest.RegionAdtphome : "..";
            addressName.city = !string.IsNullOrEmpty(applicationRequest.CityAdtphome) ? applicationRequest.CityAdtphome : "..";
            addressName.street = !string.IsNullOrEmpty(applicationRequest.StreetAdtphome) ? applicationRequest.StreetAdtphome : "..";
            addressName.language = address_nameLanguage.LANGVNM;

            address address = new address();
            address.commandSpecified = true;
            address.command = addressCommand.CMMDCRUP;
            address.address_type = "ADTPHOME";
            address.country = "704";
            address.postal_code = !string.IsNullOrEmpty(applicationRequest.PostalCodeAdtphome) ? applicationRequest.PostalCodeAdtphome : "....";
            address.region_code = !string.IsNullOrEmpty(applicationRequest.RegionCodeAdtphome) ? applicationRequest.RegionCodeAdtphome : "....";
            address.address_name = new[] { addressName };

            address_name addressAdtplglaName = new address_name();
            addressAdtplglaName.region = !string.IsNullOrEmpty(applicationRequest.RegionAdtplgla) ? applicationRequest.RegionAdtplgla : "..";
            addressAdtplglaName.city = !string.IsNullOrEmpty(applicationRequest.CityAdtplgla) ? applicationRequest.CityAdtplgla : "..";
            addressAdtplglaName.street = !string.IsNullOrEmpty(applicationRequest.StreetAdtplgla) ? applicationRequest.StreetAdtplgla : "..";
            addressAdtplglaName.language = address_nameLanguage.LANGVNM;

            address addressAdtplgla = new address();
            addressAdtplgla.commandSpecified = true;
            addressAdtplgla.command = addressCommand.CMMDCRUP;
            addressAdtplgla.address_type = "ADTPLGLA";
            addressAdtplgla.country = "704";
            addressAdtplgla.postal_code = !string.IsNullOrEmpty(applicationRequest.PostalCodeAdtplgla) ? applicationRequest.PostalCodeAdtplgla : "....";
            addressAdtplgla.region_code = !string.IsNullOrEmpty(applicationRequest.RegionCodeAdtplgla) ? applicationRequest.RegionCodeAdtplgla : "....";
            addressAdtplgla.address_name = new[] { addressAdtplglaName };

            address_name addressAdtpbsnaName = new address_name();
            addressAdtpbsnaName.region = !string.IsNullOrEmpty(applicationRequest.RegionAdtpbsna) ? applicationRequest.RegionAdtpbsna : "..";
            addressAdtpbsnaName.city = !string.IsNullOrEmpty(applicationRequest.CityAdtpbsna) ? applicationRequest.CityAdtpbsna : "..";
            addressAdtpbsnaName.street = !string.IsNullOrEmpty(applicationRequest.StreetAdtpbsna) ? applicationRequest.StreetAdtpbsna : "..";
            addressAdtpbsnaName.language = address_nameLanguage.LANGVNM;

            address addressAdtpbsna = new address();
            addressAdtpbsna.commandSpecified = true;
            addressAdtpbsna.command = addressCommand.CMMDCRUP;
            addressAdtpbsna.address_type = "ADTPBSNA";
            addressAdtpbsna.country = "704";
            addressAdtpbsna.postal_code = !string.IsNullOrEmpty(applicationRequest.PostalCodeAdtpbsna) ? applicationRequest.PostalCodeAdtpbsna : "....";
            addressAdtpbsna.region_code = !string.IsNullOrEmpty(applicationRequest.RegionCodeAdtpbsna) ? applicationRequest.RegionCodeAdtpbsna : "....";
            addressAdtpbsna.address_name = new[] { addressAdtpbsnaName };

            #endregion ADDRESS

            customer customer = new customer();
            customer.id = "customer_1";
            customer.command = applicationRequest.IsNew ? customerCommand.CMMDCRPR : customerCommand.CMMDCREX;
            customer.customer_number = applicationRequest.CIFNumber.ToString();
            customer.customer_categorySpecified = true;
            customer.customer_category = customerCustomer_category.CCTGORDN;
            customer.customer_relationSpecified = true;
            customer.customer_relation = customerCustomer_relation.RSCBEXTR;
            customer.nationality = "704";
            customer.contract = contract;
            customer.person = person;
            customer.contact = new[] { contactPrimary, contactNotification };
            customer.address = new[] { address, addressAdtplgla, addressAdtpbsna };
            customer.employment_status = customerEmployment_status.CSESEMPL;

            #region Thêm flexible_field

            flexible_field flexibleCompany = new flexible_field();
            flexibleCompany.flexible_field_name = "CST_CFC_COMPANY_NAME";
            flexibleCompany.flexible_field_value = "null";

            flexible_field flexibleReferenceName = new flexible_field();
            flexibleReferenceName.flexible_field_name = "CST_REFERENCE_NAME";
            flexibleReferenceName.flexible_field_value = applicationRequest.CstReferenceName;

            flexible_field flexibleReferenceRelation = new flexible_field();
            flexibleReferenceRelation.flexible_field_name = "CST_REFERENCE_RELATION";
            flexibleReferenceRelation.flexible_field_value = "50025230";

            flexible_field flexibleReferencePhone = new flexible_field();
            flexibleReferencePhone.flexible_field_name = "CST_REFERENCE_PHONE";
            flexibleReferencePhone.flexible_field_value = applicationRequest.CstReferencePhoneNum;

            flexible_field flexibleIssuePlace = new flexible_field();
            flexibleIssuePlace.flexible_field_name = "CST_ID_ISSUE_PLACE";
            flexibleIssuePlace.flexible_field_value = applicationRequest.CstIdIssuePlace;

            customer.flexible = new[] { flexibleCompany, flexibleReferenceName, flexibleReferenceRelation, flexibleReferencePhone, flexibleIssuePlace };

            #endregion Thêm flexible_field

            applicationType application = new applicationType();
            application.institution_id = 1001;
            application.application_flow_id = 1001; // 1001 Create new customer or contract for Credit
            application.agent_idSpecified = true;
            application.agent_id = 70000010;
            application.operator_id = "90132022";
            application.customer_typeSpecified = true;
            application.customer_type = applicationTypeCustomer_type.ENTTPERS;
            application.customer = customer;
            application.application_number = applicationRequest.ApplicationNumber;
            application.application_status = applicationTypeApplication_status.APST0006;
            application.application_type = applicationTypeApplication_type.APTPISSA;

            applicationIssRequest request = new applicationIssRequest(application);
            return request;
        }

        private static applicationIssRequest CreateUpdateDeliveryAddressRequest(CmsIssuePlasticCardRequest applicationRequest)
        {
            applicationType application = new applicationType
            {
                application_type = applicationTypeApplication_type.APTPISSA,
                application_flow_id = 1013,
                application_status = applicationTypeApplication_status.APST0006,
                customer_typeSpecified = true,
                operator_id = "admin",
                institution_id = 1001,
                agent_id = 70000010,
                agent_idSpecified = true,
                customer_type = applicationTypeCustomer_type.ENTTPERS,
                customer = new customer
                {
                    command = customerCommand.CMMDEXPR,
                    customer_number = FunctionBase.ToString(applicationRequest.CustomerNumber),
                    //employment_status = customerEmployment_status.CSESEMPL, // ?
                    contract = new contract
                    {
                        command = contractCommand.CMMDEXPR,
                        commandSpecified = true,
                        card = new card[]
                        {
                            new card
                            {
                                id = "card_1",
                                command = cardCommand.CMMDEXPR,
                                commandSpecified = true,
                                card_number = applicationRequest.FullCardNumber,
                                cardholder = new cardholder
                                {
                                    commandSpecified = true,
                                    command = cardholderCommand.CMMDEXUP,
                                    address = new address[]
                                    {
                                        new address
                                        {
                                            command = addressCommand.CMMDCRUP,
                                            commandSpecified = true,
                                            address_type = "ADTPBSNA",
                                            country = "704",
                                            address_name = new address_name[]
                                            {
                                                new address_name
                                                {
                                                    region = applicationRequest.Address.District,
                                                    city = applicationRequest.Address.City,
                                                    street = applicationRequest.Address.Ward,
                                                    language = address_nameLanguage.LANGVNM,
                                                },
                                            },
                                            house = applicationRequest.Address.House,
                                            postal_code = "700000",
                                            region_code = "VN",
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            };

            applicationIssRequest request = new applicationIssRequest(application);
            return request;
        }

        private static applicationIssRequest CreateIssuePlasticCardRequest(CmsIssuePlasticCardRequest applicationRequest)
        {
            applicationType application = new applicationType
            {
                application_type = applicationTypeApplication_type.APTPISSA,
                application_flow_id = 5,
                application_status = applicationTypeApplication_status.APST0006,
                operator_id = "admin",
                institution_id = 1001,
                agent_id = 70000010,
                agent_idSpecified = true,
                customer_typeSpecified = true,
                customer_type = applicationTypeCustomer_type.ENTTPERS,
                customer = new customer
                {
                    command = customerCommand.CMMDEXPR,
                    customer_number = FunctionBase.ToString(applicationRequest.CustomerNumber),
                    contract = new contract
                    {
                        command = contractCommand.CMMDEXPR,
                        commandSpecified = true,
                        card = new card[]
                        {
                            new card
                            {
                                command = cardCommand.CMMDEXUP,
                                commandSpecified = true,
                                card_number = applicationRequest.FullCardNumber,
                                card_type = 8017,
                                card_typeSpecified = true,
                                category = "CRCG0800",
                                card_blank_type = 7041,
                                card_blank_typeSpecified = true,
                                expiration_date_rule = "EDRLOEXP",
                                reissue_command = cardReissue_command.RCMDOLDN,
                                reissue_commandSpecified = true,
                                cardholder = new cardholder
                                {
                                    command = cardholderCommand.CMMDEXUP,
                                    commandSpecified = true,
                                }
                            }
                        },
                    },
                }
            };

            applicationIssRequest request = new applicationIssRequest(application);
            return request;
        }

        private static applicationIssRequest CreateRenewCardRequest(CmsIssuePlasticCardRequest applicationRequest)
        {
            applicationType application = new applicationType
            {
                application_type = applicationTypeApplication_type.APTPISSA,
                application_flow_id = 5,
                application_status = applicationTypeApplication_status.APST0006,
                operator_id = "admin",
                institution_id = 1001,
                agent_id = 70000010,
                agent_idSpecified = true,
                customer_typeSpecified = true,
                customer_type = applicationTypeCustomer_type.ENTTPERS,
                customer = new customer
                {
                    command = customerCommand.CMMDEXPR,
                    customer_number = FunctionBase.ToString(applicationRequest.CustomerNumber),
                    contract = new contract
                    {
                        command = contractCommand.CMMDEXPR,
                        commandSpecified = true,
                        card = new card[]
                        {
                            new card
                            {
                                command = cardCommand.CMMDEXUP,
                                commandSpecified = true,
                                card_number = applicationRequest.FullCardNumber,
                                card_type = 8017,
                                card_typeSpecified = true,
                                category = "CRCG0800",
                                card_blank_type = 7041,
                                card_blank_typeSpecified = true,
                                expiration_date_rule = "EDRLOEXP",
                                reissue_command = cardReissue_command.RCMDOLDN,
                                reissue_commandSpecified = true,
                                cardholder = new cardholder
                                {
                                    command = cardholderCommand.CMMDEXUP,
                                    commandSpecified = true,
                                }
                            }
                        },
                    },
                }
            };

            applicationIssRequest request = new applicationIssRequest(application);
            return request;
        }

        public bool UpdateDeliveryAddress(CmsIssuePlasticCardRequest req)
        {
            applicationIssRequest request = CreateUpdateDeliveryAddressRequest(req);
            if (ToXML(request, out string content) == false)
            {
                return false;
            }

            string result = Post(ApplicationServiceURL, content, ContentEnum.SOAP);

            LogController.LogTrace(RequestID, new
            {
                api = "UpdateDeliveryAddress",
                req = content,
                res = result,
            }, ContentEnum.JSON);

            /* deserialize Soap Response Message */
            if (FromXML(result, out XmlDocument documentRes) == false)
            {
                LogController.LogTrace(RequestID, $"Response XML for UpdateDeliveryAddress not well form.");
                return false;
            }

            XmlNodeList faultCodes = documentRes.GetElementsByTagName("faultcode");
            return faultCodes.Count == 0;
        }

        public bool CardRenewal(CmsIssuePlasticCardRequest req)
        {
            applicationIssRequest request = CreateRenewCardRequest(req);
            if (ToXML(request, out string content) == false)
            {
                return false;
            }

            string result = Post(ApplicationServiceURL, content, ContentEnum.SOAP);

            LogController.LogTrace(RequestID, new
            {
                api = "RenewCard",
                req = content,
                res = result,
            }, ContentEnum.JSON);

            /* deserialize Soap Response Message */
            if (FromXML(result, out XmlDocument documentRes) == false)
            {
                LogController.LogTrace(RequestID, $"Response XML for UpdateDeliveryAddress not well form.");
                return false;
            }

            XmlNodeList faultCodes = documentRes.GetElementsByTagName("faultcode");
            //reissueCardId = GetFirstElementText(documentRes, "reissue_card_id");
            //sequentialNumber = GetFirstElementText(documentRes, "sequential_number");
            return faultCodes.Count == 0;
        }

        public bool IssuePlasticCard(CmsIssuePlasticCardRequest req, out string reissueCardId, out string sequentialNumber)
        {
            reissueCardId = string.Empty;
            sequentialNumber = string.Empty;

            applicationIssRequest request = CreateIssuePlasticCardRequest(req);
            if (ToXML(request, out string content) == false)
            {
                return false;
            }

            content = content.Replace("<employment_status>CSESEMPL</employment_status>", "");
            string result = Post(ApplicationServiceURL, content, ContentEnum.SOAP);

            LogController.LogTrace(RequestID, new
            {
                api = "IssuePlasticCard",
                req = content,
                res = result,
            }, ContentEnum.JSON);

            /* deserialize Soap Response Message */
            if (FromXML(result, out XmlDocument documentRes) == false)
            {
                LogController.LogTrace(RequestID, $"Response XML for IssuePlasticCard not well form.");
                return false;
            }

            XmlNodeList faultCodes = documentRes.GetElementsByTagName("faultcode");
            reissueCardId = GetFirstElementText(documentRes, "reissue_card_id");
            sequentialNumber = GetFirstElementText(documentRes, "sequential_number");
            return faultCodes.Count == 0;
        }

        private static string GetFirstElementText(XmlDocument doc, string tagName)
        {
            try
            {
                return doc.GetElementsByTagName(tagName).Item(0).InnerText.Trim();
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return string.Empty;
            }
        }

        private static bool ToXML(applicationIssRequest request, out string content)
        {
            try
            {
                string xml = FunctionBase.SerializeToXML(request);
                XmlDocument document = new XmlDocument();
                document.LoadXml(xml);

                if (document.DocumentElement != null)
                {
                    string applicationXml = document.DocumentElement.InnerXml;
                    content =
                        $@"<S:Envelope xmlns:S='http://schemas.xmlsoap.org/soap/envelope/'>
                            <S:Body>{applicationXml}</S:Body>
                        </S:Envelope>";

                    return true;
                }
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }

            content = string.Empty;
            return false;
        }

        private static bool FromXML(string content, out XmlDocument document)
        {
            try
            {
                document = new XmlDocument();
                document.LoadXml(content);

                return true;
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }

            document = null;
            return false;
        }

        #endregion Card Process

        #region Transactions ATM POS ECOM ...

        public bool UpdateCardECOMStatus(ECOMData eCOMData)
        {
            bool result;
            if (eCOMData.IsOn)
            {
                result = RemoveTransactionRestriction(eCOMData.CardID, eCOMData.MemNumber.ToString(), eCOMData.Maker, restrictionTransType.ECOM);
            }
            else
            {
                result = DoAddTransactionRestriction(eCOMData, restrictionTransType.ECOM);
            }

            return result;
        }

        public bool RemoveTransactionRestriction(string cardId, string memNumber, string note, restrictionTransType transType)
        {
            doRemoveTransactionRestrictionRequest request = new doRemoveTransactionRestrictionRequest();
            request.Item = cardId;
            request.ItemElementName = ItemChoiceType4.cardId;
            request.memNumber = FunctionBase.ConvertToInteger(memNumber);
            request.transType = transType;
            request.note = note;

            CmsSvngChannel client = CreateChannel<CmsSvngChannel>(PaymentServiceURL, BasicHttpSecurityMode.None);
            if (client == null)
            {
                return false;
            }
            OperationContext context = new OperationContext(client);
            SoapSecurityHeader soapSecurityHeader = new SoapSecurityHeader(PaymentServiceUsername, PaymentServicePassword);
            context.OutgoingMessageHeaders.Add(soapSecurityHeader);
            OperationContext.Current = context;

            doRemoveTransactionRestrictionResponse response = client.doRemoveTransactionRestriction(new doRemoveTransactionRestrictionRequest1(request)).doRemoveTransactionRestrictionResponse;

            LogController.LogTrace(RequestID, new
            {
                api = "doRemoveTransactionRestriction",
                req = request,
                res = response,
            }, ContentEnum.JSON);
            return response.status == 0 &&
                   (response.errorCode == errorCodeType.SUCCESS || response.errorDesc == "No restrictions found on given card number.");
        }

        public bool DoAddTransactionRestriction(ECOMData eCOMData, restrictionTransType transType)
        {
            doAddTransactionRestrictionRequest request = new doAddTransactionRestrictionRequest();
            request.Item = eCOMData.CardID;
            request.ItemElementName = ItemChoiceType3.cardId;
            //Set default from, to date.
            request.fromDate = DateTime.Now;
            request.toDate = new DateTime(2099, 1, 1);
            //
            request.memNumber = eCOMData.MemNumber;
            request.transType = transType;
            request.note = eCOMData.Maker;

            CmsSvngChannel client = CreateChannel<CmsSvngChannel>(PaymentServiceURL, BasicHttpSecurityMode.None);
            if (client == null)
            {
                return false;
            }

            OperationContext context = new OperationContext(client);
            SoapSecurityHeader soapSecurityHeader = new SoapSecurityHeader(PaymentServiceUsername, PaymentServicePassword);
            context.OutgoingMessageHeaders.Add(soapSecurityHeader);
            OperationContext.Current = context;

            doAddTransactionRestrictionResponse response = client.doAddTransactionRestriction(new doAddTransactionRestrictionRequest1(request)).doAddTransactionRestrictionResponse;
            LogController.LogTrace(RequestID, $"Response AddTransactionRestriction {response.errorCode}:{response.errorDesc}");
            return (response.errorCode == errorCodeType.SUCCESS);
        }

        public bool GetCardInfoRequest(string cardID, out ECOMCardData eCOMCardData)
        {
            eCOMCardData = new ECOMCardData();
            CmsSvngChannel client = CreateChannel<CmsSvngChannel>(PaymentServiceURL, BasicHttpSecurityMode.None);
            if (client == null)
            {
                return false;
            }

            OperationContext context = new OperationContext(client);
            SoapSecurityHeader soapSecurityHeader = new SoapSecurityHeader(PaymentServiceUsername, PaymentServicePassword);
            context.OutgoingMessageHeaders.Add(soapSecurityHeader);
            OperationContext.Current = context;

            getCardInfoRequest request = new getCardInfoRequest();
            request.Items = new[] { cardID };
            request.ItemsElementName = new[] { ItemsChoiceType3.cardId };

            getCardInfoResponse response = client
                .getCardInfo(new getCardInfoRequest1(request))
                .getCardInfoResponse;
            if (response.errorCode == errorCodeType.SUCCESS)
            {
                eCOMCardData.CardID = response.cardId;
                eCOMCardData.MemNumber = response.memNumber;
                eCOMCardData.CardStatus = response.cardStatusDesc;
                eCOMCardData.AccountStatus = GetAccountStatus(response);
                eCOMCardData.ExpirationDate = response.expirationDate;
                eCOMCardData.AccountNumber = response.cardAccounts != null ? response.cardAccounts.FirstOrDefault() : string.Empty;

                bool result = GetTransactionRestrictions(cardID, eCOMCardData.MemNumber.ToString(),
                    out getTransactionRestrictionsResponse response1);

                if (result)
                {
                    // EcomOn: response.restrictions == null or not found transType == ECOM
                    // EcomOff: response.restrictions found transType == ECOM
                    if (response1.restrictions == null)
                    {
                        eCOMCardData.EcomStatus = true;
                        return true;
                    }

                    eCOMCardData.EcomStatus = response1.restrictions.All(e => e.transType != restrictionTransType.ECOM);
                    return true;
                }

                eCOMCardData.EcomStatus = false;
                return false;
            }

            return false;
        }

        public bool GetTransactionRestrictions(string cardID, string memNumber, out getTransactionRestrictionsResponse response)
        {
            response = null;

            getTransactionRestrictionsRequest request = new getTransactionRestrictionsRequest();
            request.Item = cardID;
            request.ItemElementName = ItemChoiceType23.cardId;
            request.memNumber = memNumber;

            CmsSvngChannel client = CreateChannel<CmsSvngChannel>(PaymentServiceURL, BasicHttpSecurityMode.None);
            if (client == null)
            {
                return false;
            }
            OperationContext context = new OperationContext(client);
            SoapSecurityHeader soapSecurityHeader = new SoapSecurityHeader(PaymentServiceUsername, PaymentServicePassword);
            context.OutgoingMessageHeaders.Add(soapSecurityHeader);
            OperationContext.Current = context;

            response = client
                .getTransactionRestrictions(new getTransactionRestrictionsRequest1(request))
                .getTransactionRestrictionsResponse;

            LogController.LogTrace(RequestID, new
            {
                api = "getTransactionRestrictions",
                req = request,
                res = response,
            }, ContentEnum.JSON);
            return response.status == 0 && response.errorCode == errorCodeType.SUCCESS;
        }

        public bool GetRestrictionsHistoryRequest(
            string cardID,
            string memNumber,
            DateTime fromDate,
            DateTime toDate,
            out List<RestrictionsHistoryData> restrictionsHistoryData)
        {
            restrictionsHistoryData = new List<RestrictionsHistoryData>();

            CmsSvngChannel client = CreateChannel<CmsSvngChannel>(PaymentServiceURL, BasicHttpSecurityMode.None);
            if (client == null)
            {
                return false;
            }

            OperationContext context = new OperationContext(client);
            SoapSecurityHeader soapSecurityHeader = new SoapSecurityHeader(PaymentServiceUsername, PaymentServicePassword);
            context.OutgoingMessageHeaders.Add(soapSecurityHeader);
            OperationContext.Current = context;

            getRestrictionsHistoryRequest request = new getRestrictionsHistoryRequest();
            request.Item = cardID;
            request.ItemElementName = ItemChoiceType25.cardId;
            request.fromDate = fromDate;
            request.toDate = toDate;
            request.toDateSpecified = true;
            request.memNumber = memNumber;

            getRestrictionsHistoryResponse response = client
                .getRestrictionsHistory(new getRestrictionsHistoryRequest1(request))
                .getRestrictionsHistoryResponse;
            if (response.errorCode == errorCodeType.SUCCESS)
            {
                if (response.restrictions != null)
                {
                    restrictionsHistoryData = response.restrictions.Select(e => new RestrictionsHistoryData()
                    {
                        DateTime = FunctionBase.ConvertToLong(e.date.FormatDateTime()),
                        Channel = e.transType.ToString(),
                        Marker = (e.user == "Gate" && !string.IsNullOrEmpty(e.description)) ? e.description : e.user,
                        Status = e.action == "REMOVE"
                    }).ToList();
                }

                return true;
            }
            return false;
        }

        private string GetAccountStatus(getCardInfoResponse response)
        {
            if (response.accounts != null && response.accounts.Any())
            {
                //alway get first item
                var account = response.accounts.FirstOrDefault();
                return (account.accountStatus == 0).ToString();
            }
            return "false";
        }

        public bool LockATMPOSTrans(ECOMData eCOMData)
        {
            bool result = false;
            if (FunctionBase.IsNullOrWhiteSpace(eCOMData.RestrictionType))
            {
                foreach (restrictionTransType transType in ATMPOS)
                {
                    eCOMData.Maker = $"Block {nameof(transType)} for activating virtual card";
                    result = DoAddTransactionRestriction(eCOMData, transType);
                }
            }
            else
            {
                string[] restrictionTypes = eCOMData.RestrictionType.Split(',');
                foreach (string item in restrictionTypes)
                {
                    if (FunctionBase.IsInArray(item.ToUpper(), ECOMEnum.POS, ECOMEnum.ATM, ECOMEnum.ECOM))
                    {
                        eCOMData.Maker = $"Block {item} for activating virtual card";
                        result = DoAddTransactionRestriction(eCOMData, ECOMEnum.GetDescription(item.ToUpper()));
                    }
                }
            }

            return result;
        }

        public bool UnLockATMPOSTrans(string cardId, string memNumber, string restrictionType = "")
        {
            bool result = false;
            if (FunctionBase.IsNullOrWhiteSpace(restrictionType))
            {
                foreach (restrictionTransType transType in ATMPOS)
                {
                    string note = $"Block {nameof(transType)} for activating physial card";
                    result = RemoveTransactionRestriction(cardId, memNumber, note, transType);
                }
            }
            else
            {
                string[] restrictionTypes = restrictionType.Split(',');
                foreach (string item in restrictionTypes)
                {
                    if (FunctionBase.IsInArray(item.ToUpper(), ECOMEnum.POS, ECOMEnum.ATM, ECOMEnum.ECOM))
                    {
                        string note = $"Block {item} for activating physial card";
                        result = RemoveTransactionRestriction(cardId, memNumber, note, ECOMEnum.GetDescription(item.ToUpper()));
                    }
                }
            }

            return result;
        }

        #endregion Transactions ATM POS ECOM ...

        #region SMS Post Fee

        public bool PostFeeSMS(string accountNumber, out string operId)
        {
            operId = string.Empty;
            try
            {
                ClearingWSChannel client = CreateChannel<ClearingWSChannel>(PostFeeSMSServiceURL, BasicHttpSecurityMode.None);

                if (client == null)
                {
                    return false;
                }

                OperationContext context = new OperationContext(client);
                OperationContext.Current = context;

                DateTime now = DateTime.Now;
                operation operation = new operation();
                operation.oper_type = "OPTP0119";
                operation.msg_type = "MSGTPRES";
                operation.sttl_type = "STTT0010";
                operation.oper_reason = "FETP7002";
                operation.oper_date = now;
                operation.host_date = now;
                operation.oper_amount = new amount { amount_value = FeeSMS, currency = "704" };
                operation.oper_request_amount = new amount { amount_value = FeeSMS, currency = "704" };
                operation.response_code = "RESP0001";
                operation.status = "OPST0100";
                operation.is_reversal = 0;
                operation.issuer = new participant { inst_id = 1001, network_id = 1001, account_number = accountNumber };

                operationRequest request = new operationRequest();
                request.operation = operation;

                operationResponse response = client.operation(new operationRequest1(request)).operationResponse;
                operId = response.operation_response.oper_id.ToString();
                LogController.LogTrace(RequestID, $"Response {response.operation_response.oper_id}:{response.operation_response.oper_idSpecified}");
            }
            catch (Exception ex)
            {
                LogController.LogError($"Call CMS Post Fee Error with AcoountNumber {accountNumber}: {ex}");
                operId = ex.Message;
                return false;
            }

            return true;
        }

        #endregion SMS Post Fee

        #region Purchase

        public bool Purchase(PurchaseRequestData purchaseData, out PurchaseResponseData purchaseResponse)
        {
            purchaseResponse = new PurchaseResponseData();
            CmsSvngChannel client = CreateChannel<CmsSvngChannel>(PaymentServiceURL, BasicHttpSecurityMode.None);
            if (client == null)
            {
                return false;
            }

            OperationContext context = new OperationContext(client);
            SoapSecurityHeader soapSecurityHeader = new SoapSecurityHeader(PaymentServiceUsername, PaymentServicePassword);
            context.OutgoingMessageHeaders.Add(soapSecurityHeader);
            OperationContext.Current = context;

            doPurchaseRequest request = new doPurchaseRequest();
            request.Item = purchaseData.CardID;
            request.ItemElementName = ItemChoiceType17.cardId;
            request.amount = purchaseData.Amount;
            request.terminalId = purchaseData.TerminalId;
            request.merchantId = purchaseData.MerchantId;
            request.trace = purchaseData.Trace;
            request.expirationDate = purchaseData.DateExpire;
            request.datetime = purchaseData.PaymentDateTime;
            request.datetimeSpecified = true;
            request.currency = "704";
            request.purchaseType = purchaseTypeType.NORMAL;
            request.merchantType = "5999";

            doPurchaseResponse response = new doPurchaseResponse();
            try
            {
                response = client
                .doPurchase(new doPurchaseRequest1(request))
                .doPurchaseResponse;

                if (response != null && response.errorCode == errorCodeType.SUCCESS)
                {
                    purchaseResponse.Status = response.status;
                    purchaseResponse.RefNum = response.refNum;
                    purchaseResponse.AuthId = response.authId;
                    return true;
                }

                LogController.LogTrace(RequestID, $"Response status = {response?.status}: errorCode = {response?.errorCode}: errorDesc = {response?.errorDesc}");
                return false;
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return false;
            }
        }

        public bool PurchaseReversal(PurchaseRequestData purchaseData, out PurchaseResponseData purchaseResponse)
        {
            purchaseResponse = new PurchaseResponseData();
            CmsSvngChannel client = CreateChannel<CmsSvngChannel>(PaymentServiceURL, BasicHttpSecurityMode.None);
            if (client == null)
            {
                return false;
            }

            OperationContext context = new OperationContext(client);
            SoapSecurityHeader soapSecurityHeader = new SoapSecurityHeader(PaymentServiceUsername, PaymentServicePassword);
            context.OutgoingMessageHeaders.Add(soapSecurityHeader);
            OperationContext.Current = context;

            doPurchaseReversalRequest request = new doPurchaseReversalRequest();
            request.ItemElementName = ItemChoiceType18.cardId;
            request.Item = purchaseData.CardID;
            request.amount = purchaseData.Amount;
            request.terminalId = purchaseData.TerminalId;
            request.merchantId = purchaseData.MerchantId;
            request.trace = purchaseData.Trace;
            request.datetime = purchaseData.PaymentDateTime;
            request.datetimeSpecified = true;
            request.refNum = purchaseData.RefNum;
            request.currency = "704";
            request.purchaseType = purchaseTypeType.NORMAL;
            request.merchantType = "5999";

            doPurchaseReversalResponse response = new doPurchaseReversalResponse();
            try
            {
                response = client
                .doPurchaseReversal(new doPurchaseReversalRequest1(request))
                .doPurchaseReversalResponse;

                if (response != null && response.errorCode == errorCodeType.SUCCESS)
                {
                    purchaseResponse.Status = response.status;
                    purchaseResponse.RefNum = response.refNum;
                    return true;
                }

                LogController.LogTrace(RequestID, $"Response status = {response?.status}: errorCode = {response?.errorCode}: errorDesc = {response?.errorDesc}");
                return false;
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return false;
            }
        }

        #endregion Purchase

        #region Sync BO to FE

        public bool UnloadCardData(long cardID, out string accountInfo, out string cardInfo)
        {
            accountInfo = cardInfo = string.Empty;
            CmsSvngChannel client = CreateChannel<CmsSvngChannel>(PaymentServiceURL, BasicHttpSecurityMode.None);
            if (client == null)
            {
                return false;
            }

            OperationContext context = new OperationContext(client);
            SoapSecurityHeader soapSecurityHeader = new SoapSecurityHeader(PaymentServiceUsername, PaymentServicePassword);
            context.OutgoingMessageHeaders.Add(soapSecurityHeader);
            OperationContext.Current = context;

            unloadCardDataRequest request = new unloadCardDataRequest();
            request.includeLimits = false;
            request.Item = cardID;

            unloadCardDataResponse response = client
                .unloadCardData(new unloadCardDataRequest1(request))
                .unloadCardDataResponse;

            accountInfo = response.accountInfo;
            cardInfo = response.cardInfo;

            LogController.LogTrace(RequestID, new
            {
                api = "unloadCardData",
                req = request,
                res = response,
            }, ContentEnum.JSON);
            return response.status == 0 && response.errorCode == errorCodeType.SUCCESS;
        }

        public bool UploadCardData(string accountInfo, string cardInfo)
        {
            CmsSvngChannel client = CreateChannel<CmsSvngChannel>(PaymentServiceURL, BasicHttpSecurityMode.None);
            if (client == null)
            {
                return false;
            }

            OperationContext context = new OperationContext(client);
            SoapSecurityHeader soapSecurityHeader = new SoapSecurityHeader(PaymentServiceUsername, PaymentServicePassword);
            context.OutgoingMessageHeaders.Add(soapSecurityHeader);
            OperationContext.Current = context;

            cardDataItem accountInfoItem = new cardDataItem();
            accountInfoItem.type = cardDataItemType.DBAL;
            accountInfoItem.value = accountInfo;

            cardDataItem cardInfoItem = new cardDataItem();
            cardInfoItem.type = cardDataItemType.CREF;
            cardInfoItem.value = cardInfo;

            cardDataItem[] request = new cardDataItem[]
            {
                accountInfoItem,
                cardInfoItem
            };

            uploadCardDataResponse response = client
                .uploadCardData(new uploadCardDataRequest(request))
                .uploadCardDataResponse;

            LogController.LogTrace(RequestID, new
            {
                api = "uploadCardData",
                req = request,
                res = response,
            }, ContentEnum.JSON);
            return response.status == 0 && response.errorCode == errorCodeType.SUCCESS;
        }

        #endregion Sync BO to FE

        #region FEAT: PRINCIPAL DEBT CONVERSION

        private static applicationIssRequest CreateFasmoRequest(ApplicationData applicationRequest)
        {
            #region ACCOUNTS

            account account = new account
            {
                id = "account_1",
                commandSpecified = true,
                command = accountCommand.CMMDCRUP,
                currency = "704",
                account_type = "ACTP0130"  // Credit account
            };

            #endregion ACCOUNTS

            #region Thêm payment_order và flexible_field

            payment_order paymentOrder = new payment_order
            {
                id = "payment_order_1",
                command = payment_orderCommand.CMMDCRUP,
                payment_purpose_id = 70000001,
                payment_date = DateTime.Now,
                is_payment_order_template = 1
            };

            payment_parameter paramTransferBankName = new payment_parameter
            {
                id = "payment_parameter_1",
                payment_parameter_name = "CBS_TRANSFER_BANK_NAME",
                payment_parameter_value = "None"
            };

            payment_parameter paramTransferBankBranchName = new payment_parameter
            {
                id = "payment_parameter_2",
                payment_parameter_name = "CBS_TRANSFER_BANK_BRANCH_NAME",
                payment_parameter_value = "None"
            };

            payment_parameter paramTransferRecipientAccount = new payment_parameter
            {
                id = "payment_parameter_3",
                payment_parameter_name = "CBS_TRANSFER_RECIPIENT_ACCOUNT",
                payment_parameter_value = "None"
            };

            payment_parameter paramCardHolderName = new payment_parameter
            {
                id = "payment_parameter_4",
                payment_parameter_name = "CARDHOLDER_NAME",
                payment_parameter_value = "None"
            };

            paymentOrder.payment_parameter = new[] {
                paramTransferBankName,
                paramTransferBankBranchName,
                paramTransferRecipientAccount,
                paramCardHolderName
            };
            account.payment_order = new[] { paymentOrder };

            flexible_field flexiblePayType = new flexible_field
            {
                flexible_field_name = "CST_MAD_PAY_TYPE",
                flexible_field_value = "None"
            };

            flexible_field flexibleDirectDebit = new flexible_field
            {
                flexible_field_name = "CST_DIRECT_DEBIT_DATE",
                flexible_field_value = applicationRequest.DirectDebitDate ?? "None"
            };

            flexible_field flexibleExpireDate = new flexible_field
            {
                flexible_field_name = "CST_ACCOUNT_EXPIRED_DATE",
                flexible_field_value = DateTime.Now.AddYears(3).ToString(PatternEnum.Date) //Current Date + 3 năm
            };

            account.flexible = new[]
            {
                flexiblePayType,
                flexibleDirectDebit,
                flexibleExpireDate
            };

            #endregion Thêm payment_order và flexible_field

            #region SERVICES

            attribute_char attributeChar = new attribute_char
            {
                value = 10002287,
                attribute_value_char = "STDM5003"
            };

            attribute_fee fee = new attribute_fee
            {
                value = 10000395,   // Limit value
                fee_base_calc = attribute_feeFee_base_calc.FEEB0001,
                fee_rate_calc = attribute_feeFee_rate_calc.FEEM0002,
                fee_fixed_valueSpecified = true,
                fee_fixed_value = Math.Abs(applicationRequest.OverDraftAmount).ToString(),
                currency = "704"
            };

            shift shiftDay = new shift
            {
                shift_type = "CSHTMDAY",
                shift_priority = 10,
                shift_sign = 1,
                shift_length_type = "LNGT0002",
                shift_length = applicationRequest.ShiftLength    // Account Billing Cycle
            };

            shift shiftMonth = new shift
            {
                shift_type = "CSHTPERD",
                shift_priority = 20,
                shift_sign = -1,
                shift_length_type = "LNGT0002",
                shift_length = 0 // Bằng 0 nếu là Fasmo
            };

            attribute_cycle attributeCycle = new attribute_cycle
            {
                value = 10000381,   // Invoicing period
                cycle_start_dateSpecified = true,
                cycle_start_date = DateTime.Now,    // Account Open Date
                cycle_lengthSpecified = true,
                cycle_length = 1,
                cycle_length_typeSpecified = true,
                cycle_length_type = attribute_cycleCycle_length_type.LNGT0002,
                cycle_trunc_typeSpecified = false,
                shift = new[] { shiftDay, shiftMonth }
            };

            service_object serviceObject = new service_object
            {
                ref_id = "account_1",
                attribute_char = new[] { attributeChar },
                attribute_fee = new[] { fee },
                attribute_cycle = new[] { attributeCycle }
            };

            service serviceAccountCredit = new service
            {
                value = 70000018,   // Credit service
                service_object = new[] { serviceObject }
            };

            service serviceAccountMaintenance = new service
            {
                value = 70000001, // Account Maintenance
                service_object = new[]
            {
                new service_object { ref_id = "account_1" }
            }
            };

            shift shiftDayService = new shift()
            {
                shift_type = "CSHTMDAY",
                shift_priority = 10,
                shift_sign = 1,
                shift_length_type = "LNGT0002",
                shift_length = applicationRequest.ShiftLength,
            };

            shift shiftMonthService = new shift()
            {
                shift_type = "CSHTPERD",
                shift_priority = 10,
                shift_sign = -1,
                shift_length_type = "LNGT0002",
                shift_length = 0,
            };

            attribute_cycle attributeCycleCard = new attribute_cycle
            {
                value = 10000890,   // Invoicing period
                cycle_start_dateSpecified = true,
                cycle_start_date = DateTime.Now,    // Account Open Date
                cycle_lengthSpecified = true,
                cycle_length = 1,
                cycle_trunc_typeSpecified = true,
                cycle_trunc_type = attribute_cycleCycle_trunc_type.LNGT0002,
                cycle_length_typeSpecified = true,
                cycle_length_type = attribute_cycleCycle_length_type.LNGT0002,
                shift = new[] { shiftDayService, shiftMonthService }
            };

            service_object serviceObjectCard = new service_object
            {
                ref_id = "account_1",
                attribute_cycle = new[] { attributeCycleCard }
            };

            service serviceCardMaintenance = new service
            {
                value = 70000142, // Card Maintenance
                service_object = new[]
                {
                    serviceObjectCard,
                    new service_object
                    {
                        ref_id = "account_1",
                        //attribute_num = new []
                        //{
                        //    new attribute_num()
                        //    {
                        //        value = 10000888,
                        //        attribute_value_num = applicationRequest.Duration, // giá trị số tháng vay được duyệt từ CAS
                        //    }
                        //}
                    }
                }
            };

            #endregion SERVICES

            #region CONTRACT

            contract contract = new contract
            {
                commandSpecified = true,
                command = contractCommand.CMMDCREX,
                contract_typeSpecified = true,
                contract_type = contractContract_type.CNTPFSMO,
                product_idSpecified = true,
                product_id = applicationRequest.SchemeCode, // Scheme Credit Code
                account = new[] { account },
                service = new[]
                {
                    serviceAccountCredit,
                    serviceAccountMaintenance,
                    serviceCardMaintenance,
                }
            };

            #endregion CONTRACT

            #region PERSON

            person_name personName = new person_name
            {
                language = person_nameLanguage.LANGENG,
                surname = applicationRequest.SurName,
                first_name = applicationRequest.FirstName
            };

            string idIssueStr = null;
            if (DateTime.TryParse(applicationRequest.IssueDatetime, out DateTime idIssueDate))
            {
                idIssueStr = idIssueDate.ToString("yyyy-MM-dd");
            }

            identity_card identityCard = new identity_card
            {
                command = identity_cardCommand.CMMDCRUP,
                id_type = identity_cardId_type.IDTP0045,
                id_number = applicationRequest.IdNumber,
                id_issue_dateSpecified = true,
            };
            if (idIssueStr != null)
            {
                identityCard.id_issue_date = idIssueStr;
            }

            // birthdate
            string birthDateStr = "None";
            if (DateTime.TryParse(applicationRequest.BirthDatetime, out DateTime birthDate))
            {
                birthDateStr = birthDate.ToString("yyyy-MM-dd");
            }

            // gender
            string gender;
            if ("female" == applicationRequest.Gender.ToLower())
            {
                gender = "GNDRFEML";
            }
            else
            {
                gender = "GNDRMALE";
            }

            person person = new person
            {
                command = personCommand.CMMDCRUP,
                birthdaySpecified = true,
                birthday = birthDateStr,
                genderSpecified = true,
                gender = gender,
                person_name = new[] { personName },
                identity_card = new[] { identityCard }
            };

            #endregion PERSON

            #region CONTACTS

            contact_data contactDataPrimary = new contact_data
            {
                commun_method = contact_dataCommun_method.CMNM0001, // Phone Number
                commun_address = applicationRequest.MobileNoCnttprmc ?? ""
            };

            contact_data contactEmailNotification = new contact_data
            {
                commun_method = contact_dataCommun_method.CMNM0002, // Email
                commun_address = applicationRequest.Email ?? ""
            };

            contact contactPrimary = new contact
            {
                command = contactCommand.CMMDCRUP,
                contact_type = contactContact_type.CNTTPRMC, // Primary
                preferred_langSpecified = true,
                preferred_lang = contactPreferred_lang.LANGENG,
                contact_data = new[] { contactDataPrimary, contactEmailNotification }
            };

            contact_data contactPhoneNotification = new contact_data
            {
                commun_method = contact_dataCommun_method.CMNM0001, // Phone Number
                commun_address = applicationRequest.MobileNoCnttntfc ?? ""
            };

            contact contactNotification = new contact
            {
                command = contactCommand.CMMDCRUP,
                contact_type = contactContact_type.CNTTNTFC,    // Notification
                preferred_langSpecified = true,
                preferred_lang = contactPreferred_lang.LANGENG,
                contact_data = new[] { contactPhoneNotification, contactEmailNotification }
            };

            #endregion CONTACTS

            #region ADDRESS

            address_name addressName = new address_name
            {
                region = !string.IsNullOrEmpty(applicationRequest.RegionAdtphome) ? applicationRequest.RegionAdtphome : "..",
                city = !string.IsNullOrEmpty(applicationRequest.CityAdtphome) ? applicationRequest.CityAdtphome : "..",
                street = !string.IsNullOrEmpty(applicationRequest.StreetAdtphome) ? applicationRequest.StreetAdtphome : "..",
                language = address_nameLanguage.LANGVNM
            };

            address address = new address
            {
                commandSpecified = true,
                command = addressCommand.CMMDCRUP,
                address_type = "ADTPHOME",
                country = "704",
                postal_code = !string.IsNullOrEmpty(applicationRequest.PostalCodeAdtphome) ? applicationRequest.PostalCodeAdtphome : "....",
                region_code = !string.IsNullOrEmpty(applicationRequest.RegionCodeAdtphome) ? applicationRequest.RegionCodeAdtphome : "....",
                address_name = new[] { addressName }
            };

            address_name addressAdtplglaName = new address_name
            {
                region = !string.IsNullOrEmpty(applicationRequest.RegionAdtplgla) ? applicationRequest.RegionAdtplgla : "..",
                city = !string.IsNullOrEmpty(applicationRequest.CityAdtplgla) ? applicationRequest.CityAdtplgla : "..",
                street = !string.IsNullOrEmpty(applicationRequest.StreetAdtplgla) ? applicationRequest.StreetAdtplgla : "..",
                language = address_nameLanguage.LANGVNM
            };

            address addressAdtplgla = new address
            {
                commandSpecified = true,
                command = addressCommand.CMMDCRUP,
                address_type = "ADTPLGLA",
                country = "704",
                postal_code = !string.IsNullOrEmpty(applicationRequest.PostalCodeAdtplgla) ? applicationRequest.PostalCodeAdtplgla : "....",
                region_code = !string.IsNullOrEmpty(applicationRequest.RegionCodeAdtplgla) ? applicationRequest.RegionCodeAdtplgla : "....",
                address_name = new[] { addressAdtplglaName }
            };

            address_name addressAdtpbsnaName = new address_name
            {
                region = !string.IsNullOrEmpty(applicationRequest.RegionAdtpbsna) ? applicationRequest.RegionAdtpbsna : "..",
                city = !string.IsNullOrEmpty(applicationRequest.CityAdtpbsna) ? applicationRequest.CityAdtpbsna : "..",
                street = !string.IsNullOrEmpty(applicationRequest.StreetAdtpbsna) ? applicationRequest.StreetAdtpbsna : "..",
                language = address_nameLanguage.LANGVNM
            };

            address addressAdtpbsna = new address
            {
                commandSpecified = true,
                command = addressCommand.CMMDCRUP,
                address_type = "ADTPBSNA",
                country = "704",
                postal_code = !string.IsNullOrEmpty(applicationRequest.PostalCodeAdtpbsna) ? applicationRequest.PostalCodeAdtpbsna : "....",
                region_code = !string.IsNullOrEmpty(applicationRequest.RegionCodeAdtpbsna) ? applicationRequest.RegionCodeAdtpbsna : "....",
                address_name = new[] { addressAdtpbsnaName }
            };

            #endregion ADDRESS

            #region NOTIFICATION

            notification notification = new notification
            {
                command = notificationCommand.CMMDCRUP,
                delivery_channel = 3,
                delivery_address = !string.IsNullOrEmpty(applicationRequest.DeliveryAddress) ? applicationRequest.DeliveryAddress : "..",
                is_active = 1
            };

            #endregion NOTIFICATION

            #region CUSTOMER

            customer customer = new customer
            {
                id = "customer_1",
                command = applicationRequest.IsNew ? customerCommand.CMMDCRUP : customerCommand.CMMDCREX,
                customer_number = applicationRequest.CIFNumber.ToString(),
                customer_categorySpecified = true,
                customer_category = customerCustomer_category.CCTGORDN,
                customer_relationSpecified = true,
                customer_relation = customerCustomer_relation.RSCBEXTR,
                nationality = "704",
                contract = contract,
                person = person,
                //contact = new[] { contactPrimary, contactNotification },
                //address = new[] { address, addressAdtplgla, addressAdtpbsna },
                employment_status = customerEmployment_status.CSESEMPL,
                //notification = new[] { notification }
            };

            #endregion CUSTOMER

            #region Thêm flexible_field

            flexible_field flexibleCompany = new flexible_field
            {
                flexible_field_name = "CST_CFC_COMPANY_NAME",
                flexible_field_value = applicationRequest.CstCfcCompanyName ?? "None"
            };

            flexible_field flexibleReferenceName = new flexible_field
            {
                flexible_field_name = "CST_REFERENCE_NAME",
                flexible_field_value = applicationRequest.CstReferenceName ?? "None"
            };

            flexible_field flexibleReferenceRelation = new flexible_field
            {
                flexible_field_name = "CST_REFERENCE_RELATION",
                flexible_field_value = applicationRequest.CstReferenceRelation ?? "None"
            };

            flexible_field flexibleReferencePhone = new flexible_field
            {
                flexible_field_name = "CST_REFERENCE_PHONE",
                flexible_field_value = applicationRequest.CstReferencePhoneNum ?? "None"
            };

            flexible_field flexibleIssuePlace = new flexible_field
            {
                flexible_field_name = "CST_ID_ISSUE_PLACE",
                flexible_field_value = applicationRequest.CstIdIssuePlace ?? "None"
            };

            customer.flexible = new[] {
                flexibleCompany,
                flexibleReferenceName,
                flexibleReferenceRelation,
                flexibleReferencePhone,
                flexibleIssuePlace
            };

            #endregion Thêm flexible_field

            #region APPLICATION

            applicationType application = new applicationType
            {
                institution_id = 1001,
                application_flow_id = 1001, // 1001 Create new customer or contract for Credit
                agent_idSpecified = true,
                agent_id = 70000010,
                operator_id = "admin",
                customer_typeSpecified = true,
                customer_type = applicationTypeCustomer_type.ENTTPERS,
                customer = customer,
                application_number = $"{applicationRequest.ApplicationNumber}_{applicationRequest.CardType}",
                application_status = applicationTypeApplication_status.APST0006,
                application_type = applicationTypeApplication_type.APTPISSA
            };

            #endregion APPLICATION

            applicationIssRequest request = new applicationIssRequest(application);
            return request;
        }

        public bool DoDisbursementTransfer(DisbursementTransferRequest requestContent, out DisbursementResponse responseData)
        {
            responseData = new DisbursementResponse();
            try
            {
                CmsSvngChannel client = CreateChannel<CmsSvngChannel>(PaymentServiceURL, BasicHttpSecurityMode.None);
                if (client == null)
                {
                    return false;
                }

                OperationContext context = new OperationContext(client);
                SoapSecurityHeader headers = new SoapSecurityHeader(PaymentServiceUsername, PaymentServicePassword);
                context.OutgoingMessageHeaders.Add(headers);
                OperationContext.Current = context;

                doDisbursementTransferRequest request = new doDisbursementTransferRequest
                {
                    sourceAccount = requestContent.AccountNumber,
                    datetime = requestContent.DateTime,
                    trace = requestContent.Trace,
                    terminalId = requestContent.TerminalId,
                    merchantId = requestContent.MerchantId,
                    amount = Math.Abs(requestContent.Amount),
                    currency = "704"
                };

                doDisbursementTransferResponse response = client
                        .doDisbursementTransfer(new doDisbursementTransferRequest1(request))
                        .doDisbursementTransferResponse;

                if (response != null && response.errorCode == errorCodeType.SUCCESS)
                {
                    responseData.Status = response.status;
                    responseData.RefNum = response.refNum;
                    responseData.AuthId = response.authId;
                    return true;
                }

                LogController.LogTrace(RequestID, $"Response status: {response?.status}, errorCode: {response?.errorCode}, errorDesc: {response?.errorDesc}");
                return false;
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return false;
            }
        }

        public bool DoDisbursementCompletion(DisbursementCompletionRequest requestContent, out DisbursementResponse responseData)
        {
            responseData = new DisbursementResponse();
            try
            {
                CmsSvngChannel client = CreateChannel<CmsSvngChannel>(PaymentServiceURL, BasicHttpSecurityMode.None);
                if (client == null)
                {
                    return false;
                }

                OperationContext context = new OperationContext(client);
                SoapSecurityHeader headers = new SoapSecurityHeader(PaymentServiceUsername, PaymentServicePassword);
                context.OutgoingMessageHeaders.Add(headers);
                OperationContext.Current = context;

                doDisbursementCompletionRequest request = new doDisbursementCompletionRequest
                {
                    sourceAccount = requestContent.AccountNumber,
                    refNum = requestContent.RefNum,
                    originalDatetime = requestContent.OriginalDateTime,
                    originalTrace = requestContent.OriginalTrace,
                    datetime = requestContent.DateTime,
                    trace = requestContent.Trace,
                    terminalId = requestContent.TerminalId,
                    merchantId = requestContent.MerchantId,
                    amount = Math.Abs(requestContent.Amount),
                    currency = "704"
                };

                doDisbursementCompletionResponse response = client
                        .doDisbursementCompletion(new doDisbursementCompletionRequest1(request))
                        .doDisbursementCompletionResponse;

                if (response != null && response.errorCode == errorCodeType.SUCCESS)
                {
                    responseData.Status = response.status;
                    responseData.RefNum = response.refNum;
                    responseData.AuthId = response.authId;
                    return true;
                }

                LogController.LogTrace(RequestID, $"Response status: {response?.status}, errorCode: {response?.errorCode}, errorDesc: {response?.errorDesc}");
                return false;
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return false;
            }
        }

        public bool OperationRequest(OperationRequest requestContent, out string operId)
        {
            operId = string.Empty;
            ClearingWSChannel client = CreateChannel<ClearingWSChannel>(PostFeeSMSServiceURL, BasicHttpSecurityMode.None);
            try
            {
                if (client == null)
                {
                    return false;
                }

                OperationContext context = new OperationContext(client);
                OperationContext.Current = context;

                DateTime now = DateTime.Now;
                operation operation = new operation
                {
                    oper_date = now,
                    host_date = now,
                    oper_amount = new amount
                    {
                        amount_value = Math.Abs(requestContent.Amount),
                        currency = "704"
                    },
                    oper_request_amount = new amount
                    {
                        amount_value = Math.Abs(requestContent.Amount),
                        currency = "704"
                    },
                    issuer = new participant
                    {
                        inst_id = 1001,
                        network_id = 1001,
                        account_number = requestContent.AccountNumber
                    }
                };

                switch (requestContent.Type)
                {
                    case OperationTypeEnum.DEBT_RESTRUCT_2:
                        operation.oper_reason = AccountStatusEnum.DebtRestruct2;
                        operation.oper_type = "OPTP0172";
                        operation.msg_type = "MSGTPRES";
                        operation.sttl_type = "STTT0010";
                        operation.is_reversal = 0;
                        break;

                    case OperationTypeEnum.FASMO_DISBURSEMENT:
                        operation.oper_type = "OPTP5010";
                        operation.msg_type = "MSGTAUTH";
                        operation.sttl_type = "STTT0010";
                        operation.response_code = "RESP0001";
                        operation.status = "OPST0100";
                        operation.is_reversal = 0;
                        operation.merchant_number = requestContent.MerchantId;
                        operation.merchant_country = "704";
                        operation.terminal_number = requestContent.TerminalId;
                        operation.issuer.client_id_type = "CITPACCT";
                        break;

                    case OperationTypeEnum.CREDIT_ADJUSTMENT:
                        operation.oper_reason = AccountStatusEnum.CreditAdjustment;
                        operation.oper_type = "OPTP0410";
                        operation.msg_type = "MSGTPRES";
                        operation.sttl_type = "STTT0000";
                        operation.response_code = "RESP0001";
                        operation.status = "OPST0100";
                        operation.is_reversal = 0;
                        break;

                    case OperationTypeEnum.CREDIT_INDUE_INTEREST:
                        operation.oper_reason = "BLTP1001";
                        operation.oper_type = "OPTP0409";
                        operation.msg_type = "MSGTPRES";
                        operation.sttl_type = "STTT0000";
                        operation.response_code = "RESP0001";
                        operation.status = "OPST0100";
                        operation.is_reversal = 0;
                        break;

                    case OperationTypeEnum.CREDIT_OVERDUE_INTEREST:
                        operation.oper_reason = "BLTP1001";
                        operation.oper_type = "OPTP0408";
                        operation.msg_type = "MSGTPRES";
                        operation.sttl_type = "STTT0000";
                        operation.response_code = "RESP0001";
                        operation.status = "OPST0100";
                        operation.is_reversal = 0;
                        break;

                    case OperationTypeEnum.CREDIT_LATE_PAYMENT_FEE:
                        operation.oper_reason = "BLTP1001";
                        operation.oper_type = "OPTP0413";
                        operation.msg_type = "MSGTPRES";
                        operation.sttl_type = "STTT0000";
                        operation.response_code = "RESP0001";
                        operation.status = "OPST0100";
                        break;

                    case OperationTypeEnum.CLOSE:
                        operation.oper_reason = AccountStatusEnum.Close;
                        operation.oper_type = "OPTP0172";
                        operation.msg_type = "MSGTPRES";
                        operation.sttl_type = "STTT0010";
                        operation.is_reversal = 0;
                        break;

                    case OperationTypeEnum.ACTIVE:
                        operation.oper_reason = AccountStatusEnum.Activate;
                        operation.oper_type = "OPTP0172";
                        operation.msg_type = "MSGTPRES";
                        operation.sttl_type = "STTT0010";
                        operation.is_reversal = 0;
                        break;

                    case OperationTypeEnum.REPAYMENT:
                        operation.oper_type = requestContent.OperType;
                        operation.msg_type = "MSGTPRES";
                        operation.sttl_type = "STTT0010";
                        operation.response_code = "RESP0001";
                        operation.status = "OPST0100";
                        operation.merchant_number = requestContent.MerchantId;
                        operation.terminal_number = requestContent.TerminalId;
                        operation.originator_refnum = requestContent.OriginatorRefnum;
                        operation.merchant_name = requestContent.MerchantName;
                        operation.merchant_street = "Default";
                        operation.merchant_city = "HCM";
                        operation.mcc = "5999";
                        operation.merchant_country = "704";
                        operation.terminal_type = "TRMT0002";
                        operation.is_reversal = 0;
                        break;
                    case OperationTypeEnum.ZERO_REPAYMENT:
                        operation.oper_type = "OPTP0028";
                        operation.msg_type = "MSGTPRES";
                        operation.sttl_type = "STTT0010";
                        operation.response_code = "RESP0001";
                        operation.status = "OPST0100";
                        operation.is_reversal = 0;
                        break;
                    case OperationTypeEnum.DPP_PURCHASE:
                        operation.oper_reason = AccountStatusEnum.API;
                        operation.oper_type = "OPTP1500";
                        operation.msg_type = "MSGTPRES";
                        operation.sttl_type = "STTT0010";
                        operation.originator_refnum = requestContent.OriginatorRefnum;
                        operation.network_refnum = requestContent.NetworkRefnum;
                        operation.oper_count = requestContent.OperCount;
                        operation.oper_countSpecified = true;
                        operation.response_code = "RESP0001";
                        operation.status = "OPST0100";
                        operation.is_reversal = 0;
                        operation.merchant_number = "10049998";
                        operation.mcc = "7830";
                        operation.merchant_country = "704";
                        operation.terminal_type = "TRMT0004";
                        operation.terminal_number = "70009998";
                        operation.acquirer = new participant {inst_id = 9018, network_id = 1001};
                        break;
                    case OperationTypeEnum.DPP_PURCHASE_CANCEL:
                        operation.oper_type = "OPTP1504";
                        operation.msg_type = "MSGTPRES";
                        operation.sttl_type = "STTT0010";
                        operation.network_refnum = requestContent.NetworkRefnum;
                        operation.response_code = "RESP0001";
                        operation.status = "OPST0100";
                        operation.is_reversal = 0;
                        break;
                    case OperationTypeEnum.DPP_PURCHASE_REFUND:
                        operation.oper_type = "OPTP1505";
                        operation.msg_type = "MSGTPRES";
                        operation.sttl_type = "STTT0010";
                        operation.network_refnum = requestContent.NetworkRefnum;
                        operation.response_code = "RESP0001";
                        operation.status = "OPST0100";
                        operation.is_reversal = 0;
                        break;
                    case OperationTypeEnum.CDA_TRAN:
                        operation.oper_type = "OPTP0438"; //UAT OPTP0438, PROD OPTP0440
                        operation.msg_type = "MSGTPRES";
                        operation.sttl_type = "STTT0000";
                        operation.oper_reason = "BLTP1001";
                        operation.originator_refnum = requestContent.OriginatorRefnum;
                        operation.response_code = "RESP0001";
                        operation.status = "OPST0100";
                        operation.is_reversal = 0;
                        break;
                    case OperationTypeEnum.CDA_INVOICE:
                        operation.oper_type = "OPTP0439"; //UAT OPTP0439, PROD OPTP0442
                        operation.msg_type = "MSGTPRES";
                        operation.sttl_type = "STTT0000";
                        operation.oper_reason = "BLTP1002";
                        operation.originator_refnum = requestContent.OriginatorRefnum;
                        operation.response_code = "RESP0001";
                        operation.status = "OPST0100";
                        operation.is_reversal = 0;
                        break;

                    default:
                        LogController.LogError($"Invalid operation type: {requestContent.Type}");
                        return false;
                }

                operationRequest request = new operationRequest
                {
                    operation = operation
                };

                LogController.LogTrace(RequestID, FunctionBase.Serialize(request), $"Request to CMS with: {requestContent.Type}");

                operationResponse response = client.operation(new operationRequest1(request)).operationResponse;
                operId = response.operation_response.oper_id.ToString();
                LogController.LogTrace(RequestID,
                    $"Response {response.operation_response.oper_id}:{response.operation_response.oper_idSpecified}");
                return true;
            }
            catch (FaultException<fault> ex)
            {
                LogController.LogTrace(RequestID,
                    $"WCF Fault Error in OperationType={requestContent.Type} and AccountNumber={requestContent.AccountNumber}: Code={ex.Detail.code}, Description={ex.Detail.description}");
                return false;
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return false;
            }
            finally
            {
                SafeClose(client);
            }
        }

        private static void SafeClose(IClientChannel client)
        {
            try
            {
                if (client.State == CommunicationState.Faulted)
                    client.Abort();
                else
                    client.Close();
            }
            catch
            {
                client.Abort();
            }
        }

        #endregion FEAT: PRINCIPAL DEBT CONVERSION

        #region REISSUE CARD

        public bool ReissueCard(ReissueCardRequest request, out string reissueCardID)
        {
            reissueCardID = string.Empty;
            try
            {
                applicationIssRequest appIssReq = CreateIssueCardRequest(request);
                if (ToXML(appIssReq, out string content) == false)
                {
                    return false;
                }
                content = content.Replace("<employment_status>CSESEMPL</employment_status>", "");
                string result = Post(ApplicationServiceURL, content, ContentEnum.SOAP);

                LogController.LogTrace(RequestID, new
                {
                    api = "ReissueCard",
                    req = content,
                    res = result,
                }, ContentEnum.JSON);

                if (FromXML(result, out XmlDocument documentRes) == false)
                {
                    LogController.LogTrace(RequestID, $"Response XML for ReissueCard not well form.");
                    return false;
                }

                reissueCardID = GetFirstElementText(documentRes, "reissue_card_id");
                if (string.IsNullOrEmpty(reissueCardID))
                {
                    LogController.LogTrace(RequestID, $"reissue_card_id not found in response");
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return false;
            }
        }

        private static applicationIssRequest CreateIssueCardRequest(ReissueCardRequest request)
        {
            // APPLICATION
            applicationType application = new applicationType
            {
                application_type = applicationTypeApplication_type.APTPISSA,
                application_flow_id = 5,
                application_status = applicationTypeApplication_status.APST0006,
                operator_id = "admin",
                institution_id = 1001,
                agent_idSpecified = true,
                agent_id = 70000010,
                customer_typeSpecified = true,
                customer_type = applicationTypeCustomer_type.ENTTPERS,
                customer = new customer
                {
                    command = customerCommand.CMMDEXPR,
                    customer_number = request.CustomerNumber,
                    contract = new contract
                    {
                        commandSpecified = true,
                        command = contractCommand.CMMDEXPR,
                        contract_typeSpecified = true,
                        contract_type = contractContract_type.CNTPBANK,
                        card = new card[]
                        { new card
                            {
                                id = "card_1",
                                commandSpecified = true,
                                command = cardCommand.CMMDEXUP,
                                card_id = request.CardID.ToString(),
                                card_typeSpecified = true,
                                card_type = 8017,
                                category = "CRCG0800",
                                reissue_reason = ReissueReasonDict[request.Type],
                                cardholder = new cardholder
                                {
                                    commandSpecified = true,
                                    command = cardholderCommand.CMMDEXPR,
                                }
                            }
                        }
                    },
                }
            };

            applicationIssRequest applicationReq = new applicationIssRequest(application);
            return applicationReq;
        }

        #endregion REISSUE CARD

        public bool WithDraw(string cardNumber, int amount, out string operId)
        {
            operId = string.Empty;
            try
            {
                ClearingWSChannel client = CreateChannel<ClearingWSChannel>(PostFeeSMSServiceURL, BasicHttpSecurityMode.None);

                if (client == null)
                {
                    return false;
                }

                OperationContext context = new OperationContext(client);
                OperationContext.Current = context;

                DateTime now = DateTime.Now;
                operation operation = new operation();
                operation.oper_type = "OPTP0001";
                operation.msg_type = "MSGTAUTH";
                operation.sttl_type = "STTT0007";
                operation.oper_date = now;
                operation.host_date = now;
                operation.oper_amount = new amount { amount_value = amount, currency = "704" };
                operation.oper_request_amount = new amount { amount_value = amount, currency = "704" };
                operation.response_code = "RESP0001";
                operation.status = "OPST0100";
                operation.is_reversal = 0;
                operation.terminal_type = "TRMT0002";
                operation.terminal_number = "70009998";
                operation.issuer = new participant { inst_id = 1001, network_id = 1001, client_id_type = "CITPCARD", card_number = cardNumber };
                operation.acquirer = new participant { inst_id = 9018, network_id = 1001, network_idSpecified = true, inst_idSpecified = true };
                operation.transaction = new[] { new transaction { posting_date = now } };

                operationRequest request = new operationRequest();
                request.operation = operation;

                operationResponse response = client.operation(new operationRequest1(request)).operationResponse;
                operId = response.operation_response.oper_id.ToString();
                LogController.LogTrace(RequestID, $"Response {response.operation_response.oper_id}:{response.operation_response.oper_idSpecified}");
            }
            catch (FaultException<fault> ex)
            {
                LogController.LogTrace(RequestID, $"WCF Fault Error in WithDraw for cardNumber={cardNumber}: Code={ex.Detail.code}, Description={ex.Detail.description}");
                return false;
            }
            catch (Exception ex)
            {
                LogController.LogError($"Call CMS WithDraw Error with cardNumber {cardNumber}: {ex}");
                return false;
            }

            return true;
        }

        private static applicationIssRequest CreateECOMLimitPerTransRequest(ECOMLimitParam requestParams)
        {
            var accountObj = new account
            {
                id = "account_1",
                command = accountCommand.CMMDCRUP,
                commandSpecified = true,
                account_number = requestParams.AccountNumber,
                currency = "704",
                account_type = "ACTP0130"
            };

            var serviceObj = new service
            {
                value = 70000001,
                service_object = new[]
                {
            new service_object
            {
                ref_id = "account_1",
                start_date = FunctionBase.GetDate(requestParams.StartDate),
                start_dateSpecified = true,
                attribute_limit = new[]
                {
                    new attribute_limit
                    {
                        value = 60000071,
                        limit_sum_value = float.Parse(requestParams.LimitSumValue),
                        limit_sum_valueSpecified =true,
                        currency = "704",
                        start_date = FunctionBase.GetDate(requestParams.StartDate),
                        start_dateSpecified = true,
                    }
                }
            }
        }
            };

            var contractObj = new contract
            {
                command = contractCommand.CMMDCRUP,
                commandSpecified = true,
                service = new[] { serviceObj },
                account = new[] { accountObj }
            };

            var customerObj = new customer
            {
                id = "customer_1",
                command = customerCommand.CMMDEXPR,
                customer_number = requestParams.CustomerNumber,
                customer_category = customerCustomer_category.CCTGORDN,
                customer_categorySpecified = true,
                contract = contractObj
            };

            var application = new applicationType
            {
                application_type = applicationTypeApplication_type.APTPISSA,
                application_flow_id = 1002,
                application_status = applicationTypeApplication_status.APST0006,
                operator_id = "admin",
                institution_id = 1001,
                agent_id = 70000010,
                agent_idSpecified = true,
                customer_type = applicationTypeCustomer_type.ENTTPERS,
                customer_typeSpecified = true,
                customer = customerObj
            };

            return new applicationIssRequest(application);
        }

        private static applicationIssRequest CreateECOMDailyLimitRequest(ECOMLimitParam requestParams)
        {
            //account
            var accountObj = new account
            {
                id = "account_1",
                command = accountCommand.CMMDCRUP,
                commandSpecified = true,
                account_number = requestParams.AccountNumber,
                currency = "704",
                account_type = "ACTP0130"
            };

            // 2.limit
            var serviceObj = new service
            {
                value = 70000001,
                service_object = new[]
                {
            new service_object
            {
                ref_id = "account_1",
                start_date = FunctionBase.GetDate(requestParams.StartDate),
                attribute_limit = new[]
                {
                    new attribute_limit
                    {
                        value = 60000073,
                        limit_sum_value = float.Parse(requestParams.LimitSumValue),
                        limit_sum_valueSpecified =true,
                        currency = "704",
                        start_date = FunctionBase.GetDate(requestParams.StartDate),
                        start_dateSpecified = true
                    }
                }

            }
        }
            };

            // 3.contract
            var contractObj = new contract
            {
                command = contractCommand.CMMDCRUP,
                commandSpecified = true,
                service = new[] { serviceObj },
                account = new[] { accountObj }
            };

            // 4.customer
            var customerObj = new customer
            {
                id = "customer_1",
                command = customerCommand.CMMDEXPR,
                customer_number = requestParams.CustomerNumber, // <-- Dữ liệu động
                customer_category = customerCustomer_category.CCTGORDN,
                customer_categorySpecified = true,
                contract = contractObj
            };

            // 5.application
            var application = new applicationType
            {
                application_type = applicationTypeApplication_type.APTPISSA,
                application_flow_id = 1002,
                application_status = applicationTypeApplication_status.APST0006,
                operator_id = "admin",
                institution_id = 1001,
                agent_id = 70000010,
                agent_idSpecified = true,
                customer_type = applicationTypeCustomer_type.ENTTPERS,
                customer_typeSpecified = true,
                customer = customerObj
            };

            // 6. Trả về đối tượng request cuối cùng để gửi đi
            return new applicationIssRequest(application);
        }

        public bool EComLimitPerTrans(
    ECOMLimitParam param)
        {
            applicationIssRequest request = CreateECOMLimitPerTransRequest(param);
            if (ToXML(request, out string content) == false)
            {
                return false;
            }

            // Log Request
            if (IsLog)
            {
                LogTrace("Send request to CMS", content);
            }

            string result = Post(ApplicationServiceURL, content, ContentEnum.SOAP);
            if (IsLog)
            {
                LogTrace("Receive response from CMS", result);
            }

            if (FromXML(result, out XmlDocument document) == false)
            {
                LogController.LogTrace(RequestID, "Response XML not well form.");
                return false;
            }
            //call payment 0D

            XmlNodeList cusNumbers = document.GetElementsByTagName("customer_number");
            XmlNodeList accounts = document.GetElementsByTagName("account_number");
            if (cusNumbers.Count == 0 ||
                accounts.Count == 0)
            {
                LogController.LogTrace(RequestID, "Response XML don't have card info.");
                return false;
            }

            return true;
        }

        public bool EComDailyLimit(
  ECOMLimitParam param)
        {
            applicationIssRequest request = CreateECOMDailyLimitRequest(param);
            if (ToXML(request, out string content) == false)
            {
                return false;
            }

            // Log Request
            if (IsLog)
            {
                LogTrace("Send request to CMS", content);
            }

            string result = Post(ApplicationServiceURL, content, ContentEnum.SOAP);
            if (IsLog)
            {
                LogTrace("Receive response from CMS", result);
            }

            if (FromXML(result, out XmlDocument document) == false)
            {
                LogController.LogTrace(RequestID, "Response XML not well form.");
                return false;
            }
            //call payment 0D
            XmlNodeList cusNumbers = document.GetElementsByTagName("customer_number");
            XmlNodeList accounts = document.GetElementsByTagName("account_number");
            if (cusNumbers.Count == 0 ||
                accounts.Count == 0)
            {
                LogController.LogTrace(RequestID, "Response XML don't have card info.");
                return false;
            }

            return true;
        }
    }
}