<div align="center">

<br>

# 🚗 Scratch Catch

### سیستم هوشمند تشخیص آسیب خودرو با هوش مصنوعی

<br>

**پلتفرم حرفه‌ای مدیریت اجاره و فروش خودرو**  
با قدرت هوش مصنوعی برای تشخیص خودکار خط‌وخش، آسیب‌ها و مقایسه تصاویر قبل و بعد از اجاره

<br>

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-12-239120?style=for-the-badge&logo=c-sharp&logoColor=white)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/apps/aspnet)
[![MariaDB](https://img.shields.io/badge/MariaDB-11.x-003545?style=for-the-badge&logo=mariadb&logoColor=white)](https://mariadb.org/)
[![Redis](https://img.shields.io/badge/Redis-7.x-DC382D?style=for-the-badge&logo=redis&logoColor=white)](https://redis.io/)
[![Docker](https://img.shields.io/badge/Docker-Ready-2496ED?style=for-the-badge&logo=docker&logoColor=white)](https://www.docker.com/)
[![Clean Architecture](https://img.shields.io/badge/Architecture-Clean%20%2B%20CQRS-blueviolet?style=for-the-badge)](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
[![License](https://img.shields.io/badge/License-Proprietary-red?style=for-the-badge)](LICENSE)

<br>

**ساخته‌شده با معماری Clean Architecture + CQRS + MediatR**

<br>

[✨ ویژگی‌ها](#-ویژگی‌های-اصلی) •
[🛠️ تکنولوژی](#️-تکنولوژی‌ها-و-ابزارها) •
[🏛️ معماری](#️-معماری-سیستم) •
[🚀 نصب](#-نصب-و-راه‌اندازی) •
[📡 API](#-مستندات-api) •
[🔒 امنیت](#-امنیت)

<br>

</div>

---

## 📖 فهرست مطالب

- [معرفی پروژه](#-معرفی-پروژه)
- [ویژگی‌های اصلی](#-ویژگی‌های-اصلی)
- [تکنولوژی‌ها و ابزارها](#️-تکنولوژی‌ها-و-ابزارها)
- [معماری سیستم](#️-معماری-سیستم)
- [سرویس‌های Docker](#-سرویس‌های-docker-compose)
- [پیش‌نیازها](#-پیش‌نیازها)
- [نصب و راه‌اندازی](#-نصب-و-راه‌اندازی)
- [دیتابیس](#️-دیتابیس)
- [مستندات API](#-مستندات-api)
- [امنیت](#-امنیت)
- [لاگ و مانیتورینگ](#-لاگ-و-مانیتورینگ)
- [ساختار پروژه](#-ساختار-پروژه)
- [مشارکت](#-مشارکت)
- [لایسنس](#-لایسنس)

---

## 🌟 معرفی پروژه

**Scratch Catch** یک بک‌اند قدرتمند و هوشمند برای کسب‌وکارهای **اجاره و فروش خودرو** است.

با استفاده از **هوش مصنوعی**، سیستم می‌تواند:

- خط و خش و آسیب‌های خودرو را از روی تصاویر تشخیص دهد
- تصاویر قبل و بعد از اجاره را با هم مقایسه کند
- گزارش‌های دقیق و مستند تولید کند
- اختلافات احتمالی بین مشتری و کسب‌وکار را به حداقل برساند

این پلتفرم مدیریت خودرو، مشتری و فرآیند اجاره را **شفاف‌تر، دقیق‌تر و حرفه‌ای‌تر** می‌کند.

> **هدف اصلی:** تبدیل فرآیند سنتی اجاره خودرو به یک تجربه مدرن، قابل اعتماد و بدون اختلاف.

---

## ✨ ویژگی‌های اصلی

<table>
<tr>
<td width="50%">

### 🚙 مدیریت هوشمند خودرو
- پایش روزانه وضعیت خودروها
- ثبت وضعیت فعلی هر خودرو
- مدیریت کامل اطلاعات VIN، مدل، سال ساخت و ...
- پشتیبانی از عملیات CRUD کامل

</td>
<td width="50%">

### 🤖 تشخیص آسیب با AI
- اسکن تصاویر خودرو با مدل هوش مصنوعی
- شناسایی خودکار خط و خش و آسیب‌ها
- تشخیص روی یک یا چند تصویر همزمان
- دانلود نتیجه تشخیص

</td>
</tr>
<tr>
<td width="50%">

### 👥 مدیریت مشتریان
- ثبت و ویرایش اطلاعات مشتریان
- تاریخچه کامل اجاره‌ها
- ارتباط مستقیم با گزارش‌ها و خودروها

</td>
<td width="50%">

### 📸 مقایسه تصاویر قبل/بعد
- ذخیره تصاویر قبل از اجاره
- ذخیره تصاویر بعد از اجاره
- مقایسه هوشمند برای شناسایی آسیب‌های جدید

</td>
</tr>
<tr>
<td width="50%">

### 📄 تولید گزارش حرفه‌ای
- ایجاد گزارش دقیق از وضعیت خودرو
- مستندسازی کامل برای حل اختلافات
- امکان دانلود گزارش

</td>
<td width="50%">

### ⚡ شفافیت و کارایی
- کاهش اختلافات با مستندات تصویری و AI
- بهبود فرآیند اجاره و فروش
- افزایش اعتماد مشتری

</td>
</tr>
</table>

---

## 🛠️ تکنولوژی‌ها و ابزارها

| بخش | تکنولوژی | نسخه |
|-----|----------|------|
| **زبان برنامه‌نویسی** | C# | 12 |
| **فریم‌ورک** | ASP.NET Core | 8 |
| **دیتابیس** | MariaDB | 11.x |
| **ORM** | Entity Framework Core | - |
| **کش و صف پیام** | Redis | 7.x |
| **معماری** | Clean Architecture + CQRS + MediatR | - |
| **اعتبارسنجی** | FluentValidation | - |
| **احراز هویت** | JWT + ASP.NET Identity | - |
| **لاگینگ** | Serilog | - |
| **کانتینرسازی** | Docker & Docker Compose | 24.x / v2 |
| **ایمیل** | Gmail SMTP | - |
| **ارتباط خارجی** | HttpClient (VehicleService) | - |

---

## 🏛️ معماری سیستم

پروژه بر اساس اصول **Clean Architecture** طراحی شده و به لایه‌های کاملاً جدا و مستقل تقسیم شده است:

```text
ScratchCatch/
│
├── 📁 ScratchCatch.API                 → Presentation Layer
│   └── Controllers/                    → مدیریت درخواست‌های HTTP
│       ├── Auth/
│       ├── DbBackups/
│       ├── MainDomain/                 → Customer, Vehicle, Profile, Report
│       └── SystemFiles/
│
├── 📁 ScratchCatch.Application         → Business Logic Layer
│   └── Features/                       → CQRS + MediatR
│       └── Vehicles/
│           ├── Commands/
│           ├── Queries/
│           ├── Handlers/
│           └── Validators/
│
├── 📁 ScratchCatch.Domain              → Core Domain
│   ├── Entities/
│   ├── Interfaces/
│   └── Exceptions/
│
├── 📁 ScratchCatch.Persistence         → Data Access Layer
│   ├── Repositories/
│   ├── Migrations/
│   ├── Context/                        → ApplicationDbContext
│   └── Identity/
│
├── 📁 ScratchCatch.Infrastructure      → External Integrations
│   ├── Email/
│   ├── Redis/
│   └── VehicleService/                 → HttpClient
│
└── 📁 ScratchCatch.Shared              → Common Utilities
    ├── Helpers/
    └── Constants/
```

### توضیح لایه‌ها

| لایه | مسئولیت اصلی |
|------|---------------|
| **API (Presentation)** | دریافت و پاسخ به درخواست‌های HTTP، کنترلرها |
| **Application** | منطق کسب‌وکار، Commands، Queries، Handlers، Validators |
| **Domain** | موجودیت‌های اصلی، اینترفیس‌ها و Exceptionهای دامنه |
| **Persistence** | دسترسی به داده با EF Core، Identity و Migrations |
| **Infrastructure** | یکپارچه‌سازی‌های خارجی (Redis، Email، سرویس‌های خارجی) |
| **Shared** | ابزارها و ثابت‌های مشترک بین لایه‌ها |

> این معماری باعث می‌شود پروژه **قابل نگهداری، قابل تست و مقیاس‌پذیر** باشد.

---

## 🐳 سرویس‌های Docker Compose

| سرویس | نقش | تکنولوژی |
|-------|-----|----------|
| `scratchcatch.api` | API اصلی | ASP.NET Core 8 |
| `scratchcatch.db` | دیتابیس | MariaDB 11.x |
| `scratchcatch.redis` | کش + صف پیام | Redis 7.x |
| `worker` | پردازش تصویر و مدل AI | .NET Worker |

همه سرویس‌ها با یک دستور بالا می‌آیند و HealthCheck دارند.

---

## 📋 پیش‌نیازها

قبل از شروع، موارد زیر را نصب کنید:

### نرم‌افزارهای ضروری
- **.NET 8.0 SDK** (حداقل نسخه `8.0.100`)
- **Docker** نسخه `24.x` و **Docker Compose v2**
- **Git**
- **OpenSSL** (در صورت نیاز به HTTPS)

### دیتابیس و سرویس‌ها
- MariaDB `11.x`
- Redis `7.x`

### سیستم‌عامل‌های پشتیبانی‌شده
| سیستم‌عامل | وضعیت |
|------------|--------|
| Ubuntu 22.04 LTS | ✅ توصیه شده |
| Debian 12 | ✅ |
| Windows 10/11 (x64) | ✅ |
| macOS Ventura یا جدیدتر | ✅ |

---

## 🚀 نصب و راه‌اندازی

### مرحله ۱: کلون کردن پروژه

```bash
git clone http://gitlab.neurosina.ir/scratch-catch/backend.git
cd backend
```

### مرحله ۲: تنظیم متغیرهای محیطی

```bash
cp appsettings.json appsettings.Development.json
```

سپس فایل را باز کنید و مقادیر حساس را تنظیم کنید:

- Connection String دیتابیس
- JWT Secret
- اطلاعات SMTP (Gmail)
- سایر کلیدهای حساس

> **نکته امنیتی:** هرگز مقادیر حساس را در مخزن گیت کامیت نکنید. از Environment Variables یا فایل‌های `.env` استفاده کنید.

### مرحله ۳: نصب پکیج‌ها

```bash
dotnet restore
```

### مرحله ۴: اجرای پروژه با Docker

```bash
docker compose up -d --build
```

پس از بالا آمدن سرویس‌ها، API در آدرس زیر در دسترس است:

```
https://localhost:<port>/api/v{version}/
```

### دستورات مفید دیگر

```bash
# مشاهده لاگ‌ها
docker compose logs -f

# توقف سرویس‌ها
docker compose down

# توقف + حذف Volumeها
docker compose down -v
```

---

## 🗄️ دیتابیس

**نوع:** Relational Database → **MariaDB 11.x**  
**ORM:** Entity Framework Core

### جداول اصلی

| جدول | توضیح |
|------|-------|
| `AspNetUsers` / `AspNetRoles` / `AspNetUserRoles` / ... | مدیریت کاربران، نقش‌ها و دسترسی‌ها (Identity) |
| `Customer` | اطلاعات مشتریان (کسب‌وکار و هویت) |
| `Profile` | پروفایل کاربران (نام، نام خانوادگی، تاریخ تولد، جنسیت، گروه خونی) |
| `Vehicle` | اطلاعات کامل خودروها |
| `VehicleImage` | تصاویر مرتبط با هر خودرو |
| `Report` | گزارش‌های وضعیت خودرو و مشتری |
| `SystemFile` | فایل‌های سیستمی و آپلودها |
| `Logs` | ثبت لاگ‌های سیستم |
| `DatabaseBackup` | ذخیره اطلاعات بک‌آپ‌ها |
| `__EFMigrationsHistory` | تاریخچه مایگریشن‌های EF Core |

### نمونه ساختار موجودیت‌های کلیدی

**Users (AspNetUsers)**
```
Id (GUID) • UserName • PasswordHash • Email • CreatedAt
```

**Profiles**
```
UserId (FK) • FirstName • LastName • Birthdate • Gender • BloodType
```

**Roles**
```
Id (GUID) • Name • NormalizedName • Permissions (Claims)
```

> برای اعمال مایگریشن‌ها از دستورات استاندارد EF Core استفاده کنید:
> ```bash
> dotnet ef database update
> ```

---

## 📡 مستندات API

**Base URL:**  
```
https://<your-domain>/api/v{version}/
```

| مورد | مقدار |
|------|-------|
| **پروتکل** | HTTPS |
| **استاندارد** | RESTful + OpenAPI 3.0 |
| **فرمت داده** | JSON (آپلود فایل: `multipart/form-data`) |
| **احراز هویت** | JWT Bearer Token |

```http
Authorization: Bearer <your-token>
```

---

### 🤖 AiManagement — تشخیص آسیب با هوش مصنوعی

| متد | مسیر | توضیح |
|-----|------|-------|
| `POST` | `/AiManagement/AiDetectImage` | تشخیص AI روی **یک** تصویر |
| `POST` | `/AiManagement/AiDetectImages` | تشخیص AI روی **چندین** تصویر |
| `GET` | `/AiManagement/AiDetectStatus` | بررسی وضعیت فرآیند تشخیص |
| `GET` | `/AiManagement/AiDetectDownload` | دانلود نتیجه تشخیص |

---

### 🔐 Auth — احراز هویت و مدیریت کاربران

| متد | مسیر | توضیح |
|-----|------|-------|
| `POST` | `/Auth/loginStaff` | ورود کارمند |
| `POST` | `/Auth/loginAdmin` | ورود ادمین |
| `POST` | `/Auth/Register` | ثبت‌نام کاربر جدید (کارمند یا ادمین) |
| `POST` | `/Auth/ValidateCode` | اعتبارسنجی کد (تأیید ایمیل / بازیابی رمز) |
| `PUT` | `/Auth/ForgotPassword` | درخواست بازیابی رمز عبور |
| `GET` | `/Auth/me` | دریافت اطلاعات کاربر فعلی |

---

### 👥 Customer — مدیریت مشتریان

| متد | مسیر | توضیح |
|-----|------|-------|
| `GET` | `/Customer/GetAllCustomerData` | دریافت تمام مشتریان |
| `GET` | `/Customer/GetCustomerData` | دریافت مشتری خاص |
| `POST` | `/Customer/AddNewCustomer` | افزودن مشتری جدید |
| `PUT` | `/Customer/EditCustomer` | ویرایش مشتری |
| `DELETE` | `/Customer/DeleteCustomer` | حذف مشتری |

---

### 📄 Report — مدیریت گزارش‌ها

| متد | مسیر | توضیح |
|-----|------|-------|
| `POST` | `/Report/CreateReport` | ایجاد گزارش جدید |
| `POST` | `/Report/AddVehicleImage` | افزودن تصویر خودرو به گزارش |
| `PUT` | `/Report/EditReport` | ویرایش گزارش |
| `GET` | `/Report/GetReportById` | دریافت گزارش با شناسه |
| `GET` | `/Report/GetReportByCarId` | دریافت گزارش‌ها بر اساس خودرو |
| `GET` | `/Report/GetReportByCustomer` | دریافت گزارش‌ها بر اساس مشتری |
| `GET` | `/Report/GetAllReportData` | دریافت تمام گزارش‌ها |
| `POST` | `/Report/Changestatus` | تغییر وضعیت گزارش |
| `DELETE` | `/Report/DeleteReport` | حذف گزارش |
| `POST` | `/Report/DownlodReport` | دانلود گزارش |

---

### 🚗 Vehicles — مدیریت خودروها

| متد | مسیر | توضیح |
|-----|------|-------|
| `GET` | `/Vehicles/GetVinVehicleData` | دریافت داده خودرو با VIN |
| `POST` | `/Vehicles/AddNewVehicle` | افزودن خودرو جدید |
| `GET` | `/Vehicles/GetAllVehicleData` | دریافت تمام خودروها |
| `GET` | `/Vehicles/GetVehicleData` | دریافت خودرو خاص |
| `PUT` | `/Vehicles/EditVehicle` | ویرایش خودرو |
| `DELETE` | `/Vehicles/DeleteVehicle` | حذف خودرو |

---

### 🖼️ VehicleImage & SystemFile

| متد | مسیر | توضیح |
|-----|------|-------|
| `POST` | `/VehicleImage/AddImage` | افزودن تصویر خودرو (با جزئیات آسیب) |
| `GET` | `/VehicleImage/GetAllVehicleImage` | دریافت تمام تصاویر |
| `POST` | `/SystemFile` | آپلود فایل سیستمی |

---

### 🗄️ Database

| متد | مسیر | توضیح |
|-----|------|-------|
| `POST` | `/Database` | ایجاد رکورد جدید |
| `DELETE` | `/Database` | حذف رکورد |
| `GET` | `/Database/All` | دریافت تمام رکوردها (با صفحه‌بندی) |

---

### کدهای وضعیت خطا

| کد | معنی | توضیح |
|----|------|-------|
| `400` | Bad Request | درخواست نامعتبر یا اعتبارسنجی ناموفق |
| `401` | Unauthorized | نیاز به احراز هویت (توکن نامعتبر یا وجود ندارد) |
| `403` | Forbidden | دسترسی غیرمجاز |
| `404` | Not Found | منبع مورد نظر یافت نشد |
| `409` | Conflict | تعارض در داده‌ها (مثلاً ایمیل تکراری) |
| `500` | Internal Server Error | خطای داخلی سرور |

---

## 🔒 امنیت

### روش احراز هویت
- استفاده از **JWT (JSON Web Token)**
- توکن در هدر زیر ارسال می‌شود:
  ```http
  Authorization: Bearer <token>
  ```
- اعتبارسنجی توسط Middleware انجام می‌شود

### Middlewareهای امنیتی

| مورد | توضیح |
|------|-------|
| **CORS** | محدود کردن دسترسی به API از دامنه‌های مجاز |
| **Rate Limiting** | جلوگیری از حملات Brute Force و DoS |
| **Input Validation** | اعتبارسنجی ورودی‌ها با FluentValidation + PipelineBehavior |
| **CSRF Token** | جلوگیری از حملات Cross-Site Request Forgery |

### سیاست‌های امنیتی کلیدی

- نگهداری مقادیر حساس (JWT Secret، SMTP Password، DB Password) در **Environment Variables** و Docker Compose
- مدیریت نشست‌ها به صورت **Stateless** با JWT
- هش و ذخیره امن رمز عبور با **ASP.NET Identity**
- جلوگیری از **SQL Injection** با استفاده از EF Core و پارامترهای امن
- جلوگیری از **XSS** با سریالایز امن JSON و اعتبارسنجی ورودی‌ها

---

## 📊 لاگ و مانیتورینگ

### ابزار لاگینگ
پروژه از **Serilog** به عنوان سیستم لاگینگ اصلی استفاده می‌کند.

### سطوح لاگ
```
Trace → Debug → Information → Warning → Error → Critical
```

### محل ذخیره‌سازی لاگ

| محل | کاربرد |
|-----|--------|
| **Redis** | لاگ‌های موقت و پردازش سریع (Cache / Queue) |
| **MariaDB** | ذخیره دائم لاگ‌های مهم و خطاها |

### مانیتورینگ
- استفاده از **Docker HealthCheck** برای بررسی سلامت سرویس‌ها (API، Database، Redis، Worker)

---

## 📁 ساختار پروژه

```text
ScratchCatch/
│
├── ScratchCatch.API/
│   └── Controllers/
│       ├── Auth/
│       ├── DbBackups/
│       ├── MainDomain/
│       └── SystemFiles/
│
├── ScratchCatch.Application/
│   └── Features/
│       └── Vehicles/
│           ├── Commands/
│           ├── Queries/
│           ├── Handlers/
│           └── Validators/
│
├── ScratchCatch.Domain/
│   ├── Entities/
│   ├── Interfaces/
│   └── Exceptions/
│
├── ScratchCatch.Persistence/
│   ├── Repositories/
│   ├── Migrations/
│   ├── Context/
│   └── Identity/
│
├── ScratchCatch.Infrastructure/
│   ├── Email/
│   ├── Redis/
│   └── VehicleService/
│
└── ScratchCatch.Shared/
    ├── Helpers/
    └── Constants/
```

---

## 🤝 مشارکت

این پروژه در حال حاضر **خصوصی** است.

در صورت تمایل به همکاری یا پیشنهاد، با تیم **Neurosina** تماس بگیرید.

---

## 📄 لایسنس

این پروژه متعلق به **Neurosina** است و تمامی حقوق محفوظ می‌باشد.

**استفاده، کپی، توزیع یا تغییر بدون مجوز کتبی ممنوع است.**

---

<div align="center">

<br>

**ساخته‌شده با ❤️ توسط تیم Neurosina**

<br>

[🌐 Website](https://neurosina.ir) &nbsp;•&nbsp; [🦊 GitLab](http://gitlab.neurosina.ir/scratch-catch/backend)

<br><br>

⭐ اگر این پروژه براتون مفید بود، ستاره بدید!

</div>
