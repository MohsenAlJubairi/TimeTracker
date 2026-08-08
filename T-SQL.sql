USE TimeTrackerDB;
GO

-- ==========================================
-- 1. العروض (Views) - عدد 2
-- خالية تماماً من أي تحويلات زمنية للحفاظ على الفهارس
-- ==========================================

CREATE OR ALTER VIEW vwAppsWithCategories AS
SELECT 
    A.Id AS AppId,
    A.DisplayName AS AppName,
    A.CategoryId,
    C.CategoryName,
    ISNULL(C.HexColor, '#808080') AS HexColor,
    A.IsSynced AS AppIsSynced,
    A.UpdatedAtUTC AS AppUpdatedAtUTC
FROM Apps A
LEFT JOIN Categories C ON A.CategoryId = C.Id;
GO

CREATE OR ALTER VIEW vwSessionsDetailed AS
SELECT 
    S.Id AS SessionId,
    S.ProcessId,
    P.ProcessName,
    P.AppId,
    A.DisplayName AS AppName,
    A.CategoryId,
    C.CategoryName,
    ISNULL(C.HexColor, '#808080') AS HexColor,
    S.WindowTitle,
    S.StartTimeUTC,
    S.EndTimeUTC,
    S.DurationInSeconds,
    S.IsSynced AS SessionIsSynced
FROM Sessions S
INNER JOIN Processes P ON S.ProcessId = P.Id
INNER JOIN Apps A ON P.AppId = A.Id
LEFT JOIN Categories C ON A.CategoryId = C.Id;
GO


-- ==========================================
-- 2. الإجراءات الخاصة بالجلسات (Sessions) - عدد 6
-- ==========================================

CREATE OR ALTER PROCEDURE spSessionsAddNew
    @ProcessId UNIQUEIDENTIFIER,
    @WindowTitle NVARCHAR(1000),
    @StartTimeUTC DATETIME2,
    @EndTimeUTC DATETIME2
AS
BEGIN
    INSERT INTO Sessions (ProcessId, WindowTitle, StartTimeUTC, EndTimeUTC, IsSynced)
    VALUES (@ProcessId, @WindowTitle, @StartTimeUTC, @EndTimeUTC, 0);
END
GO

CREATE OR ALTER PROCEDURE spSessionsGetAllFromTo
    @FromUTC DATETIME2,
    @ToUTC DATETIME2
AS
BEGIN
    SELECT * 
    FROM vwSessionsDetailed 
    WHERE StartTimeUTC >= @FromUTC AND StartTimeUTC <= @ToUTC
    ORDER BY StartTimeUTC DESC;
END
GO

CREATE OR ALTER PROCEDURE spSessionsGetDailyUsage
    @StartOfDayUTC DATETIME2,
    @EndOfDayUTC DATETIME2
AS
BEGIN
    SELECT 
        A.Id AS AppId,
        A.DisplayName AS AppName,
        C.CategoryName,
        ISNULL(C.HexColor, '#808080') AS HexColor,
        SUM(S.DurationInSeconds) / 60.0 AS TotalMinutes,
        COUNT(S.Id) AS TotalSessionsCount
    FROM Sessions S
    INNER JOIN Processes P ON S.ProcessId = P.Id
    INNER JOIN Apps A ON P.AppId = A.Id
    LEFT JOIN Categories C ON A.CategoryId = C.Id
    WHERE S.StartTimeUTC >= @StartOfDayUTC AND S.StartTimeUTC <= @EndOfDayUTC
    GROUP BY A.Id, A.DisplayName, C.CategoryName, C.HexColor;
END
GO

CREATE OR ALTER PROCEDURE spSessionsSearch
    @SearchTerm NVARCHAR(100),
    @FromUTC DATETIME2,
    @ToUTC DATETIME2
AS
BEGIN
    SELECT * 
    FROM vwSessionsDetailed 
    WHERE WindowTitle LIKE N'%' + @SearchTerm + N'%'
      AND StartTimeUTC >= @FromUTC AND StartTimeUTC <= @ToUTC
    ORDER BY StartTimeUTC DESC;
END
GO

CREATE OR ALTER PROCEDURE spSessionsGetUnsynced
AS
BEGIN
    SELECT * FROM Sessions WHERE IsSynced = 0;
