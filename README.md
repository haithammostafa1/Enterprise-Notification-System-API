# 🚀 Enterprise Notification System API

واجهة برمجة تطبيقات (Web API) قوية وقابلة للتطوير لإرسال الإشعارات (البريد الإلكتروني) وتوثيقها، مبنية باستخدام تقنيات **.NET** ومعمارية الطبقات الثلاث (**3-Tier Architecture**).

## ✨ المميزات (Features)
* **إرسال البريد الإلكتروني:** دمج احترافي مع مكتبة `MailKit` لإرسال الرسائل عبر خوادم SMTP (مثل Gmail).
* **التوثيق في قاعدة البيانات (Logging):** تسجيل كل محاولة إرسال (ناجحة أو فاشلة) في قاعدة بيانات SQL Server باستخدام إجراءات مخزنة (Stored Procedures) لضمان أعلى أداء.
* **معمارية نظيفة (Clean Architecture):** تقسيم المشروع إلى 3 طبقات (DAL, BLL, API) مع تطبيق مبادئ **SOLID** وفصل الاهتمامات (Separation of Concerns).
* **معالجة الأخطاء (Error Handling):** التقاط الأخطاء وتوثيقها بدلاً من توقف النظام (Crash).
* **التحقق من البيانات (Validation):** استخدام Data Annotations لضمان صحة بيانات المدخلات قبل معالجتها.

## 🛠️ التقنيات المستخدمة (Tech Stack)
* **البيئة:** C#, ASP.NET Core Web API
* **قاعدة البيانات:** Microsoft SQL Server
* **الوصول للبيانات (ORM):** ADO.NET (مع Stored Procedures)
* **خدمات خارجية:** MailKit & MimeKit
* **التوثيق والاختبار:** Swagger UI

## 📂 هيكل المشروع (Project Structure)
يعتمد المشروع على بنية **3-Tier Architecture** مقسمة داخل المجلدات التالية:
* `Controllers/`: طبقة العرض (Presentation Layer) لاستقبال الطلبات.
* `BLL/`: طبقة الأعمال (Business Logic Layer) لاتخاذ القرارات وربط الخدمات.
* `DAL/`: طبقة البيانات (Data Access Layer) للتواصل مع قاعدة البيانات باستخدام ADO.NET.
* `Infrastructure/`: طبقة البنية التحتية للتعامل مع الخدمات الخارجية (MailKit).
* `DTOs/`: كائنات نقل البيانات بين الطبقات.

## 🚀 كيفية التشغيل (Getting Started)

### 1. إعداد قاعدة البيانات
1. افتح **SQL Server Management Studio (SSMS)**.
2. قم بتنفيذ السكريبت الموجود في ملف `DatabaseSetup.sql` المرفق مع المشروع.
   * سيقوم هذا السكريبت بإنشاء جدول `NotificationLogs` والإجراءات المخزنة اللازمة.

### 2. إعدادات المشروع (Configuration)
1. افتح ملف `appsettings.json`.
2. قم بتحديث `DefaultConnection` ليتطابق مع سيرفر قاعدة البيانات الخاص بك.
3. قم بإضافة بيانات البريد الإلكتروني الخاص بك في قسم `EmailSettings` (استخدم **App Password** وليس كلمة المرور الأساسية إذا كنت تستخدم Gmail).

```json
  "EmailSettings": {
    "SmtpServer": "smtp.gmail.com",
    "Port": 587,
    "SenderEmail": "your-email@gmail.com",
    "SenderName": "My Store",
    "Password": "your-app-password"
  }
