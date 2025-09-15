using System;
using System.Globalization;

using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Log.Controllers;

namespace Plugins.ApplicationGateway.Services
{
    public class PCBSoapService : SoapService
    {
        public PCBSoapService(string requestID) : base(requestID)
        {
        }

        private static string ServiceURL => PluginSetting.Get(PluginSettingEnum.PCBServiceUrl);
        private static string Username => PluginSetting.Get(PluginSettingEnum.PCBUsername);
        private static string Password => PluginSetting.Get(PluginSettingEnum.PCBPassword);

        public bool SendMessage(LeadImportData application, out string mgResponse)
        {
            CardTypeData cardType = GeneralBusiness.GetCardType(application.CardType);
            mgResponse = string.Empty;

            try
            {
                //string currentDate = DateTime.Now.ToString("yyyy-MM-dd");
                Message msg = new Message();

                msg.GId = "ABC";
                msg.MId = "ABC12345";
                msg.MTs = DateTime.Now;

                msg.C = new MessageCredentials();
                msg.C.UD = "";
                msg.C.UId = Username;
                msg.C.UPwd = Password;

                MessageProduct[] p = new MessageProduct[1];
                p[0] = new MessageProduct();
                p[0].SId = "CB";
                p[0].PId = "RI_Req";
                p[0].PNs = $"urn:RI_Req.2011-09-19.000";
                msg.P = p;

                msg.Tx = new MessageTransform();
                msg.Tx.TxNs = $"urn:crif-messagegateway:2006-08-23";

                string xml = @"
                    <RI_Req_Input>
                          <Contract>
                            <FIContractCode>[FIContractCode]</FIContractCode>
                            <DateRequestContract>[DateRequestContract]</DateRequestContract>
                            <OperationType>31</OperationType>
                            <CodCurrency>VND</CodCurrency>
                            <CreditCard>
                              <CodPaymentPeriodicity>M</CodPaymentPeriodicity>
                              <AmountCreditLimitAccount>[AmountCreditLimitAccount]</AmountCreditLimitAccount>
                            </CreditCard>
                          </Contract>
                          <Subject>
                            <FISubjectCode>[FISubjectCode]</FISubjectCode>
                            <Person>
                              <Name>[Name]</Name>
                              <Gender>[Gender]</Gender>
                              <DateOfBirth>[DateOfBirth]</DateOfBirth>
                              <CountryOfBirth>VN</CountryOfBirth>
                              <IDCard>[IDCard]</IDCard>
                              <Address>
                                <Main>
                                  <FullAddress>[MainFullAddress]</FullAddress>
                                </Main>
                                <Additional>
                                  <FullAddress>[AdditionalFullAddress]</FullAddress>
                                </Additional>
                              </Address>
                              <Document/>
                            </Person>
                          </Subject>
                          <Role>A</Role>
                    </RI_Req_Input>
                    ";

                xml = xml.Replace("[FIContractCode]", $"{application.ApplicationNumber}_0");
                //xml = xml.Replace("[DateRequestContract]", requestDate.ToString("MMddyyyy"));
                xml = xml.Replace("[DateRequestContract]", "08022018");
                xml = xml.Replace("[AmountCreditLimitAccount]", cardType.BaseLimit.ToString(CultureInfo.InvariantCulture));
                xml = xml.Replace("[FISubjectCode]", application.ApplicationNumber);
                xml = xml.Replace("[Name]", application.FullName);
                xml = xml.Replace("[Gender]", application.Gender);
                xml = xml.Replace("[DateOfBirth]", application.DateTimeBirth.ToString("ddMMyyyy"));
                xml = xml.Replace("[IDCard]", application.IdentityNumber);
                xml = xml.Replace("[MainFullAddress]", application.FullAddress);
                xml = xml.Replace("[AdditionalFullAddress]", application.FullAddress);

                ServiceSoapChannel client = CreateChannel<ServiceSoapChannel>(ServiceURL);
                ProcessMessageRequest request = new ProcessMessageRequest(msg, xml);

                // Log Request
                if (IsLog)
                {
                    LogTrace("Send Request to PCB", xml);
                }

                ProcessMessageResponse response = client.ProcessMessage(request);
                mgResponse = response.MGResponse;

                // Log Response
                if (IsLog)
                {
                    LogTrace("Receive Response from PCB", response.MGResponse);
                }

                // Send PCB Result to Socket
                PCBBusiness.SendMessage(
                    application.RequestID,
                    application.ApplicationNumber,
                    mgResponse);

                return true;
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
            }

            return false;
        }
    }
}