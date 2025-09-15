using System;
using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Models
{
    [Serializable]
    public class KalapaFamilyData
    {
        public KalapaFamilyData()
        {
            FamilyMember = new List<FamilyInfoData>();
        }

        public List<FamilyInfoData> FamilyMember { get; set; }
        public string HouseOwner { get; set; }
    }

    public class FamilyInfoData
    {
        public string Name { get; set; }
        public string Gender { get; set; }
        public string Address { get; set; }
        public string DateOfBirth { get; set; }
        public string PersonalID  { get; set; }
        public string MedicalInsurance { get; set; }
    }
}