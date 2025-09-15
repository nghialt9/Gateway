using Plugins.VisionGateway.Business;
using Plugins.VisionGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.VisionGateway.Functions
{
    public class IdentityOCRFunction : MasterFunction
    {
        public override void Execute()
        {
            string imageFront = GetFieldValue("FrontImage");
            string imageBack = GetFieldValue("BackImage");
            string json = @"{""data"":{""address"":""14 01B C/c M\u1ef9 Ph\u00fa, P T\u00e2n Ki\u1ec3ng, Qu\u1eadn 7, TP H\u1ed3 Ch\u00ed Minh"",""address_raw"":""14.01B C/c M\u1ef9 Ph\u00fa T\u00e2n Ki\u1ec3ng, Qu\u1eadn 7, TP. H\u1ed3 Ch\u00ed Minh"",""address_score"":0.9997879167397817,""birthday"":""07-04-1985"",""birthday_raw"":""07/04/1985"",""birthday_score"":0.9999617338180542,""card_type"":""cccd"",""characteristic"":""N\u1ed1t ru\u1ed3i C2cm d\u01b0\u1edbi sau \u0111u\u00f4i m\u1eaft ph\u1ea3i"",""characteristic_score"":0.9999408721923828,""ethnic"":""N/A"",""expiry"":""07-04-2025"",""expiry_raw"":""07/04/2025"",""expiry_score"":0.9999228715896606,""hometown"":""X Long H\u01b0ng B, H L\u1ea5p V\u00f2, \u0110\u1ed3ng Th\u00e1p"",""hometown_raw"":""Long H\u01b0ng B, L\u1ea5p V\u00f2 \u0110\u1ed3ng Th\u00e1p"",""hometown_score"":0.9999724456242153,""id"":""087185000353"",""id_number_raw"":""087185000353"",""id_score"":0.9944674372673035,""issue_authority"":""C\u1ee4C TR\u01af\u1edeNG C\u1ee4C C\u1ea2NH S\u00c1T \u0110KQL C\u01af TR\u00da V\u00c0 DLQG V\u1ec0 D\u00c2N C\u01af"",""issue_authority_raw"":""C\u1ee4C TR\u01af\u1edeNG C\u1ee4C C\u1ea2NH S\u00c1T \u0110KQL C\u01af TR\u00da V\u00c0 DLQG V\u1ec0 D\u00c2N C\u01af"",""issue_authority_score"":0.9999784506284274,""issue_date"":""09-08-2017"",""issue_date_raw"":""Ng\u00e0y 09 th\u00e1ng 08 n\u0103m 2017"",""issue_date_score"":0.9999472995599111,""name"":""L\u00ca TH\u1eca XU\u00c2N LAM"",""name_raw"":""L\u00ca TH\u1eca XU\u00c2N LAM"",""name_score"":0.9999966621398926,""nationality"":""Vi\u1ec7t Nam"",""nationality_score"":0.9999881982803345,""religion"":""N/A"",""sex"":""N\u1eef"",""sex_score"":0.9999982118606567,""words_name_raw"":""L\u00ca TH\u1eca XU\u00c2N LAM""},""status"":""successful""}";
            OCRResponseData response = FunctionBase.Deserialize<OCRResponseData>(json);
            OCRData data = response.Data;

            OCRRecordData record = new OCRRecordData();
            record.ImageFront = imageFront;
            record.ImageBack = imageBack;
            record.FullName = data.FullName;
            record.IdentityNumber = data.IdentityNumber;
            record.Gender = data.Gender;
            record.Birthday = data.Birthday;
            record.DateOfBirth = data.DateOfBirth;
            record.FullAddress = data.FullAddress;
            record.DateIssue = data.DateIssue;
            record.DateExpire = data.DateExpire;
            record.IssuePlace = data.IssuePlace;
            record.Characteristic = data.Characteristic;
            record.Ethnic = data.Ethnic;
            record.Religion = data.Religion;
            record.CardType = data.CardType;
            record.Nation = data.Nation;
            record.HomeTown = data.HomeTown;

            Content = record;
            ResponseCode = ResponseEnum.Success;
        }
    }
}