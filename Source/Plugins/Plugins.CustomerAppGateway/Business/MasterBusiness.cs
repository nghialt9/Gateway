using System.Collections.Generic;

using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Library.Global;

namespace Plugins.CustomerAppGateway.Business
{
    public static class MasterBusiness
    {
        public static MasterData GetMasterData()
        {
            MasterData master = new MasterData();
            master.CustomerTypes = GetCustomerTypes();
            master.CardTypes = GetCardTypes();
            master.CardLimits = GetCardLimits();
            master.PaymentDays = GetPaymentDays();
            master.DeliveryAddress = GetDeliveryAddress();
            master.Designations = GetDesignations();
            master.DocumentTypes = GetDocumentTypes();
            master.Relationships = GetRelationships();
            master.SalaryRanks = GetSalaryRanks();
            master.MaritalStatuses = GetMaritalStatuses();
            master.FinancialCompanies = GetFinancialCompanies();
            master.BusinessCustomerType = GetBusinessCustomerTypes();

            return master;
        }

        private static object GetCustomerTypes()
        {
            List<OptionData> result = new List<OptionData>();
            result.Add(new OptionData("Thu nhập từ lương", CustomerCategoryEnum.Normal));
            result.Add(new OptionData("Hộ kinh doanh/Tiểu thương", CustomerCategoryEnum.Business));
            result.Add(new OptionData("Sinh viên", CustomerCategoryEnum.Student));

            return result;
        }
        public static object GetBusinessCustomerType()
        {
            List<OptionData> result = new List<OptionData>();
            result.Add(new OptionData("KH Sinh viên", BusinessCustomerTypeEnum.StudentsCard));
            result.Add(new OptionData("KH Nông dân", BusinessCustomerTypeEnum.FarmerCard));
            result.Add(new OptionData("KH CBNV VietCredit", BusinessCustomerTypeEnum.LiteCard));
            result.Add(new OptionData("KH ĐV Hành chính sự nghiệp nhà nước", BusinessCustomerTypeEnum.StateCard));
            result.Add(new OptionData("KH cung cấp chứng từ chứng minh thu nhập", BusinessCustomerTypeEnum.SalaryCard));
            result.Add(new OptionData("KH cung cấp chứng từ đơn vị công tác", BusinessCustomerTypeEnum.ExpressCard));
            result.Add(new OptionData("KH mua nhà", BusinessCustomerTypeEnum.MortgageCard));

            return result;

        }

        private static object GetCardTypes()
        {
            List<OptionData> result = new List<OptionData>();
            result.Add(new OptionData("Thu nhập từ lương", CardTypeEnum.Normal));
            result.Add(new OptionData("Hộ kinh doanh/Tiểu thương", CardTypeEnum.Business));
            result.Add(new OptionData("Sinh viên", CardTypeEnum.Student));

            return result;
        }

        private static object GetCardLimits()
        {
            const int min = 5;
            const int max = 100;

            List<OptionData> result = new List<OptionData>();
            for (int i = min; i <= max; i += 5)
            {
                string value = (i * 1000000).ToString();
                string display = FunctionBase.FormatDecimal(value);
                result.Add(new OptionData(display, value));
            }

            return result;
        }

        private static object GetPaymentDays()
        {
            const int min = 2;
            const int max = 28;

            List<OptionData> result = new List<OptionData>();
            for (int i = min; i <= max; i++)
            {
                string value = i.ToString();
                result.Add(new OptionData(value, value));
            }

            return result;
        }

        private static object GetDeliveryAddress()
        {
            List<OptionData> result = new List<OptionData>();
            result.Add(new OptionData("Địa chỉ nơi ở hiện tại", "Residential Address"));
            result.Add(new OptionData("Địa chỉ nơi công tác", "Office Address"));
            result.Add(new OptionData("Địa chỉ hộ khẩu", "Permanent Address"));

            return result;
        }

        private static object GetDesignations()
        {
            List<OptionData> result = new List<OptionData>();

            foreach (MasterDesignationData designation in GeneralBusiness.GetDesignations())
            {
                OptionData item = new OptionData(designation.DesignationName, designation.DesignationCode);
                result.Add(item);
            }

            return result;
        }

        private static object GetDocumentTypes()
        {
            List<OptionData> result = new List<OptionData>();

            foreach (MasterDocumentTypeData documentType in GeneralBusiness.GetDocumentTypes())
            {
                OptionData item = new OptionData(documentType.DocumentTypeName, documentType.DocumentTypeCode);
                result.Add(item);
            }

            return result;
        }

        private static object GetRelationships()
        {
            List<OptionData> result = new List<OptionData>();

            foreach (MasterRelationshipData relationship in GeneralBusiness.GetRelationships())
            {
                OptionData item = new OptionData(relationship.DisplayName, relationship.RelationshipCode);
                result.Add(item);
            }

            return result;
        }

        private static object GetSalaryRanks()
        {
            List<OptionData> result = new List<OptionData>();
            List<int> ranks = new List<int>
            {
                4, 5, 6, 7, 8, 9, 10,
                11, 12, 13, 14, 15, 16, 17, 18, 19, 20,
                21, 22, 23, 24, 25, 26, 27, 28, 29, 30,
                35, 40, 45, 50, 55, 60, 70, 80, 90, 100
            };

            foreach (int rank in ranks)
            {
                string display = rank.ToString();
                string value = (rank * 1000000).ToString();

                OptionData item = new OptionData(display, value);
                result.Add(item);
            }

            return result;
        }

        private static object GetMaritalStatuses()
        {
            List<OptionData> result = new List<OptionData>();

            foreach (MasterMaritalStatusData marital in GeneralBusiness.GetMaritalStatuses())
            {
                OptionData item = new OptionData(marital.DisplayName, marital.MaritalStatusCode);
                result.Add(item);
            }

            return result;
        }

        private static object GetBusinessCustomerTypes()
        {
            List<OptionData> result = new List<OptionData>();

            foreach (BusinessCustomerTypeData product in GeneralBusiness.GetBusinessCustomerTypes())
            {
                OptionData item = new OptionData(product.Name, product.Code, product.SortOrder);
                result.Add(item);
            }

            return result;
        }

        private static object GetFinancialCompanies()
        {
            List<OptionData> result = new List<OptionData>();

            foreach (FinancialCompanyData product in GeneralBusiness.GetFinancialCompanies())
            {
                OptionData item = new OptionData(product.CompanyName, product.CompanyName);
                result.Add(item);
            }

            return result;
        }
    }
}