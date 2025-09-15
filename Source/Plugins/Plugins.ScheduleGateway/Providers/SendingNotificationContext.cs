using Plugins.ScheduleGateway.Models;
using ServiceGateway.Core.Providers;
using ServiceGateway.Model.Enum;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using ConnectionEnum = Plugins.ScheduleGateway.Enum.ConnectionEnum;

namespace Plugins.ScheduleGateway.Providers
{
    public class SendingNotificationContext : DataContext
    {
        protected SendingNotificationContext() : base(ConnectionEnum.VietCreditApp)
        {
        }

        static SendingNotificationContext()
        {
        }

		private static string SqlGetUnSendSMSMessage = @"
            Begin Transaction
            Begin Try
                Declare @MessageTable As Table (
					PhoneNumber VARCHAR(15),
		            MessageID Bigint,
		            Content NVarchar(500),
					IsSMS bit,
                    AccountNumber VARCHAR(10),
                    FullName NVarchar(50),
                    MessageType Varchar(50)
	            );

	            -- SELECT TOP 50
	            Insert Into @MessageTable
                Select Top 50
					PhoneNumber =
					Case 
						When Notifications.PhoneNumber = '' or Notifications.PhoneNumber Is Null 
						Then Profiles.UserName 
						Else Notifications.PhoneNumber
					End,
                    MessageID = Notifications.MessageID,
		            Content = Notifications.[Message],
					IsSMS = 
					Case 
						When Profiles.IsSMS Is Null or Profiles.IsSMS = ''
						Then 1 
						Else Profiles.IsSMS
					End,
                    AccountNumber =
					Case 
						When Profiles.AccountNumber = '' or Profiles.AccountNumber Is Null 
						Then Profiles.UserName 
						Else Profiles.AccountNumber
					End,
                    FullName = Profiles.LastName + ' ' +  Profiles.FirstName,
                    MessageType = Notifications.MessageType
                From
                    dbo.SMSNotification As Notifications With(NoLock)
	            Left Join (
					Select
						Profiles.CIFNumber,
						Accounts.UserName,
						Profiles.IsSMS,
						Profiles.AccountNumber,
						Profiles.FullName,
						Profiles.LastName,
						Profiles.FirstName,
                        ROW_NUMBER() OVER (PARTITION BY CIFNumber ORDER BY Profiles.ID DESC) as RN
					From
						dbo.[Profile] As Profiles With(NoLock)		            
					Inner Join
						dbo.Account As Accounts With(NoLock)
						On
							Accounts.ProfileID = Profiles.ID
						And Accounts.AccountStatus = 0
				) Profiles
					On  
			            Profiles.CIFNumber = Notifications.CIFNumber
                        And Profiles.RN = 1
                Where 
                    IsNotify = 0
                And DateTimeOriginal >= @DateTimeFrom
                Order By DateTimeOriginal

	            -- SET FLAG IS_NOTIFY = TRUE
	            Update dbo.SMSNotification
	            Set 
		            IsNotify = 1
	            Where MessageID In (Select MessageID From @MessageTable);

	            -- QUERY FCM TOKENS
	            Select
					[To] = Notifications.PhoneNumber,
		            Content = Notifications.Content,
					IsSMS = Notifications.IsSMS,
					AccountNumber = Notifications.AccountNumber,
					FullName = Notifications.FullName,
                    MessageType = Notifications.MessageType
	            From
		            @MessageTable Notifications

                Commit Transaction;
                Select @Result = 1;
            End Try
            Begin Catch
                Rollback Transaction;
                Select @Result = -1;
            End Catch";

		private static string SqlGetUnSendReminder = @"
			Begin Transaction
			Begin Try
				Declare @MessageTable As Table (
					MessageID Bigint,
					Content NVarchar(2000),
					Title Nvarchar(1000),
					IsRead Nvarchar(5),
                    PhoneNumber VARCHAR(50)
				);

				-- SELECT TOP 50
				Insert Into @MessageTable
				Select Top 50
					MessageID = Notifications.MessageID,
					Content = Notifications.MessageContent,
					Title = Notifications.MessageTitle,
                    IsRead = Notifications.IsRead,
                    PhoneNumber = Notifications.PhoneNumber
				From
					dbo.NotificationReminder As Notifications With(NoLock)
				Where
					IsNotify = 0
				And Notifications.MessageType = 'SMS_PD'
				And DateImport >= @DateFrom
				Order By MessageID

				-- SET FLAG IS_NOTIFY = TRUE
				Declare @CurrentDateTime As BigInt = Convert(BigInt, Convert(Varchar(8), GetDate(), 112) + Replace(Convert(Varchar(8), GetDate(), 114), ':', ''))
				Update dbo.NotificationReminder
				Set 
					IsNotify = 1,
					DateTimeNotify = @CurrentDateTime
				Where 
					MessageID In (Select MessageID From @MessageTable);

				-- QUERY FCM TOKENS
				Select
                    [To] = Notifications.PhoneNumber,
					IsRead = Notifications.IsRead,
					Content = Notifications.Content,
                    FullName = Notifications.Title
				From
					@MessageTable Notifications	

