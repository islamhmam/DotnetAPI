USE DotNetCourseDatabase
GO

SELECT [UserId],
       [FirstName],
       [LastName],
       [Email],
       [Gender],
       [Active]
FROM TutorialAppSchema.Users
WHERE [UserId] = 1

SELECT [UserId],
       [JobTitle],
       [Department]
FROM TutorialAppSchema.UserJobInfo
SELECT [UserId],
       [Salary]
FROM TutorialAppSchema.UserSalary


Update TutorialAppSchema.Users
SET [FirstName] = 'John',
    [LastName] = 'Doe',
    [Email] = '',
    [Gender] = 'Male',
    [Active] = 1 
WHERE [UserId] = 1


UPDATE TutorialAppSchema.Users
SET [FirstName] = '$Franky',
    [LastName] = 'Laidler',
    [Email] = 'flaidler1@over-blog.com',
    [Gender] = 'Bigender',
    [Active] = 'false'
WHERE [UserId] = 2


SELECT * from TutorialAppSchema.Users ORDER BY [UserId] DESC

Select Count(*) from TutorialAppSchema.Users


Delete from TutorialAppSchema.Users where [UserId] = 1001


CREATE TABLE TutorialAppSchema.Auth(
    Email NVARCHAR(MAX),
    PasswordHash VARBINARY(MAX),
    PasswordSalt VARBINARY(MAX),
)

Drop Table TutorialAppSchema.Auth

CREATE TABLE TutorialAppSchema.Posts(
    PostId INT  IDENTITY(1,1),
    UserId INT ,
    PostTitle NVARCHAR(255),
    PostContent NVARCHAR(MAX),
    PostCreated DATETIME ,
    PostUpdated DATETIME
)

CREATE CLUSTERED INDEX cix_Posts_UserId_PostId ON TutorialAppSchema.Posts(UserId, PostId)

SELECT [PostId],
       [UserId],
       [PostTitle],
       [PostContent],
       [PostCreated],
       [PostUpdated]
FROM TutorialAppSchema.Posts