END
GO

CREATE OR ALTER PROCEDURE spSessionsMarkAsSynced
    @IdsCsv NVARCHAR(MAX)
AS
BEGIN
    UPDATE Sessions
    SET IsSynced = 1
    WHERE Id IN (
        SELECT TRY_CAST(value AS UNIQUEIDENTIFIER) 
        FROM STRING_SPLIT(@IdsCsv, ',') 
        WHERE TRY_CAST(value AS UNIQUEIDENTIFIER) IS NOT NULL
    );
END
GO


-- ==========================================
-- 3. الإجراءات الخاصة بالتطبيقات (Apps) - عدد 6
-- ==========================================

CREATE OR ALTER PROCEDURE spAppsGetOrAddNew
    @DisplayName NVARCHAR(100)
AS
BEGIN
    DECLARE @AppId UNIQUEIDENTIFIER;
    
    SELECT @AppId = Id FROM Apps WHERE DisplayName = @DisplayName;
    
    IF @AppId IS NULL
    BEGIN
        INSERT INTO Apps (DisplayName, IsSynced, UpdatedAtUTC)
        VALUES (@DisplayName, 0, SYSUTCDATETIME());
        
        SELECT @AppId = Id FROM Apps WHERE DisplayName = @DisplayName;
    END
    
    SELECT @AppId AS AppId;
END
GO

CREATE OR ALTER PROCEDURE spAppsUpdateCategory
    @AppId UNIQUEIDENTIFIER,
    @CategoryId UNIQUEIDENTIFIER
AS
BEGIN
    UPDATE Apps
    SET CategoryId = @CategoryId, 
        IsSynced = 0, 
        UpdatedAtUTC = SYSUTCDATETIME()
    WHERE Id = @AppId;
END
GO

CREATE OR ALTER PROCEDURE spAppsGetAll
AS
BEGIN
    SELECT * FROM vwAppsWithCategories ORDER BY AppName ASC;
END
GO

CREATE OR ALTER PROCEDURE spAppsSearch
    @SearchTerm NVARCHAR(100)
AS
BEGIN
    SELECT * FROM vwAppsWithCategories 
    WHERE AppName LIKE N'%' + @SearchTerm + N'%'
    ORDER BY AppName ASC;
END
GO

CREATE OR ALTER PROCEDURE spAppsGetUnsynced
AS
BEGIN
    SELECT * FROM Apps WHERE IsSynced = 0;
END
GO

CREATE OR ALTER PROCEDURE spAppsMarkAsSynced
    @IdsCsv NVARCHAR(MAX)
AS
BEGIN
    UPDATE Apps
    SET IsSynced = 1
    WHERE Id IN (
        SELECT TRY_CAST(value AS UNIQUEIDENTIFIER) 
        FROM STRING_SPLIT(@IdsCsv, ',')
        WHERE TRY_CAST(value AS UNIQUEIDENTIFIER) IS NOT NULL
    );
END
GO


-- ==========================================
-- 4. الإجراءات الخاصة بالعمليات (Processes) - عدد 4
-- ==========================================

CREATE OR ALTER PROCEDURE spProcessesGetOrAddNew
    @ProcessName NVARCHAR(100)
AS
BEGIN
    DECLARE @ProcId UNIQUEIDENTIFIER;
    SELECT @ProcId = Id FROM Processes WHERE ProcessName = @ProcessName;
    
    IF @ProcId IS NULL
    BEGIN
        DECLARE @AppName NVARCHAR(100) = REPLACE(@ProcessName, '.exe', '');
        DECLARE @AppId UNIQUEIDENTIFIER;
        
        -- جلب أو إضافة التطبيق المرتبط أولاً
        SELECT @AppId = Id FROM Apps WHERE DisplayName = @AppName;
        IF @AppId IS NULL
        BEGIN
            INSERT INTO Apps (DisplayName, IsSynced, UpdatedAtUTC) 
            VALUES (@AppName, 0, SYSUTCDATETIME());
            
            SELECT @AppId = Id FROM Apps WHERE DisplayName = @AppName;
        END
        
        -- إضافة العملية
        INSERT INTO Processes (ProcessName, AppId, IsSynced, UpdatedAtUTC)
        VALUES (@ProcessName, @AppId, 0, SYSUTCDATETIME());
        
        SELECT @ProcId = Id FROM Processes WHERE ProcessName = @ProcessName;
    END
    
    SELECT @ProcId AS ProcessId;
