# Source Context Knowledge — Architecture

> **Single Source of Truth** برای همه‌ی چت‌های این پروژه.
> نسخه: 0.1 — وضعیت: Foundation (هنوز هیچ فیچری پیاده نشده)
> بعد از هر فیچر، بلوک `[UPDATE]` را به بخش ۹ (Changelog) اضافه کن.

---

## ۱. هدف پروژه
یک پیاده‌سازی مرجع از **Clean Architecture + DDD + CQRS** روی .NET، با **.NET Aspire** برای Orchestration و Observability، به‌عنوان ریپوی تخصصی در GitHub (`KTajerbashi/Architecture`).

## ۲. ساختار ثابت Solution (تغییر ممنوع بدون تأیید)

```
Architecture/                         (root)
├── Architecture.slnx
└── Src/
    ├── 1.Domain/
    │   └── Architecture.Domain/
    ├── 2.Application/
    │   └── Architecture.Application/
    ├── 3.Infrastructure/
    │   └── Architecture.Infrastructure/
    ├── 4.EndPoints/
    │   ├── Architecture.WebApi/
    │   └── Architecture.WebApp/
    ├── 5.Host/
    │   ├── Architecture.AppHost/
    │   └── Architecture.ServiceDefaults/
    └── SharedKernel/
        └── Architecture.SharedKernel/
```

