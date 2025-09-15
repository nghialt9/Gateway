using System;

using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using Plugins.ApplicationGateway.Soap;

using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;

using DateTime = System.DateTime;
using String = Plugins.ApplicationGateway.Soap.String;

namespace Plugins.ApplicationGateway.Services
{
    public class ScoringSoapService : SoapService
    {
        public ScoringSoapService(string requestID) : base(requestID)
        {
        }

        public static string ServiceURL => PluginSetting.Get(PluginSettingEnum.ScoreServiceUrl);

        public ScoringResponseData Scoring(LeadImportData lead, string pcbXml)
        {
            try
            {
                ScoringData scoring = BuildRequest(lead, pcbXml);

                // Call Scoring
                HeaderType hd = new HeaderType();
                hd.ClientTimeZoneID = "Asia/Ho_Chi_Minh";
                hd.Identity = "91";
                EventType eventType = new EventType();

                DataItemType[] itemTypes = GetDataItemType(scoring);
                eventType.Body = itemTypes;
                eventType.Header = hd;

                EventRequest request = new EventRequest(eventType);

                //Log Request
                if (IsLog)
                {
                    LogTrace("Send Request to Scoring", FunctionBase.SerializeToXML(request));
                }

                EventPortTypeChannel client = CreateChannel<EventPortTypeChannel>(ServiceURL);
                EventResponse response = client.Event(request);

                // Log Response
                if (IsLog)
                {
                    LogTrace("Receive Response from Scoring", FunctionBase.SerializeToXML(response));
                }

                return BuildResponseData(response.EventResponse1.Body);
            }
            catch (Exception e)
            {
                LogController.LogError(e);
                return null;
            }
        }

        private static ScoringData BuildRequest(LeadImportData lead, string pcbXml)
        {
            ScoringData scoringData = new ScoringData();
            try
            {
                CardTypeData cardInfo = GeneralBusiness.GetCardType(lead.CardType);
                decimal requestLimit = FunctionBase.GetCoalesceValue(lead.RequestLimit, cardInfo.BaseLimit);

                scoringData.Age = CalculateAge(lead.DateTimeBirth);
                scoringData.AddressType = "SELF";   // Home Owner: Nhà riêng
                //data.AnnualGrossIncome = 15000000;
                scoringData.AnnualNetIncome = (double)lead.YearlyIncome;
                scoringData.ApplicationID = lead.ApplicationNumber;
                scoringData.CardExpiry = "";

                scoringData.CardLimit = (double) requestLimit;
                scoringData.CardType = cardInfo.CardTypeName;
                scoringData.City = lead.City.Link.CASCode;
                scoringData.CompanyType = FunctionBase.GetCoalesceString(lead.CompanyType, "LtdLiaPrt");  // CT TNHH
                scoringData.EmployerStatus = "Hoạt động - Working";
                scoringData.EmploymentFrom = CalculateDateStartWork(lead.TotalMonthsInJob, lead.TotalYearsInJob);
                scoringData.EmploymentLocation = lead.FullAddress;

                scoringData.EmploymentStatus = "Nhân viên/junior officer";  // chức vụ
                scoringData.EmploymentType = "Không xác định thời hạn - Permanent"; // thời hạn hợp đồng
                scoringData.GrossMonthlyIncome = (double)lead.MonthlyIncome;
                scoringData.Product = lead.IdentityNumber;
                scoringData.IncomeFromOtherSources = 0;
                scoringData.OccupationType = "salaried"; // loại thu nhập
                scoringData.Industry = "Others";    // Others
                scoringData.MaritalStatus = string.Empty;
                scoringData.NatureOfBusiness = string.Empty;
                scoringData.NumberOfChildren = 0;
                scoringData.NumberOfDependents = 0;

                string pcbResult = $"<![CDATA[{pcbXml}]]>";
                scoringData.PCBResponseXML = pcbResult;
                scoringData.PromoCode = "RET";

                scoringData.RequestLimit = (double) requestLimit;
                scoringData.ResidentType = "SELF";   // loại nhà ở hiện tại
                scoringData.State = "VN";
                scoringData.SubIndustry = "Others";
                scoringData.YearsInJob = CalculateYearInJob(lead.TotalMonthsInJob, lead.TotalYearsInJob);
            }
            catch (Exception e)
            {
                LogController.LogError(e);
            }

            return scoringData;
        }

