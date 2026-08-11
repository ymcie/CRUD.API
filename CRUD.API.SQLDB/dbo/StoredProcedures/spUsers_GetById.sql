CREATE PROCEDURE [dbo].[spUsers_GetById]
    @Id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT [Id], [FirstName], [LastName], [Email], [Dob]
    FROM [dbo].[Users]
    WHERE [Id] = @Id;
END;
