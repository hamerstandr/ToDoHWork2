# ToDoHWork2

## تغییرات نسخهٔ یکپارچه (۱۰ دی ۱۴۰۵)

دفترهای کار با ظاهر شیشه‌ای هماهنگ‌اند و قابلیت ورود رویداد تقویم با بستهٔ محلی و شناسهٔ ثابت، تأیید کاربر و جلوگیری از تکرار در H-Suite توسعه یافته است. این قابلیت را با پیش‌انتشار مستقل تاریخی اشتباه نگیرید. [مستندات و وضعیت نسخه‌ها](https://github.com/hamerstandr/H-Suite/blob/c3bc78c12994cac5cf9748f0b9b67c75283a4a06/docs/PRODUCT-STATUS.fa.md).


برنامهٔ ویندوزی مدیریت کارها با WPF. کارها در دفترهای جداگانه و به‌صورت زبانه نمایش داده می‌شوند. می‌توانید دفتر تازه بسازید، کار اضافه یا حذف کنید و فهرست را برای استفادهٔ بعدی نگه دارید. داده‌ها در یک فایل XML محلی ذخیره می‌شوند؛ همگام‌سازی ابری در این راهنما فرض نشده است.

> **نسخهٔ یکپارچه و به‌روزرسانی‌ها:** توسعهٔ جاری این برنامه در [شاخهٔ اصلی H Suite](https://github.com/hamerstandr/H-Suite/tree/main/apps/ToDoHWork2) ادامه دارد. برای آخرین نسخهٔ مجموعه، [انتشارهای مرکزی H Suite](https://github.com/hamerstandr/H-Suite/releases) را دنبال کنید. [انتشار مستقل v1.0.0-preview.1](https://github.com/hamerstandr/ToDoHWork2/releases/tag/v1.0.0-preview.1) و [بستهٔ توسعه‌دهندهٔ 1.0.0-preview.1](https://github.com/hamerstandr/ToDoHWork2/pkgs/nuget/Hamed.ToDoHWork2.Source) با محتوای قبلی حفظ می‌شوند و جایگزین نصب‌کنندهٔ معتبر ویندوز نیستند.

این برنامه عضو [H Suite](https://github.com/hamerstandr/H-Suite) است. [ساخت و آزمون مجموعه ویندوز](https://github.com/hamerstandr/H-Suite/actions/workflows/h-suite.yml) در مخزن مرکزی قرار دارد. برای ساخت مستقل از Windows و SDK نسخهٔ ۱۰ دات‌نت استفاده کنید. کتابخانه‌های مشترک در پوشهٔ `HSuite` همراه پروژه هستند.

تغییر رنگ در H.Center به پنجره‌های متصل به H.UI منتقل می‌شود. کلید **Local companion status** در تنظیمات TrafficWatch هم ارسال آمار محدود و هم پذیرش فرمان‌های محلی از پردازه‌های همین حساب ویندوز را فعال می‌کند. در حالت پیش‌فرض هر دو خاموش‌اند. این کلید به وب‌سرور عمومی نیاز ندارد.

دفترها مستقل از H.Notes هستند. یادداشت سریع در فایل متنی جدا ذخیره می‌شود.

## نسخهٔ سورس مستقل — 1.0.0-preview.1

رابط فارسی راست‌به‌چپ و آیکن پنجره، فهرست‌ها، وضعیت انجام کار و پیشرفت تسک‌بار با [سورس یکپارچهٔ H Suite در 8ff8218](https://github.com/hamerstandr/H-Suite/tree/8ff8218/apps/ToDoHWork2) هماهنگ شده‌اند. ارجاع‌های پروژهٔ مستقل به کتابخانه‌های خود مخزن، مدل XML و وضعیت قدیمی TrafficWatch عمداً حفظ شده‌اند. نسخهٔ مرکزی از پروتکل Hub جدید H Suite استفاده می‌کند و برای هماهنگی کامل مجموعه توصیه می‌شود.

این برچسب نسخهٔ پیش‌انتشار سورس است، نه نصب‌کنندهٔ امضاشده. [Releases](https://github.com/hamerstandr/ToDoHWork2/releases) و [Packages](https://github.com/hamerstandr/ToDoHWork2/packages) فقط در صورت پایان موفق انتشار حاوی نسخه خواهند بود. فایل‌های تاریخی Telerik در `lib/` به پروژهٔ فعلی وابسته نیستند و همراه خروجی سورس جدید صادر نمی‌شوند؛ مجوز/حقوق بازنشر آن‌ها در این بازبینی تأیید نشده است. هیچ مجوز تازه‌ای اضافه یا فرض نشده است.

```powershell
dotnet build ToDoHWork2/ToDoHWork2.csproj -c Release
dotnet run --project HSuite/Tests -c Release
dotnet exec ToDoHWork2/bin/Release/net10.0-windows/ToDoHWork2.dll --test-layout "$env:TEMP\ToDoHWork2-VisualQA"
```

آزمون سوم چهار اندازهٔ پنجره، افزودن کار و فهرست، پیشرفت و آیکن دیالوگ را با دادهٔ مصنوعی و بدون ذخیره‌سازی شخصی می‌سنجد. آزمون واقعی همین رابط در نسخهٔ یکپارچه ثبت شده است؛ وضعیت ساخت مستقل را از [Actions](https://github.com/hamerstandr/ToDoHWork2/actions) بررسی کنید. [جزئیات تست](ToDoHWork2/VISUAL-QA.md).

## تصاویر محیط نسخهٔ یکپارچهٔ H Suite

رندرهای واقعی کنترل‌های WPF از [نسخهٔ یکپارچهٔ H Suite در کامیت 4e8706fc](https://github.com/hamerstandr/H-Suite/commit/4e8706fc4a4173dac96b1ba68827c1c5a626b4d8) و [آزمون تصویری ایزولهٔ ویندوز](https://github.com/hamerstandr/H-Suite/actions/runs/52500021182)، با دفتر و وظایف مصنوعی. تصاویر از نسخهٔ یکپارچه‌اند، نه پیش‌انتشار مستقل این مخزن. فقط وارونگی افقی خروجی RTL اصلاح شده است.

![نمای بزرگ دفتر کارها](https://raw.githubusercontent.com/hamerstandr/H-Suite/42b7bc0ce5b3c37e6703ba1ebd8966858289d3f7/docs/screenshots/todo-wide.png)

![نمای فشردهٔ دفتر کارها](https://raw.githubusercontent.com/hamerstandr/H-Suite/42b7bc0ce5b3c37e6703ba1ebd8966858289d3f7/docs/screenshots/todo-compact.png)

## برنامه‌های مرتبط با TrafficWatch

| پروژه | اطلاعات قابل نمایش در نسخهٔ سورس |
| --- | --- |
| [TrafficWatch](https://github.com/hamerstandr/TrafficWatch) | دریافت وضعیت محلی و نمایش آن در تنظیمات و راهنمای شناور پنجرهٔ اصلی |
| [Music Player H](https://github.com/hamerstandr/music-player-H) | درصد پیشرفت پخش |
| [DownloadManagerH](https://github.com/hamerstandr/DownloadManagerH) | تعداد کل موارد فهرست دانلود |
| [ToDoHWork2](https://github.com/hamerstandr/ToDoHWork2) | تعداد دفترهای باز |

در نسخهٔ جدید TrafficWatch از تنظیمات، زبانهٔ **Dashboard Server**، گزینهٔ **Local companion status** را فعال کنید. برنامه‌های موردنظر را با همان حساب ویندوز اجرا کنید. پس از چند ثانیه، وضعیت زیر همان گزینه دیده می‌شود. آخرین نمونه پس از ۱۶ ثانیه بدون دریافت داده کنار گذاشته می‌شود. برای قطع ارتباط، تیک را بردارید.

اشتراک وضعیت پیش‌فرض خاموش است. این مسیر فقط شناسهٔ برنامه و یک عدد را از راه Named Pipe محلی می‌فرستد. عنوان آهنگ، مسیر فایل، لینک دانلود و متن کارها ارسال نمی‌شوند. وب‌سرور و پورت ۹۰۹۰ برای این قابلیت لازم نیستند. فرایندهای دیگر با همان حساب ویندوز می‌توانند وضعیت شبیه‌سازی‌شده ارسال کنند. این فهرست بر اساس پیاده‌سازی سورس است و آزمون یکپارچهٔ ویندوز هنوز انجام نشده است.

## اجرای پروژه

1. روی ویندوز، [ToDoHWork2.sln](ToDoHWork2.sln) را در Visual Studio با بستهٔ توسعهٔ دسکتاپ ‎.NET باز کنید.
2. پروژه [ToDoHWork2](ToDoHWork2/ToDoHWork2.csproj) را به‌عنوان Startup Project انتخاب کنید. هدف پروژه `net10.0-windows` است؛ محیط ساخت باید بتواند برای ‎.NET 10 برنامهٔ WPF بسازد.
3. پروژه را Build کنید و با F5 اجرا کنید. برای نتایج این نسخه، خروجی Actions و جزئیات تست بصری را بررسی کنید.

[MainWindow](ToDoHWork2/MainWindow.xaml.cs) مدیریت دفترها، [Page](ToDoHWork2/Page.xaml.cs) مدیریت کارهای هر دفتر و [Database](ToDoHWork2/Database.cs) ذخیره‌سازی محلی را انجام می‌دهد.

## نگهداری داده‌ها

[کد ذخیره‌سازی](ToDoHWork2/Database.cs) فایل `Data.xml` را در پوشه‌ای به نام اسمبلی برنامه زیر `%APPDATA%` قرار می‌دهد. در ساخت پیش‌فرض، مسیر را با وارد کردن `%APPDATA%\ToDoHWork2` در نوار آدرس Explorer باز کنید.

برای پشتیبان‌گیری، برنامه را ببندید و فایل را در پوشه‌ای دیگر کپی کنید. برای بررسی ذخیره‌سازی، در دو دفتر، دو کار متفاوت ثبت کنید و پس از باز کردن دوبارهٔ برنامه محتوای هر دفتر را بررسی کنید.

## راهنمای قدیمی توسعهٔ داشبورد TrafficWatch

این بخش مربوط به طرح HTTP است. برای اتصال فعلی، راهنمای بالای صفحه را دنبال کنید.

[کد مربوط به داشبورد](ToDoHWork2/Services/Dashboard/)

بخش زیر راهنمای موجود برای توسعه و یکپارچه‌سازی با TrafficWatch است. برای استفادهٔ مستقل از فهرست کارها لازم نیست مراحل یکپارچه‌سازی را طی کنید.


## فهرست مطالب
1. [معرفی سیستم افزونه‌ها](#معرفی-سیستم-افزونه‌ها)
2. [معماری سیستم](#معماری-سیستم)
3. [راه‌اندازی اولیه](#راه‌اندازی-اولیه)
4. [ایجاد افزونه جدید](#ایجاد-افزونه-جدید)
5. [یکپارچه‌سازی با DownloadMenger2](#یکپارچه‌سازی-با-downloadmenger2)
6. [تنظیمات و پیکربندی](#تنظیمات-و-پیکربندی)
7. [نمونه کدها](#نمونه-کدها)

---

## معرفی سیستم افزونه‌ها

سیستم داشبورد TrafficWatch یک سیستم قابل گسترش است که امکان اضافه کردن ماژول‌های مختلف را فراهم می‌کند. هر افزونه می‌تواند:

- اطلاعات خاصی را نمایش دهد (دانلود، موسیقی، مانیتورینگ سیستم و...)
- تنظیمات مخصوص به خود داشته باشد
- به صورت مستقل فعال یا غیرفعال شود
- با برنامه‌های خارجی ارتباط برقرار کند

### ویژگی‌های کلیدی

1. **نصب آسان**: افزونه‌ها به صورت خودکار شناسایی می‌شوند
2. **قابل پیکربندی**: هر افزونه تنظیمات مخصوص به خود را دارد
3. **ترتیب نمایش**: کاربر می‌تواند ترتیب نمایش افزونه‌ها را تغییر دهد
4. **ارتباط API**: امکان ارتباط با برنامه‌های خارجی از طریق HTTP API

---

## معماری سیستم

```
┌─────────────────────────────────────────────────────────┐
│                   TrafficWatch Dashboard                │
├─────────────────────────────────────────────────────────┤
│  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐     │
│  │   Addon 1   │  │   Addon 2   │  │   Addon 3   │     │
│  │  (Download) │  │   (Music)   │  │  (System)   │     │
│  └─────────────┘  └─────────────┘  └─────────────┘     │
├─────────────────────────────────────────────────────────┤
│              DashboardAddonService                      │
│         (مدیریت افزونه‌ها و تنظیمات)                     │
├─────────────────────────────────────────────────────────┤
│              External APIs (Optional)                   │
│    DownloadMenger2 :9090 | MusicPlayer :9091 | ...      │
└─────────────────────────────────────────────────────────┘
```

### ساختار فایل‌ها

```
ToDoHWork2/
├── Models/
│   └── Dashboard/
│       ├── AddonInfo.cs              # مدل‌های پایه افزونه
│       └── [AddonName]AddonInfo.cs   # مدل‌های اختصاصی
├── Services/
│   └── Dashboard/
│       ├── DashboardAddonService.cs  # سرویس مدیریت افزونه‌ها
│       └── [AddonName]Service.cs     # سرویس‌های اختصاصی
└── View/
    └── Dashboard/
        └── [AddonName]Tab.xaml       # UI هر افزونه
```

---

## راه‌اندازی اولیه

### 1. افزودن به App.xaml.cs

در فایل `App.xaml.cs`، سرویس داشبورد را در روش `OnStartup` راه‌اندازی کنید:

```csharp
protected override void OnStartup(StartupEventArgs e)
{
    base.OnStartup(e);
    
    // راه‌اندازی سرویس داشبورد
    DashboardAddonService.Instance.Initialize();
}
```

### 2. بررسی وضعیت نصب

برنامه باید به صورت دوره‌ای وضعیت نصب بودن برنامه‌های خارجی را بررسی کند:

```csharp
// در MainWindow یا هر جای دیگر
await DashboardAddonService.Instance.ScanAllAddonsAsync();
```

---

## ایجاد افزونه جدید

### مرحله 1: ایجاد مدل اطلاعات

یک کلاس جدید در پوشه `Models/Dashboard` ایجاد کنید:

```csharp
using System.Collections.Generic;
using ToDoHWork2.Models.Dashboard;

namespace ToDoHWork2.Models.Dashboard
{
    public class MyNewAddonInfo : AddonInfo
    {
        public MyNewAddonInfo()
        {
            Id = "my-new-addon";
            Name = "My New Addon";
            Description = "Description of my new addon";
            Version = "1.0.0";
            Author = "Your Name";
            ApiPort = 9092; // پورت API
            DisplayOrder = 4; // ترتیب نمایش
            
            Settings = new Dictionary<string, object>
            {
                { "Setting1", true },
                { "Setting2", 100 },
                { "Setting3", "value" }
            };
        }
    }
}
```

### مرحله 2: ایجاد سرویس اختصاصی

یک سرویس برای مدیریت منطق افزونه ایجاد کنید:

```csharp
using System;
using System.Threading.Tasks;
using ToDoHWork2.Services.Dashboard;

namespace ToDoHWork2.Services.Dashboard
{
    public class MyNewAddonService
    {
        private readonly string _apiEndpoint;
        
        public MyNewAddonService()
        {
            var addon = DashboardAddonService.Instance.GetAddonById("my-new-addon");
            _apiEndpoint = DashboardAddonService.Instance.GetAddonApiEndpoint("my-new-addon");
        }
        
        public async Task<object> GetDataAsync()
        {
            // دریافت داده از API یا منابع دیگر
            // ...
            return null;
        }
    }
}
```

### مرحله 3: ایجاد UI

یک UserControl یا Tab برای نمایش افزونه ایجاد کنید:

```xml
<!-- View/Dashboard/MyNewAddonTab.xaml -->
<UserControl x:Class="ToDoHWork2.View.Dashboard.MyNewAddonTab"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
    <Grid>
        <!-- UI elements here -->
    </Grid>
</UserControl>
```

### مرحله 4: ثبت افزونه

در روش `RegisterDefaultAddons` از کلاس `DashboardAddonService`:

```csharp
private void RegisterDefaultAddons()
{
    // ... افزونه‌های موجود ...
    
    if (!_addons.Any(a => a.Id == "my-new-addon"))
    {
        _addons.Add(new MyNewAddonInfo());
    }
}
```

---

## یکپارچه‌سازی با DownloadMenger2

### پیش‌نیازها

- نصب بودن DownloadMenger2 نسخه 2.0 یا بالاتر
- فعال بودن API در تنظیمات DownloadMenger2
- پورت پیش‌فرض: 9090

### مراحل اتصال

#### 1. بررسی نصب بودن

سیستم به صورت خودکار مسیرهای نصب معمول را بررسی می‌کند:

```csharp
bool isInstalled = DownloadManagerService.IsDownloadMengerInstalled();
// یا
var addon = DashboardAddonService.Instance.GetAddonById("download-manager");
bool isInstalled = addon.IsInstalled;
```

#### 2. دریافت وضعیت دانلود منیجر

```csharp
var dmService = new DownloadManagerService();
dmService.IsEnabled = true;
dmService.SetApiEndpoint("http://127.0.0.1:9090");

var status = await dmService.GetStatusAsync();

if (status.IsRunning)
{
    Console.WriteLine($"Active Downloads: {status.ActiveDownloads}");
    Console.WriteLine($"Total Speed: {status.TotalDownloadSpeed} bytes/s");
}
```

#### 3. دریافت لیست دانلودها

```csharp
var downloads = await dmService.GetActiveDownloadsAsync();

foreach (var download in downloads)
{
    Console.WriteLine($"{download.FileName}: {download.Progress}%");
}
```

### تنظیمات DownloadMenger2

در برنامه DownloadMenger2، تنظیمات زیر باید فعال باشند:

1. **Enable TrafficWatch Integration**: `true`
2. **API Port**: `9090` (یا پورت دلخواه)
3. **Allow Local Connections**: `true`

---

## تنظیمات و پیکربندی

### تنظیمات عمومی داشبورد

| نام تنظیم | نوع | پیش‌فرض | توضیحات |
|-----------|-----|---------|----------|
| IsEnabled | bool | true | فعال/غیرفعال کردن کل سیستم داشبورد |
| RefreshInterval | int | 5 | فاصله بروزرسانی (ثانیه) |

### تنظیمات هر افزونه

هر افزونه می‌تواند تنظیمات مخصوص به خود را داشته باشد:

```csharp
var addon = DashboardAddonService.Instance.GetAddonById("download-manager");

// خواندن تنظیم
bool showSpeed = (bool)addon.Settings["ShowSpeed"];

// تغییر تنظیم
addon.Settings["ShowSpeed"] = false;
DashboardAddonService.Instance.UpdateAddonSettings("download-manager", addon.Settings);
```

### تغییر ترتیب نمایش

```csharp
// قرار دادن دانلود منیجر در اولویت اول
DashboardAddonService.Instance.SetAddonDisplayOrder("download-manager", 1);

// قرار دادن مانیتور سیستم در اولویت دوم
DashboardAddonService.Instance.SetAddonDisplayOrder("system-monitor", 2);
```

### فعال/غیرفعال کردن افزونه

```csharp
// غیرفعال کردن افزونه موسیقی
DashboardAddonService.Instance.SetAddonEnabled("music-player", false);

// فعال کردن مجدد
DashboardAddonService.Instance.SetAddonEnabled("music-player", true);
```

---

## نمونه کدها

### نمونه کامل: نمایش اطلاعات دانلود منیجر در داشبورد

```csharp
using System;
using System.Threading.Tasks;
using System.Windows;
using ToDoHWork2.Services.Dashboard;
using ToDoHWork2.Models.Dashboard;

namespace ToDoHWork2.ViewModel
{
    public class DownloadManagerViewModel
    {
        private readonly DownloadManagerService _dmService;
        private System.Timers.Timer _refreshTimer;
        
        public DownloadManagerViewModel()
        {
            _dmService = new DownloadManagerService();
            
            // بررسی نصب بودن
            var addon = DashboardAddonService.Instance.GetAddonById("download-manager");
            if (addon.IsInstalled && addon.IsEnabled)
            {
                Initialize();
            }
            
            // گوش دادن به تغییرات وضعیت افزونه
            DashboardAddonService.Instance.OnAddonStateChanged += OnAddonStateChanged;
        }
        
        private void OnAddonStateChanged(object sender, AddonStateChangedEventArgs e)
        {
            if (e.Addon.Id == "download-manager")
            {
                if (e.Addon.IsEnabled && e.Addon.IsInstalled)
                {
                    Initialize();
                }
                else
                {
                    Stop();
                }
            }
        }
        
        private void Initialize()
        {
            _dmService.IsEnabled = true;
            _dmService.SetApiEndpoint(DashboardAddonService.Instance.GetAddonApiEndpoint("download-manager"));
            
            _refreshTimer = new System.Timers.Timer(5000); // 5 seconds
            _refreshTimer.Elapsed += async (s, e) => await RefreshDataAsync();
            _refreshTimer.Start();
            
            // اولین بروزرسانی
            _ = RefreshDataAsync();
        }
        
        private async Task RefreshDataAsync()
        {
            try
            {
                var status = await _dmService.GetStatusAsync();
                
                if (status.IsRunning)
                {
                    // بروزرسانی UI
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        ActiveDownloads = status.ActiveDownloads;
                        TotalSpeed = status.TotalDownloadSpeed;
                    });
                    
                    var downloads = await _dmService.GetActiveDownloadsAsync();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error refreshing download data: {ex.Message}");
            }
        }
        
        private void Stop()
        {
            _refreshTimer?.Stop();
            _refreshTimer?.Dispose();
        }
        
        public int ActiveDownloads { get; private set; }
        public double TotalSpeed { get; private set; }
    }
}
```

---

## عیب‌یابی

### مشکل: افزونه نمایش داده نمی‌شود

**راه حل:**
1. بررسی کنید افزونه در `RegisterDefaultAddons` ثبت شده باشد
2. بررسی کنید `IsEnabled` و `IsInstalled` هر دو `true` باشند
3. لاگ‌ها را بررسی کنید

### مشکل: ارتباط با DownloadMenger2 برقرار نمی‌شود

**راه حل:**
1. بررسی کنید DownloadMenger2 در حال اجرا باشد
2. بررسی کنید پورت 9090 آزاد باشد
3. API را مستقیماً تست کنید: `curl http://127.0.0.1:9090/api/status`
4. تنظیمات DownloadMenger2 را بررسی کنید

---

## بهترین روش‌ها

1. **Thread Safety**: همیشه بروزرسانی UI را در thread اصلی انجام دهید
2. **Error Handling**: تمام خطاها را مدیریت کنید تا برنامه کرش نکند
3. **Performance**: از Timer با فاصله مناسب استفاده کنید (نه خیلی کوتاه)
4. **Memory Management**: رویدادها را هنگام حذف اشتراک لغو کنید
5. **User Experience**: وضعیت نصب/اجرا را به کاربر نمایش دهید

---

## سوالات متداول

**سوال:** آیا می‌توانم افزونه‌های شخص ثالث اضافه کنم؟  
**جواب:** بله، با پیروی از ساختار `AddonInfo` می‌توانید افزونه‌های جدید ایجاد کنید.

**سوال:** چگونه می‌توانم پورت API را تغییر دهم؟  
**جواب:** در تنظیمات هر افزونه، مقدار `ApiPort` را تغییر دهید.

**سوال:** آیا افزونه‌ها می‌توانند به اینترنت متصل شوند؟  
**جواب:** بله، اما توصیه می‌شود فقط از localhost استفاده کنید.

---

**نسخه سند:** 1.0  
**تاریخ انتشار:** 2024  
**تهیه شده برای:** TrafficWatch Development Team