        private static ScoringResponseData BuildResponseData(DataItemResponseType[] response)
        {
            ScoringResponseData scoringResponse = new ScoringResponseData();
            foreach (DataItemResponseType dataItemResponse in response)
            {
                switch (dataItemResponse.name)
                {
                    case DataItemResponseTypeName.Application_Number:
                        scoringResponse.ApplicationNumber = ((String)dataItemResponse.Item).Val;
                        break;

                    case DataItemResponseTypeName.Score:
                        scoringResponse.Score = ((Float)dataItemResponse.Item).Val;
                        break;

                    case DataItemResponseTypeName.Score_Category:
                        scoringResponse.ScoreCategory = ((String)dataItemResponse.Item).Val;
                        break;

                    case DataItemResponseTypeName.Results:
                        scoringResponse.Results = ((String)dataItemResponse.Item).Val;
                        break;

                    case DataItemResponseTypeName.Scheme_Code:
                        scoringResponse.SchemeCode = ((String)dataItemResponse.Item).Val;
                        break;

                    case DataItemResponseTypeName.Score_Credit_Limit:
                        scoringResponse.ScoreCreditLimit = ((Float)dataItemResponse.Item).Val;
                        break;

                    case DataItemResponseTypeName.STATUSCODE:
                        scoringResponse.StatusCode = ((Int)dataItemResponse.Item).Val;
                        break;

                    case DataItemResponseTypeName.STATUSDESC:
                        scoringResponse.StatusDescription = ((String)dataItemResponse.Item).Val;
                        break;
                }
            }

            return scoringResponse;
        }

        public static string CalculateAge(DateTime birthday)
        {
            DateTime now = DateTime.Today;
            int age = now.Year - birthday.Year;
            if (now < birthday.AddYears(age)) age--;

            return age.ToString();
        }

        private static DateTime CalculateDateStartWork(int monthStart, int yearStart)
        {
            DateTime dateStartWork = DateTime.Now.AddMonths(-monthStart).AddYears(-yearStart);

            // set default day start work is 1
            return new DateTime(dateStartWork.Year, dateStartWork.Month, 1);
        }

        private static double CalculateYearInJob(int months, int years)
        {
            return years + Math.Round((double) months / 12, 1);
        }

