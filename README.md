<div dir="rtl">

# חנות תכשיטים – Web API

פרויקט Web API שנכתב ב-**ASP.NET Core (.NET 9)** עבור חנות תכשיטים: משתמשים, מוצרים, קטגוריות, הזמנות ופריטי הזמנה.
הפרויקט חושף API בסגנון **REST**, ומגיש גם צד לקוח סטטי (HTML/JS) מתוך התיקייה `wwwroot`.

## טכנולוגיות

| נושא | טכנולוגיה |
|---|---|
| שפה ו-Framework | C#, ASP.NET Core 9 |
| מסד נתונים | SQL Server |
| ORM | Entity Framework Core 9 |
| מיפוי אובייקטים | AutoMapper |
| תיעוד ה-API | OpenAPI (Swagger) |
| לוגים | NLog |
| בדיקת חוזק סיסמה | zxcvbn-core |
| בדיקות | xUnit, Moq, EF InMemory, LocalDB |

## ארכיטקטורה

הפרויקט בנוי בשכבות, וכל שכבה מכירה רק את הממשק (interface) של השכבה שמתחתיה:

```
Controller  →  Service  →  Repository  →  DbContext  →  SQL Server
 (Application)  (לוגיקה עסקית)  (גישה לנתונים)   (Entity Framework)
```

| שכבה | תיקייה | תפקיד |
|---|---|---|
| Application | `WEB-API/` | Controllers שמקבלים בקשות HTTP ומחזירים קוד סטטוס מתאים. כאן נמצאים גם `Program.cs`, ה-Middleware ופרופיל ה-AutoMapper. |
| Services | `Services/` | הלוגיקה העסקית: ולידציות, חישוב סכום הזמנה, בדיקת חוזק סיסמה ומניעת מחיקה של נתונים שנמצאים בשימוש. |
| Repositories | `Repositories/` | הגישה למסד הנתונים דרך Entity Framework, והמיפוי בין Entities ל-DTOs. |
| Entities | `Entities/` | מחלקות שמייצגות את הטבלאות במסד הנתונים (Database First). |
| DTOs | `DTOs/` | האובייקטים שעוברים בין הלקוח לשרת. |

### Dependency Injection
השכבות מתקשרות זו עם זו רק דרך ממשקים, שמוזרקים בבנאי באמצעות Dependency Injection. כל הרישומים נמצאים ב-`WEB-API/Program.cs`.
כך כל שכבה בלתי תלויה במימוש של השכבה שמתחתיה, ואפשר להחליף אותה ב-Mock בבדיקות.

### async / await
כל הקוד, מה-Controller ועד הגישה למסד הנתונים, כתוב באופן אסינכרוני עם `async`/`await`.
בזמן שמחכים למסד הנתונים, ה-Thread משתחרר לטפל בבקשות אחרות. זה משפר את ה-**Scalability** של השרת.

### DTOs ו-records
ה-API לא מחזיר Entities ישירות, אלא DTOs שנכתבו כ-`record`, משתי סיבות:
- **מניעת תלות מעגלית:** ל-Entities יש Navigation Properties, למשל הזמנה ← פריטים ← הזמנה. החזרה ישירה שלהם יוצרת מעגל בזמן הסריאליזציה ל-JSON.
- **הסתרת מאפיינים חסויים:** למשל, הסיסמה של המשתמש אף פעם לא מוחזרת בתשובה.

לחלק מהמשאבים יש DTO נפרד לבקשה ולתשובה, למשל `OrderRequestDto` ו-`OrderResponseDto`. כך הלקוח לא יכול לשלוח שדות שהשרת מחשב בעצמו, כמו סכום ההזמנה או התאריך.

### AutoMapper
המיפוי בין Entities ל-DTOs נעשה באמצעות **AutoMapper**, בשכבת ה-Repository. כל המיפויים מוגדרים במקום אחד: `WEB-API/Mapper.cs`.

## REST API

הנתיבים הם שמות עצם ברבים, והפעולה נקבעת לפי שיטת ה-HTTP (`GET`, `POST`, `PUT`, `DELETE`).

| משאב | נתיב | פעולות |
|---|---|---|
| משתמשים | `api/users` | `GET {id}`, `POST` (הרשמה), `POST login` (התחברות), `PUT {id}` |
| סיסמאות | `api/passwords` | `POST` – בדיקת חוזק סיסמה |
| קטגוריות | `api/categories` | `GET`, `GET {id}`, `POST`, `PUT {id}`, `DELETE {id}` |
| מוצרים | `api/products` | `GET` (עם סינון ועמודים), `GET {id}`, `POST`, `PUT {id}`, `DELETE {id}` |
| הזמנות | `api/orders` | `GET`, `GET {id}`, `POST`, `PUT {id}`, `DELETE {id}` |
| פריטי הזמנה | `api/orders/{orderId}/items` | `GET`, `GET {id}`, `POST`, `PUT {id}`, `DELETE {id}` |

