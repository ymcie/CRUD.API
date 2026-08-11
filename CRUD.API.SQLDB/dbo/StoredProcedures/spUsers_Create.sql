CREATE PROCEDURE [dbo].[spUsers_Create]
    @Id UNIQUEIDENTIFIER,
    @FirstName NVARCHAR(100),
    @LastName NVARCHAR(100),
    @Email NVARCHAR(256),
    @Dob DATE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO [dbo].[Users] ([Id], [FirstName], [LastName], [Email], [Dob])
    VALUES (@Id, @FirstName, @LastName, @Email, @Dob);
END;