        private static DataItemType[] GetDataItemType(ScoringData scoreData)
        {
            DataItemType[] itemTypes = new DataItemType[51];
            itemTypes[0] = GetScoreObjStr(DataItemTypeName.Application_Number, scoreData.ApplicationID); // app id
            itemTypes[1] = GetScoreObjFloat(DataItemTypeName.Request_Limit, scoreData.RequestLimit); // default
            itemTypes[2] = GetScoreObjStr(DataItemTypeName.Application_ID, scoreData.ApplicationID); // app id
            itemTypes[3] = GetScoreObjStr(DataItemTypeName.Product, scoreData.Product); // CMND
            itemTypes[4] = GetScoreObjStr(DataItemTypeName.Credit_Card_Type, scoreData.CardType); // Card type
            itemTypes[5] = GetScoreObjStr(DataItemTypeName.Promo_Code, scoreData.PromoCode); // default
            itemTypes[6] = GetScoreObjStr(DataItemTypeName.Age, scoreData.Age); // call calculate age
            itemTypes[7] = GetScoreObjStr(DataItemTypeName.Resident_Type, scoreData.ResidentType); // Loại nhà ở hiện tại : ResidenHouseType
            itemTypes[8] = GetScoreObjStr(DataItemTypeName.Marital_Status, scoreData.MaritalStatus); // Tình trạng hôn nhân : MaritalStatus
            itemTypes[9] = GetScoreObjStr(DataItemTypeName.Address_Type, scoreData.AddressType); // chưa xác định ?

            itemTypes[10] = GetScoreObjStr(DataItemTypeName.State, scoreData.State); // default
            itemTypes[11] = GetScoreObjStr(DataItemTypeName.City, scoreData.City); // Mã tỉnh, địa chỉ ở hiện tại
            itemTypes[12] = GetScoreObjInt(DataItemTypeName.Number_of_Dependents, scoreData.NumberOfDependents); // số người phụ thuộc tài chính
            itemTypes[13] = GetScoreObjInt(DataItemTypeName.Number_of_Children, scoreData.NumberOfChildren); // null
            itemTypes[14] = GetScoreObjStr(DataItemTypeName.Occupation_Type, scoreData.OccupationType); // loại thu nhập . e.x: "salaried"
            itemTypes[15] = GetScoreObjStr(DataItemTypeName.Industry, scoreData.Industry); // default
            itemTypes[16] = GetScoreObjStr(DataItemTypeName.Nature_of_Business, scoreData.NatureOfBusiness); // trình độ học vấn
            itemTypes[17] = GetScoreObjStr(DataItemTypeName.SubIndustry, scoreData.SubIndustry); // default
            itemTypes[18] = GetScoreObjStr(DataItemTypeName.Company_Type, scoreData.CompanyType); // loại hình công ty
            itemTypes[19] = GetScoreObjStr(DataItemTypeName.Employment_type, scoreData.EmploymentType); // thời hạn hợp đồng

            itemTypes[20] = GetScoreObjStr(DataItemTypeName.Employment_Status, scoreData.EmploymentStatus); // chức vụ
            itemTypes[21] = GetScoreObjDate(DataItemTypeName.Employment_From, scoreData.EmploymentFrom); // ngày bắt đầu làm việc
            itemTypes[22] = GetScoreObjFloat(DataItemTypeName.Years_In_Job, scoreData.YearsInJob); //  số năm đã làm việc : year + (month/12)
            itemTypes[23] = GetScoreObjStr(DataItemTypeName.Employment_Location, scoreData.EmploymentLocation); // tên đường, phường, huyện, tỉnh/tp
            itemTypes[24] = GetScoreObjFloat(DataItemTypeName.Gross_Monthly_Income, scoreData.GrossMonthlyIncome); // lương hằng tháng
            itemTypes[25] = GetScoreObjStr(DataItemTypeName.Missing_Information, ""); // null
            itemTypes[26] = GetScoreObjStr(DataItemTypeName.Employer_Status, scoreData.EmployerStatus); // default
            itemTypes[27] = GetScoreObjStr(DataItemTypeName.Employer_Establish_Day, "2"); // null (code e.x is: 10)
            itemTypes[28] = GetScoreObjFloat(DataItemTypeName.Annual_Net_Income, scoreData.AnnualNetIncome); // lương 1 năm = lương hằng tháng * 12
            itemTypes[29] = GetScoreObjFloat(DataItemTypeName.Annual_Gross_Income, scoreData.AnnualGrossIncome); // null (code e.x is: 150000000)

            itemTypes[30] = GetScoreObjFloat(DataItemTypeName.Income_From_Other_Sources, scoreData.IncomeFromOtherSources); // thu nhập khác
            itemTypes[31] = GetScoreObjFloat(DataItemTypeName.Card_Limit, 0); // hạn mức yêu cầu default : 0
            itemTypes[32] = GetScoreObjStr(DataItemTypeName.Card_Expiry, scoreData.CardExpiry); // default
            itemTypes[33] = GetScoreObjStr(DataItemTypeName.PCB_Response_XML, scoreData.PCBResponseXML); // file xml parse string
            itemTypes[34] = GetScoreObjInt(DataItemTypeName.Maximum_Worststatus, 1); // default
            itemTypes[35] = GetScoreObjStr(DataItemTypeName.Result, ""); // default
            itemTypes[36] = GetScoreObjInt(DataItemTypeName.No_of_Contract, 0); // default
            itemTypes[37] = GetScoreObjStr(DataItemTypeName.Results_2, ""); // default
            itemTypes[38] = GetScoreObjFloat(DataItemTypeName.Amount_of_Unpaid_Due_Installments, 0); // default
            itemTypes[39] = GetScoreObjFloat(DataItemTypeName.Overdue_Not_Paid_Amount, 0); // default

            itemTypes[40] = GetScoreObjFloat(DataItemTypeName.Total_Current_Overdue_Amount, 0); // default
            itemTypes[41] = GetScoreObjStr(DataItemTypeName.Results_3, ""); // default
            itemTypes[42] = GetScoreObjFloat(DataItemTypeName.Number_of_Bank_Relationship, 0); // default
            itemTypes[43] = GetScoreObjFloat(DataItemTypeName.No_of_Installment_Loans, 0); // default
            itemTypes[44] = GetScoreObjFloat(DataItemTypeName.Total_Outstanding_Balances, 0); // default
            itemTypes[45] = GetScoreObjFloat(DataItemTypeName.No_of_Credit_Cards, 0); // default
            itemTypes[46] = GetScoreObjFloat(DataItemTypeName.Total_Credit_Limit, 0); // default
            itemTypes[47] = GetScoreObjFloat(DataItemTypeName.Total_Oustanding_Balance_1, 0); // default
            itemTypes[48] = GetScoreObjFloat(DataItemTypeName.No_Overdraft, 0); // default
            itemTypes[49] = GetScoreObjFloat(DataItemTypeName.Total_Credit_Limit_1, 0); // default

            itemTypes[50] = GetScoreObjFloat(DataItemTypeName.Total_Monthly_Payment_Excluding_Overdraft, 0); // default

            return itemTypes;
        }

        private static DataItemType GetScoreObjStr(DataItemTypeName dtItemName, string value)
        {
            DataItemType itemType = new DataItemType();
            itemType.name = dtItemName;
            var str = new String();
            str.Val = value;
            itemType.Item = str;
            return itemType;
        }

        private static DataItemType GetScoreObjInt(DataItemTypeName dtItemName, long value)
        {
            DataItemType itemType = new DataItemType();
            itemType.name = dtItemName;
            Int str = new Int();
            str.ValSpecified = true;
            str.Val = value;
            itemType.Item = str;
            return itemType;
        }

        private static DataItemType GetScoreObjFloat(DataItemTypeName dtItemName, double value)
        {
            DataItemType itemType = new DataItemType();
            itemType.name = dtItemName;
            Float str = new Float();
            str.ValSpecified = true;
            str.Val = value;
            itemType.Item = str;
            return itemType;
        }

        private static DataItemType GetScoreObjDate(DataItemTypeName dtItemName, System.DateTime value)
        {
            DataItemType itemType = new DataItemType();
            itemType.name = dtItemName;
            var str = new Plugins.ApplicationGateway.Soap.DateTime();
            str.ValSpecified = true;
            str.Val = value;
            itemType.Item = str;
            return itemType;
        }
    }
}