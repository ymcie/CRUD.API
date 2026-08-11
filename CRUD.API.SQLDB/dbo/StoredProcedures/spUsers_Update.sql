CREATE PROCEDURE [dbo].[spUsers_Update]
    @Id UNIQUEIDENTIFIER,
    @FirstName NVARCHAR(100),
    @LastName NVARCHAR(100),
    @Email NVARCHAR(256),
    @Dob DATE
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE [dbo].[Users]
    SET [FirstName] = @FirstName,
        [LastName] = @LastName,
        [Email] = @Email,
        [Dob] = @Dob
    WHERE [Id] = @Id;

    SELECT @@ROWCOUNT;
END;
