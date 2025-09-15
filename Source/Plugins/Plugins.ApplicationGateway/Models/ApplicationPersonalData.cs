using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;

using ServiceGateway.Library.Global;

namespace Plugins.ApplicationGateway.Models
{
    public class ApplicationPersonalData
    {
        public string FullName { get; set; }
        public string Gender { get; set; }
        public int BirthDay { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string IdentityNumber { get; set; }
        public string OldIdentityNumber { get; set; }
        public int IssueDate { get; set; }
        public string IssuePlace { get; set; }
        public string MaritalStatus { get; set; }
        public string Education { get; set; }
        public int NumberOfDependents { get; set; }
        public string ResidentHouseType { get; set; }
        public int ResidentTimeYear { get; set; }
        public int ResidentTimeMonth { get; set; }
        /// <summary>
        /// Thu nhập vợ chồng
        /// </summary>
        public double? CoupleIncome { get; set; }

        [IgnoreDataMember]
        public string IssuePlaceID
        {
            get
            {
                if (string.IsNullOrWhiteSpace(LocalIssuePlaceID))
                {
                    LocalIssuePlaceID = IssuePlace == IssuePlaceEnum.DefaultPlaceValue
                        ? IssuePlaceEnum.DefaultPlaceID
                        : GeneralBusiness.GetCity(IssuePlace)
                            ?.Link.CASID ?? IssuePlaceEnum.DefaultPlaceID;
                }

                return LocalIssuePlaceID;
            }
        }
        private string LocalIssuePlaceID;


        [IgnoreDataMember]
        public string IdentityType => IdentityNumber.Length == 9
            ? F1IdentityTypeEnum.NationalIDCard9
            : F1IdentityTypeEnum.NationalIDCard12;

        [IgnoreDataMember]
        public bool IsHasOldIdentityNumber =>
            string.IsNullOrWhiteSpace(OldIdentityNumber) == false &&
            OldIdentityNumber.Length == 9 &&
            OldIdentityNumber != IdentityNumber;

        [IgnoreDataMember]
        public DateTime DateIssue => FunctionBase.GetDate(IssueDate.ToString());

        [IgnoreDataMember]
        public DateTime DateOfBirth => FunctionBase.GetDate(BirthDay.ToString());

        [IgnoreDataMember]
        public List<string> CustomerNames => LocalCustomerNames ?? (LocalCustomerNames = GetNames());

        private List<string> LocalCustomerNames;
        public string FirstName => CustomerNames.Count > 0 ? CustomerNames.First() : string.Empty;
        public string LastName => CustomerNames.Count > 0 ? CustomerNames.Last() : string.Empty;
        public string MiddleName
        {
            get
            {
                List<string> list = new List<string>();
                for (int i = 1; i < CustomerNames.Count - 1; i++)
                {
                    list.Add(CustomerNames[i]);
                }

                return string.Join(" ", list);
            }
        }

        public List<string> GetNames()
        {
            if (string.IsNullOrWhiteSpace(FullName))
            {
                return new List<string>();
            }

            string fullName = (FullName + string.Empty)
                .Trim()
                .Replace("  ", " ");

            TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
            return fullName.Split(' ')
                .Select(item => textInfo.ToTitleCase(item))
                .ToList();
        }
    }
}