IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [Apps] (
    [Id] uniqueidentifier NOT NULL,
    [DisplayName] nvarchar(max) NOT NULL,
    [CategoryId] uniqueidentifier NULL,
    [IconBase64] nvarchar(max) NOT NULL,
    [IsSynced] bit NOT NULL,
    [UpdatedAtUTC] datetime2 NOT NULL,
    CONSTRAINT [PK_Apps] PRIMARY KEY ([Id])
);

CREATE TABLE [Categories] (
    [Id] uniqueidentifier NOT NULL,
    [CategoryName] nvarchar(max) NOT NULL,
    [HexColor] nvarchar(max) NOT NULL,
    [IsProductive] bit NOT NULL,
    [IsSynced] bit NOT NULL,
    [UpdatedAtUTC] datetime2 NOT NULL,
    CONSTRAINT [PK_Categories] PRIMARY KEY ([Id])
);

CREATE TABLE [IgnoredProcesses] (
    [ProcessName] nvarchar(450) NOT NULL,
    [IsSynced] bit NOT NULL,
    [IsDeleted] bit NOT NULL,
    CONSTRAINT [PK_IgnoredProcesses] PRIMARY KEY ([ProcessName])
);

CREATE TABLE [Processes] (
    [Id] uniqueidentifier NOT NULL,
    [ProcessName] nvarchar(max) NOT NULL,
    [AppId] uniqueidentifier NOT NULL,
    [IsSynced] bit NOT NULL,
    [UpdatedAtUTC] datetime2 NOT NULL,
    CONSTRAINT [PK_Processes] PRIMARY KEY ([Id])
);

CREATE TABLE [Sessions] (
    [Id] uniqueidentifier NOT NULL,
    [ProcessId] uniqueidentifier NOT NULL,
    [WindowTitle] nvarchar(max) NOT NULL,
    [StartTimeUTC] datetime2 NOT NULL,
    [EndTimeUTC] datetime2 NOT NULL,
    [DurationInSeconds] AS DATEDIFF(SECOND, StartTimeUTC, EndTimeUTC),
    [IsSynced] bit NOT NULL,
    CONSTRAINT [PK_Sessions] PRIMARY KEY ([Id])
);

CREATE TABLE [Settings] (
    [SettingKey] nvarchar(450) NOT NULL,
    [SettingValue] nvarchar(max) NOT NULL,
    [IsSynced] bit NOT NULL,
    [UpdatedAtUTC] datetime2 NOT NULL,
    CONSTRAINT [PK_Settings] PRIMARY KEY ([SettingKey])
);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260806030044_InitialCreate', N'10.0.10');

COMMIT;
GO

BEGIN TRANSACTION;
DROP TABLE [Settings];

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260806030705_RemoveSettingsTable', N'10.0.10');

COMMIT;
GO

BEGIN TRANSACTION;
DECLARE @var nvarchar(max);
SELECT @var = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Sessions]') AND [c].[name] = N'IsSynced');
IF @var IS NOT NULL EXEC(N'ALTER TABLE [Sessions] DROP CONSTRAINT ' + @var + ';');
ALTER TABLE [Sessions] DROP COLUMN [IsSynced];

DECLARE @var1 nvarchar(max);
SELECT @var1 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Processes]') AND [c].[name] = N'IsSynced');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [Processes] DROP CONSTRAINT ' + @var1 + ';');
ALTER TABLE [Processes] DROP COLUMN [IsSynced];

DECLARE @var2 nvarchar(max);
SELECT @var2 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[c1olumns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[IgnoredProcesses]') AND [c].[name] = N'IsSynced');
IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [IgnoredProcesses] DROP CONSTRAINT ' + @var2 + ';');
ALTER TABLE [IgnoredProcesses] DROP COLUMN [IsSynced];

DECLARE @var3 nvarchar(max);
SELECT @var3 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Categories]') AND [c].[name] = N'IsSynced');
IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [Categories] DROP CONSTRAINT ' + @var3 + ';');
ALTER TABLE [Categories] DROP COLUMN [IsSynced];

DECLARE @var4 nvarchar(max);
SELECT @var4 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Apps]') AND [c].[name] = N'IsSynced');
IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [Apps] DROP CONSTRAINT ' + @var4 + ';');
ALTER TABLE [Apps] DROP COLUMN [IsSynced];

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260806215743_RemoveIsSynced', N'10.0.10');

COMMIT;
GO

