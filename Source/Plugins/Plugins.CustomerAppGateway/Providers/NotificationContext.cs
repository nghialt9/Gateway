using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Extension;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Providers
{
    public class NotificationContext : PluginContext
    {
        private static readonly string ScriptGetUnSendReminder;

        static NotificationContext()
        {
            ScriptGetUnSendReminder = PluginSetting.Get(PluginSettingEnum.ScriptGetUnSendReminder);
        }

        public DbSet<AppNotificationData> AppNotifications { get; set; }
        public DbSet<SMSNotificationData> SMSNotifications { get; set; }


        private const string SqlSearchNotifications = @"
            IF @UserID > 0
                BEGIN
                    SELECT
                        @TotalUnread = Count(1),
                        @TotalUnreadPromotions = IsNull(Sum(Case When Type = 'Promotion' Then 1 Else 0 End), 0),
                        @TotalUnreadNews = IsNull(Sum(Case When Type = 'Notification' Then 1 Else 0 End), 0),
                        @TotalUnreadNotifications = IsNull(Sum(Case When Type = 'AppNotification' Then 1 Else 0 End), 0)
                    FROM
		            (
			            SELECT
				            TypeId,
				            [Type]				            
			            FROM
				            ManageNotification WITH(NOLOCK)
			            WHERE
				            ReceiverId = @UserID
                        AND [Read] = 0
			            GROUP BY TypeId, [Type]
		            ) Result;
                END
            ELSE
                BEGIN
                    SET @TotalUnread = 0;
                    SET @TotalUnreadPromotions = 0;
                    SET @TotalUnreadNews = 0;
                    SET @TotalUnreadNotifications = 0;
                END

            ;
            WITH 
            ListHotPromotions As
            (
	            SELECT
		            NotificationID = Id,
		            NotificationType = 'Promotion',
		            NotificationTitle = Title,
		            ShortDescription = ShortDescription, 
		            PhotoUrl = FeaturePhotoUrl,
		            DateCreate = CreatedAt,
		            IsRead = Convert(Bit, 0),
		            IsFeature = Convert(Bit, 1)
	            FROM [Promotion] WITH(NOLOCK)
	            WHERE 
		            IsFeaturePromotion = 1
                And IsDisable = 0
	            And @PageIndex = 0	
            ),
            ListHotNews As
            (
	            SELECT
		            NotificationID = Id,
		            NotificationType = 'Notification',
		            NotificationTitle = Title,
		            ShortDescription = ShortDescription, 
		            PhotoUrl = FeaturePhotoUrl,
		            DateCreate = CreatedAt,
		            IsRead = Convert(Bit, 0),
		            IsFeature = Convert(Bit, 1)
	            FROM [Notification] WITH(NOLOCK)
	            WHERE 
		            IsFeatureNotification = 1
                And IsDisable = 0
	            And @PageIndex = 0	
            ),
            ListPromotions As 
            (
	            SELECT		
		            Promotion.Id,
                    IsRead = Max(Case When ManageNotification.[Read] = 0 Then 0 Else 1 End) -- NULL as IsRead = 1
	            FROM 
                    Promotion WITH(NoLock)
                LEFT JOIN
                    ManageNotification WITH(NoLock)
                    ON  ManageNotification.TypeId = Promotion.Id
                    AND ManageNotification.[Type] = 'Promotion'
                    AND ManageNotification.ReceiverId > 0
                    AND ManageNotification.ReceiverId = @UserID
	            WHERE 1 = 
			            CASE 
				            WHEN @Keyword = '' THEN 1
				            WHEN Title LIKE N'%' + @Keyword + '%' COLLATE Latin1_General_CI_AI THEN 1
				            ELSE 0
			            END
                    AND IsFeaturePromotion = 0
                    And IsDisable = 0
                    AND @NotificationType In ('', 'Promotion')
	            GROUP BY Promotion.Id
            ),
            ListNotifications
            AS (
	            SELECT		
		            [Notification].Id,		
                    IsRead = Max(Case When ManageNotification.[Read] = 0 Then 0 Else 1 End) -- NULL as IsRead = 1
	            FROM
                    [Notification] WITH(NoLock)
                LEFT JOIN
                    ManageNotification WITH(NoLock)
                    ON  ManageNotification.TypeId = [Notification].Id
                    AND ManageNotification.[Type] = 'Notification'
                    AND ManageNotification.ReceiverId > 0
                    AND ManageNotification.ReceiverId = @UserID
	            WHERE 1 = 
			            CASE 
				            WHEN @Keyword = '' THEN 1
				            WHEN Title LIKE N'%' + @Keyword + '%' COLLATE Latin1_General_CI_AI THEN 1
				            ELSE 0
			            END
                    AND IsFeatureNotification = 0
                    And IsDisable = 0
                    AND @NotificationType In ('', 'Notification')
	            GROUP BY [Notification].Id
            ),
            ListAppNotifications
            AS (
	            SELECT		
		            AppNotification.Id,		
                    IsRead = Max(Case When ManageNotification.[Read] = 1 Then 1 Else 0 End)
	            FROM
                    AppNotification WITH(NoLock)
                INNER JOIN
                    ManageNotification WITH(NoLock)
                    ON  ManageNotification.TypeId = AppNotification.Id
                    AND ManageNotification.[Type] = 'AppNotification'
                    AND ManageNotification.ReceiverId > 0
                    AND ManageNotification.ReceiverId = @UserID
	            WHERE 1 = 
			            CASE 
				            WHEN @Keyword = '' THEN 1
				            WHEN Title LIKE N'%' + @Keyword + '%' COLLATE Latin1_General_CI_AI THEN 1
				            ELSE 0
			            END
                    AND @NotificationType In ('', 'AppNotification')
	            GROUP BY AppNotification.Id
            )

            SELECT * FROM ListHotPromotions
            UNION
            SELECT * FROM ListHotNews
            UNION
            SELECT
	            NotificationID = Id,
	            NotificationType = NotificationType,
	            NotificationTitle = Title,
	            ShortDescription = ShortDescription, 
	            PhotoUrl = FeaturePhotoUrl,
	            DateCreate = CreatedAt,
                IsRead = Cast(IsRead AS Bit),
	            IsFeature = Convert(Bit, 0)
            FROM
            (
	            SELECT		
		            NotificationType = 'Promotion',
		            Promotion.Id,
		            Promotion.Title,
		            Promotion.ShortDescription,
		            Promotion.FeaturePhotoUrl,
		            Promotion.CreatedAt,
                    ListPromotions.IsRead
	            FROM 
                    Promotion WITH(NoLock)
	            INNER JOIN
		            ListPromotions
	            ON
		            ListPromotions.Id = Promotion.Id		
	            ORDER BY CreatedAt DESC
	            OFFSET (@PageIndex * @PageCount) ROWS FETCH NEXT @PageCount ROWS ONLY

	            UNION

	            SELECT
		            NotificationType = 'Notification',
		            [Notification].Id,
		            [Notification].Title,
		            [Notification].ShortDescription, 
		            [Notification].FeaturePhotoUrl, 
		            [Notification].CreatedAt,
                    ListNotifications.IsRead
	            FROM
                    [Notification] WITH(NoLock)
	            INNER JOIN
		            ListNotifications
	            ON
		            ListNotifications.Id = [Notification].Id
	            ORDER BY CreatedAt DESC
	            OFFSET (@PageIndex * @PageCount) ROWS FETCH NEXT @PageCount ROWS ONLY

	            UNION
	                        
	            SELECT
		            NotificationType = 'AppNotification',
		            AppNotification.Id, 
		            AppNotification.Title, 
		            AppNotification.ShortDescription, 
		            AppNotification.FeaturePhotoUrl,
		            AppNotification.CreatedAt,
                    ListAppNotifications.IsRead
	            FROM
                    AppNotification WITH(NoLock)
                INNER JOIN
                    ListAppNotifications
	            ON
		            ListAppNotifications.Id = AppNotification.Id
	            ORDER BY CreatedAt DESC
	            OFFSET (@PageIndex * @PageCount) ROWS FETCH NEXT @PageCount ROWS ONLY
            ) Result
        ";

        private const string SqlQueryNotification = @"
            If @UserID > 0
            Begin
                Update ManageNotification
                Set
                    [Read] = 1,
                    ReadAt = GetDate()
                Where
                    ManageNotification.TypeId = @NotificationID
                    AND ManageNotification.Type = @NotificationType
                    AND ManageNotification.ReceiverId = @UserID
            End

            SELECT TOP 1
	            NotificationID = Id,
	            NotificationType = @NotificationType,
	            NotificationTitle = Title, 
	            PhotoUrl = FeaturePhotoUrl, 
	            FullContent = Content,
	            DateCreate = CreatedAt
            FROM
            (
	            SELECT		
		            Id, 
		            FeaturePhotoUrl, 
		            Title, 
		            Content, 
		            CreatedAt
	            FROM Promotion WITH(Nolock)
	            WHERE 
		            Id = @NotificationID
		            AND @NotificationType = 'Promotion'
	            UNION

	            SELECT		
		            Id, 
		            FeaturePhotoUrl, 
		            Title, 
		            Content, 
		            CreatedAt
	            FROM [Notification] WITH(Nolock)
	            WHERE 
		            Id = @NotificationID
		            AND @NotificationType = 'Notification'	

	            UNION

	            SELECT		
		            Id, 
		            FeaturePhotoUrl, 
		            Title, 
		            Content, 
		            CreatedAt
	            FROM AppNotification WITH(Nolock)
	            WHERE 
		            Id = @NotificationID
		            AND @NotificationType = 'AppNotification'
            ) Result
        ";

        private const string SqlInsertNotifications = @"
            --Check bảng tạm ListUsers tồn tại thì xóa
            IF OBJECT_ID('tempdb..#ListUsers') IS NOT NULL
                DROP TABLE #ListUsers;

            -- Tạo bảng tạm với dữ liệu của ListUsers
            SELECT UserID = Account.ID
            INTO #ListUsers
            FROM dbo.Account WITH(NOLOCK)
            INNER JOIN dbo.Profile WITH(NOLOCK) ON Account.ProfileID = Profile.ID
            INNER JOIN dbo.FcmSubscription WITH(NOLOCK) ON FcmSubscription.OwnerId = Account.ID
            WHERE Account.AccountStatus = 0
            AND Profile.Type = 0
            {0};

            -- Chèn dữ liệu từ bảng tạm vào bảng ManageNotification
            INSERT INTO ManageNotification (
                [Type],
                [TypeId],
                [CreatedAt],
                [ReceiverId],
                [CreatedBy],
                [Read],
                [ReadAt]
            )
            SELECT
                @NotificationType,
                @NotificationID,
                @DateTimeCreate,
                UserID,
                @UserIDCreate,
                0,
                NULL
            FROM (
                SELECT UserID, ROW_NUMBER() OVER (ORDER BY UserID) AS RowNum
                FROM #ListUsers
            ) AS T
            WHERE T.RowNum > @Offset
            AND T.RowNum <= @Offset + @BatchSize;

            -- Xóa bảng tạm sau khi hoàn thành
            DROP TABLE #ListUsers;     
        ";

        private const string SqlQueryTotalUnread = @"
            SELECT
                @TotalUnread = Count(1)
            FROM
		    (
			    SELECT
				    TypeId,
				    [Type],
				    IsRead = Max(Case When [Read] = 1 Then 1 Else 0 End)
			    FROM
				    ManageNotification WITH(NOLOCK)
			    WHERE
				    ReceiverId = @UserID			
			    GROUP BY TypeId, [Type]
		    ) Result
		    Where IsRead = 0;
        ";

        private const string SqlQueryFlashSales = @"
            select
	            NotificationID = Id,
	            NotificationType = 'Promotion',
	            PhotoUrl = MobilePhotoUrl
            from dbo.Promotion With(NoLock)
            where IsFlash = 1

            union

            select 
	            NotificationID = Id,
	            NotificationType = 'Notification',
	            PhotoUrl = MobilePhotoUrl
            from dbo.Notification With(NoLock)
            where IsFlash = 1
        ";

        private const string SqlQueryNotifications = @"
            ;
            WITH ListPromotions AS 
            (
	            SELECT		
		            ID = ManageNotification.TypeID                   
	            FROM 
                    Promotion WITH(NoLock)
                INNER JOIN
                    ManageNotification WITH(NoLock)
                    ON  ManageNotification.TypeID = Promotion.ID
                    AND ManageNotification.ReceiverID > 0
                    AND ManageNotification.ReceiverID = @UserID
					AND ManageNotification.[Read] = 0
                    AND ManageNotification.[Type] = @NotificationType
                    AND @NotificationType = 'Promotion'
				 GROUP BY ManageNotification.TypeID
            ),
            ListNotifications AS 
            (
	            SELECT		
		            ID = ManageNotification.TypeID                    
	            FROM
                    [Notification] WITH(NoLock)
                LEFT JOIN
                    ManageNotification WITH(NoLock)
                    ON  ManageNotification.TypeID = [Notification].ID
                    AND ManageNotification.ReceiverID > 0
                    AND ManageNotification.ReceiverID = @UserID
					AND ManageNotification.[Read] = 0	  
                    AND ManageNotification.[Type] = @NotificationType
                    AND @NotificationType = 'Notification'
	            GROUP BY ManageNotification.TypeID
            ),
            ListAppNotifications
            AS (
	            SELECT		
		            ID = ManageNotification.TypeID	                    
	            FROM
                    AppNotification WITH(NoLock)
                INNER JOIN
                    ManageNotification WITH(NoLock)
                    ON  ManageNotification.TypeID = AppNotification.ID
                    AND ManageNotification.ReceiverID > 0
                    AND ManageNotification.ReceiverID = @UserID
					AND ManageNotification.[Read] = 0
                    AND ManageNotification.[Type] = @NotificationType
                    AND @NotificationType = 'AppNotification'
	            GROUP BY ManageNotification.TypeID
            )

			SELECT
	            NotificationID = ID,
	            NotificationType = NotificationType,
	            NotificationTitle = Title,
	            ShortDescription = ShortDescription, 
	            PhotoUrl = FeaturePhotoUrl,
	            DateCreate = CreatedAt                
            FROM
            (
	            SELECT		
		            NotificationType = 'Promotion',
		            Promotion.ID,
		            Promotion.Title,
		            Promotion.ShortDescription,
		            Promotion.FeaturePhotoUrl,
		            Promotion.CreatedAt                    
	            FROM 
                    Promotion WITH(NoLock)
	            INNER JOIN
		            ListPromotions
	            ON
		            ListPromotions.ID = Promotion.ID		

	            UNION

	            SELECT
		            NotificationType = 'Notification',
		            [Notification].ID,
		            [Notification].Title,
		            [Notification].ShortDescription, 
		            [Notification].FeaturePhotoUrl, 
		            [Notification].CreatedAt
	            FROM
                    [Notification] WITH(NoLock)
	            INNER JOIN
		            ListNotifications
	            ON
		            ListNotifications.ID = [Notification].ID

	            UNION
	                        
	            SELECT
		            NotificationType = 'AppNotification',
		            AppNotification.ID, 
		            AppNotification.Title, 
		            AppNotification.ShortDescription, 
		            AppNotification.FeaturePhotoUrl,
		            AppNotification.CreatedAt
	            FROM
                    AppNotification WITH(NoLock)
                INNER JOIN
                    ListAppNotifications
	            ON
		            ListAppNotifications.ID = AppNotification.ID
            ) Result
            ORDER BY CreatedAt DESC
	        OFFSET (@PageIndex * @PageCount) ROWS FETCH NEXT @PageCount ROWS ONLY
        ";


        private static SqlParameter CreateOutputParameter(
            string parameterName, 
            SqlDbType dbType = SqlDbType.Int)
        {
            SqlParameter outParameter = new SqlParameter();
            outParameter.ParameterName = parameterName;
            outParameter.SqlDbType = dbType;
            outParameter.Direction = ParameterDirection.Output;

            return outParameter;
        }

        public static List<NotificationData> Search(
            NotificationSearchData searchData, 
            out int totalUnread,
            out int totalUnreadPromotions,
            out int totalUnreadNews,
            out int totalUnreadNotifications)
        {
            List<object> parameters = new List<object>();
            SqlParameter outTotalUnread = CreateOutputParameter("TotalUnread");
            SqlParameter outTotalUnreadPromotions = CreateOutputParameter("TotalUnreadPromotions");
            SqlParameter outTotalUnreadNews = CreateOutputParameter("TotalUnreadNews");
            SqlParameter outTotalUnreadNotifications = CreateOutputParameter("TotalUnreadNotifications");

            parameters.Add(new SqlParameter(PluginFieldEnum.Keyword, searchData.Keyword));
            parameters.Add(new SqlParameter(PluginFieldEnum.NotificationType, searchData.NotificationType));
            parameters.Add(new SqlParameter(PluginFieldEnum.PageIndex, searchData.PageIndex));
            parameters.Add(new SqlParameter(PluginFieldEnum.PageCount, searchData.PageCount));
            parameters.Add(new SqlParameter("UserID", searchData.UserID));
            parameters.Add(outTotalUnread);
            parameters.Add(outTotalUnreadPromotions);
            parameters.Add(outTotalUnreadNews);
            parameters.Add(outTotalUnreadNotifications);

            List<NotificationData> notifications;
            using (NotificationContext context = new NotificationContext())
            {
                notifications = context.Database
                    .SqlQuery<NotificationData>(SqlSearchNotifications, parameters.ToArray())
                    .ToList();
            }

            totalUnread = Convert.ToInt32(outTotalUnread.Value);
            totalUnreadPromotions = Convert.ToInt32(outTotalUnreadPromotions.Value);
            totalUnreadNews = Convert.ToInt32(outTotalUnreadNews.Value);
            totalUnreadNotifications = Convert.ToInt32(outTotalUnreadNotifications.Value);

            return notifications;
        }

        public static NotificationData QueryByID(NotificationQueryData queryData)
        {
            List<object> parameters = new List<object>();
            parameters.Add(new SqlParameter("NotificationType", queryData.NotificationType));
            parameters.Add(new SqlParameter("NotificationID", queryData.NotificationID));
            parameters.Add(new SqlParameter("UserID", queryData.UserID));

            NotificationData notification;
            using (NotificationContext context = new NotificationContext())
            {
                notification = context.Database
                    .SqlQuery<NotificationData>(SqlQueryNotification, parameters.ToArray())
                    .FirstOrDefault();
            }

            return notification;
        }

        public static List<NotificationData> QueryList(NotificationListData queryData)
        {
            List<object> parameters = new List<object>();
            parameters.Add(new SqlParameter(PluginFieldEnum.PageIndex, queryData.PageIndex));
            parameters.Add(new SqlParameter(PluginFieldEnum.PageCount, queryData.PageCount));
            parameters.Add(new SqlParameter("UserID", queryData.UserID));
            parameters.Add(new SqlParameter("NotificationType", queryData.NotificationType));

            List<NotificationData> notifications;
            using (NotificationContext context = new NotificationContext())
            {
                notifications = context.Database
                    .SqlQuery<NotificationData>(SqlQueryNotifications, parameters.ToArray())
                    .ToList();
            }

            return notifications;
        }

        public static bool InsertAppNotification(AppNotificationData appNotification)
        {
            using (NotificationContext context = new NotificationContext())
            {
                context.AppNotifications.Add(appNotification);
                context.SaveChanges();
            }

            return true;
        }

        public static bool InsertNotifications(NotificationInsertData notification)
        {
            List<object> parameters = new List<object>();
            parameters.Add(new SqlParameter("NotificationID", notification.NotificationID));
            parameters.Add(new SqlParameter("NotificationType", notification.NotificationType));
            parameters.Add(new SqlParameter("UserIDCreate", notification.UserIDCreate));
            parameters.Add(new SqlParameter("DateTimeCreate", notification.DateTimeCreate));

            List<string> listUsers = new List<string>();
            if (notification.Receivers != null &&
                notification.Receivers.Count > 0)
            {
                foreach (string phoneNumber in notification.Receivers)
                {
                    listUsers.Add($"'{phoneNumber.Replace("'", string.Empty)}'");
                }
            }

            string condition = string.Empty;
            if (listUsers.Count == 0)
            {
                string sql = string.Format(SqlInsertNotifications, condition);
                Task.Run(() =>
                {
                    int offset = 0, batchSize = 10000, rowsAffectedHis = 0; // Bắt đầu từ vị trí 0

                    while (true)
                    {
                        List<object> batchParameters = new List<object>(parameters)
                        {
                            new SqlParameter("@Offset", offset),
                            new SqlParameter("@BatchSize", batchSize)
                        };

                        int rowsAffected = ExecuteSqlAsync(sql, batchParameters).Result;
                        
                        if (rowsAffectedHis != 0 && rowsAffected != rowsAffectedHis)
                        {
                            break;
                        }

                        rowsAffectedHis = rowsAffected;
                        // Tăng giá trị offset cho batch tiếp theo
                        offset += batchSize;
                        Thread.Sleep(1000);
                    }
                });

                return true;
            }

            int limit = 1000, start = 0;
            parameters = new List<object>(parameters)
            {
                new SqlParameter("@Offset", start),
                new SqlParameter("@BatchSize", limit)
            };
            // Send to list Users
            HashSet<string> phones = new HashSet<string>();
            for (int i = 0; i < listUsers.Count; i++)
            {
                phones.Add(listUsers[i]);
                if (phones.Count >= limit)
                {
                    condition = $"And Profile.PhoneNumber In ({string.Join(",", phones)})";
                    string sql = string.Format(SqlInsertNotifications, condition);
                    ExecuteSql(sql, parameters);

                    phones = new HashSet<string>();
                    Thread.Sleep(1000);
                }
            }

            if (phones.Count > 0)
            {
                condition = $"And Profile.PhoneNumber In ({string.Join(",", phones)})";
                string sql = string.Format(SqlInsertNotifications, condition);
                ExecuteSql(sql, parameters);
            }
            
            return true;
        }

        private static void ExecuteSql(string sql, List<object> parameters)
        {
            using (NotificationContext context = new NotificationContext())
            {
                context.Database.ExecuteSqlCommand(sql, parameters.ToArray());
            }
        }

        private static async Task<int> ExecuteSqlAsync(string sql, List<object> parameters)
        {
            using (NotificationContext context = new NotificationContext())
            {
                // Thực thi SQL command bất đồng bộ
                return await context.Database.ExecuteSqlCommandAsync(sql, parameters.ToArray());
            }
        }

        public static int GetTotalUnread(int userID)
        {
            List<object> parameters = new List<object>();
            SqlParameter outParameter = new SqlParameter();
            outParameter.ParameterName = "TotalUnread";
            outParameter.SqlDbType = SqlDbType.Int;
            outParameter.Direction = ParameterDirection.Output;

            parameters.Add(new SqlParameter("UserID", userID));
            parameters.Add(outParameter);

            using (NotificationContext context = new NotificationContext())
            {
                context.Database
                    .ExecuteSqlCommand(SqlQueryTotalUnread, parameters.ToArray());
            }

            return Convert.ToInt32(outParameter.Value);
        }

        public static List<FlashSaleData> GetFlashSales()
        {
            List<FlashSaleData> flashSales;
            using (NotificationContext context = new NotificationContext())
            {
                flashSales = context.Database
                    .SqlQuery<FlashSaleData>(SqlQueryFlashSales)
                    .ToList();
            }

            return flashSales;
        }


        private static string SqlGetUnSendMessage = @"
            Begin Transaction
            Begin Try
                Declare @MessageTable As Table (
		            UserID Int,
		            MessageID Bigint,
		            Content NVarchar(500)
	            );

	            -- SELECT TOP 50
	            Insert Into @MessageTable
                Select Top 50
		            UserID = Accounts.ID,
                    MessageID = Notifications.MessageID,
		            Content = Notifications.[Message]
                From
                    dbo.SMSNotification As Notifications With(NoLock)
	            Inner Join
		            dbo.[Profile] As Profiles With(NoLock)
		            On  
			            Profiles.CIFNumber = Notifications.CIFNumber		            
	            Inner Join
		            dbo.Account As Accounts With(NoLock)
		            On
			            Accounts.ProfileID = Profiles.ID
		            And Accounts.AccountStatus = 0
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
		            Token = Tokens.RegistrationToken,
		            Content = Notifications.Content
	            From
		            @MessageTable Notifications	

	            Inner Join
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

        public static List<InAppNotificationData> GetBalanceNotifications(DateTime dateFrom)
        {
            List<InAppNotificationData> result;
            long dateTimeFrom = long.Parse(dateFrom.ToString(PatternEnum.DateTime));

            List<object> parameters = new List<object>();
            SqlParameter outParameter = new SqlParameter();
            outParameter.ParameterName = "Result";
            outParameter.SqlDbType = SqlDbType.Int;
            outParameter.Direction = ParameterDirection.Output;

            parameters.Add(new SqlParameter("DateTimeFrom", dateTimeFrom));
            parameters.Add(outParameter);

            using (NotificationContext context = new NotificationContext())
            {
                result = context.Database
                    .SqlQuery<InAppNotificationData>(SqlGetUnSendMessage, parameters.ToArray())
                    .ToList();
            }

            return result;
        }

        public static List<InAppNotificationData> GetReminderNotifications(DateTime dateFrom)
        {
            List<InAppNotificationData> result;
            int date = int.Parse(dateFrom.ToString(PatternEnum.Date));

            List<object> parameters = new List<object>();
            SqlParameter outParameter = new SqlParameter();
            outParameter.ParameterName = "Result";
            outParameter.SqlDbType = SqlDbType.Int;
            outParameter.Direction = ParameterDirection.Output;

            parameters.Add(new SqlParameter("DateFrom", date));
            parameters.Add(outParameter);

            using (NotificationContext context = new NotificationContext())
            {
                result = context.Database
                    .SqlQuery<InAppNotificationData>(ScriptGetUnSendReminder, parameters.ToArray())
                    .ToList();
            }

            return result;
        }


        public static List<SMSNotificationData> GetSMSNotifications(
            string cifNumber, 
            int pageIndex, 
            int pageCount)
        {
            int skip = pageIndex * pageCount;

            List<SMSNotificationData> list;
            using (NotificationContext context = new NotificationContext())
            {
                list = context.SMSNotifications
                    .Where(item => item.CIFNumber == cifNumber)
                    .OrderByDescending(item => item.DateTimeOriginal)
                    .Skip(skip)
                    .Take(pageCount)
                    .ToList();
            }

            return list;
        }
    }
}