חיפוש מוצרים תומך בפרמטרים: `page`, `pageSize`, `description`, `categoryIds`, `minPrice`, `maxPrice`.

קודי סטטוס:

| קוד | מתי |
|---|---|
| `200` | הבקשה הצליחה והתשובה מכילה גוף |
| `201` | נוצר משאב חדש (עם כותרת `Location`) |
| `204` | עדכון או מחיקה הצליחו |
| `400` | הקלט לא תקין |
| `401` | ההתחברות נכשלה |
| `404` | המשאב לא נמצא |
| `409` | התנגשות, למשל שם משתמש תפוס או מחיקת קטגוריה שיש בה מוצרים |
| `500` | שגיאה לא צפויה בשרת (נתפסת ונרשמת ללוג ע"י ה-Middleware לטיפול בשגיאות) |

השגיאות מוחזרות במבנה אחיד של `ProblemDetails`.

### OpenAPI (Swagger)
בסביבת הפיתוח אפשר לראות את כל ה-endpoints ולנסות אותם בכתובת:
`https://localhost:7246/swagger`

## Middleware

- **טיפול בשגיאות:** כל בקשה לנתיב `/api` עוברת גם דרך `WEB-API/ErrorHandlingMiddleware.cs`. זה ה-Middleware הראשון ב-pipeline של `/api`, ולכן הוא תופס שגיאות מכל השלבים שאחריו, כולל ה-Middleware של Rating.
הוא עוטף את המשך הטיפול בבקשה ב-`try/catch`. כשנזרקת שגיאה שלא טופלה, הוא:
  - רושם ללוג (NLog) את השגיאה המלאה, כולל ה-Stack Trace, השיטה והנתיב.
  - מחזיר ללקוח קוד `500` עם גוף `ProblemDetails`, באותו מבנה כמו שאר השגיאות ב-API. פרטי השגיאה הפנימיים לא נחשפים ללקוח.
- **רישום כניסות לטבלת Rating:** כל בקשה לנתיב `/api` עוברת דרך `WEB-API/Middleware.cs`. ה-Middleware שומר בטבלה `Rating` את ה-Host, השיטה, הנתיב, ה-Referer, ה-User-Agent ותאריך הבקשה.
- **HTTPS:** השימוש ב-HTTPS נאכף באמצעות `app.UseHttpsRedirection()`, שמפנה כל בקשת HTTP ל-HTTPS.
- **קבצים סטטיים:** `UseStaticFiles` ו-`UseFileServer` מגישים את צד הלקוח מתוך `wwwroot`.

## לוגים

הלוגים נכתבים באמצעות **NLog**. שגיאות לא צפויות מגיעות ללוג דרך ה-Middleware לטיפול בשגיאות. ההגדרות נמצאות ב-`WEB-API/nlog.config`:
- הלוגים נשמרים כקבצי JSON בתיקייה `c:\temp\`.
- שגיאות נשלחות גם במייל.

הסיסמה של שרת המייל לא נשמרת בקוד. היא נקראת ממשתנה הסביבה `NLOG_SMTP_PASSWORD`.

## קונפיגורציה

כל ההגדרות נמצאות בקבצי `appsettings` לפי הסביבה:
- `appsettings.json` – ההגדרות הכלליות, כולל מחרוזת החיבור למסד הנתונים (`ConnectionStrings:home`).
- `appsettings.Development.json` – הגדרות שדורסות את הכלליות בסביבת הפיתוח.

## הרצה

דרישות: .NET 9 SDK ו-SQL Server עם מסד הנתונים `management`.

1. עדכנו את מחרוזת החיבור `home` בקובץ `WEB-API/appsettings.json`.
2. הגדירו את סיסמת המייל של NLog (לא חובה):
   ```
   setx NLOG_SMTP_PASSWORD "your-app-password"
   ```
3. בנו והריצו:
   ```
   dotnet build WEB-API.slnx
   dotnet run --project WEB-API
   ```
4. פתחו את `https://localhost:7246/home.html` (צד הלקוח) או את `https://localhost:7246/swagger`.

## בדיקות

```
dotnet test WEB-API.slnx
```

- **`Tests/WEB-API.Tests`** – בדיקות יחידה לכל השכבות (xUnit + Moq). בכל שכבה, השכבה שמתחתיה מוחלפת ב-Mock. ה-Repositories נבדקים מול EF InMemory.
- **`Tests/WEB-API.IntegrationTests`** – בדיקות אינטגרציה ל-Repositories מול SQL Server אמיתי (LocalDB). הבדיקות יוצרות מסד נתונים זמני בשם `management_tests` ומוחקות אותו בסוף, כך שמסד הנתונים האמיתי לא נפגע.

</div>