END
GO

CREATE OR ALTER PROCEDURE spProcessesGetAllByAppId
    @AppId UNIQUEIDENTIFIER
AS
BEGIN
    SELECT * FROM Processes WHERE AppId = @AppId ORDER BY ProcessName ASC;
END
GO

CREATE OR ALTER PROCEDURE spProcessesGetUnsynced
AS
BEGIN
    SELECT * FROM Processes WHERE IsSynced = 0;
END
GO

CREATE OR ALTER PROCEDURE spProcessesMarkAsSynced
    @IdsCsv NVARCHAR(MAX)
AS
BEGIN
    UPDATE Processes
    SET IsSynced = 1
    WHERE Id IN (
        SELECT TRY_CAST(value AS UNIQUEIDENTIFIER) 
        FROM STRING_SPLIT(@IdsCsv, ',')
        WHERE TRY_CAST(value AS UNIQUEIDENTIFIER) IS NOT NULL
    );
END
GO


-- ==========================================
-- 5. الإجراءات الخاصة بالفئات (Categories) - عدد 5
-- ==========================================

CREATE OR ALTER PROCEDURE spCategoriesAddNew
    @CategoryName NVARCHAR(50),
    @HexColor VARCHAR(7)
AS
BEGIN
    INSERT INTO Categories (CategoryName, HexColor, IsSynced, UpdatedAtUTC)
    VALUES (@CategoryName, @HexColor, 0, SYSUTCDATETIME());
END
GO

CREATE OR ALTER PROCEDURE spCategoriesUpdate
    @CategoryId UNIQUEIDENTIFIER,
    @CategoryName NVARCHAR(50),
    @HexColor VARCHAR(7)
AS
BEGIN
    UPDATE Categories
    SET CategoryName = @CategoryName, 
        HexColor = @HexColor, 
        IsSynced = 0, 
        UpdatedAtUTC = SYSUTCDATETIME()
    WHERE Id = @CategoryId;
END
GO

CREATE OR ALTER PROCEDURE spCategoriesGetAll
AS
BEGIN
    SELECT * FROM Categories ORDER BY CategoryName ASC;
END
GO

CREATE OR ALTER PROCEDURE spCategoriesGetUnsynced
AS
BEGIN
    SELECT * FROM Categories WHERE IsSynced = 0;
END
GO

CREATE OR ALTER PROCEDURE spCategoriesMarkAsSynced
    @IdsCsv NVARCHAR(MAX)
AS
BEGIN
    UPDATE Categories
    SET IsSynced = 1
    WHERE Id IN (
        SELECT TRY_CAST(value AS UNIQUEIDENTIFIER) 
        FROM STRING_SPLIT(@IdsCsv, ',')
        WHERE TRY_CAST(value AS UNIQUEIDENTIFIER) IS NOT NULL
    );
END
GO


-- ==========================================
-- 6. الإجراءات الخاصة بالمستثنيات (IgnoredProcesses) - عدد 7
-- ==========================================

CREATE OR ALTER FUNCTION fnIgnoredProcessesIsIgnored
(
    @ProcessName NVARCHAR(100)
)
RETURNS BIT
AS
BEGIN
    DECLARE @IsIgnored BIT = 0;
    IF EXISTS (SELECT 1 FROM IgnoredProcesses WHERE ProcessName = @ProcessName AND IsDeleted = 0)
    BEGIN
        SET @IsIgnored = 1;
    END
    RETURN @IsIgnored;
END
GO

CREATE OR ALTER PROCEDURE spIgnoredProcessesAddNew
    @ProcessName NVARCHAR(100)
AS
BEGIN
    IF EXISTS (SELECT 1 FROM IgnoredProcesses WHERE ProcessName = @ProcessName)
    BEGIN
        UPDATE IgnoredProcesses SET IsDeleted = 0, IsSynced = 0 WHERE ProcessName = @ProcessName;
    END
    ELSE
    BEGIN
        INSERT INTO IgnoredProcesses (ProcessName, IsSynced, IsDeleted)
        VALUES (@ProcessName, 0, 0);
    END
