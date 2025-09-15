Begin Transaction
Begin Try
    Declare @MessageTable As Table (
		UserID Int,
		MessageID Bigint,
		Content NVarchar(2000),
		Title Nvarchar(1000)
	);

	Declare @NotificationTable As Table (
		NotificationID Int,
		MessageID BigInt,
		UserID Int
	);

	-- SELECT TOP 50
	Insert Into @MessageTable
    Select Top 50
		UserID = Accounts.ID,
        MessageID = Notifications.MessageID,
		Content = Notifications.MessageContent,
		Title = Notifications.MessageTitle
    From
        dbo.NotificationReminder As Notifications With(NoLock)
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


	-- INSERT INTO APP NOTIFICATION
	Declare @DateTimeCreate As DateTime = GetDate();
	Merge Into dbo.AppNotification As Destination
	Using 
	(
		Select
			MessageID,
			UserID,
			Content As [Content],
			@DateTimeCreate As [CreatedAt],
			1 As [CreatedBy],
			Content As [ShortDescription],
			Title As [Title]
		From 
			@MessageTable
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
		1,
		Content,
		Title)
	OutPut Inserted.Id, Source.MessageID, Source.UserID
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
		On MessageTable.MessageID = NotificationTable.MessageID
		

	-- QUERY FCM TOKENS
	Select
		Token = Tokens.RegistrationToken,
		Title = Notifications.Title,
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
End Catch