مسیر لوکال: `C:\Users\Tajer\Desktop\GitHub\Repo_KTajerbashi\Architecture\`

## ۳. نقش هر پروژه و «چرا»

| پروژه | مسئولیت | چرا اینجا؟ |
|---|---|---|
| **SharedKernel** | بلوک‌های پایه‌ی بدون وابستگی: `Entity`, `AggregateRoot`, `ValueObject`, `IDomainEvent`, `Result/Error`, `Guard`, انتزاع‌هایی مثل `IClock` | چیزهایی که همه‌ی لایه‌ها لازم دارند ولی نباید به لایه‌ای خاص گره بخورند. باید **کوچک و پایدار** بماند، وگرنه تبدیل به «Common» آشغال‌دانی می‌شود |
| **Domain** | مدل دامنه: Aggregate، Entity، ValueObject، Domain Event، Domain Service، Repository **Interface** (فقط قرارداد)، Specification | قلب سیستم؛ بدون وابستگی به EF/ASP.NET تا تست‌پذیر و عمرش طولانی باشد |
| **Application** | Use Caseها: Command/Query/Handler، Validation، Pipeline Behaviors، DTO، قراردادهای Port (مثل `IUnitOfWork`, `IEmailSender`) | هماهنگ‌کننده‌ی جریان کار؛ منطق دامنه را صدا می‌زند، خودش منطق دامنه ندارد |
| **Infrastructure** | پیاده‌سازی Portها: EF Core، Repository ها، Outbox، Identity، Cache، Messaging، سرویس‌های خارجی | جزئیات فنی قابل‌تعویض؛ هرچه به تکنولوژی گره دارد اینجاست |
| **WebApi** | HTTP Endpoint، Auth، Versioning، ProblemDetails، **Composition Root** | لایه‌ی نازک تحویل؛ فقط ترجمه‌ی HTTP ↔ Use Case |
| **WebApp** | کلاینت وب (UI) که WebApi را مصرف می‌کند | جدا از API تا UI مستقل تکامل پیدا کند |
| **ServiceDefaults** | تنظیمات مشترک Aspire: OpenTelemetry، Health Checks، Resilience، Service Discovery | یک‌بار تعریف، استفاده در همه‌ی سرویس‌ها |
| **AppHost** | Orchestration محلی (DB، Cache، WebApi، WebApp) | اجرای کل سیستم با یک دستور و Dashboard برای Trace/Log |

## ۴. قانون وابستگی (Dependency Rule)

```
SharedKernel   ← (هیچ پروژه‌ای)
Domain         → SharedKernel
Application    → Domain, SharedKernel
Infrastructure → Application, Domain, SharedKernel
WebApi         → Application, Infrastructure*, ServiceDefaults, SharedKernel
WebApp         → (فقط از طریق HTTP به WebApi؛ ارجاع مستقیم به Domain/Infrastructure ممنوع)
AppHost        → WebApi, WebApp (ارجاع Orchestration)
ServiceDefaults→ (فقط پکیج‌های Aspire/OpenTelemetry)
```
\* WebApi فقط برای **ثبت DI در Composition Root** به Infrastructure ارجاع دارد؛ کد Endpoint نباید مستقیم از Infrastructure چیزی استفاده کند.

**چرا؟** تا تغییرات تکنولوژی (مثلاً عوض کردن DB) هرگز به Domain/Application سرایت نکند. این قانون با **Architecture Test** اجباری می‌شود.

## ۵. Conventionها (تا اطلاع ثانوی)

- **Language/Framework**: C# با Nullable فعال، `ImplicitUsings` فعال، `TreatWarningsAsErrors`.
- **Namespace** = مسیر پوشه، مثلاً `Architecture.Domain.<Context>.<Aggregate>`.
- **سازماندهی داخل هر لایه**: بر اساس **Feature/Bounded Context** (مثلاً `Orders/`)، نه بر اساس نوع فنی (`Entities/`, `Services/`).
- **Domain**
  - Aggregate با Constructor خصوصی + Factory Method (`Create`) و Invariant داخلی.
  - Setter خصوصی؛ تغییر حالت فقط با متد رفتاری.
  - ValueObject ها `immutable` (ترجیحاً `record`/کلاس با Equality ساختاری).
  - Aggregateها فقط با **Id** به هم ارجاع می‌دهند.
  - Domain Event ها در Aggregate جمع می‌شوند و بعد از Commit منتشر می‌شوند.
- **Application**
  - CQRS: `Command` (تغییر حالت) و `Query` (فقط خواندن) جدا.
  - هر Handler یک Use Case. Pipeline Behaviors: Logging → Validation → Transaction.
  - خطاهای قابل‌انتظار با `Result<T>` برمی‌گردند، **Exception فقط برای شرایط استثنایی**.
- **Infrastructure**
  - Repository فقط برای Aggregate Root؛ Queryهای خواندنی می‌توانند مستقیم Projection بزنند (Read Model).
  - Configuration های EF با `IEntityTypeConfiguration<T>` جدا.
- **WebApi**
  - خطاها → `ProblemDetails`. Endpointها نازک: Map → Send → Map.
  - Versioning از اول.
- **Git**: Conventional Commits (`feat:`, `fix:`, `refactor:`, `docs:`, `test:`, `chore:`)، هر فیچر یک Branch (`feature/<name>`).

## ۶. تصمیم‌های معماری (ADR خلاصه)

| # | تصمیم | چرا | جایگزین رد شده |
|---|---|---|---|
| ADR-001 | Clean Architecture + DDD + CQRS | جداسازی دامنه از فناوری، تست‌پذیری | N-Tier ساده: وابستگی به DB در همه جا |
| ADR-002 | .NET Aspire برای Host و Observability | تجربه‌ی توسعه‌ی یکپارچه و Telemetry آماده | docker-compose دستی |
| ADR-003 | ساختار پوشه‌ی شماره‌دار (1.Domain ...) | نمایش ترتیب لایه‌ها در IDE | — |
| ADR-004 | فایل Solution با فرمت `.slnx` | فرمت جدید و خواناتر XML | `.sln` قدیمی |
| ADR-005 | Dispatcher/Mediator: **هنوز تصمیم نگرفته** — در فیچر Application تصمیم گرفته می‌شود (پیاده‌سازی سبک خودمان یا Source-Generator-based در برابر MediatR با توجه به مجوز تجاری نسخه‌های جدید) | وابستگی به Library تجاری باید آگاهانه باشد | — |

## ۷. نقشه‌ی راه (Roadmap) — هر ردیف یک چت

| گام | فیچر / موضوع | خروجی اصلی | چرا در این ترتیب |
|---|---|---|---|
| 0 | **Repo Foundation** | `.gitignore`, `.editorconfig`, `Directory.Build.props`, `Directory.Packages.props` (Central Package Management), `global.json`, README, LICENSE, GitHub Actions (build+test) | استاندارد یکسان از روز اول؛ تغییر بعدی گران است |
| 1 | **SharedKernel** | `Entity<TId>`, `AggregateRoot`, `ValueObject`, `IDomainEvent`, `Result/Error`, `Guard`, `IClock` | همه‌ی لایه‌ها روی آن بنا می‌شوند |
| 2 | **Domain Skeleton + Architecture Tests** | پروژه‌ی تست، NetArchTest/ArchUnitNET، قوانین وابستگی | قبل از نوشتن کد، قانون را اجباری کن |
| 3 | **Application Core (CQRS)** | Command/Query abstractions، Dispatcher، Behaviors (Logging, Validation, Transaction)، `IUnitOfWork` | زیرساخت Use Case قبل از اولین فیچر واقعی |
| 4 | **Infrastructure Persistence** | EF Core DbContext، Configurations، Repository پایه، UoW، Interceptor برای Audit و انتشار Domain Event، Migration | اتصال Domain به DB بدون آلوده کردن Domain |
| 5 | **WebApi Foundation** | Composition Root، Endpoint conventions، ProblemDetails، Versioning، Swagger/OpenAPI | سطح تحویل HTTP |
| 6 | **ServiceDefaults + AppHost** | OpenTelemetry، HealthChecks، Resilience، اجرای DB و API با Aspire | Observability قبل از پیچیده شدن سیستم |
| 7 | **اولین فیچر کامل (Vertical Slice نمونه)** | یک Bounded Context ساده، از Domain تا Endpoint، با تست | اثبات اینکه کل معماری یکپارچه کار می‌کند؛ الگو برای بقیه |
| 8 | **Identity & Authorization** | Authentication، Policy-based Authorization، Current User abstraction | امنیت قبل از رشد فیچرها |
| 9 | **Outbox + Integration Events** | Outbox Pattern، Background Worker | سازگاری رویداد و DB (Reliable Messaging) |
| 10 | **Caching و Performance** | Read Model/Cache، Pagination، Specification | بعد از درستی، بهینه‌سازی |
| 11 | **WebApp** | UI و مصرف API | بعد از پایدار شدن Contract ها |
| 12 | **Docs & Release** | README نهایی، دیاگرام C4، ADRها، CI/CD، Badge ها | آماده‌سازی نمایش در GitHub |

> ترتیب می‌تواند بر اساس نیاز عوض شود ولی گام‌های ۰ تا ۶ پیش‌نیاز همه‌ی فیچرها هستند.

## ۸. قالب Feature Brief (در شروع هر چت پر شود)

```
Feature: <نام>
Bounded Context: <نام>
هدف کسب‌وکار: <یک جمله>
Aggregate ها و Invariantها:
Use Cases (Commands/Queries):
Domain Events:
Endpoints:
وابستگی به فیچرهای قبلی:
خارج از محدوده (Out of scope):
```

## ۹. Changelog / وضعیت فیچرها

| گام | فیچر | وضعیت | تاریخ |
|---|---|---|---|
| 0 | Repo Foundation | ⬜ شروع نشده | |
| 1 | SharedKernel | ⬜ شروع نشده | |
| 2 | Domain Skeleton + Arch Tests | ⬜ شروع نشده | |
| 3 | Application Core | ⬜ شروع نشده | |
| 4 | Infrastructure Persistence | ⬜ شروع نشده | |
| 5 | WebApi Foundation | ⬜ شروع نشده | |
| 6 | ServiceDefaults + AppHost | ⬜ شروع نشده | |
| 7 | First Vertical Slice | ⬜ شروع نشده | |

### بلوک‌های `[UPDATE]` (به ترتیب زمانی اضافه کن)

<!-- هر خروجی «Knowledge Update Block» چت‌ها را از اینجا به پایین پیست کن -->
## [UPDATE] Feature: Repo Foundation (گام ۰) — 2026-11-26
### Bounded Context / Module
ندارد (زیرساخت ریپو)
### Aggregates & Entities & ValueObjects
ندارد
### Use Cases
ندارد
### Domain Events / Integration Events
ندارد
### Endpoints
ندارد
### تصمیم‌های معماری جدید
- ADR-006: Central Package Management با `Directory.Packages.props` — چرا: نسخه‌ی یکتا برای هر پکیج؛ جایگزین رد شده: نسخه در هر `.csproj`
- ADR-007: Build Conventions مرکزی در `Directory.Build.props` (Nullable, ImplicitUsings, TreatWarningsAsErrors, net10.0*) — چرا: جلوگیری از drift؛ جایگزین: تنظیم در هر `.csproj`
- ADR-008: LICENSE = MIT؛ CI فقط روی ubuntu-latest؛ branch اصلی `main` (محافظت‌شده)؛ line ending = LF — چرا: سادگی و یکسانی Windows/CI؛ جایگزین: Apache-2.0، CI چندسکویی
- ADR-009: قفل SDK با `global.json` (`rollForward: latestFeature`)
(*نسخه‌ی SDK/TFM باید با `dotnet --version` ماشین مالک تأیید شود)
### Packageهای جدید اضافه‌شده
هیچ (فقط ساختار CPM)
### قراردادها/Convention های جدید
- File-scoped namespace اجباری (error)
- فیلد private: `_camelCase`؛ Interface: پیشوند `I`
- `TargetFramework` و `Version` پکیج‌ها فقط در `Directory.*.props`، نه در `.csproj`
- هر PR باید چک CI را بگذراند
- `end_of_line = lf` و `.gitattributes` با `eol=lf`
### Technical Debt / کارهای باز
- تأیید نسخه‌ی واقعی SDK و TFM
- انتقال `Version` پکیج‌های Aspire/Web از `.csproj` به `Directory.Packages.props`
- `InvariantGlobalization=true` ممکن است برای نیازهای Localization فارسی بازنگری شود
- Step تست در CI تا گام ۲ (پروژه‌ی تست)
- فعال‌سازی Branch Protection به‌صورت دستی
---

## [UPDATE] Feature: SharedKernel — 2026-11-26
### Bounded Context / Module
SharedKernel (Cross-cutting). Namespaceها: Architecture.SharedKernel.{Primitives, Results, Guards, Time}
### Aggregates & Entities & ValueObjects (نام + مسیر)
- Primitives/Entity<TId> — Equality بر اساس نوع + Id، سازنده‌ی protected خالی برای ORM
- Primitives/IAggregateRoot, AggregateRoot<TId> — جمع‌آوری Domain Event با RaiseDomainEvent
- Primitives/ValueObject — Equality از طریق GetEqualityComponents
- Primitives/IDomainEvent, DomainEvent (abstract record، پارامتر OccurredOn)
### Use Cases (Commands / Queries)
ندارد
### Domain Events / Integration Events
قرارداد پایه: IDomainEvent (EventId, OccurredOn)
### Endpoints
ندارد
### تصمیم‌های معماری جدید
- ADR-006: Result/Error سبک خودمان (ErrorType برای مپ به ProblemDetails) — چرا: بدون وابستگی خارجی — رد شده: ErrorOr, FluentResults
- ADR-007: IClock خودمان به‌جای TimeProvider — چرا: هم‌راستا با Knowledge — رد شده: TimeProvider (قابل بازنگری)
- ADR-008: Guard فقط برای خطای برنامه‌نویس (Exception)؛ خطای کسب‌وکار → Result — رد شده: Guard کامل مثل Ardalis
- ADR-009: فولدر Primitives به‌جای Domain در SharedKernel برای جلوگیری از تداخل namespace
### Packageهای جدید اضافه‌شده
هیچ
### قراردادها/Convention های جدید
- Repository فقط با `where T : IAggregateRoot`
- Domain Event ها از record مشتق از DomainEvent ساخته می‌شوند و زمان از IClock تزریق می‌شود
- Aggregate ها فقط با RaiseDomainEvent رویداد ثبت می‌کنند؛ Interceptor در Infrastructure با IAggregateRoot آن‌ها را جمع و پاک می‌کند
- سازنده‌ی خالی protected فقط برای ORM است
### Technical Debt / کارهای باز
- Unit Test برای SharedKernel (گام ۲)
- انتقال Nullable/ImplicitUsings/TreatWarningsAsErrors از csproj به Directory.Build.props (گام ۰)
- پیاده‌سازی SystemClock در Infrastructure (گام ۴)
- تصمیم نهایی IClock در برابر TimeProvider

## ۱۰. وضعیت فعلی کد
- فایل Solution و ۸ پروژه ساخته شده‌اند (ساختار بخش ۲).
- هیچ کد فیچری هنوز نوشته نشده؛ ارجاع‌های بین پروژه‌ای باید طبق بخش ۴ بررسی/تنظیم شود (در گام ۰ و ۲).