END
GO

CREATE OR ALTER PROCEDURE spIgnoredProcessesDelete
    @ProcessName NVARCHAR(100)
AS
BEGIN
    UPDATE IgnoredProcesses
    SET IsDeleted = 1, IsSynced = 0
    WHERE ProcessName = @ProcessName;
END
GO

CREATE OR ALTER PROCEDURE spIgnoredProcessesGetAll
AS
BEGIN
    SELECT * FROM IgnoredProcesses WHERE IsDeleted = 0 ORDER BY ProcessName ASC;
END
GO

CREATE OR ALTER PROCEDURE spIgnoredProcessesSearch
    @SearchTerm NVARCHAR(100)
AS
BEGIN
    SELECT * FROM IgnoredProcesses 
    WHERE ProcessName LIKE N'%' + @SearchTerm + N'%' AND IsDeleted = 0
    ORDER BY ProcessName ASC;
END
GO

CREATE OR ALTER PROCEDURE spIgnoredProcessesGetUnsynced
AS
BEGIN
    SELECT * FROM IgnoredProcesses WHERE IsSynced = 0;
END
GO

CREATE OR ALTER PROCEDURE spIgnoredProcessesMarkAsSynced
    @NamesCsv NVARCHAR(MAX)
AS
BEGIN
    DELETE FROM IgnoredProcesses
    WHERE IsDeleted = 1 AND ProcessName IN (SELECT value FROM STRING_SPLIT(@NamesCsv, ','));

    UPDATE IgnoredProcesses
    SET IsSynced = 1
    WHERE IsDeleted = 0 AND ProcessName IN (SELECT value FROM STRING_SPLIT(@NamesCsv, ','));
END
GO


-- ==========================================
-- 7. الإجراءات الخاصة بالإعدادات (Settings) - عدد 3
-- ==========================================

CREATE OR ALTER PROCEDURE spSettingsSetSetting
    @SettingKey VARCHAR(50),
    @SettingValue NVARCHAR(500)
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Settings WHERE SettingKey = @SettingKey)
    BEGIN
        UPDATE Settings SET SettingValue = @SettingValue WHERE SettingKey = @SettingKey;
    END
    ELSE
    BEGIN
        INSERT INTO Settings (SettingKey, SettingValue) VALUES (@SettingKey, @SettingValue);
    END
END
GO

CREATE OR ALTER PROCEDURE spSettingsGetByKey
    @SettingKey VARCHAR(50)
AS
BEGIN
    SELECT SettingValue FROM Settings WHERE SettingKey = @SettingKey;
END
GO

CREATE OR ALTER PROCEDURE spSettingsGetAll
AS
BEGIN
    SELECT * FROM Settings;
END
GO



-- 1. إضافة الحقل الجديد لجدول الفئات
ALTER TABLE Categories 
ADD IsProductive BIT NOT NULL DEFAULT 0;
GO

-- 2. تحديث إجراء إضافة فئة (spCategoriesAddNew)
ALTER PROCEDURE [dbo].[spCategoriesAddNew]
    @CategoryName NVARCHAR(100),
    @HexColor NVARCHAR(7),
    @IsProductive BIT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Categories (Id, CategoryName, HexColor, IsProductive, IsSynced, UpdatedAtUTC)
    VALUES (NEWID(), @CategoryName, @HexColor, @IsProductive, 0, GETUTCDATE());
END
GO

-- 3. تحديث إجراء تعديل فئة (spCategoriesUpdate)
ALTER PROCEDURE [dbo].[spCategoriesUpdate]
    @CategoryId UNIQUEIDENTIFIER,
    @CategoryName NVARCHAR(100),
    @HexColor NVARCHAR(7),
    @IsProductive BIT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Categories
    SET CategoryName = @CategoryName,
        HexColor = @HexColor,
        IsProductive = @IsProductive,
        IsSynced = 0,
        UpdatedAtUTC = GETUTCDATE()
    WHERE Id = @CategoryId;
END
GO


-- 1. تعديل جدول التطبيقات لاستقبال الأيقونة كـ Base64
ALTER TABLE Apps ADD IconBase64 VARCHAR(MAX) NULL;
GO

