using System.Data.Entity;
using System.Linq;

using Plugins.VisionGateway.Enum;
using Plugins.VisionGateway.Models;

using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;

namespace Plugins.VisionGateway.Providers
{
    public class VisionContext : DataContext
    {
        public VisionContext() : base(ConnectionEnum.Vision)
        {
        }

        public DbSet<OCRRecordData> OCRRecords { get; set; }
        public DbSet<FaceRecordData> FaceRecords { get; set; }
        public DbSet<KYCRecordData> KYCRecords { get; set; }

        public static bool InsertOCRRecord(OCRRecordData record)
        {
            using (VisionContext context = new VisionContext())
            {
                context.OCRRecords.Add(record);
                context.SaveChanges();
                return true;
            }
        }

        public static bool UpdateOCRRecord(OCRRecordData record)
        {
            using (VisionContext context = new VisionContext())
            {
                OCRRecordData source = context.OCRRecords
                    .FirstOrDefault(item =>
                        item.RequestID == record.RequestID);

                if (source == null)
                {
                    return false;
                }

                source.DateTimeModify = FunctionBase.GetDateTimeModify();
                source.Vendor = record.Vendor ?? "";

                if (string.IsNullOrWhiteSpace(record.ResponseStatus) == false)
                {
                    source.ResponseStatus = record.ResponseStatus;
                }

                if (string.IsNullOrWhiteSpace(record.ResponseCode) == false)
                {
                    source.ResponseCode = record.ResponseCode;
                }

                if (string.IsNullOrWhiteSpace(record.ResponseData) == false)
                {
                    source.ResponseData = record.ResponseData;
                }

                if (string.IsNullOrWhiteSpace(record.ResponseMessage) == false)
                {
                    source.ResponseMessage = record.ResponseMessage;
                }

                source.IdentityNumber = record.IdentityNumber;
                source.FullName = record.FullName;
                source.Birthday = record.Birthday;
                source.FullAddress = record.FullAddress;
                source.HomeTown = record.HomeTown ?? string.Empty;
                source.Gender = record.Gender;

                if (record.DateExpire > 0)
                {
                    source.DateExpire = record.DateExpire;
                }

                if (record.DateIssue > 0)
                {
                    source.DateIssue = record.DateIssue;
                }

                if (record.DateOfBirth > 0)
                {
                    source.DateOfBirth = record.DateOfBirth;
                }

                source.Ethnic = record.Ethnic;
                source.Religion = record.Religion;
                source.Nation = record.Nation ?? string.Empty;
                source.Characteristic = record.Characteristic;
                source.CardType = record.CardType;
                source.IssuePlace = record.IssuePlace;

                context.SaveChanges();
                return true;
            }
        }


        public static bool InsertFaceRecord(FaceRecordData face)
        {
            using (VisionContext context = new VisionContext())
            {
                context.FaceRecords.Add(face);
                context.SaveChanges();
                return true;
            }
        }
        public static bool UpdateFaceRecord(FaceRecordData face)
        {
            using (VisionContext context = new VisionContext())
            {
                FaceRecordData source = context.FaceRecords
                    .Include(item => item.Records)
                    .FirstOrDefault(item => item.RequestID == face.RequestID);

                if (source == null)
                {
                    return false;
                }

                foreach (FaceRecordDetailData record in face.Records)
                {
                    FaceRecordDetailData detail  = source
                        .Records
                        .FirstOrDefault(item => item.API == record.API);

                    if (detail == null)
                    {
                        source.Records.Add(record);
                    }
                }
                
                source.IsRegister = face.IsRegister;
                source.DateTimeModify = FunctionBase.GetDateTimeModify();

                context.SaveChanges();
                return true;
            }
        }


        public static bool InsertKYCRecord(KYCRecordData record)
        {
            using (VisionContext context = new VisionContext())
            {
                context.KYCRecords.Add(record);
                context.SaveChanges();
                return true;
            }
        }

        public static bool UpdateKYCRecord(KYCRecordData record)
        {
            using (VisionContext context = new VisionContext())
            {
                KYCRecordData source = context.KYCRecords
                    .FirstOrDefault(item => item.RequestID == record.RequestID);

                if (source == null)
                {
                    return false;
                }

                source.Result = record.Result;
                source.ScorePercent = record.ScorePercent;
                source.ScoreConfident = record.ScoreConfident;

                source.ResponseCode = record.ResponseCode;
                source.ResponseMessage = record.ResponseMessage;
                source.ResponseData = record.ResponseData;
                source.ResponseStatus = record.ResponseStatus;
                source.DateTimeModify = FunctionBase.GetDateTimeModify();

                context.SaveChanges();
                return true;
            }
        }
    }
}