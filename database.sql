/* ====================================================
   مشروع نظام الإشعارات - إعداد قاعدة البيانات
   هذا السكريبت يقوم بإنشاء الجدول والعمليات المخزنة
   ====================================================
*/

-- 1. إنشاء جدول سجل الإشعارات
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'NotificationLogs')
BEGIN
    CREATE TABLE NotificationLogs (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        RecipientEmail NVARCHAR(255) NOT NULL,
        Subject NVARCHAR(255) NOT NULL,
        IsSuccess BIT NOT NULL,
        ErrorMessage NVARCHAR(MAX) NULL,
        CreatedAt DATETIME DEFAULT GETDATE()
    );
END
GO

-- 2. إنشاء Stored Procedure لإضافة سجل جديد
CREATE OR ALTER PROCEDURE sp_InsertNotificationLog
    @Email NVARCHAR(255),
    @Subject NVARCHAR(255),
    @IsSuccess BIT,
    @ErrorMessage NVARCHAR(MAX)
AS
BEGIN
    INSERT INTO NotificationLogs (RecipientEmail, Subject, IsSuccess, ErrorMessage) 
    VALUES (@Email, @Subject, @IsSuccess, @ErrorMessage);
END
GO

-- 3. إنشاء Stored Procedure لجلب كل السجلات
CREATE OR ALTER PROCEDURE sp_GetAllNotificationLogs
AS
BEGIN
    SELECT Id, RecipientEmail, Subject, IsSuccess, ErrorMessage, CreatedAt 
    FROM NotificationLogs 
    ORDER BY CreatedAt DESC;
END
GO