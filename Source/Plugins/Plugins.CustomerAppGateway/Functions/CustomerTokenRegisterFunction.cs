using System;

using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Attributes;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    [NotValidateSession]
    public class CustomerTokenRegisterFunction : MasterFunction
    {
        public override void Execute()
        {
            TokenFirebaseData firebaseToken = new TokenFirebaseData();
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            firebaseToken.OwnerID = 1;

            if (customerProfile != null)
            {
                firebaseToken.OwnerID = customerProfile.UserID;
            }

            firebaseToken.ID = Guid.NewGuid();
            firebaseToken.DeviceID = GetFieldValue(PluginFieldEnum.DeviceID);
            firebaseToken.RegistrationToken = GetFieldValue(PluginFieldEnum.TokenFirebase);
            firebaseToken.DateTimeExpire = DateTime.Now.AddDays(15);
            firebaseToken.CreatedAt = DateTime.Now;
            firebaseToken.ModifiedAt = DateTime.Now;       
            firebaseToken.DeviceADID = GetFieldValue(PluginFieldEnum.DeviceADID);
            firebaseToken.DeviceADIDBackup = GetFieldValue(PluginFieldEnum.DeviceADIDBackup);
            firebaseToken.AdjustADID = GetFieldValue(PluginFieldEnum.AdjustADID);
            firebaseToken.IsSupportNFC = FunctionBase.ConvertToBool(GetFieldValue(PluginFieldEnum.IsSupportNFC));

            string platfrom = GetFieldValue(PluginFieldEnum.Platform);
            firebaseToken.Platform = 0;
            if (platfrom.Contains("iOS"))
            {
                firebaseToken.Platform = 1;
            }

            bool result = UserAccountBusiness.RegisterTokens(firebaseToken);
            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}
