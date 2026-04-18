using PuppeteerSharp;
using PuppeteerSharp.Media;

namespace GradeX.Application.Helpers.Services
{
    public class PdfService : IPdfService
    {
        private static IBrowser? _browser;
        private static readonly SemaphoreSlim _semaphore = new(1, 1);

        public async Task<string> PrintReport()
        {
            var browser = await GetBrowserAsync();
            await using var page = await browser.NewPageAsync();

            var html = PrepareHtml();

            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "PdfFolder");
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var filePath = Path.Combine(folderPath, $"Contract_{Guid.NewGuid()}.pdf");

            await page.SetContentAsync(html, new NavigationOptions
            {
                WaitUntil = new[] { WaitUntilNavigation.Networkidle0 }
            });

            await page.PdfAsync(filePath, new PdfOptions
            {
                Format = PaperFormat.A4,
                PrintBackground = true,
                MarginOptions = new MarginOptions
                {
                    Top = "0px",
                    Bottom = "0px",
                    Left = "0px",
                    Right = "0px"
                }
            });

            return $"/PdfFolder/{Path.GetFileName(filePath)}";
        }

        private static async Task<IBrowser> GetBrowserAsync()
        {
            if (_browser != null && !_browser.IsClosed)
                return _browser;

            await _semaphore.WaitAsync();
            try
            {
                if (_browser != null && !_browser.IsClosed)
                    return _browser;

                var options = new LaunchOptions
                {
                    Headless = true,
                    Args = new[]
                    {
                        "--no-sandbox",
                        "--disable-setuid-sandbox",
                        "--disable-dev-shm-usage",
                        "--disable-gpu",
                        "--disable-dbus",
                        "--no-first-run",
                        "--disable-extensions"
                    }
                };

                // مسارات Chromium على كل OS
                var chromiumPaths = new[]
                {
                    "/usr/bin/chromium",           // Linux (Debian/Ubuntu)
                    "/usr/bin/chromium-browser",   // Linux (بعض distros)
                    "/usr/bin/google-chrome",      // Linux (Chrome)
                    @"C:\Program Files\Google\Chrome\Application\chrome.exe",  // Windows
                    @"C:\Program Files (x86)\Google\Chrome\Application\chrome.exe",
                    "/Applications/Google Chrome.app/Contents/MacOS/Google Chrome" // Mac
                };

                var foundPath = chromiumPaths.FirstOrDefault(File.Exists);

                if (foundPath != null)
                {
                    // استخدم المثبت على الجهاز
                    options.ExecutablePath = foundPath;
                }
                else
                {
                    // مفيش Chromium - حمّله تلقائي (development fallback)
                    await new BrowserFetcher().DownloadAsync();
                }

                _browser = await Puppeteer.LaunchAsync(options);
                return _browser;
            }
            finally
            {
                _semaphore.Release();
            }
        }
        private string PrepareHtml()
        {
            var html = """
                <!DOCTYPE html>
                <html lang="ar" dir="rtl">
                <head>
                <meta charset="UTF-8">
                <link rel="preconnect" href="https://fonts.googleapis.com">
                <link href="https://fonts.googleapis.com/css2?family=Cairo:wght@400;700&display=swap" rel="stylesheet">
                <title>العقد الموحد لتسجيل طالب في المدرسة - ELM</title>
                <style>
                  :root {
                    --green-dark: #1a5c35;
                    --green-mid: #2e7d52;
                    --green-light: #3a9c65;
                    --bg: #f8f9f6;
                    --white: #ffffff;
                    --text: #1a1a1a;
                    --text-muted: #555;
                    --border: #d4e4d8;
                    --row-alt: #f0f7f2;
                  }

                  * { box-sizing: border-box; margin: 0; padding: 0; }

                  body {
                    font-family: 'Cairo', sans-serif;
                    background: #f8f9f6;
                    color: #1a1a1a;
                    font-size: 13px;
                    line-height: 1.7;
                    direction: rtl;
                  }

                    p, td, th, div, span {
                    direction: rtl;
                }
                
                .bi-en, .header-date, .fin-val {
                direction: ltr;
                }

                  .page {
                    width: 750px;
                    margin: 20px auto;
                    background: #ffffff;
                  }

                  /* ===== HEADER ===== */
                  .header-table {
                    width: 100%;
                    border-bottom: 2px solid #d4e4d8;
                    padding: 16px 24px;
                    margin-bottom: 0;
                  }

                  .logo-box {
                    background: #1a5c35;
                    color: #fff;
                    font-size: 18px;
                    font-weight: bold;
                    padding: 8px 14px;
                    border-radius: 6px;
                    display: inline-block;
                  }

                  .header-title {
                    font-size: 13px;
                    color: #1a5c35;
                    font-weight: bold;
                    text-align: center;
                  }

                  .header-date {
                    font-size: 11px;
                    color: #555;
                    text-align: left;
                    direction: ltr;
                  }

                  /* ===== SCHOOL NAME ===== */
                  .school-section {
                    padding: 14px 24px 8px;
                    text-align: right;
                    background: #ffffff;
                  }

                  .school-name-label {
                    font-size: 16px;
                    font-weight: bold;
                    color: #1a5c35;
                    display: block;
                  }

                  .school-address {
                    font-size: 12px;
                    color: #555;
                  }

                  /* ===== SECTION HEADER ===== */
                  .section-header {
                    background: #1a5c35;
                    color: #fff;
                    font-size: 13px;
                    font-weight: bold;
                    padding: 10px 24px;
                    text-align: center;
                    border-radius: 0;
                  }

                  .section-header-bilingual {
                    background: #1a5c35;
                    color: #fff;
                    font-size: 13px;
                    font-weight: bold;
                    padding: 10px 24px;
                    border-radius: 0;
                  }

                  /* ===== DATA ROWS ===== */
                  .data-block {
                    padding: 10px 24px;
                    background: #ffffff;
                  }

                  .data-tbl {
                    width: 100%;
                    border-collapse: collapse;
                  }

                  .data-tbl td {
                    padding: 5px 4px;
                    border-bottom: 1px solid #d4e4d8;
                    font-size: 12px;
                  }

                  .data-tbl tr:last-child td {
                    border-bottom: none;
                  }

                  .lbl {
                    color: #555;
                    text-align: right;
                    width: 45%;
                  }

                  .val {
                    font-weight: bold;
                    color: #1a1a1a;
                    text-align: right;
                    width: 55%;
                  }

                  .tag-value {
                    background: #f0f7f2;
                    color: #1a5c35;
                    font-weight: bold;
                    padding: 2px 8px;
                    border-radius: 3px;
                    font-size: 12px;
                  }

                  /* ===== BILINGUAL ROWS ===== */
                  .bi-block {
                    padding: 10px 24px;
                    background: #ffffff;
                  }

                  .bi-tbl {
                    width: 100%;
                    border-collapse: collapse;
                  }

                  .bi-tbl td {
                    padding: 6px 6px;
                    border-bottom: 1px solid #d4e4d8;
                    font-size: 12px;
                    vertical-align: middle;
                  }

                  .bi-tbl tr:last-child td {
                    border-bottom: none;
                  }

                  .bi-en {
                    color: #555;
                    text-align: left;
                    direction: ltr;
                    width: 33%;
                  }

                  .bi-val {
                    font-weight: bold;
                    color: #1a1a1a;
                    text-align: center;
                    width: 34%;
                  }

                  .bi-ar {
                    color: #555;
                    text-align: right;
                    direction: rtl;
                    width: 33%;
                  }

                  /* ===== FINANCIAL ===== */
                  .fin-block {
                    padding: 10px 24px;
                    background: #ffffff;
                  }

                  .fin-tbl {
                    width: 100%;
                    border-collapse: collapse;
                  }

                  .fin-tbl td {
                    padding: 6px 4px;
                    border-bottom: 1px solid #d4e4d8;
                    font-size: 12px;
                  }

                  .fin-tbl tr:last-child td {
                    border-bottom: none;
                  }

                  .fin-lbl {
                    color: #555;
                    text-align: right;
                    width: 60%;
                  }

                  .fin-val {
                    font-weight: bold;
                    text-align: left;
                    direction: ltr;
                    width: 40%;
                  }

                  .fin-total-row td {
                    background: #f0f7f2;
                    font-weight: bold;
                    color: #1a5c35;
                    font-size: 13px;
                    padding: 8px 4px;
                  }

                  /* ===== PAYMENT TABLE ===== */
                  .pay-block {
                    padding: 12px 24px 16px;
                  }

                  .pay-tbl {
                    width: 100%;
                    border-collapse: collapse;
                    font-size: 12px;
                    text-align: center;
                  }

                  .pay-tbl thead tr {
                    background: #1a5c35;
                    color: #ffffff;
                  }

                  .pay-tbl thead th {
                    padding: 8px 6px;
                    font-weight: bold;
                    border: 1px solid #0f3d22;
                  }

                  .pay-tbl tbody tr:nth-child(even) { background: #f0f7f2; }
                  .pay-tbl tbody tr:nth-child(odd)  { background: #ffffff; }

                  .pay-tbl tbody td {
                    padding: 7px 6px;
                    border: 1px solid #d4e4d8;
                  }

                  /* ===== WITHDRAWAL TABLE ===== */
                  .wd-tbl {
                    width: 100%;
                    border-collapse: collapse;
                    font-size: 12px;
                    text-align: center;
                    margin: 8px 0;
                  }

                  .wd-tbl thead tr { background: #1a5c35; color: #ffffff; }
                  .wd-tbl thead th { padding: 7px 8px; font-weight: bold; border: 1px solid #0f3d22; }
                  .wd-tbl tbody tr:nth-child(even) { background: #f0f7f2; }
                  .wd-tbl tbody td { padding: 6px 8px; border: 1px solid #d4e4d8; }

                  /* ===== ARTICLE ===== */
                  .article-block {
                    padding: 14px 24px;
                    background: #ffffff;
                  }

                  .article-text {
                    font-size: 12px;
                    color: #1a1a1a;
                    line-height: 1.9;
                    text-align: justify;
                    direction: rtl;
                    margin-bottom: 8px;
                  }

                  .article-text:last-child { margin-bottom: 0; }

                  /* ===== SEPARATOR ===== */
                  .sep { height: 10px; background: #f0f7f2; }
                  .sep-lg { height: 20px; background: #e4ece6; }

                  /* ===== FOOTER ===== */
                  .footer-tbl {
                    width: 100%;
                    background: #1a5c35;
                    padding: 10px 24px;
                  }

                  .footer-tbl td {
                    color: rgba(255,255,255,0.9);
                    font-size: 11px;
                    padding: 4px 6px;
                    vertical-align: middle;
                  }

                  .footer-logo-box {
                    background: rgba(255,255,255,0.15);
                    color: #ffffff;
                    font-size: 13px;
                    font-weight: bold;
                    padding: 4px 10px;
                    border-radius: 4px;
                    display: inline-block;
                  }

                  /* ===== PAGE BREAK ===== */
                  .page-break-header {
                    border-top: 2px solid #d4e4d8;
                    padding: 8px 24px;
                    font-size: 11px;
                    color: #555;
                    background: #ffffff;
                    text-align: left;
                    direction: ltr;
                  }
                </style>
                </head>
                <body>
                <div class="page">

                <!-- ==================== PAGE 1 ==================== -->

                <!-- Header -->
                <table class="header-table" cellpadding="0" cellspacing="0" width="100%">
                  <tr>
                    <td width="15%" valign="middle">
                      <span class="logo-box">ELM</span>
                    </td>
                    <td width="55%" valign="middle" align="center">
                      <div class="header-title">العقد الموحد لتسجيل طالب/ة في المدرسة</div>
                    </td>
                    <td width="30%" valign="middle" align="left">
                      <div class="header-date">تاريخ إبرام العقد: 21/09/2024</div>
                    </td>
                  </tr>
                </table>

                <!-- School Name -->
                <div class="school-section">
                  <span class="school-name-label">اسم المدرسة</span>
                  <span class="school-address">4246 السليمانية - طريق العرونة الرياض - المملكة العربية السعودية</span>
                </div>

                <!-- Section: بيانات العقد -->
                <div class="section-header">بيانات العقد</div>
                <div class="data-block">
                  <table class="data-tbl" cellpadding="0" cellspacing="0">
                    <tr>
                      <td class="lbl">:رقم العقد</td>
                      <td class="val"><span class="tag-value">82827TE</span></td>
                    </tr>
                    <tr>
                      <td class="lbl">:نوع العقد</td>
                      <td class="val">أساسي</td>
                    </tr>
                    <tr>
                      <td class="lbl">:مكان إبرام العقد</td>
                      <td class="val">الرياض</td>
                    </tr>
                    <tr>
                      <td class="lbl">:فصل دراسي</td>
                      <td class="val">عام دراسي: العام الدراسي كاملاً - 1448/1447</td>
                    </tr>
                  </table>
                </div>

                <div class="sep"></div>

                <!-- Section: بيانات البرنامج التعليمي -->
                <div class="section-header">بيانات البرنامج التعليمي للعام الدراسي</div>
                <div class="data-block">
                  <table class="data-tbl" cellpadding="0" cellspacing="0">
                    <tr>
                      <td class="lbl">:المرحلة الدراسية</td>
                      <td class="val">رياض الأطفال</td>
                    </tr>
                    <tr>
                      <td class="lbl">:نوع التعليم</td>
                      <td class="val">عالمي أمريكي</td>
                    </tr>
                    <tr>
                      <td class="lbl">:الخدمات الإضافية</td>
                      <td class="val">عام دراسي: العام الدراسي كاملاً - 1448/1447</td>
                    </tr>
                  </table>
                </div>

                <div class="sep"></div>

                <!-- Section: بيانات الطرف الأول -->
                 <div class="section-header">بيانات الطرف الأول</div>
               
                <div class="bi-block">
                  <table class="bi-tbl" cellpadding="0" cellspacing="0">
                    <tr>
                      <td class="bi-en">Institue Name (School):</td>
                      <td class="bi-val">ريما العالمية الثانية</td>
                      <td class="bi-ar">:اسم المنشأة التعليمية (المدرسة)</td>
                    </tr>
                    <tr>
                      <td class="bi-en">Description (Company/Establishment):</td>
                      <td class="bi-val">شركة</td>
                      <td class="bi-ar">:الوصف (شركة / مؤسسة)</td>
                    </tr>
                    <tr>
                      <td class="bi-en">Commercial Registration No:</td>
                      <td class="bi-val">7007701779</td>
                      <td class="bi-ar">:رقم التسجيل التجاري</td>
                    </tr>
                    <tr>
                      <td class="bi-en">Tax Number:</td>
                      <td class="bi-val">7007701779</td>
                      <td class="bi-ar">:الرقم الضريبي</td>
                    </tr>
                    <tr>
                      <td class="bi-en">National Address:</td>
                      <td class="bi-val">7060RFFA</td>
                      <td class="bi-ar">:العنوان الوطني المختصر</td>
                    </tr>
                    <tr>
                      <td class="bi-en">Institute Representative Name:</td>
                      <td class="bi-val">عبدالكريم محمد عبدالكريم النمر</td>
                      <td class="bi-ar">:اسم ممثل المنشأة التعليمية في العقد</td>
                    </tr>
                    <tr>
                      <td class="bi-en">Institute Rep Authority:</td>
                      <td class="bi-val">ممثل نظامي</td>
                      <td class="bi-ar">:صفة ممثل المنشأة التعليمية</td>
                    </tr>
                    <tr>
                      <td class="bi-en">Authorized by:</td>
                      <td class="bi-val">تفويض غرفه تجارية</td>
                      <td class="bi-ar">:مستند الصفة</td>
                    </tr>
                  </table>
                </div>

                <!-- Footer -->
                <table class="footer-tbl" cellpadding="0" cellspacing="0" width="100%">
                  <tr>
                    <td align="right">
                      <span style="margin-left:12px;">&#9993; info@elm.com</span>
                      <span style="margin-left:12px;">&#127760; www.elm.com</span>
                      <span style="margin-left:12px;">&#128222; 0500029999</span>
                      <span>&#128241; 0112223333</span>
                    </td>
                    <td align="left" width="60"><span class="footer-logo-box">ELM</span></td>
                  </tr>
                </table>

                <!-- ==================== PAGE 2 ==================== -->
               
                <div class="page-break-header">2/11</div>

                <div class="bi-block">
                  <table class="bi-tbl" cellpadding="0" cellspacing="0">
                    <tr>
                      <td class="bi-en">Nationality:</td>
                      <td class="bi-val">سعودي</td>
                      <td class="bi-ar">:الجنسية</td>
                    </tr>
                    <tr>
                      <td class="bi-en">ID Type:</td>
                      <td class="bi-val">هوية وطنية</td>
                      <td class="bi-ar">:(نوع الهوية (هوية وطنية / هوية مقيم</td>
                    </tr>
                    <tr>
                      <td class="bi-en">Mobile:</td>
                      <td class="bi-val">+966557818080</td>
                      <td class="bi-ar">:رقم الجوال</td>
                    </tr>
                    <tr>
                      <td class="bi-en">Phone:</td>
                      <td class="bi-val">0596694021</td>
                      <td class="bi-ar">:الهاتف</td>
                    </tr>
                    <tr>
                      <td class="bi-en">Email:</td>
                      <td class="bi-val">ibrasalato@gmail.com</td>
                      <td class="bi-ar">:البريد الإلكتروني</td>
                    </tr>
                  </table>
                </div>

                <div class="sep"></div>

                <!-- Section: بيانات الطرف الثاني -->
                 <div class="section-header">بيانات الطرف الثاني</div>
                <div class="bi-block">
                  <table class="bi-tbl" cellpadding="0" cellspacing="0">
                    <tr>
                      <td class="bi-en">Guardian Name:</td>
                      <td class="bi-val">ريما العالمية الثانية</td>
                      <td class="bi-ar">:إسم الطرف الثاني</td>
                    </tr>
                    <tr>
                      <td class="bi-en">Guardian Legal Relation:</td>
                      <td class="bi-val">ولي الأمر</td>
                      <td class="bi-ar">:صفته</td>
                    </tr>
                    <tr>
                      <td class="bi-en">Relation Type:</td>
                      <td class="bi-val">ولي الأمر</td>
                      <td class="bi-ar">:صلة القرابة بالطالب / الطالبة</td>
                    </tr>
                    <tr>
                      <td class="bi-en">ID/Iqama:</td>
                      <td class="bi-val">2332739107</td>
                      <td class="bi-ar">:رقم الهوية</td>
                    </tr>
                    <tr>
                      <td class="bi-en">Mobile:</td>
                      <td class="bi-val">+966557818080</td>
                      <td class="bi-ar">:رقم الجوال</td>
                    </tr>
                    <tr>
                      <td class="bi-en">National Address:</td>
                      <td class="bi-val">الرياض</td>
                      <td class="bi-ar">:العنوان الوطني المختصر</td>
                    </tr>
                    <tr>
                      <td class="bi-en">ID Type:</td>
                      <td class="bi-val">إقامة</td>
                      <td class="bi-ar">:نوع الهوية</td>
                    </tr>
                    <tr>
                      <td class="bi-en">Nationality:</td>
                      <td class="bi-val">مصري</td>
                      <td class="bi-ar">:الجنسية</td>
                    </tr>
                    <tr>
                      <td class="bi-en">Email:</td>
                      <td class="bi-val">example@gmail.com</td>
                      <td class="bi-ar">:البريد الإلكتروني</td>
                    </tr>
                    <tr>
                      <td class="bi-en">Phone:</td>
                      <td class="bi-val">0596694021</td>
                      <td class="bi-ar">:الهاتف</td>
                    </tr>
                  </table>
                </div>

                <div class="sep"></div>

                <!-- Section: بيانات الطالب -->
                <div class="section-header">بيانات الطالب المدرسية</div>
                <div class="bi-block">
                  <table class="bi-tbl" cellpadding="0" cellspacing="0">
                    <tr>
                      <td class="bi-en">Student name:</td>
                      <td class="bi-val">ريم السيد محمد أحمد</td>
                      <td class="bi-ar">:اسم الطالب / الطالبة</td>
                    </tr>
                    <tr>
                      <td class="bi-en">Educational Level:</td>
                      <td class="bi-val">رياض الأطفال</td>
                      <td class="bi-ar">:المرحلة الدراسية</td>
                    </tr>
                    <tr>
                      <td class="bi-en">Grade:</td>
                      <td class="bi-val">المستوى الثاني</td>
                      <td class="bi-ar">:الصف الدراسي</td>
                    </tr>
                    <tr>
                      <td class="bi-en">Gender:</td>
                      <td class="bi-val">بنات</td>
                      <td class="bi-ar">:الجنس</td>
                    </tr>
                    <tr>
                      <td class="bi-en">Nationality:</td>
                      <td class="bi-val">مصر</td>
                      <td class="bi-ar">:الجنسية</td>
                    </tr>
                  </table>
                </div>

                <!-- Footer -->
                <table class="footer-tbl" cellpadding="0" cellspacing="0" width="100%">
                   <tr>
                    <td align="right">
                      <span style="margin-left:12px;">&#9993; info@elm.com</span>
                      <span style="margin-left:12px;">&#127760; www.elm.com</span>
                      <span style="margin-left:12px;">&#128222; 0500029999</span>
                      <span>&#128241; 0112223333</span>
                    </td>
                    <td align="left" width="60"><span class="footer-logo-box">ELM</span></td>
                  </tr>
                </table>

                <!-- ==================== PAGE 3 ==================== -->
                
                <div class="page-break-header">3/11</div>

                <div class="bi-block">
                  <table class="bi-tbl" cellpadding="0" cellspacing="0">
                    <tr>
                      <td class="bi-en">ID Type:</td>
                      <td class="bi-val">إقامة</td>
                      <td class="bi-ar">:نوع الهوية</td>
                    </tr>
                    <tr>
                      <td class="bi-en">IQ / Iqama Number:</td>
                      <td class="bi-val">2529836435</td>
                      <td class="bi-ar">:رقم الهوية</td>
                    </tr>
                    <tr>
                      <td class="bi-en">Student with special needs?</td>
                      <td class="bi-val">لا</td>
                      <td class="bi-ar">هل الطالب من ذوي الاحتياجات الخاصة؟</td>
                    </tr>
                  </table>
                </div>

                <div class="sep"></div>

                <!-- Section: البيانات المالية -->
                <div class="section-header">بيانات المالية و وسيلة الدفع</div>
                <div class="fin-block">
                  <table class="fin-tbl" cellpadding="0" cellspacing="0">
                    <tr>
                      <td class="fin-lbl">:رسوم الدراسة (شاملة الكتب)</td>
                      <td class="fin-val">15820.00</td>
                    </tr>
                    <tr>
                      <td class="fin-lbl">:رسوم النقل</td>
                      <td class="fin-val">0.00</td>
                    </tr>
                    <tr>
                      <td class="fin-lbl">:رسوم الزي</td>
                      <td class="fin-val">0.00</td>
                    </tr>
                    <tr>
                      <td class="fin-lbl">:(رسوم خدمات إضافية (إن وجدت</td>
                      <td class="fin-val">0.00</td>
                    </tr>
                    <tr>
                      <td class="fin-lbl">:الرسوم الإدارية</td>
                      <td class="fin-val">0.00</td>
                    </tr>
                    <tr>
                      <td class="fin-lbl">:ضريبة القيمة المضافة</td>
                      <td class="fin-val">0.00</td>
                    </tr>
                    <tr class="fin-total-row">
                      <td class="fin-lbl" style="font-weight:bold; color:#1a5c35;">:إجمالي الرسوم شامل الضريبة</td>
                      <td class="fin-val" style="font-size:14px; color:#1a5c35;">18193.00</td>
                    </tr>
                    <tr>
                      <td class="fin-lbl">:إجمالي الرسوم كتابة</td>
                      <td class="fin-val" style="direction:rtl; text-align:right;">ثمانية عشر ألفاً ومائة وثلاثة وتسعون ريالاً</td>
                    </tr>
                    <tr>
                      <td class="fin-lbl">:وسيلة الدفع</td>
                      <td class="fin-val" style="direction:rtl; text-align:right;">المنصة</td>
                    </tr>
                  </table>
                </div>

                <div class="sep"></div>

                <!-- Section: جدول الدفعات -->
                <div class="section-header">بيانات سداد الدفعات و تواريخ الاستحقاق</div>
                <div class="pay-block">
                  <table class="pay-tbl" cellpadding="0" cellspacing="0">
                    <thead>
                      <tr>
                        <th>الرقم المسلسل</th>
                        <th>الفصل الدراسي</th>
                        <th>تاريخ الاستحقاق م/هـ</th>
                        <th>نهاية تاريخ الاستحقاق م/هـ</th>
                        <th>القيمة</th>
                      </tr>
                    </thead>
                    <tbody>
                      <tr>
                        <td>1</td>
                        <td>الصف الدراسي الأول</td>
                        <td>18-08-2025</td>
                        <td>18-09-2025</td>
                        <td>750 SAR</td>
                      </tr>
                      <tr>
                        <td>2</td>
                        <td>الصف الدراسي الثاني</td>
                        <td>18-08-2025</td>
                        <td>18-09-2025</td>
                        <td>50 SAR</td>
                      </tr>
                    </tbody>
                  </table>
                </div>

                <!-- Footer -->
                <table class="footer-tbl" cellpadding="0" cellspacing="0" width="100%">
                   <tr>
                    <td align="right">
                      <span style="margin-left:12px;">&#9993; info@elm.com</span>
                      <span style="margin-left:12px;">&#127760; www.elm.com</span>
                      <span style="margin-left:12px;">&#128222; 0500029999</span>
                      <span>&#128241; 0112223333</span>
                    </td>
                    <td align="left" width="60"><span class="footer-logo-box">ELM</span></td>
                  </tr>
                </table>

                <!-- ==================== PAGE 4 ==================== -->
                
                <div class="page-break-header">4/11</div>

                <div class="section-header">المادة الأولى</div>
                <div class="article-block">
                  <p class="article-text">تعد البيانات المحددة في البنود من (1 إلى 7) أعلاه و الملحق أدناه جزءًا لا يتجزأ من هذا العقد ومفسيراً ومكملاً له</p>
                </div>

                <div class="sep"></div>
                <div class="section-header">المادة الثانية: محل العقد</div>
                <div class="article-block">
                  <p class="article-text">اتفق الطرفان على أن يقدم الطرف الأول رقم (2) للطالب/ـة المحددة بياناته/ـا في البند (5). وفقاً للأحكام و الشروط و الالتزامات المنصوص عليها في هذا العقد</p>
                </div>

                <div class="sep"></div>
                <div class="section-header">المادة الثالثة: سريان العقد</div>
                <div class="article-block">
                  <p class="article-text">يسري هذا العقد من تاريخ بداية العام الدراسي ويكون ملزماً للطرفين و ينتهي بنهاية العام الدراسي</p>
                </div>

                <div class="sep"></div>
                <div class="section-header">المادة الرابعة: سداد الرسوم الدراسية</div>
                <div class="article-block">
                  <p class="article-text">1/4 إجمالي الرسوم 18193.00 ريالاً سعودياً. يلتزم الطرف الثاني بدفعها للطرف الأول في تاريخ الاستحقاق عبر وسيلة الدفع المعتمدة وبحسب ما هو محدد في البند رقم (7) من هذا العقد.</p>
                  <p class="article-text">العقد الموحد لتسجيل طالبة في المدارس الخاصة</p>
                  <p class="article-text">2/4 اتفق الطرفان على منح الطرف الثاني مهلة لسداد الدفعة المستحقة حسب جدول الدفعات الموضح في البند رقم (7) من هذا العقد. قبل اتخاذ أي إجراءات بموجب الفقرة (1/2) من المادة الثانية عشر من هذا العقد.</p>
                </div>

                <div class="sep"></div>
                <div class="section-header">المادة الخامسة: التزامات الطرف الأول</div>
                <div class="article-block">
                  <p class="article-text">يلتزم الطرف الأول بالآتي:</p>
                  <p class="article-text">1/5 استصدار كافة التراخيص اللازمة حسب اشتراطات ولوائح وزارة التعليم.</p>
                  <p class="article-text">2/5 تقديم البرنامج التعليمي للطالب الموضح في البند رقم (2) ويشمل ذلك توفير الكتب الدراسية. حسب أنظمة ولوائح وتعاميم وزارة التعليم</p>
                </div>

                <!-- Footer -->
                <table class="footer-tbl" cellpadding="0" cellspacing="0" width="100%">
                   <tr>
                    <td align="right">
                      <span style="margin-left:12px;">&#9993; info@elm.com</span>
                      <span style="margin-left:12px;">&#127760; www.elm.com</span>
                      <span style="margin-left:12px;">&#128222; 0500029999</span>
                      <span>&#128241; 0112223333</span>
                    </td>
                    <td align="left" width="60"><span class="footer-logo-box">ELM</span></td>
                  </tr>
                </table>

                <!-- ==================== PAGE 5 ==================== -->
                
                <div class="page-break-header">5/11</div>

                <div class="article-block">
                  <p class="article-text">2/5 تقديم البرنامج التعليمي للطالب الموضح في البند رقم (2) ويشمل ذلك توفير الكتب الدراسية. حسب أنظمة ولوائح وقرارات وتعاميم وزارة التعليم.</p>
                  <p class="article-text">وبذل العناية اللازمة في ذلك على ألا تقل عن عناية الشخص المعتاد.</p>
                  <p class="article-text">3/5 تقديم الخدمات الإضافية المنصوص عليها في البند رقم (2)</p>
                  <p class="article-text">4/5 تسليم الشهادات الدراسية للطالب في كل الأحوال وبغض النظر عن الالتزام بسداد الرسوم الدراسية.</p>
                  <p class="article-text">5/5 عدم منع الطالب من الحضور إلى الصفوف الدراسية نتيجة لظروفه الطارئة بعد نهاية مهلة السداد الواردة في البند (7). والسماح له بحضور الصفوف الدراسية إلى حين قدرة الطالب إلى الانتقال إلى مدرسة أخرى.</p>
                </div>

                <div class="sep"></div>
                <div class="section-header">المادة السادسة: التزامات الطرف الثاني</div>
                <div class="article-block">
                  <p class="article-text">يلتزم الطرف الثاني بالآتي:</p>
                  <p class="article-text">1/6 دفع إجمالي الرسوم الواردة في البند رقم (7) عبر المنصة في التواريخ المتفق عليها حسب البند رقم (7) من هذا العقد.</p>
                  <p class="article-text">2/6 تسليم كافة الوثائق المطلوبة حسب متطلبات وزارة التعليم والخاصة بالطالب خلال مدة 7 أيام من تاريخ طلب الطرف الأول لها عبر المنصة.</p>
                  <p class="article-text">3/6 اتخاذ الإجراءات اللازمة للتنفيذ بأنظمة وزارة التعليم ولوائح وتعليمات المدارس الأهلية وما تتضمنه قواعد السلوك والمواظبة المعتمدة.</p>
                </div>

                <div class="sep"></div>
                <div class="section-header">المادة السابعة: شروط وأحكام العدول عن الدراسة</div>
                <div class="article-block">
                  <p class="article-text">1/7 في حال العدول عن الدراسة قبل بداية العام / الفصل الدراسي (الأول - الثاني - الثالث) تكون نسبة الخصم من إجمالي الرسوم وفق الجدول الآتي:</p>
                  <p class="article-text">1/7 في حال العدول عن الدراسة قبل بداية العام الدراسي (الفصل الأول - الثاني)، يتم طلب العدول خارج المنصة، وذلك وفقاً للشروط والأحكام التالية:</p>
                </div>

                <!-- Footer -->
                <table class="footer-tbl" cellpadding="0" cellspacing="0" width="100%">
                 <tr>
                    <td align="right">
                      <span style="margin-left:12px;">&#9993; info@elm.com</span>
                      <span style="margin-left:12px;">&#127760; www.elm.com</span>
                      <span style="margin-left:12px;">&#128222; 0500029999</span>
                      <span>&#128241; 0112223333</span>
                    </td>
                    <td align="left" width="60"><span class="footer-logo-box">ELM</span></td>
                  </tr>
                </table>

                <!-- ==================== PAGE 6 ==================== -->
                
                <div class="page-break-header">6/11</div>

                <div class="article-block">
                  <p class="article-text">يلتزم الطرف الثاني بالآتي:</p>
                  <p class="article-text">1/6 دفع إجمالي الرسوم الواردة في البند رقم (6) عبر المنصة في التواريخ المتفق عليها حسب البند رقم (7) من هذا العقد.</p>
                  <p class="article-text">2/6 تسليم كافة الوثائق المطلوبة حسب متطلبات وزارة التعليم والخاصة بالطالب خلال مدة 7 أيام من تاريخ طلب الطرف الأول لها عبر المنصة.</p>
                  <p class="article-text">3/6 اتخاذ الإجراءات اللازمة للتنفيذ بأنظمة وزارة التعليم ولوائح وتعليمات المدارس الأهلية وما تتضمنه قواعد السلوك والمواظبة المعتمدة.</p>
                </div>

                <div class="sep"></div>
                <div class="section-header">العدول قبل بداية الفصل الدراسي</div>
                <div class="pay-block">
                  <table class="wd-tbl" cellpadding="0" cellspacing="0">
                    <thead>
                      <tr>
                        <th>الفصل الدراسي</th>
                        <th>فترة العدول</th>
                        <th>نسبة خصم الرسوم الإدارية</th>
                        <th>قيمة الخصم</th>
                        <th>إجمالي الرسوم</th>
                      </tr>
                    </thead>
                    <tbody>
                      <tr>
                        <td>الصف الدراسي الأول</td>
                        <td>قبل بدء العام الدراسي بـ 90 يوم</td>
                        <td>50%</td>
                        <td>750 SAR</td>
                        <td>750 SAR</td>
                      </tr>
                      <tr>
                        <td>الصف الدراسي الثاني</td>
                        <td>قبل بدء العام الدراسي بـ 90 يوم</td>
                        <td>50%</td>
                        <td>50 SAR</td>
                        <td>50 SAR</td>
                      </tr>
                    </tbody>
                  </table>
                </div>

                <div class="article-block">
                  <p class="article-text">2/7 يلتزم الطرف الأول برد إجمالي الرسوم المدفوعة بعد خصم النسبة الواردة في الفقرة (1/7) عبر وسيلة الدفع المعتمدة خلال مدة 10 أيام من تاريخ طلب العدول عبر المنصة.</p>
                  <p class="article-text">3/7 في حال العدول عن الدراسة بعد بداية الفصل الدراسي الثاني والثالث وخلال الفترة المحددة في الجدول أدناه، تكون نسبة الخصم من إجمالي الرسوم وفق الجدول الآتي:</p>
                </div>

                <div class="sep"></div>
                <div class="section-header">العدول بعد بداية الفصل الدراسي</div>
                <div class="pay-block">
                  <table class="wd-tbl" cellpadding="0" cellspacing="0">
                    <thead>
                      <tr>
                        <th>الفصل الدراسي</th>
                        <th>فترة العدول</th>
                        <th>نسبة خصم الرسوم الإدارية</th>
                        <th>قيمة الخصم</th>
                        <th>إجمالي الرسوم</th>
                      </tr>
                    </thead>
                    <tbody>
                      <tr>
                        <td>الصف الدراسي الأول</td>
                        <td>من 7 إلى 30 يوم من بدء العام الدراسي</td>
                        <td>0.00</td>
                        <td>0.00 SAR</td>
                        <td>0.00 SAR</td>
                      </tr>
                      <tr>
                        <td>الصف الدراسي الثاني</td>
                        <td>قبل بدء العام الدراسي بـ 90 يوم</td>
                        <td>0.00</td>
                        <td>0.00 SAR</td>
                        <td>0.00 SAR</td>
                      </tr>
                    </tbody>
                  </table>
                </div>

                <!-- Footer -->
                <table class="footer-tbl" cellpadding="0" cellspacing="0" width="100%">
                   <tr>
                    <td align="right">
                      <span style="margin-left:12px;">&#9993; info@elm.com</span>
                      <span style="margin-left:12px;">&#127760; www.elm.com</span>
                      <span style="margin-left:12px;">&#128222; 0500029999</span>
                      <span>&#128241; 0112223333</span>
                    </td>
                    <td align="left" width="60"><span class="footer-logo-box">ELM</span></td>
                  </tr>
                </table>


                <!-- ==================== PAGE 7 ==================== -->
            
                <div class="page-break-header">7/11</div>

                <div class="article-block">
                  <p class="article-text">4/7 يلتزم الطرف الأول برد المبلغ المتبقي من إجمالي الرسوم المدفوعة - مخصوماً منها الرسوم الإدارية الواردة في الفقرة (1/7) - وبعد خصم النسبة الواردة في الفقرة (3/7) عبر المنصة خلال مدة 15 يوم من تاريخ طلب العدول عبر المنصة.</p>
                  <p class="article-text">5/7 في حال العدول بعد الفترة المشار إليها في الفقرة (3/7) من بدء الفصل الدراسي غير مستردة للفصل الدراسي الذي عدل عنه، ويسترد المتبقي من إجمالي الرسوم المدفوعة لبقية الفصول الدراسية وفقاً للفقرة (1/7).</p>
                </div>

                <div class="sep"></div>
                <div class="section-header">المادة الثامنة: القوة القاهرة</div>
                <div class="article-block">
                  <p class="article-text">1/8 في حال تعرض أي من الطرفين للقوة القاهرة، فيلتزم الطرف المتأثر بإشعار الطرف الآخر عبر المنصة خلال مدة أقصاها 30 يوم من تاريخ التعرض للقوة القاهرة، ويبين في الإشعار الالتزامات التي يتعذر تنفيذها.</p>
                  <p class="article-text">2/8 يلتزم الطرف الذي تعرض للقوة القاهرة في جميع الأحوال ببذل الجهود المعقولة للوفاء بالتزاماته الواردة في هذا العقد التي لا تسمح به القوة القاهرة، والبحث عن بدائل أخرى لاستكمال تنفيذ التزاماته.</p>
                  <p class="article-text">3/8 مع مراعاة ما تصدره الجهة المختصة من أنظمة ولوائح وقرارات وتعاميم بشأن القوة القاهرة، يجوز للطرفين إنهاء العقد بالتراضي عبر المنصة.</p>
                </div>

                <div class="sep"></div>
                <div class="section-header">المادة التاسعة: فسخ العقد</div>
                <div class="article-block">
                  <p class="article-text">1/9 يجوز لأي طرف طلب فسخ هذا العقد في حال إخلال الطرف الآخر بأحد التزاماته بعد إعذار الطرف المخل عبر المنصة ومضي مدة 30 يوم من تاريخ الإعذار دون تصحيح، ما لم يتفق الطرفان على تحديد مهلة أخرى لتصحيح الإخلال عبر المنصة. 2/9 لا يؤثر فسخ العقد على الحقوق والالتزامات التي ترتبت على طرفيه خلال مدة سريانه.</p>
                </div>

                <div class="sep"></div>
                <div class="section-header">المادة العاشرة: انتهاء العقد</div>
                <div class="article-block">
                  <p class="article-text">ينتهي هذا العقد في الأحوال الآتية:</p>
                  <p class="article-text">1/10 انتهاء العقد حسب الوارد في المادة الثالثة.</p>
                  <p class="article-text">2/10 عدول الطرف الثاني عن العقد حسب الوارد في المادة السابعة. 3/10 اتفاق الطرفين على إنهاء العقد بالتراضي عبر المنصة.</p>
                  <p class="article-text">4/10 إيقاف نشاط الطرف الأول أو إغلاق المنشأة التعليمية لأي سبب. 5/10 وفاة الطالب أو عجزه كلياً عن مواصلة الدراسة.</p>
                  <p class="article-text">6/10 وقوع قوة قاهرة حسب الوارد في المادة الثامنة.</p>
                </div>

                <!-- Footer -->
                <table class="footer-tbl" cellpadding="0" cellspacing="0" width="100%">
                  <tr>
                    <td align="right">
                      <span style="margin-left:12px;">&#9993; info@elm.com</span>
                      <span style="margin-left:12px;">&#127760; www.elm.com</span>
                      <span style="margin-left:12px;">&#128222; 0500029999</span>
                      <span>&#128241; 0112223333</span>
                    </td>
                    <td align="left" width="60"><span class="footer-logo-box">ELM</span></td>
                  </tr>
                </table>

                <!-- ==================== PAGE 8 ==================== -->
              
                <div class="page-break-header">8/11</div>

                <div class="section-header">المادة الحادية عشرة: آثار انتهاء العقد</div>
                <div class="article-block">
                  <p class="article-text">1/11 يلتزم الطرف الأول برد ما تبقى من إجمالي الرسوم المدفوعة عند تحقق أي من الحالات المنصوص عليها في الفقرات (4) و (5) و (6) من المادة العاشرة، وذلك خلال 25 يوم من وقوع الحالة.</p>
                  <p class="article-text">2/11 يلتزم الطرف الأول بتسليم الطرف الثاني كافة الوثائق والشهادات والنتائج حسب متطلبات وزارة التعليم والخاصة بالطالب خلال مدة 25 يوماً من تاريخ وقوع أي من الحالات المنصوص عليها في المادة العاشرة.</p>
                </div>

                <div class="sep"></div>
                <div class="section-header">المادة الثانية عشرة: النظام واجب التطبيق وتسوية النزاعات</div>
                <div class="article-block">
                  <p class="article-text">1/12 يخضع العقد وفقاً للأنظمة واللوائح المعمول بها في المملكة العربية السعودية. 2/12 بعد هذا العقد سنداً تنفيذياً، وينعقد الاختصاص لمحكمة التنفيذ فيما يلي:</p>
                  <p class="article-text">2/12 الفقرة (1) من المادة السادسة من التزامات الطرف الثاني من هذا العقد. 2/2 الفقرة (2) من المادة السابعة في حال العدول قبل بدء العام / الفصل الدراسي. 3/2/12 الفقرة (3) من المادة السابعة في حال العدول بعد بدء الفصل الدراسي.</p>
                  <p class="article-text">3/12 فيما عدا الحقوق والالتزامات القابلة للتنفيذ الواردة في الفقرة (212) من هذه المادة، والتي ينعقد الاختصاص بشأنها لمحكمة التنفيذ وفقاً لنظام التنفيذ؛ فإن أي نزاع أو خلاف بشأن هذا العقد أو يتعلق به بأي صورة من الصور، فعلى الطرفين حله بالطرق الودية خلال (30) يوماً من تاريخ نشوء النزاع، فإذا لم تتم التسوية الودية خلال المدة المحددة، فيكون لأي من الطرفين رفع الدعوى أمام المحكمة المختصة في المملكة العربية السعودية.</p>
                </div>

                <div class="sep"></div>
                <div class="section-header">المادة الثالثة عشرة: العنوان الرسمي والمراسلات</div>
                <div class="article-block">
                  <p class="article-text">1/13 تتم الإخطارات والإشعارات من خلال المنصة، ويحق للطرفين في حال عدم توفر الخدمات اللازمة لتوثيق تصرفاتهم عبر المنصة توجيه الإشعارات والإخطارات بواسطة العنوان الوطني أو البريد المسجل أو البريد الإلكتروني، أو عن طريق التسليم باليد مقابل إيصال استلام على العنوان الموضح أمام اسم كل طرف في بيانات الأطراف. واتفق الطرفان على أن استخدام أي من الوسائل المذكورة في حال تعذر التبليغ من خلال المنصة ستكون منتجة لآثارها القانونية والقضائية، بشرط تقديم الطرف الذي تعذر عليه الإبلاغ من خلال المنصة ما يثبت عدم تقديم الطرف الآخر اتفق 2/13 الطرفان على أن أي منهما إخطارات وإشعارات التي تصدر عن المنصة وتكون موجهة لأي منهما، أو ما تصدره المنصة للقائها يكون معبراً عن إرادة أي منهما كإشعارات الفواتير وإذنارات السداد ونحو ذلك ستكون منتجة لآثارها القانونية والقضائية.</p>
                </div>

                <!-- Footer -->
                <table class="footer-tbl" cellpadding="0" cellspacing="0" width="100%">
                  <tr>
                    <td align="right">
                      <span style="margin-left:12px;">&#9993; info@elm.com</span>
                      <span style="margin-left:12px;">&#127760; www.elm.com</span>
                      <span style="margin-left:12px;">&#128222; 0500029999</span>
                      <span>&#128241; 0112223333</span>
                    </td>
                    <td align="left" width="60"><span class="footer-logo-box">ELM</span></td>
                  </tr>
                </table>

                <!-- ==================== PAGE 9 ==================== -->
             
                <div class="page-break-header">9/11</div>

                <div class="section-header">المادة الحادية عشرة: آثار انتهاء العقد</div>
                <div class="article-block">
                  <p class="article-text">1/11 يلتزم الطرف الأول برد ما تبقى من إجمالي الرسوم المدفوعة عند تحقق أي من الحالات المنصوص عليها في الفقرات (4) و (5) و (6) من المادة العاشرة، وذلك خلال 25 يوم من وقوع الحالة.</p>
                  <p class="article-text">2/11 يلتزم الطرف الأول بتسليم الطرف الثاني كافة الوثائق والشهادات والنتائج حسب متطلبات وزارة التعليم والخاصة بالطالب خلال مدة 25 يوماً من تاريخ وقوع أي من الحالات المنصوص عليها في المادة العاشرة.</p>
                </div>

                <div class="sep"></div>
                <div class="section-header">المادة الثانية عشرة: النظام واجب التطبيق وتسوية النزاعات</div>
                <div class="article-block">
                  <p class="article-text">1/12 يخضع العقد وفقاً للأنظمة واللوائح المعمول بها في المملكة العربية السعودية. 2/12 بعد هذا العقد سنداً تنفيذياً، وينعقد الاختصاص لمحكمة التنفيذ فيما يلي:</p>
                  <p class="article-text">2/12 الفقرة (1) من المادة السادسة من التزامات الطرف الثاني من هذا العقد. 2/2/12 الفقرة (2) من المادة السابعة في حال العدول قبل بدء العام / الفصل الدراسي. 3/2/12 الفقرة (3) من المادة السابعة في حال العدول بعد بدء الفصل الدراسي.</p>
                  <p class="article-text">3/12 فيما عدا الحقوق والالتزامات القابلة للتنفيذ الواردة في الفقرة (212) من هذه المادة، والتي ينعقد الاختصاص بشأنها لمحكمة التنفيذ وفقاً لنظام التنفيذ؛ فإن أي نزاع أو خلاف بشأن هذا العقد أو يتعلق به بأي صورة من الصور، فعلى الطرفين حله بالطرق الودية خلال (30) يوماً من تاريخ نشوء النزاع، فإذا لم تتم التسوية الودية خلال المدة المحددة، فيكون لأي من الطرفين رفع الدعوى أمام المحكمة المختصة في المملكة العربية السعودية.</p>
                </div>

                <div class="sep"></div>
                <div class="section-header">المادة الرابعة عشرة: التاريخ المعمول به</div>
                <div class="article-block">
                  <p class="article-text">يعمل بالتاريخ (الميلادي) في جميع ما يتعلق بتنفيذ هذا العقد</p>
                </div>

                <div class="sep"></div>
                <div class="section-header">المادة الخامسة عشرة: لغة العقد</div>
                <div class="article-block">
                  <p class="article-text">تعتبر اللغة العربية هي اللغة المعتمدة في تفسير وتنفيذ هذا العقد، ويجوز للطرفين استخدام لغة أخرى إلى جانب اللغة العربية، وفي حال وجود اختلاف، فإن النص العربي هو المعتمد.</p>
                </div>

                <!-- Footer -->
                <table class="footer-tbl" cellpadding="0" cellspacing="0" width="100%">
                  <tr>
                    <td align="right">
                      <span style="margin-left:12px;">&#9993; info@elm.com</span>
                      <span style="margin-left:12px;">&#127760; www.elm.com</span>
                      <span style="margin-left:12px;">&#128222; 0500029999</span>
                      <span>&#128241; 0112223333</span>
                    </td>
                    <td align="left" width="60"><span class="footer-logo-box">ELM</span></td>
                  </tr>
                </table>

                <!-- ==================== PAGE 10 ==================== -->
           
                <div class="page-break-header">10/11</div>

                <div class="section-header">المادة السادسة عشرة: نسخ العقد</div>
                <div class="article-block">
                  <p class="article-text">حُرر هذا العقد إلكترونياً ومصادقاً عليه من أطراف العقد عبر الوسائل الإلكترونية المعتمدة وقد تسلم كل طرف نسخته إلكترونياً للعمل بموجبها. كما اتفق الطرفان على أن للمنصة تبادل بيانات هذا العقد وتسجل المعاملات المالية وغيرها الناتجة عن تنفيذه، وذلك مع الجهات ذات العلاقة.</p>
                </div>

                <div class="sep"></div>
                <div class="section-header">المادة الثانية عشرة: النظام واجب التطبيق وتسوية النزاعات</div>
                <div class="article-block">
                  <p class="article-text">1/12 يخضع العقد وفقاً للأنظمة واللوائح المعمول بها في المملكة العربية السعودية. 2/12 بعد هذا العقد سنداً تنفيذياً، وينعقد الاختصاص لمحكمة التنفيذ فيما يلي:</p>
                  <p class="article-text">2/12 الفقرة (1) من المادة السادسة من التزامات الطرف الثاني من هذا العقد. 2/2/12 الفقرة (2) من المادة السابعة في حال العدول قبل بدء العام / الفصل الدراسي. 3/2/12 الفقرة (3) من المادة السابعة في حال العدول بعد بدء الفصل الدراسي.</p>
                  <p class="article-text">3/12 فيما عدا الحقوق والالتزامات القابلة للتنفيذ الواردة في الفقرة (212) من هذه المادة، والتي ينعقد الاختصاص بشأنها لمحكمة التنفيذ وفقاً لنظام التنفيذ؛ فإن أي نزاع أو خلاف بشأن هذا العقد أو يتعلق به بأي صورة من الصور، فعلى الطرفين حله بالطرق الودية خلال (30) يوماً من تاريخ نشوء النزاع، فإذا لم تتم التسوية الودية خلال المدة المحددة، فيكون لأي من الطرفين رفع الدعوى أمام المحكمة المختصة في المملكة العربية السعودية.</p>
                </div>

                <div class="sep"></div>
                <div class="section-header">ملحق التعريفات</div>
                <div class="data-block">
                  <table class="data-tbl" cellpadding="0" cellspacing="0">
                    <tr>
                      <td colspan="2" style="padding:8px 4px 4px; font-weight:bold; color:#1a5c35; font-size:13px; border-bottom:1px solid #d4e4d8;">المنصة / منصة:</td>
                    </tr>
                    <tr>
                      <td colspan="2" class="val" style="font-weight:normal; padding-bottom:10px;">المنصة الإلكترونية الموحدة التي يتم من خلالها إنشاء وتوثيق عقود تسجيل طالب أو طالبة لدى المنشأة التعليمية.</td>
                    </tr>
                    <tr>
                      <td colspan="2" style="padding:8px 4px 4px; font-weight:bold; color:#1a5c35; font-size:13px; border-bottom:1px solid #d4e4d8;">العام الدراسي:</td>
                    </tr>
                    <tr>
                      <td colspan="2" class="val" style="font-weight:normal; padding-bottom:10px;">يقصد به العام الدراسي الموضح في البند رقم (1) حسب التقويم الدراسي المعتمد من وزارة التعليم، يقصد به الفصل الدراسي في البند رقم (1) حسب التقويم الدراسي المعتمد من وزارة التعليم.</td>
                    </tr>
                    <tr>
                      <td colspan="2" style="padding:8px 4px 4px; font-weight:bold; color:#1a5c35; font-size:13px; border-bottom:1px solid #d4e4d8;">الفصل الدراسي:</td>
                    </tr>
                    <tr>
                      <td colspan="2" class="val" style="font-weight:normal; padding-bottom:10px;">يقصد به الفصل الدراسي الموضح في البند رقم (1) حسب التقويم الدراسي المعتمد من وزارة التعليم.</td>
                    </tr>
                  </table>
                </div>

                <!-- Footer -->
                <table class="footer-tbl" cellpadding="0" cellspacing="0" width="100%">
                  <tr>
                    <td align="right">
                      <span style="margin-left:12px;">&#9993; info@elm.com</span>
                      <span style="margin-left:12px;">&#127760; www.elm.com</span>
                      <span style="margin-left:12px;">&#128222; 0500029999</span>
                      <span>&#128241; 0112223333</span>
                    </td>
                    <td align="left" width="60"><span class="footer-logo-box">ELM</span></td>
                  </tr>
                </table>

                <!-- ==================== PAGE 11 ==================== -->
                
                <div class="page-break-header">11/11</div>

                <div class="data-block">
                  <table class="data-tbl" cellpadding="0" cellspacing="0">
                    <tr>
                      <td colspan="2" style="padding:8px 4px 4px; font-weight:bold; color:#1a5c35; font-size:13px; border-bottom:1px solid #d4e4d8;">البرنامج التعليمي:</td>
                    </tr>
                    <tr>
                      <td colspan="2" class="val" style="font-weight:normal; padding-bottom:10px;">يقصد به الخدمة التعليمية (البرنامج الدراسي) التي يقدمها الطرف الأول أو الشريك وفق التقويم المعتمد من وزارة التعليم للعملية التعليمية وحسب الأنظمة واللوائح والقرارات التي تصدر منها.</td>
                    </tr>
                    <tr>
                      <td colspan="2" style="padding:8px 4px 4px; font-weight:bold; color:#1a5c35; font-size:13px; border-bottom:1px solid #d4e4d8;">الطالب / الطالبة:</td>
                    </tr>
                    <tr>
                      <td colspan="2" class="val" style="font-weight:normal; padding-bottom:10px;">المستفيد بشكل مباشر من البرنامج التعليمي المذكور في البند رقم (5).</td>
                    </tr>
                    <tr>
                      <td colspan="2" style="padding:8px 4px 4px; font-weight:bold; color:#1a5c35; font-size:13px; border-bottom:1px solid #d4e4d8;">الظروف الطارئة للطالب:</td>
                    </tr>
                    <tr>
                      <td colspan="2" class="val" style="font-weight:normal; padding-bottom:10px;">يقصد بها في سياق المادة الخامسة حالات طارئة تؤثر بشكل جوهري على قدرة الطالب المالية على سداد الرسوم الدراسية نتيجة لحالة وفاة أو مرض أو أي ظروف يبتج عنه تأثر الوضع المالي للطرف الثاني بشكل مؤقت أو دائم.</td>
                    </tr>
                    <tr>
                      <td colspan="2" style="padding:8px 4px 4px; font-weight:bold; color:#1a5c35; font-size:13px; border-bottom:1px solid #d4e4d8;">إجمالي الرسوم:</td>
                    </tr>
                    <tr>
                      <td colspan="2" class="val" style="font-weight:normal; padding-bottom:10px;">هي الرسوم التي يدفعها الطرف الثاني مقابل البرنامج التعليمي شاملة ضريبة القيمة المضافة وكافة الرسوم الأخرى مقابل الخدمات المقدمة من الطرف الأول والتي تشكل في مجموعها إجمالي الرسوم حسب المنصوص عليه في البند رقم (6).</td>
                    </tr>
                    <tr>
                      <td colspan="2" style="padding:8px 4px 4px; font-weight:bold; color:#1a5c35; font-size:13px; border-bottom:1px solid #d4e4d8;">تاريخ إبرام العقد:</td>
                    </tr>
                    <tr>
                      <td colspan="2" class="val" style="font-weight:normal; padding-bottom:10px;">يوضح هذا الحقل تاريخ توثيق هذا العقد من كلا الطرفين.</td>
                    </tr>
                    <tr>
                      <td colspan="2" style="padding:8px 4px 4px; font-weight:bold; color:#1a5c35; font-size:13px; border-bottom:1px solid #d4e4d8;">طلب العدول:</td>
                    </tr>
                    <tr>
                      <td colspan="2" class="val" style="font-weight:normal; padding-bottom:10px;">يوضح هذا الحقل المدينة التي تم إبرام العقد فيها.</td>
                    </tr>
                    <tr>
                      <td colspan="2" style="padding:8px 4px 4px; font-weight:bold; color:#1a5c35; font-size:13px; border-bottom:1px solid #d4e4d8;">القوة القاهرة:</td>
                    </tr>
                    <tr>
                      <td colspan="2" class="val" style="font-weight:normal; padding-bottom:10px;">كل حدث خارج عن إرادة أي من الطرفين لا يمكن توقعه عند إبرام العقد، ويمنعه من تنفيذ أي من التزاماته الواردة في هذا العقد.</td>
                    </tr>
                    <tr>
                      <td colspan="2" style="padding:8px 4px 4px; font-weight:bold; color:#1a5c35; font-size:13px; border-bottom:1px solid #d4e4d8;">وسيلة الدفع المعتمدة:</td>
                    </tr>
                    <tr>
                      <td colspan="2" class="val" style="font-weight:normal; padding-bottom:10px;">هي وسيلة الدفع المحددة والمعتمدة عبر المنصة المذكور في البند رقم (6).</td>
                    </tr>
                    <tr>
                      <td colspan="2" style="padding:8px 4px 4px; font-weight:bold; color:#1a5c35; font-size:13px; border-bottom:none;">الجهة المختصة:</td>
                    </tr>
                    <tr>
                      <td colspan="2" class="val" style="font-weight:normal; padding-bottom:16px;">وزارة التعليم والجهات التنظيمية والجهات القضائية وأي جهة مختصة أخرى.</td>
                    </tr>
                  </table>
                </div>

                <!-- QR Code placeholder -->
                <div style="text-align:left; padding:10px 24px 20px;">
                  <table cellpadding="0" cellspacing="0">
                    <tr>
                      <td style="border:2px solid #1a5c35; padding:8px; width:70px; height:70px; text-align:center; font-size:10px; color:#555;">QR Code</td>
                    </tr>
                  </table>
                </div>

                <!-- Footer -->
                <table class="footer-tbl" cellpadding="0" cellspacing="0" width="100%">
                  <tr>
                    <td align="right">
                      <span style="margin-left:12px;">&#9993; info@elm.com</span>
                      <span style="margin-left:12px;">&#127760; www.elm.com</span>
                      <span style="margin-left:12px;">&#128222; 0500029999</span>
                      <span>&#128241; 0112223333</span>
                    </td>
                    <td align="left" width="60"><span class="footer-logo-box">ELM</span></td>
                  </tr>
                </table>

                </div><!-- end .page -->
                </body>
                </html>
                """;
            return html;
        }
    }
}
