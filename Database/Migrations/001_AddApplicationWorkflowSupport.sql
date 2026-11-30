IF COL_LENGTH('dbo.Employees', 'EmployeeCode') IS NULL
	ALTER TABLE dbo.Employees ADD EmployeeCode varchar(50) NULL;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Employees_EmployeeCode' AND object_id = OBJECT_ID('dbo.Employees'))
	CREATE UNIQUE INDEX UX_Employees_EmployeeCode ON dbo.Employees(EmployeeCode) WHERE EmployeeCode IS NOT NULL;

IF COL_LENGTH('dbo.User_Accounts', 'EmployeeID') IS NOT NULL
	ALTER TABLE dbo.User_Accounts ALTER COLUMN EmployeeID varchar(50) NULL;

IF COL_LENGTH('dbo.User_Accounts', 'FullName') IS NULL
	ALTER TABLE dbo.User_Accounts ADD FullName varchar(100) NULL;
IF COL_LENGTH('dbo.User_Accounts', 'Phone') IS NULL
	ALTER TABLE dbo.User_Accounts ADD Phone varchar(20) NULL;
IF COL_LENGTH('dbo.User_Accounts', 'Designation') IS NULL
	ALTER TABLE dbo.User_Accounts ADD Designation varchar(100) NULL;
IF COL_LENGTH('dbo.User_Accounts', 'Location') IS NULL
	ALTER TABLE dbo.User_Accounts ADD Location varchar(200) NULL;
IF COL_LENGTH('dbo.User_Accounts', 'AccountStatus') IS NULL
	ALTER TABLE dbo.User_Accounts ADD AccountStatus varchar(30) NULL;
IF COL_LENGTH('dbo.User_Accounts', 'PasswordHash') IS NOT NULL
	ALTER TABLE dbo.User_Accounts ALTER COLUMN PasswordHash varchar(200) NOT NULL;

IF COL_LENGTH('dbo.Machines', 'Manufacturer') IS NULL
	ALTER TABLE dbo.Machines ADD Manufacturer varchar(100) NULL;
IF COL_LENGTH('dbo.Machines', 'Model') IS NULL
	ALTER TABLE dbo.Machines ADD Model varchar(100) NULL;
IF COL_LENGTH('dbo.Machines', 'Location') IS NULL
	ALTER TABLE dbo.Machines ADD Location varchar(200) NULL;
IF COL_LENGTH('dbo.Machines', 'OperatingCondition') IS NULL
	ALTER TABLE dbo.Machines ADD OperatingCondition varchar(50) NULL;
IF COL_LENGTH('dbo.Machines', 'Remarks') IS NULL
	ALTER TABLE dbo.Machines ADD Remarks varchar(max) NULL;
IF COL_LENGTH('dbo.Machines', 'ImagePath') IS NULL
	ALTER TABLE dbo.Machines ADD ImagePath varchar(500) NULL;
IF COL_LENGTH('dbo.Machines', 'CalibrationDueDate') IS NULL
	ALTER TABLE dbo.Machines ADD CalibrationDueDate date NULL;

IF COL_LENGTH('dbo.Inventory_Items', 'Category') IS NULL
	ALTER TABLE dbo.Inventory_Items ADD Category varchar(50) NULL;
IF COL_LENGTH('dbo.Inventory_Items', 'Unit') IS NULL
	ALTER TABLE dbo.Inventory_Items ADD Unit varchar(30) NULL;
IF COL_LENGTH('dbo.Inventory_Items', 'StorageLocation') IS NULL
	ALTER TABLE dbo.Inventory_Items ADD StorageLocation varchar(200) NULL;
IF COL_LENGTH('dbo.Inventory_Items', 'PurchaseDate') IS NULL
	ALTER TABLE dbo.Inventory_Items ADD PurchaseDate date NULL;
IF COL_LENGTH('dbo.Inventory_Items', 'Supplier') IS NULL
	ALTER TABLE dbo.Inventory_Items ADD Supplier varchar(100) NULL;
IF COL_LENGTH('dbo.Inventory_Items', 'ImagePath') IS NULL
	ALTER TABLE dbo.Inventory_Items ADD ImagePath varchar(500) NULL;

IF COL_LENGTH('dbo.Reports', 'ClientName') IS NULL
	ALTER TABLE dbo.Reports ADD ClientName varchar(150) NULL;
IF COL_LENGTH('dbo.Reports', 'ProjectName') IS NULL
	ALTER TABLE dbo.Reports ADD ProjectName varchar(150) NULL;
IF COL_LENGTH('dbo.Reports', 'SiteAddress') IS NULL
	ALTER TABLE dbo.Reports ADD SiteAddress varchar(500) NULL;
IF COL_LENGTH('dbo.Reports', 'WorkOrderReference') IS NULL
	ALTER TABLE dbo.Reports ADD WorkOrderReference varchar(100) NULL;
IF COL_LENGTH('dbo.Reports', 'SampleReceivedDate') IS NULL
	ALTER TABLE dbo.Reports ADD SampleReceivedDate date NULL;
IF COL_LENGTH('dbo.Reports', 'TestDate') IS NULL
	ALTER TABLE dbo.Reports ADD TestDate date NULL;
IF COL_LENGTH('dbo.Reports', 'Engineer') IS NULL
	ALTER TABLE dbo.Reports ADD Engineer varchar(100) NULL;
IF COL_LENGTH('dbo.Reports', 'SiteContactPerson') IS NULL
	ALTER TABLE dbo.Reports ADD SiteContactPerson varchar(100) NULL;
IF COL_LENGTH('dbo.Reports', 'ContactNumber') IS NULL
	ALTER TABLE dbo.Reports ADD ContactNumber varchar(20) NULL;
IF COL_LENGTH('dbo.Reports', 'Remarks') IS NULL
	ALTER TABLE dbo.Reports ADD Remarks varchar(max) NULL;
IF COL_LENGTH('dbo.Reports', 'MachineType') IS NULL
	ALTER TABLE dbo.Reports ADD MachineType varchar(100) NULL;
IF COL_LENGTH('dbo.Reports', 'TestType') IS NULL
	ALTER TABLE dbo.Reports ADD TestType varchar(100) NULL;
IF COL_LENGTH('dbo.Reports', 'SampleDescription') IS NULL
	ALTER TABLE dbo.Reports ADD SampleDescription varchar(250) NULL;
IF COL_LENGTH('dbo.Reports', 'Quantity') IS NULL
	ALTER TABLE dbo.Reports ADD Quantity decimal(18, 3) NULL;
IF COL_LENGTH('dbo.Reports', 'TestMethod') IS NULL
	ALTER TABLE dbo.Reports ADD TestMethod varchar(150) NULL;