-- 2. تحديث إجراء الحفظ للعمليات ليقوم بإنشاء التطبيقات مع أيقوناتها
ALTER PROCEDURE [dbo].[spProcessesGetOrAddNew]
    @ProcessName NVARCHAR(255),
    @IconBase64 VARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @ProcessId UNIQUEIDENTIFIER;
    DECLARE @AppId UNIQUEIDENTIFIER;

    -- التحقق إذا كانت العملية موجودة
    SELECT @ProcessId = Id, @AppId = AppId FROM Processes WHERE ProcessName = @ProcessName;

    IF @ProcessId IS NULL
    BEGIN
        -- لم يتم العثور على العملية، نبحث عن تطبيق بنفس الاسم
        SELECT @AppId = Id FROM Apps WHERE DisplayName = @ProcessName;

        IF @AppId IS NULL
        BEGIN
            -- التطبيق غير موجود أيضاً، نقوم بإنشائه مع الأيقونة
            SET @AppId = NEWID();
            INSERT INTO Apps (Id, DisplayName, IconBase64, IsSynced, UpdatedAtUTC)
            VALUES (@AppId, @ProcessName, @IconBase64, 0, GETUTCDATE());
        END
        ELSE IF @IconBase64 IS NOT NULL
        BEGIN
            -- إذا كان التطبيق موجوداً ولكن ينقصه أيقونة
            UPDATE Apps SET IconBase64 = @IconBase64, IsSynced = 0, UpdatedAtUTC = GETUTCDATE()
            WHERE Id = @AppId AND IconBase64 IS NULL;
        END

        -- إضافة العملية
        SET @ProcessId = NEWID();
        INSERT INTO Processes (Id, ProcessName, AppId, IsSynced, UpdatedAtUTC)
        VALUES (@ProcessId, @ProcessName, @AppId, 0, GETUTCDATE());
    END
    ELSE IF @IconBase64 IS NOT NULL
    BEGIN
        -- العملية موجودة لكن ربما الأيقونة كانت ناقصة للتطبيق
        UPDATE Apps SET IconBase64 = @IconBase64, IsSynced = 0, UpdatedAtUTC = GETUTCDATE()
        WHERE Id = @AppId AND IconBase64 IS NULL;
    END

    -- إرجاع الـ ID للبرنامج
    SELECT @ProcessId;
END
GO



-- 1. تحديث عرض التطبيقات ليشمل الأيقونة
ALTER VIEW vwAppsWithCategories AS
SELECT 
    A.Id AS AppId,
    A.DisplayName AS AppName,
    A.CategoryId,
    C.CategoryName,
    ISNULL(C.HexColor, '#808080') AS HexColor,
    A.IconBase64, -- الحقل الجديد
    A.IsSynced AS AppIsSynced,
    A.UpdatedAtUTC AS AppUpdatedAtUTC
FROM Apps A
LEFT JOIN Categories C ON A.CategoryId = C.Id;
GO

-- 2. تحديث عرض الجلسات ليشمل الأيقونة
ALTER VIEW vwSessionsDetailed AS
SELECT 
    S.Id AS SessionId,
    S.ProcessId,
    P.ProcessName,
    P.AppId,
    A.DisplayName AS AppName,
    A.CategoryId,
    C.CategoryName,
    ISNULL(C.HexColor, '#808080') AS HexColor,
    A.IconBase64, -- الحقل الجديد
    S.WindowTitle,
    S.StartTimeUTC,
    S.EndTimeUTC,
    S.DurationInSeconds,
    S.IsSynced AS SessionIsSynced
FROM Sessions S
INNER JOIN Processes P ON S.ProcessId = P.Id
INNER JOIN Apps A ON P.AppId = A.Id
LEFT JOIN Categories C ON A.CategoryId = C.Id;
GO

-- 3. تحديث إجراء إحصائيات الاستخدام اليومية
ALTER PROCEDURE spSessionsGetDailyUsage
    @StartOfDayUTC DATETIME2,
    @EndOfDayUTC DATETIME2
