using System;
using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerInsuranceQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
           
            if (customerProfile == null)
            {
                return;
            }

            bool result = RenewCardBusiness.GetInsuranceContractData(customerProfile.IdentityNumber, out InsuranceContractData insuranceContractData);

            if (result)
            {
                if (insuranceContractData.IsSigned == false && FunctionBase.IsNullOrWhiteSpace(insuranceContractData.PdfPathUpload) == false)
                {
                    goto End;
                }

                if (insuranceContractData.IsSigned == false && FunctionBase.IsNullOrWhiteSpace(insuranceContractData.PdfPathUpload))
                {
                    Content = new { Link = insuranceContractData.LinkRequestSign};
                }

                if (insuranceContractData.IsSigned)
                {
                    Content = new { Link = string.Empty};
                }

                ResponseCode = ResponseEnum.Success;
                return;
            }


            End:
            string birthDay = GetFieldValue(PluginFieldEnum.CustDob);
            string address = GetFieldValue(PluginFieldEnum.CustAddress);
            if (FunctionBase.IsNullOrWhiteSpace(birthDay, address))
            {
                Description = "Vui lòng nhập đầy đủ thông tin địa chỉ và ngày sinh";
                return;
            }

            insuranceContractData = new InsuranceContractData
            {
                IdentityNumber = customerProfile.IdentityNumber,
                CustomerName = customerProfile.FullName,
                PhoneNumber = customerProfile.PhoneNumber,
                AgreementNo = customerProfile.AccountNumber,
                DateOfBirth = birthDay,
                PermanentAddress = address
            };

            result = RenewCardBusiness.InitialInsurance(RequestID, insuranceContractData, out Description);

            if (result)
            {
                Content = new { Link = Description };
                Description = string.Empty;
                ResponseCode = ResponseEnum.Success;
            }
            else
            {
                ResponseCode = ResponseEnum.Error;
            }
        }
    }
}
