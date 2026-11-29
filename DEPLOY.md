# نشر الموقع على MonsterASP.NET من GitHub

المشروع ASP.NET Core MVC + SQL Server، وMonsterASP.NET بيدعم .NET 10 وMSSQL مجانًا، فالنشر هنا أسهل من Docker: بنرفع الكود من GitHub والموقع هيبنيه على السيرفر.

## 1) اعمل Website وDatabase على نفس الخطة

1. سجّل دخول https://admin.monsterasp.net.
2. **Websites** → أنشئ Website جديد واختار subdomain مجاني (هيطلع بصيغة `xxx.runasp.net` أو `xxx.tryasp.net`).
3. **Databases** → أنشئ قاعدة **MSSQL** جديدة. لو الموقع Free، القاعدة لازم تكون Free كمان (والعكس)، لأنهم بيشتغلوا في بيئتين منفصلتين.
4. افتح القاعدة → **Users** → أنشئ مستخدم وكلمة سر → اضغط **Connection string** جنبه وانسخ قيمة **Local access** (اللي الموقع مستضاف عندهم يستخدم الـ local مش الـ remote).

## 2) الـ Connection String

الكونيكشن الحالي موجود في `appsettings.json`:

```json
"DefaultConnection": "Server=db83782.databaseasp.net; Database=db83782; User Id=db83782; Password=oH_3=2XaxP+8; Encrypt=False; MultipleActiveResultSets=True;"
```

**تنبيه أمني:** الباسورد ظاهر في الملف والمستودع عام. يفضّل بعد النشر تنقله لمتغير بيئة (أو تبدّل الباسورد) عشان ما يفضلش متاح للكل.

لو عايز الباسورد ما يروحش GitHub، اعمل override في الـ Control Panel:
1. افتح الموقع من **Websites** → **Scripting** → **Environment variables**.
2. أضف `ConnectionStrings__DefaultConnection` بالقيمة الكاملة (من الخطوة 1).
3. أضف كمان لو مش موجود: `ASPNETCORE_ENVIRONMENT` = `Production`.
4. اضغط **Restart application**.

الـ environment variable بيتمكن على قيمة `appsettings.json`.

## 3) اربط GitHub وانشر

1.ادفع التعديلات على GitHub:

```bash
git add .
git commit -m "Prepare app for MonsterASP.NET deployment"
git push origin master
```

2. في الـ Control Panel: افتح الموقع → **Git deploy**.
3. **GitHub repository URL**: `https://github.com/keroaziz12/Subscription-amp-Bill-Radar.git`
   (المستودع public فمش محتاج token؛ لو عملته private هتحتاج Personal access token).
4. **Branch**: `master`.
5. **Deployment type**: اختار **Build .NET app** عشان السيرفر يعمل `dotnet publish` بنفسه.
6. اضغط **Enable Git deploy** (ده مش هيغيّر الموقع الحي).
7. اضغط **Pull latest** وبعدين **Build & publish**. شوف نتيجة البناء من **Recent builds** لو حصل خطأ.

## 4) فعّل HTTPS وافتتح اللينك

1. **Domains & HTTPS** → فعّل Let's Encrypt للموقع (Usually one click, auto-renew).
2. افتح الرابط اللي ظهر في الـ Control Panel، وجرّب تضيف اشتراك وتفعّل/تلغي/تحذف.

الـ migrations بتتنفذ تلقائيًا عند أول بدء للتطبيق، فالجدول هيتم إنشاءه من غير ما تشغّل أي أمر يدوي.

## ملاحظات

- الخطة المجانية النشر فيها **يدوي**: كل مرة تpush على GitHub تضغط `Pull latest` ثم `Build & publish`. الـ auto deploy بالـ webhook ميزة Premium.
- لو عندك بيانات في SQL Server المحلي وعايز تنقلها، MonsterASP عنده دليل **Export a local database to a .bak file** و**Import a .sql script** في قسم Databases.
- الموقع **بدون تسجيل دخول**؛ أي حد يعرف اللينك يقدر يضيف/يحذف. لو هتشاركه مع ناس كتير، نضيف authentication قبل النشر العام.
- للتشغيل محليًا بعد التعديل: الـ `appsettings.Development.json` فيه الـ connection string المحلي القديم (`.\SQL2025`)، فـ `dotnet run` هيشتغل زي ما كان.