AS
BEGIN
    SELECT 
        A.Id AS AppId,
        A.DisplayName AS AppName,
        C.CategoryName,
        ISNULL(C.HexColor, '#808080') AS HexColor,
        A.IconBase64, -- الحقل الجديد
        SUM(S.DurationInSeconds) / 60.0 AS TotalMinutes,
        COUNT(S.Id) AS TotalSessionsCount
    FROM Sessions S
    INNER JOIN Processes P ON S.ProcessId = P.Id
    INNER JOIN Apps A ON P.AppId = A.Id
    LEFT JOIN Categories C ON A.CategoryId = C.Id
    WHERE S.StartTimeUTC >= @StartOfDayUTC AND S.StartTimeUTC <= @EndOfDayUTC
    GROUP BY A.Id, A.DisplayName, C.CategoryName, C.HexColor, A.IconBase64;
END
GO- -   1 .   � � � � � � � � � �   � � �  � � � � � & � � � �   � � �  � & � � �  � �� � � �   �  �  � � � � � � � & �     � � � `  � � � � � ��    � � �  � � � � � � � � � � � � � �  
 A L T E R   T A B L E   S e t t i n g s  
 A D D   I s S y n c e d   B I T   N O T   N U L L   D E F A U L T   0 ,  
         U p d a t e d A t U T C   D A T E T I M E 2   N O T   N U L L   D E F A U L T   S Y S U T C D A T E T I M E ( ) ;  
 G O  
  
 - -   2 .   � � � � � � � `� �   � � � � � � � � � �   � � �  � � � � � � � � � � / � � �  � � � � � � � `�    �  � � � � � ��    � � �  � � � � � � � � � � � � � �   �  � `�  � �� &   � � � � � � � � � `� �   � � �  � � � � � � � & �    
 C R E A T E   O R   A L T E R   P R O C E D U R E   s p S e t t i n g s S e t S e t t i n g  
         @ S e t t i n g K e y   V A R C H A R ( 5 0 ) ,  
         @ S e t t i n g V a l u e   N V A R C H A R ( 5 0 0 )  
 A S  
 B E G I N  
         I F   E X I S T S   ( S E L E C T   1   F R O M   S e t t i n g s   W H E R E   S e t t i n g K e y   =   @ S e t t i n g K e y )  
         B E G I N  
                 U P D A T E   S e t t i n g s    
                 S E T   S e t t i n g V a l u e   =   @ S e t t i n g V a l u e ,  
                         I s S y n c e d   =   0 ,  
                         U p d a t e d A t U T C   =   S Y S U T C D A T E T I M E ( )  
                 W H E R E   S e t t i n g K e y   =   @ S e t t i n g K e y ;  
         E N D  
         E L S E  
         B E G I N  
                 I N S E R T   I N T O   S e t t i n g s   ( S e t t i n g K e y ,   S e t t i n g V a l u e ,   I s S y n c e d ,   U p d a t e d A t U T C )    
                 V A L U E S   ( @ S e t t i n g K e y ,   @ S e t t i n g V a l u e ,   0 ,   S Y S U T C D A T E T I M E ( ) ) ;  
         E N D  
 E N D  
 G O  
  
 - -   3 .   � � � � � � � � � �   �  � � �  � �   � � �  � � � � � � � � � � � � � �   � � � `� �   � � �  � & � � � � � � � & �   � �  
 C R E A T E   O R   A L T E R   P R O C E D U R E   s p S e t t i n g s G e t U n s y n c e d  
 A S  
 B E G I N  
         S E L E C T   *   F R O M   S e t t i n g s   W H E R E   I s S y n c e d   =   0 ;  
 E N D  
 G O  
  
 - -   4 .   � � � � � � � � � �   �  � � � � � � � `� �   � � �  � � � � � � � � � � � � � �   � �� & � � � � � � � & �   � �  
 C R E A T E   O R   A L T E R   P R O C E D U R E   s p S e t t i n g s M a r k A s S y n c e d  
         @ K e y s C s v   N V A R C H A R ( M A X )  
 A S  
 B E G I N  
         U P D A T E   S e t t i n g s  
         S E T   I s S y n c e d   =   1  
         W H E R E   S e t t i n g K e y   I N   (  
                 S E L E C T   v a l u e   F R O M   S T R I N G _ S P L I T ( @ K e y s C s v ,   ' , ' )  
         ) ;  
 E N D  
 G O  
 