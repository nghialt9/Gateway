using System.Linq;
using System.Collections.Generic;
using Plugins.ESBGateway.Models;
using System.Data.SqlClient;
using System.Data;
using System;

namespace Plugins.ESBGateway.Providers
{
    public class UserAccountContext : PluginContext
    {
        private const string SqlQueryFirebaseTokens = @"
            Begin Transaction
            Begin Try
                Declare @MessageTable As Table (
					PhoneNumber VARCHAR(50),
		            UserID Int,
					Content nvarchar(500),
					Title nvarchar(500),
					IsSMS bit
	            );

				Declare @NotificationTable As Table (
					NotificationID Int,
					UserID Int
				);

	            Insert Into @MessageTable
				Select
					PhoneNumber = @PhoneNumber,
					UserID = Case 
						When Accounts.ID = '' or Accounts.ID Is Null 
						Then 0 
						Else Accounts.ID
					End,
					Content = @Content,
					Title = 'VietCredit xin thông báo',
					IsSMS = Profiles.IsSMS
				From
					dbo.[Profile] As Profiles With(NoLock)		            
				Inner Join
					dbo.Account As Accounts With(NoLock)
					On
						Accounts.ProfileID = Profiles.ID
					And Accounts.AccountStatus = 0
					And Profiles.PhoneNumber = @PhoneNumber

				-- INSERT INTO APP NOTIFICATION
				Declare @DateTimeCreate As DateTime = GetDate();
				Merge Into dbo.AppNotification As Destination
				Using 
				(
					Select
						UserID,
						Content As [Content],
						@DateTimeCreate As [CreatedAt],
						2 As [CreatedBy],
						Content As [ShortDescription],
						Title As [Title]
					From 
						@MessageTable MessageTable
					Where
						MessageTable.IsSMS = 0
				) As Source On 1 = 0
				WHEN NOT MATCHED BY TARGET THEN
				Insert(
					[Content],
					[CreatedAt],
					[CreatedBy],		
					[ShortDescription],
					[Title])
				Values(
					Content,
					@DateTimeCreate,
					2,
					Content,
					Title)
				OutPut Inserted.Id, Source.UserID
				Into @NotificationTable;

				-- INSERT INTO MANAGE NOTIFICATION
				Insert into ManageNotification(
					[Type],
					[TypeId],
					[CreatedAt],
					[ReceiverId],
					[CreatedBy],
					[Read],
					[ReadAt])
				Select
					[Type] = 'AppNotification',
					[TypeId] = NotificationTable.NotificationID,
					[CreatedAt] = @DateTimeCreate,
					[ReceiverId] = NotificationTable.UserID,
					[CreatedBy] = 1,
					[Read] = 0,
					[ReadAt] = NULL
				From
					@MessageTable MessageTable
				Inner Join 
					@NotificationTable NotificationTable
					On MessageTable.UserID = NotificationTable.UserID
				Where
					MessageTable.IsSMS = 0

	            -- QUERY FCM TOKENS
	            Select
		            Token = Tokens.RegistrationToken,
					IsSMS = Notifications.IsSMS,
					Content = Notifications.Content,
					Title = Notifications.Title,
					PhoneNumber = Notifications.PhoneNumber
	            From
		            @MessageTable Notifications	

	            Left Join
		            dbo.FcmSubscription As Tokens With(NoLock)
		            On
			            Tokens.OwnerID = Notifications.UserID

                Commit Transaction;
                Select @Result = 1;
            End Try
            Begin Catch
                Rollback Transaction;
                Select @Result = -1;
            End Catch";

        public static NotificationData GetFirebaseTokens(PushNotificationSMSRequestData pushNotification)
        {
			NotificationData result;

			List<object> parameters = new List<object>();
			SqlParameter outParameter = new SqlParameter();
			outParameter.ParameterName = "Result";
			outParameter.SqlDbType = SqlDbType.Int;
			outParameter.Direction = ParameterDirection.Output;

			parameters.Add(new SqlParameter("PhoneNumber", pushNotification.Phone));
			parameters.Add(new SqlParameter("Content", pushNotification.Message));
			parameters.Add(outParameter);

			try
			{
				using (UserAccountContext context = new UserAccountContext())
				{
					result = context.Database
						.SqlQuery<NotificationData>(SqlQueryFirebaseTokens, parameters.ToArray())
						.FirstOrDefault();
				}
			}
			catch (Exception ex)
            {
				return null;
            }

			return result;
		}
    }
}