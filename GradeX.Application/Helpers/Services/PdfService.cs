using System.Text;
using GradeX.Application.Features.School.Contract.Dto;
using PuppeteerSharp;
using PuppeteerSharp.Media;

namespace GradeX.Application.Helpers.Services
{
    public class PdfService : IPdfService
    {
        private static IBrowser? _browser;
        private static readonly SemaphoreSlim _semaphore = new(1, 1);

        public async Task<string> GenerateContractPdfAsync(ContractDataDto data)
        {
            var browser = await GetBrowserAsync();
            await using var page = await browser.NewPageAsync();

            var html = BuildHtml(data);

            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "PdfFolder");
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var studentFirstName = data.SchoolStudentData?.StudentName?.Split(' ')[0] ?? "Student";
            var safeName = string.Concat(studentFirstName.Where(c => !Path.GetInvalidFileNameChars().Contains(c)));
            var filePath = Path.Combine(folderPath, $"Contract_{data.ContractNumber}_{safeName}.pdf");

            // ✅ امسح الملف القديم عشان نكتب الجديد مكانه
            if (File.Exists(filePath))
            {
                try
                {
                    File.Delete(filePath);
                }
                catch (IOException)
                {
                    // لو مقفول، حط timestamp عشان ما نكسرش العملية
                    filePath = Path.Combine(folderPath,
                        $"Contract_{data.ContractNumber}_{safeName}_{DateTime.Now:yyyyMMddHHmmss}.pdf");
                }
            }

            // ✅ DOMContentLoaded بدل Networkidle0 + Timeout أكبر
            await page.SetContentAsync(html, new NavigationOptions
            {
                WaitUntil = new[] { WaitUntilNavigation.DOMContentLoaded },
                Timeout = 60000
            });

            await page.PdfAsync(filePath, new PdfOptions
            {
                Format = PaperFormat.A4,
                PrintBackground = true,
                DisplayHeaderFooter = false,
                MarginOptions = new MarginOptions
                {
                    Top = "0mm",
                    Bottom = "0mm",  
                    Left = "0mm",
                    Right = "0mm"
                }
            });

            return $"/PdfFolder/{Path.GetFileName(filePath)}";
        }

