IF NOT EXISTS
(
	SELECT 1
	FROM sys.columns C
	INNER JOIN sys.types T ON T.user_type_id = C.user_type_id
	WHERE C.object_id = OBJECT_ID(N'dbo.User_Accounts')
	  AND C.name = N'EmployeeID'
	  AND T.name = N'varchar'
	  AND C.max_length = 50
)
BEGIN
	THROW 50001, 'User_Accounts.EmployeeID is not the expected varchar(50) column.', 1;
END;

IF EXISTS
(
	SELECT 1
	FROM sys.columns
	WHERE object_id = OBJECT_ID(N'dbo.User_Accounts')
	  AND name = N'EmployeeID'
	  AND is_nullable = 0
)
BEGIN
	ALTER TABLE dbo.User_Accounts ALTER COLUMN EmployeeID varchar(50) NULL;
END;
