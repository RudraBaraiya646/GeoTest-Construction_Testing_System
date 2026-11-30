/*
	PRE-MIGRATION BACKUP (required before execution):
	Copy App_Data\Database1.mdf and App_Data\Database1_log.ldf to a safe backup location,
	or create a SQL Server backup of the attached database.

	This migration changes only dbo.Inventory_Transactions.EmployeeID. It does not
	delete or recreate either table and preserves the existing foreign-key name and
	column mapping.
*/

SET XACT_ABORT ON;
GO

BEGIN TRANSACTION;

DECLARE @EmployeeType sysname;
DECLARE @EmployeeMaxLength smallint;
DECLARE @EmployeePrecision tinyint;
DECLARE @EmployeeScale tinyint;
DECLARE @EmployeeNullable bit;
DECLARE @EmployeeCollation sysname;
DECLARE @TransactionType sysname;
DECLARE @TransactionMaxLength smallint;
DECLARE @TransactionNullable bit;
DECLARE @TransactionCollation sysname;
DECLARE @ForeignKeyName sysname;
DECLARE @ForeignKeySchema sysname;
DECLARE @DeleteAction nvarchar(20);
DECLARE @UpdateAction nvarchar(20);
DECLARE @TypeDeclaration nvarchar(500);
DECLARE @DropForeignKey nvarchar(4000);
DECLARE @AddForeignKey nvarchar(4000);

SELECT
	@EmployeeType = T.name,
	@EmployeeMaxLength = C.max_length,
	@EmployeePrecision = C.precision,
	@EmployeeScale = C.scale,
	@EmployeeNullable = C.is_nullable,
	@EmployeeCollation = C.collation_name
FROM sys.columns C
INNER JOIN sys.types T ON T.user_type_id = C.user_type_id
WHERE C.object_id = OBJECT_ID(N'dbo.Employees')
  AND C.name = N'EmployeeID';

IF @EmployeeType IS NULL
	THROW 50010, 'dbo.Employees.EmployeeID was not found.', 1;

SELECT
	@TransactionType = T.name,
	@TransactionMaxLength = C.max_length,
	@TransactionNullable = C.is_nullable,
	@TransactionCollation = C.collation_name
FROM sys.columns C
INNER JOIN sys.types T ON T.user_type_id = C.user_type_id
WHERE C.object_id = OBJECT_ID(N'dbo.Inventory_Transactions')
  AND C.name = N'EmployeeID';

IF @TransactionType IS NULL
	THROW 50012, 'dbo.Inventory_Transactions.EmployeeID was not found.', 1;

SELECT
	N'Employees.EmployeeID: ' + @EmployeeType + N'(' +
		CASE WHEN @EmployeeMaxLength = -1 THEN N'MAX' ELSE CONVERT(nvarchar(10), @EmployeeMaxLength) END +
		N'), nullable=' + CONVERT(nvarchar(5), @EmployeeNullable),
	N'Inventory_Transactions.EmployeeID: ' + @TransactionType + N'(' +
		CASE WHEN @TransactionMaxLength = -1 THEN N'MAX' ELSE CONVERT(nvarchar(10), @TransactionMaxLength) END +
		N'), nullable=' + CONVERT(nvarchar(5), @TransactionNullable);

IF @TransactionType = @EmployeeType
   AND @TransactionMaxLength = @EmployeeMaxLength
   AND @TransactionNullable = @EmployeeNullable
BEGIN
	COMMIT TRANSACTION;
	RETURN;
END;

SELECT TOP (1)
	@ForeignKeyName = FK.name,
	@ForeignKeySchema = SCHEMA_NAME(FK.schema_id),
	@DeleteAction = FK.delete_referential_action_desc,
	@UpdateAction = FK.update_referential_action_desc
FROM sys.foreign_keys FK
INNER JOIN sys.foreign_key_columns FKC ON FKC.constraint_object_id = FK.object_id
WHERE FK.parent_object_id = OBJECT_ID(N'dbo.Inventory_Transactions')
  AND FK.referenced_object_id = OBJECT_ID(N'dbo.Employees')
  AND COL_NAME(FKC.parent_object_id, FKC.parent_column_id) = N'EmployeeID'
  AND COL_NAME(FKC.referenced_object_id, FKC.referenced_column_id) = N'EmployeeID';

IF @ForeignKeyName IS NULL
	THROW 50013, 'The Inventory_Transactions.EmployeeID foreign key to Employees was not found.', 1;

SET @TypeDeclaration = QUOTENAME(@EmployeeType) +
	CASE
		WHEN @EmployeeType IN (N'varchar', N'char', N'varbinary', N'binary')
			THEN N'(' + CASE WHEN @EmployeeMaxLength = -1 THEN N'MAX' ELSE CONVERT(nvarchar(10), @EmployeeMaxLength) END + N')'
		WHEN @EmployeeType IN (N'nvarchar', N'nchar')
			THEN N'(' + CASE WHEN @EmployeeMaxLength = -1 THEN N'MAX' ELSE CONVERT(nvarchar(10), @EmployeeMaxLength / 2) END + N')'
		WHEN @EmployeeType IN (N'decimal', N'numeric')
			THEN N'(' + CONVERT(nvarchar(10), @EmployeePrecision) + N',' + CONVERT(nvarchar(10), @EmployeeScale) + N')'
		ELSE N''
	END;

IF @EmployeeType NOT IN (N'varchar', N'char', N'varbinary', N'binary', N'nvarchar', N'nchar', N'decimal', N'numeric', N'int', N'bigint', N'smallint', N'tinyint', N'uniqueidentifier', N'date', N'datetime', N'datetime2', N'smalldatetime', N'bit')
	THROW 50014, 'The referenced EmployeeID type is not supported by this targeted migration.', 1;

SET @DropForeignKey = N'ALTER TABLE dbo.Inventory_Transactions DROP CONSTRAINT ' + QUOTENAME(@ForeignKeyName) + N';';
EXEC sys.sp_executesql @DropForeignKey;

DECLARE @AlterColumn nvarchar(4000) = N'ALTER TABLE dbo.Inventory_Transactions ALTER COLUMN EmployeeID '
	+ @TypeDeclaration + CASE WHEN @TransactionNullable = 1 THEN N' NULL;' ELSE N' NOT NULL;' END;
EXEC sys.sp_executesql @AlterColumn;

SET @AddForeignKey = N'ALTER TABLE dbo.Inventory_Transactions WITH CHECK ADD CONSTRAINT '
	+ QUOTENAME(@ForeignKeyName)
	+ N' FOREIGN KEY (EmployeeID) REFERENCES dbo.Employees (EmployeeID)'
	+ CASE WHEN @DeleteAction <> N'NO_ACTION' THEN N' ON DELETE ' + REPLACE(@DeleteAction, N'_', N' ') ELSE N'' END
	+ CASE WHEN @UpdateAction <> N'NO_ACTION' THEN N' ON UPDATE ' + REPLACE(@UpdateAction, N'_', N' ') ELSE N'' END + N';'
	+ N' ALTER TABLE dbo.Inventory_Transactions CHECK CONSTRAINT '
	+ QUOTENAME(@ForeignKeyName) + N';';
EXEC sys.sp_executesql @AddForeignKey;

COMMIT TRANSACTION;
GO