				Commit Transaction;
				Select @Result = 1;
			End Try
			Begin Catch
				Rollback Transaction;
				Select @Result = -1;
			End Catch
        ";

		private static string SqlGetUnSendSMSReminder = @"
            Begin Transaction
			Begin Try
				Declare @MessageTable As Table (
					PhoneNumber Varchar(50),
					MessageID Bigint,
					Content NVarchar(2000),
                    AccountNumber VARCHAR(10),
                    FullName NVarchar(50)
				);

				-- SELECT TOP 50
				Insert Into @MessageTable
				Select Top 50
					PhoneNumber = Notifications.PhoneNumber,
					MessageID = Notifications.MessageID,
					Content = Notifications.MessageContent,
                    AccountNumber =
					Case 
						When Profiles.AccountNumber = '' or Profiles.AccountNumber Is Null 
						Then Profiles.PhoneNumber 
						Else Profiles.AccountNumber
					End,
                    FullName = Profiles.LastName + ' ' +  Profiles.FirstName
				From
					dbo.NotificationReminder As Notifications With(NoLock)
				Left Join (
					Select
						Profiles.CIFNumber,
						Profiles.AccountNumber,
						Profiles.PhoneNumber,
						Profiles.FullName,
						Profiles.LastName,
						Profiles.FirstName
					From
						dbo.[Profile] As Profiles With(NoLock)		            
					Inner Join
						dbo.Account As Accounts With(NoLock)
						On
							Accounts.ProfileID = Profiles.ID
						And Accounts.AccountStatus = 0
				) Profiles
					On  
			            Profiles.CIFNumber = Notifications.CIFNumber
				Where
					IsNotify = 0
				And Notifications.MessageType = 'SMS_INVOICE'
				And DateImport >= @DateFrom
				Order By MessageID

				-- SET FLAG IS_NOTIFY = TRUE
				Declare @CurrentDateTime As BigInt = Convert(BigInt, Convert(Varchar(8), GetDate(), 112) + Replace(Convert(Varchar(8), GetDate(), 114), ':', ''))
				Update dbo.NotificationReminder
				Set 
					IsNotify = 1,
					DateTimeNotify = @CurrentDateTime
				Where 
					MessageID In (Select MessageID From @MessageTable);

				-- QUERY Mobile Number
	            Select
		            [To] = Notifications.PhoneNumber,
		            Content = Notifications.Content,
					AccountNumber = Notifications.AccountNumber,
					FullName = Notifications.FullName
	            From
		            @MessageTable Notifications	

				Commit Transaction;
				Select @Result = 1;
			End Try
			Begin Catch
				Rollback Transaction;
				Select @Result = -1;
			End Catch
        ";

		public static List<SMSNotificationData> GetBalanceSMSNotifications(DateTime dateFrom)
		{
			List<SMSNotificationData> result;
			long dateTimeFrom = long.Parse(dateFrom.ToString(PatternEnum.DateTime));

			List<object> parameters = new List<object>();
			SqlParameter outParameter = new SqlParameter();
			outParameter.ParameterName = "Result";
			outParameter.SqlDbType = SqlDbType.Int;
			outParameter.Direction = ParameterDirection.Output;

			parameters.Add(new SqlParameter("DateTimeFrom", dateTimeFrom));
			parameters.Add(outParameter);

			using (SendingNotificationContext context = new SendingNotificationContext())
			{
				result = context.Database
					.SqlQuery<SMSNotificationData>(SqlGetUnSendSMSMessage, parameters.ToArray())
					.ToList();
			}

			return result;
		}

		public static List<SMSNotificationData> GetReminderNotifications(DateTime dateFrom)
        {
            List<SMSNotificationData> result;
            int date = int.Parse(dateFrom.ToString(PatternEnum.Date));

            List<object> parameters = new List<object>();
            SqlParameter outParameter = new SqlParameter();
            outParameter.ParameterName = "Result";
            outParameter.SqlDbType = SqlDbType.Int;
            outParameter.Direction = ParameterDirection.Output;

            parameters.Add(new SqlParameter("DateFrom", date));
            parameters.Add(outParameter);

            using (SendingNotificationContext context = new SendingNotificationContext())
            {
                result = context.Database
                    .SqlQuery<SMSNotificationData>(SqlGetUnSendReminder, parameters.ToArray())
                    .ToList();
            }

            return result;
        }

		public static List<SMSNotificationData> GetReminderSMSNotifications(DateTime dateFrom)
		{
			List<SMSNotificationData> result;
			int date = int.Parse(dateFrom.ToString(PatternEnum.Date));

			List<object> parameters = new List<object>();
			SqlParameter outParameter = new SqlParameter();
			outParameter.ParameterName = "Result";
			outParameter.SqlDbType = SqlDbType.Int;
			outParameter.Direction = ParameterDirection.Output;

			parameters.Add(new SqlParameter("DateFrom", date));
			parameters.Add(outParameter);

			using (SendingNotificationContext context = new SendingNotificationContext())
			{
				result = context.Database
					.SqlQuery<SMSNotificationData>(SqlGetUnSendSMSReminder, parameters.ToArray())
					.ToList();
			}

			return result;
		}
	}
}