        // ═══════════════════════════════════════════════════════
        //  HTML BUILDER  (DTO → HTML)
        // ═══════════════════════════════════════════════════════
        private static string BuildHtml(ContractDataDto d)
        {
            var fp = d.FirstParty;
            var sp = d.secondParty;
            var st = d.SchoolStudentData;
            var fin = d.FinancialDataAndPaymentMethod;
            var pay = d.PaymentDetailsAndDueDate;

            var today = DateTime.Now.ToString("dd/MM/yyyy");
            var academicSystems = string.Join(" / ",
                d.AcademicSubSystem?.Select(a => a.AcademicSubSystemName) ?? []);

            var hijriYear = new System.Globalization.HijriCalendar();
            var currentHijri = hijriYear.GetYear(DateTime.Now);
            var hijriDisplay = $"{currentHijri - 1}/{currentHijri}";

            var paidServices = string.Join(" | ",
                fin?.FinancialDataStudentPaidService?.Select(p =>
                    $"{p.TuitionFeesPaidServiceName}: العام الدراسي كاملاً - {hijriDisplay}") ?? []);

            // ── Paid Services rows ─────────────────────────────
            var paidServiceRows = new StringBuilder();
            foreach (var svc in fin?.FinancialDataStudentPaidService ?? [])
            {
                paidServiceRows.Append($"""
                <tr>
                  <td class="bi-en">{svc.TuitionFeesPaidServiceName}:</td>
                  <td class="bi-val">{svc.Amount:F2}</td>
                  <td class="bi-ar">:{svc.TuitionFeesPaidServiceName}</td>
                </tr>
            """);
            }
            // ── Installments rows ──────────────────────────────
            var installmentRows = new StringBuilder();
            int rowIdx = 1;
            foreach (var i in pay?.Installments ?? [])
            {
                installmentRows.Append($"""
                    <tr>
                      <td>{rowIdx++}</td>
                      <td>-</td>
                      <td>{i.DueDate:dd-MM-yyyy}</td>
                      <td>-</td>
                      <td>{i.Value:F2}</td>
                    </tr>
                """);
            }

            // ── Withdrawal rows ────────────────────────────────
            var wdBefore = new StringBuilder();
            var wdAfter = new StringBuilder();
            foreach (var w in d.WithdrawalPeriods ?? [])
            {
                var row = $"""
                    <tr>
                      <td>{w.Semester}</td>
                      <td>{w.WithdrawalPeriodText}</td>
                      <td>{w.AdminFeeDiscountPercentage}%</td>
                      <td>{w.TotalFees}</td>
                      <td>{w.TotalFees}</td>
                    </tr>
                """;
                if (w.WithdrawalTime == WithdrawalTime.BeforeSemesterStart)
                    wdBefore.Append(row);
                else
                    wdAfter.Append(row);
            }

            return $$"""
            <!DOCTYPE html>
            <html lang="ar" dir="rtl">
            <head>
            <meta charset="UTF-8">
            
            <title>العقد الموحد لتسجيل طالب في المدرسة</title>
            <style>

              * { box-sizing: border-box; }
             body {
                font-family: 'Cairo', 'Segoe UI', 'Tahoma', Arial, sans-serif;
                background: #fff;
                color: #1a1a1a;
                font-size: 13px;
                line-height: 1.7;
                direction: rtl;
                margin: 0;
                padding: 0;
            }
              p, td, th, div, span { direction: rtl; }
              .bi-en, .header-date, .fin-val { direction: ltr; }

              .page { 
                width: 100%;        
                margin: 0; 
                padding: 0;
                background: #fff; 
            }
            .data-tbl td,
            .bi-tbl td,
            .fin-tbl td {
              padding: 8px 6px;
            }
            .data-tbl, .bi-tbl, .fin-tbl, .pay-tbl, .wd-tbl,
            .article-block, .section-header {
                page-break-inside: avoid;
                break-inside: avoid;
            }
             .section-header {
              margin-top: 10px;
              margin-bottom: 6px;
            }
            table {
              border-spacing: 0;
            }

            td, th {
              padding: 6px 8px;   
            }

                        .bi-en {
              padding-left: 10px;
            }

            .bi-ar {
              padding-right: 10px;
            }

            .bi-val {
              padding: 0 10px;
            }

                        p {
              margin-bottom: 6px;
            }

            .article-text {
              line-height: 2;
            }

              /* HEADER */
              .header-table { width: 100%; border-bottom: 2px solid #d4e4d8; padding: 16px 24px; }
              .logo-box { background: #1a5c35; color: #fff; font-size: 18px; font-weight: bold;
                          padding: 8px 14px; border-radius: 6px; display: inline-block; }
              .header-title { font-size: 13px; color: #1a5c35; font-weight: bold; text-align: center; }
              .header-date  { font-size: 11px; color: #555; text-align: left; direction: ltr; }

              /* SCHOOL */
              .school-section { padding: 14px 24px 8px; text-align: right; background: #fff; }
              .school-name-label { font-size: 16px; font-weight: bold; color: #1a5c35; display: block; }
              .school-address    { font-size: 12px; color: #555; }

              /* SECTION HEADER */
              .section-header {
              page-break-after: avoid;
              break-after: avoid;
              background: #1a5c35; color: #fff; font-size: 13px;
              font-weight: bold; padding: 10px 24px; text-align: center;
              }

              /* DATA TABLE */
              .data-block, .bi-block, .fin-block, .pay-block, .article-block {
                padding: 10px 24px;
            }
              .data-tbl   { width: 100%; border-collapse: collapse; }
              .data-tbl td { padding: 5px 4px; border-bottom: 1px solid #d4e4d8; font-size: 12px; }
              .data-tbl tr:last-child td { border-bottom: none; }
              .lbl { color: #555; text-align: right; width: 45%; }
              .val { font-weight: bold; color: #1a1a1a; text-align: right; width: 55%; }
              .tag-value { background: #f0f7f2; color: #1a5c35; font-weight: bold;
                           padding: 2px 8px; border-radius: 3px; font-size: 12px; }

              /* BILINGUAL TABLE */
             td {
              vertical-align: middle;
              word-break: break-word;
            }
              .bi-block { padding: 10px 24px; background: #fff; }
              .bi-tbl   { width: 100%; border-collapse: collapse; }
              .bi-tbl td { padding: 6px 6px; border-bottom: 1px solid #d4e4d8;
                           font-size: 12px; vertical-align: middle; }
              .bi-tbl tr:last-child td { border-bottom: none; }
              .bi-en  { color: #555; text-align: left; direction: ltr; width: 33%; }
              .bi-val { font-weight: bold; color: #1a1a1a; text-align: center; width: 34%; }
              .bi-ar  { color: #555; text-align: right; direction: rtl; width: 33%; }

              /* FINANCIAL */
              .fin-block { padding: 10px 24px; background: #fff; }
              .fin-tbl   { width: 100%; border-collapse: collapse; }
              .fin-tbl td { padding: 6px 4px; border-bottom: 1px solid #d4e4d8; font-size: 12px; }
              .fin-tbl tr:last-child td { border-bottom: none; }
              .fin-lbl { color: #555; text-align: right; width: 60%; }
              .fin-val { font-weight: bold; text-align: left; direction: ltr; width: 40%; }
              .fin-total-row td { background: #f0f7f2; font-weight: bold; color: #1a5c35;
                                  font-size: 13px; padding: 8px 4px; }

              /* PAYMENT / WITHDRAWAL TABLES */
              .pay-block { padding: 12px 24px 16px; }
              .pay-tbl, .wd-tbl {
                width: 100%; border-collapse: collapse; font-size: 12px; text-align: center;
              }
              .wd-tbl { margin: 8px 0; }
              .pay-tbl thead tr, .wd-tbl thead tr { background: #1a5c35; color: #fff; }
              .pay-tbl thead th, .wd-tbl thead th {
                padding: 8px 6px; font-weight: bold; border: 1px solid #0f3d22;
              }
              .pay-tbl tbody tr:nth-child(even), .wd-tbl tbody tr:nth-child(even) { background: #f0f7f2; }
              .pay-tbl tbody tr:nth-child(odd),  .wd-tbl tbody tr:nth-child(odd)  { background: #fff; }
              .pay-tbl tbody td, .wd-tbl tbody td { padding: 7px 6px; border: 1px solid #d4e4d8; }

              /* ARTICLES */
              .article-block { padding: 14px 24px; background: #fff; }
              .article-text {
                font-size: 12px; color: #1a1a1a; line-height: 1.9;
                text-align: justify; direction: rtl; margin-bottom: 8px;
                line-height: 2;
              }
              .article-text:last-child { margin-bottom: 0; }

              /* SEPARATORS */
              .sep    { height: 6px; background: #f0f7f2; margin: 0; padding: 0; }
              .sep-lg { height: 20px; background: #e4ece6; }

              /* FOOTER */
            .footer-tbl { width: 100%; background: #1a5c35; padding: 10px 24px; margin: 0; }
            .footer-tbl td { color: rgba(255,255,255,.9); font-size: 11px;
                             padding: 4px 6px; vertical-align: middle; }
            .footer-logo-box { background: rgba(255,255,255,.15); color: #fff; font-size: 13px;
                               font-weight: bold; padding: 4px 10px; border-radius: 4px; display: inline-block; }

              /* PAGE BREAK */
            .page-break-header {
                display: block;
                page-break-before: always;
                break-before: page;
                height: 0;
                overflow: hidden;
                margin: 0;
                padding: 0;
                font-size: 0;
                line-height: 0;
            }
            </style>
            </head>
            <body>
            <div class="page">

            <!-- ==================== PAGE 1 ==================== -->

            <table class="header-table" cellpadding="0" cellspacing="0" width="100%">
              <tr>
                <td width="15%" valign="middle"><span class="logo-box">ELM</span></td>
                <td width="55%" valign="middle" align="center">
                  <div class="header-title">العقد الموحد لتسجيل طالب/ة في المدرسة</div>
                </td>
                <td width="30%" valign="middle" align="left">
                  <div class="header-date">تاريخ إبرام العقد: {{today}}</div>
                </td>
              </tr>
            </table>

            <div class="school-section">
              <span class="school-name-label">{{d.SchoolName}}</span>
              <span class="school-address">{{d.Place}}</span>
            </div>

            <!-- بيانات العقد -->
            <div class="section-header">بيانات العقد</div>
            <div class="data-block">
              <table class="data-tbl" cellpadding="0" cellspacing="0">
                <tr>
                  <td class="lbl">:رقم العقد</td>
                  <td class="val"><span class="tag-value">{{d.ContractNumber}}</span></td>
                </tr>
                <tr>
                  <td class="lbl">:نوع العقد</td>
                  <td class="val">أساسي</td>
                </tr>
                <tr>
                  <td class="lbl">:مكان إبرام العقد</td>
                  <td class="val">{{d.Place}}</td>
                </tr>
                <tr>
                  <td class="lbl">:فصل دراسي</td>
                  <td class="val">العام الدراسي كاملاً - {{hijriDisplay}}</td>
                </tr>
              </table>
            </div>

            <!-- بيانات البرنامج التعليمي -->
            <div class="section-header">بيانات البرنامج التعليمي للعام الدراسي</div>
            <div class="data-block">
              <table class="data-tbl" cellpadding="0" cellspacing="0">
                <tr>
                  <td class="lbl">:المرحلة الدراسية</td>
                  <td class="val">{{d.GradeName}}</td>
                </tr>
                <tr>
                  <td class="lbl">:نوع التعليم</td>
                  <td class="val">{{academicSystems}}</td>
                </tr>
                <tr>
                  <td class="lbl">:الخدمات الإضافية</td>
                  <td class="val">{{paidServices}}</td>
                </tr>
              </table>
            </div>

            <!-- بيانات الطرف الأول -->
            <div class="section-header">بيانات الطرف الأول</div>
            <div class="bi-block">
              <table class="bi-tbl" cellpadding="0" cellspacing="0">
                <tr>
                  <td class="bi-en">Institue Name (School):</td>
                  <td class="bi-val">{{d.SchoolName}}</td>
                  <td class="bi-ar">:اسم المنشأة التعليمية (المدرسة)</td>
                </tr>
                <tr>
                  <td class="bi-en">Description (Company/Establishment):</td>
                  <td class="bi-val">{{fp?.Description}}</td>
                  <td class="bi-ar">:الوصف (شركة / مؤسسة)</td>
                </tr>
                <tr>
                  <td class="bi-en">Commercial Registration No:</td>
                  <td class="bi-val">{{fp?.CommercialRegister}}</td>
                  <td class="bi-ar">:رقم التسجيل التجاري</td>
                </tr>
                <tr>
                  <td class="bi-en">Tax Number:</td>
                  <td class="bi-val">{{fp?.TaxNumber}}</td>
                  <td class="bi-ar">:الرقم الضريبي</td>
                </tr>
                <tr>
                  <td class="bi-en">National Address:</td>
                  <td class="bi-val">{{fp?.NationalAddress}}</td>
                  <td class="bi-ar">:العنوان الوطني المختصر</td>
                </tr>
                <tr>
                  <td class="bi-en">Institute Representative Name:</td>
                  <td class="bi-val">{{fp?.RepresentativeName}}</td>
                  <td class="bi-ar">:اسم ممثل المنشأة التعليمية في العقد</td>
                </tr>
                <tr>
                  <td class="bi-en">Institute Rep Authority:</td>
                  <td class="bi-val">{{fp?.RepresentativePosition}}</td>
                  <td class="bi-ar">:صفة ممثل المنشأة التعليمية</td>
                </tr>
                <tr>
                  <td class="bi-en">Authorized by:</td>
                  <td class="bi-val">{{fp?.RepresentativeDocument}}</td>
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


            <!-- بيانات الطرف الثاني -->
            <div class="section-header">بيانات الطرف الثاني</div>
            <div class="bi-block">
              <table class="bi-tbl" cellpadding="0" cellspacing="0">
                <tr>
                  <td class="bi-en">Guardian Name:</td>
                  <td class="bi-val">{{sp?.ParentName}}</td>
                  <td class="bi-ar">:إسم الطرف الثاني</td>
                </tr>
                <tr>
                  <td class="bi-en">Guardian Legal Relation:</td>
                  <td class="bi-val">{{sp?.RelationshipType}}</td>
                  <td class="bi-ar">:صفته</td>
                </tr>
                <tr>
                  <td class="bi-en">Relation Type:</td>
                  <td class="bi-val">{{sp?.RelationshipType}}</td>
                  <td class="bi-ar">:صلة القرابة بالطالب / الطالبة</td>
                </tr>
                <tr>
                  <td class="bi-en">ID/Iqama:</td>
                  <td class="bi-val">{{sp?.ParentNationalId}}</td>
                  <td class="bi-ar">:رقم الهوية</td>
                </tr>
                <tr>
                  <td class="bi-en">Mobile:</td>
                  <td class="bi-val">{{sp?.MobileNumber}}</td>
                  <td class="bi-ar">:رقم الجوال</td>
                </tr>
                <tr>
                  <td class="bi-en">Nationality:</td>
                  <td class="bi-val">{{sp?.LKCountryName}}</td>
                  <td class="bi-ar">:الجنسية</td>
                </tr>
                <tr>
                  <td class="bi-en">Email:</td>
                  <td class="bi-val">{{sp?.Email}}</td>
                  <td class="bi-ar">:البريد الإلكتروني</td>
                </tr>
              </table>
            </div>

            <!-- بيانات الطالب المدرسية -->
            <div class="section-header">بيانات الطالب المدرسية</div>
            <div class="bi-block">
              <table class="bi-tbl" cellpadding="0" cellspacing="0">
                <tr>
                  <td class="bi-en">Student name:</td>
                  <td class="bi-val">{{st?.StudentName}}</td>
                  <td class="bi-ar">:اسم الطالب / الطالبة</td>
                </tr>
                <tr>
                  <td class="bi-en">Educational Level:</td>
                  <td class="bi-val">{{d.GradeName}}</td>
                  <td class="bi-ar">:المرحلة الدراسية</td>
                </tr>
                <tr>
                  <td class="bi-en">Classroom:</td>
                  <td class="bi-val">{{st?.ClassroomName}}</td>
                  <td class="bi-ar">:الصف الدراسي</td>
                </tr>
                <tr>
                  <td class="bi-en">Nationality:</td>
                  <td class="bi-val">{{st?.NationalityName}}</td>
                  <td class="bi-ar">:الجنسية</td>
                </tr>
                <tr>
                  <td class="bi-en">IQ / Iqama Number:</td>
                  <td class="bi-val">{{st?.StudentNationalId}}</td>
                  <td class="bi-ar">:رقم الهوية</td>
                </tr>
                <tr>
                  <td class="bi-en">Student with special needs?</td>
                  <td class="bi-val">{{(st?.HasDisability == true ? "نعم" : "لا")}}</td>
                  <td class="bi-ar">هل الطالب من ذوي الاحتياجات الخاصة؟</td>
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

            <!-- البيانات المالية -->
            <div class="section-header">بيانات المالية و وسيلة الدفع</div>
            <div class="bi-block">
              <table class="bi-tbl" cellpadding="0" cellspacing="0">
                <tr>
                  <td class="bi-en">Tuition Fee (Books fee included):</td>
                  <td class="bi-val">{{fin?.TuitionAmount:F2}}</td>
                  <td class="bi-ar">:رسوم الدراسة (شاملة الكتب)</td>
                </tr>
                {{paidServiceRows}}
                <tr>
                  <td class="bi-en">Administrative Fee:</td>
                  <td class="bi-val">{{fin?.AdministrativeFees:F2}}</td>
                  <td class="bi-ar">:الرسوم الإدارية</td>
                </tr>
                <tr>
                  <td class="bi-en">VAT:</td>
                  <td class="bi-val">{{fin?.ValueAddedtax:F2}}</td>
                  <td class="bi-ar">:ضريبة القيمة المضافة</td>
                </tr>
                <tr style="background:#f0f7f2;">
                  <td class="bi-en" style="font-weight:bold; color:#1a5c35;">Total Fees (Included VAT):</td>
                  <td class="bi-val" style="font-size:14px; color:#1a5c35;">{{fin?.TotalNumber:F2}}</td>
                  <td class="bi-ar" style="font-weight:bold; color:#1a5c35;">:إجمالي الرسوم شامل الضريبة</td>
                </tr>
             <tr>
             <td class="bi-en">Total fees in Writing:</td>
             <td class="bi-val">{{fin?.TotalText:F2}}</td>
             <td class="bi-ar">:إجمالي الرسوم كتابة</td>
             </tr>
             <tr>
              <td class="bi-en">Payment Method:</td>
              <td class="bi-val">{{fin?.lKPaymentMethodName:F2}}</td>
              <td class="bi-ar">:وسيلة الدفع</td>
            </tr>
            </table>
            </div>


            <!-- جدول الدفعات -->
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
                  {{installmentRows}}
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

            <div class="section-header">المادة الثانية: محل العقد</div>
            <div class="article-block">
              <p class="article-text">اتفق الطرفان على أن يقدم الطرف الأول رقم (2) للطالب/ـة المحددة بياناته/ـا في البند (5). وفقاً للأحكام و الشروط و الالتزامات المنصوص عليها في هذا العقد</p>
            </div>

            <div class="section-header">المادة الثالثة: سريان العقد</div>
            <div class="article-block">
              <p class="article-text">يسري هذا العقد من تاريخ بداية العام الدراسي ويكون ملزماً للطرفين و ينتهي بنهاية العام الدراسي</p>
            </div>

            <div class="section-header">المادة الرابعة: سداد الرسوم الدراسية</div>
            <div class="article-block">
              <p class="article-text">1/4 إجمالي الرسوم {{fin?.TotalNumber:F2}} {{(d.Place?.Contains("مصر") == true || d.Place?.Contains("EG") == true ? "جنيهاً مصرياً" : "ريالاً سعودياً")}}. يلتزم الطرف الثاني بدفعها للطرف الأول في تاريخ الاستحقاق عبر وسيلة الدفع المعتمدة وبحسب ما هو محدد في البند رقم (7) من هذا العقد.</p>
              <p class="article-text">2/4 اتفق الطرفان على منح الطرف الثاني مهلة لسداد الدفعة المستحقة حسب جدول الدفعات الموضح في البند رقم (7) من هذا العقد. قبل اتخاذ أي إجراءات بموجب الفقرة (1/2) من المادة الثانية عشر من هذا العقد.</p>
            </div>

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
              <p class="article-text">3/5 تقديم الخدمات الإضافية المنصوص عليها في البند رقم (2)</p>
              <p class="article-text">4/5 تسليم الشهادات الدراسية للطالب في كل الأحوال وبغض النظر عن الالتزام بسداد الرسوم الدراسية.</p>
              <p class="article-text">5/5 عدم منع الطالب من الحضور إلى الصفوف الدراسية نتيجة لظروفه الطارئة بعد نهاية مهلة السداد الواردة في البند (7).</p>
            </div>

            <div class="section-header">المادة السادسة: التزامات الطرف الثاني</div>
            <div class="article-block">
              <p class="article-text">يلتزم الطرف الثاني بالآتي:</p>
              <p class="article-text">1/6 دفع إجمالي الرسوم الواردة في البند رقم (7) عبر المنصة في التواريخ المتفق عليها حسب البند رقم (7) من هذا العقد.</p>
              <p class="article-text">2/6 تسليم كافة الوثائق المطلوبة حسب متطلبات وزارة التعليم والخاصة بالطالب خلال مدة 7 أيام من تاريخ طلب الطرف الأول لها عبر المنصة.</p>
              <p class="article-text">3/6 اتخاذ الإجراءات اللازمة للتنفيذ بأنظمة وزارة التعليم ولوائح وتعليمات المدارس الأهلية وما تتضمنه قواعد السلوك والمواظبة المعتمدة.</p>
            </div>

            <div class="section-header">المادة السابعة: شروط وأحكام العدول عن الدراسة</div>
            <div class="article-block">
              <p class="article-text">1/7 في حال العدول عن الدراسة قبل بداية العام / الفصل الدراسي تكون نسبة الخصم من إجمالي الرسوم وفق الجدول الآتي:</p>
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

            <!-- جدول العدول قبل الفصل -->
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
                <tbody>{{wdBefore}}</tbody>
              </table>
            </div>

            <div class="article-block">
              <p class="article-text">2/7 يلتزم الطرف الأول برد إجمالي الرسوم المدفوعة بعد خصم النسبة الواردة في الفقرة (1/7) عبر وسيلة الدفع المعتمدة خلال مدة 10 أيام من تاريخ طلب العدول عبر المنصة.</p>
              <p class="article-text">3/7 في حال العدول عن الدراسة بعد بداية الفصل الدراسي وخلال الفترة المحددة في الجدول أدناه، تكون نسبة الخصم من إجمالي الرسوم وفق الجدول الآتي:</p>
            </div>


            <!-- جدول العدول بعد الفصل -->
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
                <tbody>{{wdAfter}}</tbody>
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
              <p class="article-text">4/7 يلتزم الطرف الأول برد المبلغ المتبقي من إجمالي الرسوم المدفوعة - مخصوماً منها الرسوم الإدارية الواردة في الفقرة (1/7) - عبر المنصة خلال مدة 15 يوم من تاريخ طلب العدول.</p>
              <p class="article-text">5/7 في حال العدول بعد الفترة المشار إليها في الفقرة (3/7) من بدء الفصل الدراسي، تكون الرسوم غير مستردة للفصل الذي عدل عنه.</p>
            </div>

            <div class="section-header">المادة الثامنة: القوة القاهرة</div>
            <div class="article-block">
              <p class="article-text">1/8 في حال تعرض أي من الطرفين للقوة القاهرة، فيلتزم الطرف المتأثر بإشعار الطرف الآخر عبر المنصة خلال مدة أقصاها 30 يوم من تاريخ التعرض للقوة القاهرة.</p>
              <p class="article-text">2/8 يلتزم الطرف الذي تعرض للقوة القاهرة ببذل الجهود المعقولة للوفاء بالتزاماته والبحث عن بدائل أخرى لاستكمال تنفيذ التزاماته.</p>
              <p class="article-text">3/8 يجوز للطرفين إنهاء العقد بالتراضي عبر المنصة.</p>
            </div>

            <div class="section-header">المادة التاسعة: فسخ العقد</div>
            <div class="article-block">
              <p class="article-text">1/9 يجوز لأي طرف طلب فسخ هذا العقد في حال إخلال الطرف الآخر بأحد التزاماته بعد إعذاره ومضي مدة 30 يوم دون تصحيح.</p>
              <p class="article-text">2/9 لا يؤثر فسخ العقد على الحقوق والالتزامات التي ترتبت على طرفيه خلال مدة سريانه.</p>
            </div>

            <div class="section-header">المادة العاشرة: انتهاء العقد</div>
            <div class="article-block">
              <p class="article-text">ينتهي هذا العقد في الأحوال الآتية:</p>
              <p class="article-text">1/10 انتهاء العقد حسب الوارد في المادة الثالثة.</p>
              <p class="article-text">2/10 عدول الطرف الثاني عن العقد حسب الوارد في المادة السابعة.</p>
              <p class="article-text">3/10 اتفاق الطرفين على إنهاء العقد بالتراضي عبر المنصة.</p>
              <p class="article-text">4/10 إيقاف نشاط الطرف الأول أو إغلاق المنشأة التعليمية لأي سبب.</p>
              <p class="article-text">5/10 وفاة الطالب أو عجزه كلياً عن مواصلة الدراسة.</p>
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
              <p class="article-text">2/11 يلتزم الطرف الأول بتسليم الطرف الثاني كافة الوثائق والشهادات والنتائج خلال مدة 25 يوماً من تاريخ وقوع أي من الحالات المنصوص عليها في المادة العاشرة.</p>
            </div>

            <div class="section-header">المادة الثانية عشرة: النظام واجب التطبيق وتسوية النزاعات</div>
            <div class="article-block">
              <p class="article-text">1/12 يخضع العقد وفقاً للأنظمة واللوائح المعمول بها في المملكة العربية السعودية.</p>
              <p class="article-text">2/12 يُعد هذا العقد سنداً تنفيذياً، وينعقد الاختصاص لمحكمة التنفيذ فيما يخص: الفقرة (1) من المادة السادسة، والفقرة (2) من المادة السابعة في حال العدول قبل بدء العام الدراسي، والفقرة (3) من المادة السابعة في حال العدول بعد بدء الفصل الدراسي.</p>
              <p class="article-text">3/12 فيما عدا ذلك، فإن أي نزاع يُحل بالطرق الودية خلال (30) يوماً، وإلا رُفعت الدعوى أمام المحكمة المختصة في المملكة العربية السعودية.</p>
            </div>

            <div class="section-header">المادة الثالثة عشرة: العنوان الرسمي والمراسلات</div>
            <div class="article-block">
              <p class="article-text">تتم الإخطارات والإشعارات من خلال المنصة، ويحق للطرفين توجيه الإشعارات بواسطة العنوان الوطني أو البريد المسجل أو البريد الإلكتروني في حال عدم توفر خدمات المنصة.</p>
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

            <div class="section-header">المادة الرابعة عشرة: التاريخ المعمول به</div>
            <div class="article-block">
              <p class="article-text">يعمل بالتاريخ (الميلادي) في جميع ما يتعلق بتنفيذ هذا العقد</p>
            </div>

            <div class="section-header">المادة الخامسة عشرة: لغة العقد</div>
            <div class="article-block">
              <p class="article-text">تعتبر اللغة العربية هي اللغة المعتمدة في تفسير وتنفيذ هذا العقد، وفي حال وجود اختلاف، فإن النص العربي هو المعتمد.</p>
            </div>

            <div class="section-header">المادة السادسة عشرة: نسخ العقد</div>
            <div class="article-block">
              <p class="article-text">حُرر هذا العقد إلكترونياً ومصادقاً عليه من أطراف العقد عبر الوسائل الإلكترونية المعتمدة وقد تسلم كل طرف نسخته إلكترونياً للعمل بموجبها.</p>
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

            <div class="section-header">ملحق التعريفات</div>
            <div class="data-block">
              <table class="data-tbl" cellpadding="0" cellspacing="0">
                <tr><td colspan="2" style="padding:8px 4px 4px; font-weight:bold; color:#1a5c35; font-size:13px; border-bottom:1px solid #d4e4d8;">المنصة / منصة:</td></tr>
                <tr><td colspan="2" class="val" style="font-weight:normal; padding-bottom:10px;">المنصة الإلكترونية الموحدة التي يتم من خلالها إنشاء وتوثيق عقود تسجيل طالب أو طالبة لدى المنشأة التعليمية.</td></tr>
                <tr><td colspan="2" style="padding:8px 4px 4px; font-weight:bold; color:#1a5c35; font-size:13px; border-bottom:1px solid #d4e4d8;">العام الدراسي:</td></tr>
                <tr><td colspan="2" class="val" style="font-weight:normal; padding-bottom:10px;">يقصد به العام الدراسي الموضح في البند رقم (1) حسب التقويم الدراسي المعتمد من وزارة التعليم.</td></tr>
                <tr><td colspan="2" style="padding:8px 4px 4px; font-weight:bold; color:#1a5c35; font-size:13px; border-bottom:1px solid #d4e4d8;">الفصل الدراسي:</td></tr>
                <tr><td colspan="2" class="val" style="font-weight:normal; padding-bottom:10px;">يقصد به الفصل الدراسي الموضح في البند رقم (1) حسب التقويم الدراسي المعتمد من وزارة التعليم.</td></tr>
                <tr><td colspan="2" style="padding:8px 4px 4px; font-weight:bold; color:#1a5c35; font-size:13px; border-bottom:1px solid #d4e4d8;">البرنامج التعليمي:</td></tr>
                <tr><td colspan="2" class="val" style="font-weight:normal; padding-bottom:10px;">يقصد به الخدمة التعليمية التي يقدمها الطرف الأول وفق التقويم المعتمد من وزارة التعليم.</td></tr>
                <tr><td colspan="2" style="padding:8px 4px 4px; font-weight:bold; color:#1a5c35; font-size:13px; border-bottom:1px solid #d4e4d8;">إجمالي الرسوم:</td></tr>
                <tr><td colspan="2" class="val" style="font-weight:normal; padding-bottom:10px;">هي الرسوم التي يدفعها الطرف الثاني مقابل البرنامج التعليمي شاملة ضريبة القيمة المضافة وكافة الرسوم الأخرى.</td></tr>
                <tr><td colspan="2" style="padding:8px 4px 4px; font-weight:bold; color:#1a5c35; font-size:13px; border-bottom:1px solid #d4e4d8;">القوة القاهرة:</td></tr>
                <tr><td colspan="2" class="val" style="font-weight:normal; padding-bottom:10px;">كل حدث خارج عن إرادة أي من الطرفين لا يمكن توقعه عند إبرام العقد، ويمنعه من تنفيذ أي من التزاماته الواردة في هذا العقد.</td></tr>
                <tr><td colspan="2" style="padding:8px 4px 4px; font-weight:bold; color:#1a5c35; font-size:13px; border-bottom:none;">الجهة المختصة:</td></tr>
                <tr><td colspan="2" class="val" style="font-weight:normal; padding-bottom:16px;">وزارة التعليم والجهات التنظيمية والجهات القضائية وأي جهة مختصة أخرى.</td></tr>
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

            <!-- QR Code + Contract number -->
            <div style="text-align:left; padding:10px 24px 20px;">
              <table cellpadding="0" cellspacing="0">
                <tr>
                  <td style="border:2px solid #1a5c35; padding:8px; width:70px; height:70px;
                             text-align:center; font-size:10px; color:#555;">QR Code</td>
                  <td style="padding-right:12px; font-size:11px; color:#555; vertical-align:bottom;">
                    رقم العقد: {{d.ContractNumber}}<br/>
                    تاريخ الإصدار: {{today}}
                  </td>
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
        }

        //  BROWSER SINGLETON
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

                var chromiumPaths = new[]
                {
                    "/usr/bin/chromium",
                    "/usr/bin/chromium-browser",
                    "/usr/bin/google-chrome",
                    @"C:\Program Files\Google\Chrome\Application\chrome.exe",
                    @"C:\Program Files (x86)\Google\Chrome\Application\chrome.exe",
                    "/Applications/Google Chrome.app/Contents/MacOS/Google Chrome"
                };

                var foundPath = chromiumPaths.FirstOrDefault(File.Exists);

                if (foundPath != null)
                    options.ExecutablePath = foundPath;
                else
                    await new BrowserFetcher().DownloadAsync();

                _browser = await Puppeteer.LaunchAsync(options);
                return _browser;
            }
            finally
            {
                _semaphore.Release();
            }
        }
    }
}