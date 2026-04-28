using GradeX.Application.Features.School.Contract.Dto;
using PuppeteerSharp;
using PuppeteerSharp.Media;
using QRCoder;
using System.Text;

namespace GradeX.Application.Helpers.Services
{
    public class PdfService : IPdfService
    {
        private static IBrowser? _browser;
        private static readonly SemaphoreSlim _semaphore = new(1, 1);

        public async Task<string> GenerateContractPdfAsync(ContractDataDto data)
        {
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "PdfFolder");
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            // ── فولدر المدرسة ────────────────────────────────────
            var branchFolder = Path.Combine(folderPath, "SchoolBranch", data.SchoolBranchId.ToString());
            if (!Directory.Exists(branchFolder))
                Directory.CreateDirectory(branchFolder);

            // ── اسم الملف ────────────────────────────────────────
            var studentFirstName = data.SchoolStudentData?.StudentName?.Split(' ')[0] ?? "Student";
            var safeName = string.Concat(studentFirstName.Where(c => !Path.GetInvalidFileNameChars().Contains(c)));
            var filePath = Path.Combine(branchFolder, $"{data.ContractNumber}_{safeName}.pdf");

            // ──العقد لو موجود و متوقع رجعه ──
            if (data.IsAlreadySigned && File.Exists(filePath))
                return $"/PdfFolder/SchoolBranch/{data.SchoolBranchId}/{Path.GetFileName(filePath)}";

            var browser = await GetBrowserAsync();
            await using var page = await browser.NewPageAsync();

            // ──Footer Static Info ──────────────────────
            var fe = string.IsNullOrWhiteSpace(data.Email) ? "-" : data.Email;
            var fw = string.IsNullOrWhiteSpace(data.WebSite) ? "-" : data.WebSite;
            var fp2 = string.IsNullOrWhiteSpace(data.PhoneNumber) ? "-" : data.PhoneNumber;
            var fm = string.IsNullOrWhiteSpace(data.LandlineNumber) ? "-" : data.LandlineNumber;

            var html = BuildHtml(data);

            if (File.Exists(filePath))
            {
                try { File.Delete(filePath); }
                catch (IOException)
                {
                    filePath = Path.Combine(branchFolder,
                        $"Contract_{data.ContractNumber}_{safeName}_{DateTime.Now:yyyyMMddHHmmss}.pdf");
                }
            }

            await page.SetContentAsync(html, new NavigationOptions
            {
                WaitUntil = new[] { WaitUntilNavigation.DOMContentLoaded },
                Timeout = 60000
            });

            await page.PdfAsync(filePath, new PdfOptions
            {
                Format = PaperFormat.A4,
                PrintBackground = true,
                DisplayHeaderFooter = true,
                MarginOptions = new MarginOptions
                {
                    Top = "12mm",   
                    Bottom = "18mm",  
                    Left = "0mm",
                    Right = "0mm"
                },
                HeaderTemplate = """
                <div style="width:100%; font-family:'Tahoma',Arial,sans-serif;
                            font-size:10px; color:#1a5c35; padding:2px 24px;
                            display:flex; justify-content:flex-left; direction:ltr;">
                    <span style="background:#f0f7f2; color:#1a5c35; font-weight:bold;
                                 padding:1px 10px; border-radius:3px; border:1px solid #1a5c35;">
                        <span class="pageNumber"></span> / <span class="totalPages"></span>
                    </span>
                </div>
                """,
                FooterTemplate = $"""
                <div style="width:100%; font-family:'Tahoma',Arial,sans-serif;
                            padding:8px 28px; margin:0;
                            display:flex; justify-content:space-between; align-items:center;
                            font-size:11px; color:#1a5c35;
                            box-sizing:border-box;">
                        <span style="font-size:11px;font-weight:bold;color:#1a1a1a;direction:ltr;">
                          Class<span style="color:#1a5c35;">ti</span>
                        </span>
                    <span style="direction:ltr; color:#1a5c35;">
                        &#9993; {fe} &nbsp;&nbsp;
                        &#127760; {fw} &nbsp;&nbsp;
                        &#128222; {fm} &nbsp;&nbsp;
                        &#128241; {fp2}
                    </span>
                </div>
                """
            });

            return $"/PdfFolder/SchoolBranch/{data.SchoolBranchId}/{Path.GetFileName(filePath)}";
        }

        public static string GenerateQrBase64(string text)
        {
            using var qrGenerator = new QRCodeGenerator();
            using var qrData = qrGenerator.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q);
            using var qrCode = new PngByteQRCode(qrData);
            var bytes = qrCode.GetGraphic(10);
            return Convert.ToBase64String(bytes);
        }
        // ═══════════════════════════════════════════════════════
        //  HTML BUILDER
        // ═══════════════════════════════════════════════════════
        private static string BuildHtml(ContractDataDto d)
        {
            var fp = d.FirstParty;
            var sp = d.secondParty;
            var st = d.SchoolStudentData;
            var fin = d.FinancialDataAndPaymentMethod;
            var pay = d.PaymentDetailsAndDueDate;

            var today = d.ContractDate.HasValue
            ? d.ContractDate.Value.ToString("dd/MM/yyyy")
            : "";
            var hijriYear = new System.Globalization.HijriCalendar();
            var currentHijri = hijriYear.GetYear(DateTime.Now);
            var hijriDisplay = $"{currentHijri - 1}/{currentHijri}";
            var lang = d.Language;

            var hasDisabilityText = (st?.HasDisability == true)
                ? (lang == AppLanguage.Arabic ? "نعم" : "Yes")
                : (lang == AppLanguage.Arabic ? "لا" : "No");

            var paidServices = string.Join(" | ",
                fin?.FinancialDataStudentPaidService?.Select(p =>
                    $"{p.TuitionFeesPaidServiceName}: العام الدراسي كاملاً - {hijriDisplay}") ?? []);

            var (currencyAr, currencyEn) = d.CountryCode?.Trim().ToUpper() switch
            {
                "EGY" => ("جنيه مصري", "Egyptian Pound"),
                "KSA" => ("ريال سعودي", "Saudi Riyal"),
                _ => ("عملة", "Currency")
            };
            var currency = lang == AppLanguage.Arabic ? currencyAr : currencyEn;

            // ── pre-format كل الأرقام ───────────────────────────
            var tuitionStr = (fin?.TuitionAmount ?? 0).ToString("F2");
            var adminStr = (fin?.AdministrativeFees ?? 0).ToString("F2");
            var vatRateStr = (fin?.ValueAddedtax ?? 0).ToString("F2");
            var vatAmtStr = (fin?.VatAmount ?? 0).ToString("F2");
            var totalStr = (fin?.TotalNumber ?? 0).ToString("F2");
            var totalText = fin?.TotalText ?? "";
            var payMethod = fin?.lKPaymentMethodName ?? "";

            // ── Paid Services rows ───────────────────────────────
            var paidServiceRows = new StringBuilder();
            foreach (var svc in fin?.FinancialDataStudentPaidService ?? [])
            {
                paidServiceRows.Append(
                    $"<tr>" +
                    $"<td class=\"bi-ar\">:{svc.TuitionFeesPaidServiceName}</td>" +
                    $"<td class=\"bi-val\">{svc.Amount.ToString("F2")} {currency}</td>" +
                    $"<td class=\"bi-en\">{svc.TuitionFeesPaidServiceName}:</td>" +
                    $"</tr>");
            }

            var academicSubSystemsBadges = string.Join("",
                d.AcademicSubSystem?.Select(a =>
                    $"<span style=\"display:inline-block;background:#1a5c35;color:#fff;" +
                    $"padding:2px 10px;border-radius:4px;margin-inline-end:6px;font-size:11px;\">" +
                    $"{a.AcademicSubSystemName}</span>") ?? []);

            // ── Installments rows ────────────────────────────────
            var installmentRows = new StringBuilder();
            int rowIdx = 1;
            foreach (var i in pay?.Installments ?? [])
            {
                installmentRows.Append(
                    $"<tr>" +
                    $"<td>{rowIdx++}</td>" +
                    $"<td>{i.DueDate.ToString("dd-MM-yyyy")}</td>" +
                    $"<td>-</td>" +
                    $"<td>{i.Value.ToString("F2")} {currency}</td>" +
                    $"</tr>");
            }

            // ── Withdrawal rows ──────────────────────────────────
            var wdBefore = new StringBuilder();
            var wdAfter = new StringBuilder();
            foreach (var w in d.WithdrawalPeriods ?? [])
            {
                var semesterName = w.Semester.Localize(lang);
                var row =
                    $"<tr>" +
                    $"<td>{semesterName}</td>" +
                    $"<td>{w.WithdrawalPeriodText}</td>" +
                    $"<td>{w.AdminFeeDiscountPercentage.ToString("F2")}%</td>" +
                    $"<td>{w.TotalFees.ToString("F2")}</td>" +
                    $"<td>{w.TotalFees.ToString("F2")} {currency}</td>" +
                    $"</tr>";

                if (w.WithdrawalTime == WithdrawalTime.BeforeSemesterStart)
                    wdBefore.Append(row);
                else
                    wdAfter.Append(row);
            }

            var wdBeforeContent = wdBefore.Length > 0
                ? wdBefore.ToString()
                : "<tr><td colspan=\"5\" style=\"text-align:center;color:#aaa;\">-</td></tr>";

            var wdAfterContent = wdAfter.Length > 0
                ? wdAfter.ToString()
                : "<tr><td colspan=\"5\" style=\"text-align:center;color:#aaa;\">-</td></tr>";

            // ── Signature Block ──────────────────────────────────
            var signatureBlock = "";
            if (d.Signature?.IsSigned == true)
            {
                var signerName = d.Signature.SignerName ?? "";
                var signedAt = d.Signature.SignedAt.ToString("dd/MM/yyyy");
                signatureBlock =
                "<div class=\"section-group\" style=\"padding:24px 24px 16px;\">" +
                "<table width=\"100%\" cellpadding=\"0\" cellspacing=\"0\"><tr>" +

                // يمين — توقيع فوق الخط ثم الاسم تحته
                "<td width=\"50%\" style=\"text-align:right;padding:0 12px;\">" +
                "<div style=\"display:inline-block;min-width:220px;text-align:right;\">" +
                "<div style=\"font-size:12px;color:#555;margin-bottom:8px;\">توقيع الطرف الثاني</div>" +
                "<div style=\"border-top:2px solid #1a5c35;\"></div>" +
                $"<div style=\"font-size:13px;font-weight:bold;color:#1a1a1a;margin-top:6px;\">{signerName}</div>" +
                "</div></td>" +

                // يسار — ✓ تم التوقيع
                "<td width=\"50%\" style=\"text-align:left;padding:0 12px;vertical-align:bottom;\">" +
                "<span style=\"font-size:11px;color:#1a5c35;font-weight:bold;\">&#10003; تم التوقيع إلكترونياً عبر المنصة</span>" +
                "</td></tr></table></div>";
            }

            // ── QR Code ──────────────────────────────────
            var qrImg = !string.IsNullOrWhiteSpace(d.QrCodeBase64)
            ? $"""
              <div style="text-align:center;">
                  <img src="data:image/png;base64,{d.QrCodeBase64}" 
                       style="width:80px;height:80px;" alt="QR"/>
                  <div style="font-size:9px;color:#888;margin-top:2px;">امسح للتحقق من العقد</div>
              </div>
              """
            : "";

            // ── pre-format باقي المتغيرات ────────────────────────
            var schoolName = d.SchoolName ?? "";
            var place = d.Place ?? "";
            var contractNumber = d.ContractNumber ?? "";
            var gradeName = d.GradeName ?? "";
            var parentName = sp?.ParentName ?? "";
            var parentNatId = sp?.ParentNationalId ?? "";
            var parentMobile = sp?.MobileNumber ?? "";
            var parentEmail = sp?.Email ?? "";
            var parentNat = sp?.LKCountryName ?? "";
            var relType = sp?.RelationshipType?.Localize(lang) ?? "";
            var studentName = st?.StudentName ?? "";
            var classroomName = st?.ClassroomName ?? "";
            var studentNat = st?.NationalityName ?? "";
            var studentNatId = st?.StudentNationalId ?? "";
            var fpDesc = fp?.Description.Localize(lang) ?? "";
            var fpComReg = fp?.CommercialRegister ?? "";
            var fpTax = fp?.TaxNumber ?? "";
            var fpAddr = fp?.NationalAddress ?? "";
            var fpRepName = fp?.RepresentativeName ?? "";
            var fpRepPos = fp?.RepresentativePosition ?? "";
            var fpRepDoc = string.IsNullOrWhiteSpace(fp?.RepresentativeDocument)
                ? ""
                : Path.GetFileName(fp.RepresentativeDocument);
            var fpMobile = fp?.MobileNumber ?? "";
            var fpPhone = fp?.PhoneNumber ?? "";
            var fpEmail = fp?.Email ?? "";
            var fpIdType = fp?.IdentityType.Localize(lang) ?? "";

            var html = """
            <!DOCTYPE html>
            <html lang="ar" dir="rtl">
            <head>
            <meta charset="UTF-8">
            <title>العقد الموحد لتسجيل طالب في المدرسة</title>
            <style>
              * { box-sizing: border-box; }
              body {
                font-family: 'Cairo', 'Segoe UI', 'Tahoma', Arial, sans-serif;
                background: #fff; color: #1a1a1a;
                font-size: 13px; line-height: 1.7;
                direction: rtl; margin: 0; padding: 0;
              }
              p, td, th, div, span { direction: rtl; }
              .bi-en, .header-date, .fin-val { direction: ltr; }
              table { border-spacing: 0; }
              td, th { padding: 6px 8px; }
              .bi-en { padding-left: 10px; }
              .bi-ar { padding-right: 10px; }
              .bi-val { padding: 0 10px; }
              p { margin-bottom: 6px; }
              .header-table { width: 100%; border-bottom: 2px solid #d4e4d8; padding: 16px 24px; }
              .logo-box { background: #1a5c35; color: #fff; font-size: 18px; font-weight: bold;
                          padding: 8px 14px; border-radius: 6px; display: inline-block; }
              .header-title { font-size: 13px; color: #1a5c35; font-weight: bold; text-align: center; }
              .header-date  { font-size: 11px; color: #555; text-align: left; direction: ltr; }
              .school-section { padding: 14px 24px 8px; text-align: right; background: #fff; }
              .school-name-label { font-size: 16px; font-weight: bold; color: #1a5c35; display: block; }
              .school-address { font-size: 12px; color: #555; }
              .section-header {
                background: #1a5c35; color: #fff; font-size: 13px;
                font-weight: bold; padding: 7px 20px; text-align: center;
                margin-top: 6px; margin-bottom: 0;
                page-break-after: avoid; break-after: avoid;
              }
              .data-block, .bi-block, .fin-block, .pay-block, .article-block { padding: 6px 20px; }
              .data-tbl { width: 100%; border-collapse: collapse; }
              .data-tbl td { padding: 4px; border-bottom: 1px solid #d4e4d8; font-size: 12px; }
              .data-tbl tr:last-child td { border-bottom: none; }
              .lbl { color: #555; text-align: right; width: 45%; }
              .val { font-weight: bold; color: #1a1a1a; text-align: right; width: 55%; }
              .tag-value { background: #f0f7f2; color: #1a5c35; font-weight: bold;
                           padding: 2px 8px; border-radius: 3px; font-size: 12px; }
              td { vertical-align: middle; word-break: break-word; }
              .bi-block { padding: 10px 24px; background: #fff; }
              .bi-tbl { width: 100%; border-collapse: collapse; }
              .bi-tbl td { padding: 4px 6px; border-bottom: 1px solid #d4e4d8; font-size: 12px; vertical-align: middle; }
              .bi-tbl tr:last-child td { border-bottom: none; }
              .bi-en  { color: #555; text-align: left;   direction: ltr; width: 33%; }
              .bi-val { font-weight: bold; color: #1a1a1a; text-align: center; width: 34%; }
              .bi-ar  { color: #555; text-align: right;  direction: rtl; width: 33%; }
              .pay-block { padding: 12px 24px 16px; }
              .pay-tbl, .wd-tbl { width: 100%; border-collapse: collapse; font-size: 12px; text-align: center; }
              .wd-tbl { margin: 8px 0; }
              .pay-tbl thead tr, .wd-tbl thead tr { background: #1a5c35; color: #fff; }
              .pay-tbl thead th, .wd-tbl thead th { padding: 8px 6px; font-weight: bold; border: 1px solid #0f3d22; }
              .pay-tbl tbody tr:nth-child(even), .wd-tbl tbody tr:nth-child(even) { background: #f0f7f2; }
              .pay-tbl tbody tr:nth-child(odd),  .wd-tbl tbody tr:nth-child(odd)  { background: #fff; }
              .pay-tbl tbody td, .wd-tbl tbody td { padding: 7px 6px; border: 1px solid #d4e4d8; }
              .article-block { padding: 14px 24px; background: #fff; }
              .article-text { font-size: 12px; color: #1a1a1a; line-height: 1.6; text-align: justify; direction: rtl; margin-bottom: 4px; }
              .article-text:last-child { margin-bottom: 0; }
              .section-group { page-break-inside: avoid; break-inside: avoid; }
            </style>
            </head>
            <body>

            <table class="header-table" cellpadding="0" cellspacing="0" width="100%">
              <tr>
                <td width="15%" valign="middle">
                  <div style="display:inline-flex;align-items:center;gap:8px;direction:ltr;">
                    <div style="background:#1a5c35;width:34px;height:34px;border-radius:8px;
                                display:flex;align-items:center;justify-content:center;
                                font-size:15px;font-weight:bold;color:#fff;flex-shrink:0;">
                      C
                    </div>
                    <span style="font-size:15px;font-weight:bold;color:#1a1a1a;letter-spacing:-0.3px;">
                      Class<span style="color:#1a5c35;">ti</span>
                    </span>
                  </div>
                </td>
                <td width="55%" valign="middle" align="center">
                  <div class="header-title">العقد الموحد لتسجيل طالب/ة في المدرسة</div>
                </td>
                <td width="30%" valign="middle" align="left">
                  <div class="header-date">تاريخ إبرام العقد: [[TODAY]]</div>
                </td>
              </tr>
            </table>

            <div class="school-section">
              <span class="school-name-label">[[SCHOOL_NAME]]</span>
              <span class="school-address">[[PLACE]]</span>
            </div>

            <div class="section-group">
              <div class="section-header">بيانات العقد</div>
              <div class="data-block">
                <table class="data-tbl" cellpadding="0" cellspacing="0">
                  <tr><td class="lbl">رقم العقد:</td><td class="val"><span class="tag-value">[[CONTRACT_NUMBER]]</span></td></tr>
                  <tr><td class="lbl">نوع العقد:</td><td class="val">أساسي</td></tr>
                  <tr><td class="lbl">مكان إبرام العقد:</td><td class="val">[[PLACE]]</td></tr>
                  <tr><td class="lbl">فصل دراسي:</td><td class="val">العام الدراسي كاملاً - [[HIJRI]]</td></tr>
                </table>
              </div>
            </div>

            <div class="section-group">
              <div class="section-header">بيانات البرنامج التعليمي للعام الدراسي</div>
              <div class="data-block">
                <table class="data-tbl" cellpadding="0" cellspacing="0">
                  <tr><td class="lbl">المرحلة الدراسية:</td><td class="val">[[GRADE_NAME]]</td></tr>
                  <tr><td class="lbl">نوع التعليم:</td><td class="val">[[ACADEMIC_BADGES]]</td></tr>
                  <tr><td class="lbl">الخدمات الإضافية:</td><td class="val">[[PAID_SERVICES]]</td></tr>
                </table>
              </div>
            </div>

            <div class="section-group">
              <div class="section-header">بيانات الطرف الأول</div>
              <div class="bi-block">
                <table class="bi-tbl" cellpadding="0" cellspacing="0">
                  <tr><td class="bi-ar">اسم المنشأة التعليمية (المدرسة)</td><td class="bi-val">[[SCHOOL_NAME]]</td><td class="bi-en">Institute Name (School)</td></tr>
                  <tr><td class="bi-ar">الوصف (شركة / مؤسسة)</td><td class="bi-val">[[FP_DESC]]</td><td class="bi-en">Description (Company/Establishment)</td></tr>
                  <tr><td class="bi-ar">رقم التسجيل التجاري</td><td class="bi-val">[[FP_COM_REG]]</td><td class="bi-en">Commercial Registration No</td></tr>
                  <tr><td class="bi-ar">الرقم الضريبي</td><td class="bi-val">[[FP_TAX]]</td><td class="bi-en">Tax Number</td></tr>
                  <tr><td class="bi-ar">العنوان الوطني المختصر</td><td class="bi-val">[[FP_ADDR]]</td><td class="bi-en">National Address</td></tr>
                  <tr><td class="bi-ar">اسم ممثل المنشأة التعليمية في العقد</td><td class="bi-val">[[FP_REP_NAME]]</td><td class="bi-en">Institute Representative Name</td></tr>
                  <tr><td class="bi-ar">صفة ممثل المنشأة التعليمية</td><td class="bi-val">[[FP_REP_POS]]</td><td class="bi-en">Institute Rep Authority</td></tr>
                  <tr><td class="bi-ar">مستند الصفة</td><td class="bi-val">[[FP_REP_DOC]]</td><td class="bi-en">Authorized by</td></tr>
                  <tr><td class="bi-ar">رقم الجوال</td><td class="bi-val">[[FP_MOBILE]]</td><td class="bi-en">Mobile</td></tr>
                  <tr><td class="bi-ar">الهاتف</td><td class="bi-val">[[FP_PHONE]]</td><td class="bi-en">Phone</td></tr>
                  <tr><td class="bi-ar">البريد الإلكتروني</td><td class="bi-val">[[FP_EMAIL]]</td><td class="bi-en">Email</td></tr>
                  <tr><td class="bi-ar">نوع الهوية</td><td class="bi-val">[[FP_ID_TYPE]]</td><td class="bi-en">ID Type</td></tr>
                </table>
              </div>
            </div>

            <div class="section-group">
              <div class="section-header">بيانات الطرف الثاني</div>
              <div class="bi-block">
                <table class="bi-tbl" cellpadding="0" cellspacing="0">
                  <tr><td class="bi-ar">إسم الطرف الثاني</td><td class="bi-val">[[PARENT_NAME]]</td><td class="bi-en">Guardian Name</td></tr>
                  <tr><td class="bi-ar">صفته</td><td class="bi-val">ولي الأمر</td><td class="bi-en">Guardian Legal Relation</td></tr>
                  <tr><td class="bi-ar">صلة القرابة بالطالب / الطالبة</td><td class="bi-val">[[REL_TYPE]]</td><td class="bi-en">Relation Type</td></tr>
                  <tr><td class="bi-ar">رقم الهوية</td><td class="bi-val">[[PARENT_NAT_ID]]</td><td class="bi-en">ID/Iqama</td></tr>
                  <tr><td class="bi-ar">رقم الجوال</td><td class="bi-val">[[PARENT_MOBILE]]</td><td class="bi-en">Mobile</td></tr>
                  <tr><td class="bi-ar">الجنسية</td><td class="bi-val">[[PARENT_NAT]]</td><td class="bi-en">Nationality</td></tr>
                  <tr><td class="bi-ar">البريد الإلكتروني</td><td class="bi-val">[[PARENT_EMAIL]]</td><td class="bi-en">Email</td></tr>
                </table>
              </div>
            </div>

            <div class="section-group">
              <div class="section-header">بيانات الطالب المدرسية</div>
              <div class="bi-block">
                <table class="bi-tbl" cellpadding="0" cellspacing="0">
                  <tr><td class="bi-ar">اسم الطالب / الطالبة</td><td class="bi-val">[[STUDENT_NAME]]</td><td class="bi-en">Student name</td></tr>
                  <tr><td class="bi-ar">المرحلة الدراسية</td><td class="bi-val">[[GRADE_NAME]]</td><td class="bi-en">Educational Level</td></tr>
                  <tr><td class="bi-ar">الصف الدراسي</td><td class="bi-val">[[CLASSROOM]]</td><td class="bi-en">Classroom</td></tr>
                  <tr><td class="bi-ar">الجنسية</td><td class="bi-val">[[STUDENT_NAT]]</td><td class="bi-en">Nationality</td></tr>
                  <tr><td class="bi-ar">رقم الهوية</td><td class="bi-val">[[STUDENT_NAT_ID]]</td><td class="bi-en">IQ / Iqama Number</td></tr>
                  <tr><td class="bi-ar">هل الطالب من ذوي الاحتياجات الخاصة؟</td><td class="bi-val">[[DISABILITY]]</td><td class="bi-en">Student with special needs?</td></tr>
                </table>
              </div>
            </div>

            <div class="section-group">
              <div class="section-header">بيانات المالية و وسيلة الدفع</div>
              <div class="bi-block">
                <table class="bi-tbl" cellpadding="0" cellspacing="0">
                  <tr><td class="bi-ar">رسوم الدراسة (شاملة الكتب)</td><td class="bi-val">[[TUITION]] [[CURRENCY]]</td><td class="bi-en">Tuition Fee (Books fee included)</td></tr>
                  [[PAID_SERVICE_ROWS]]
                  <tr><td class="bi-ar">الرسوم الإدارية</td><td class="bi-val">[[ADMIN_FEES]] [[CURRENCY]]</td><td class="bi-en">Administrative Fee</td></tr>
                  <tr><td class="bi-ar">ضريبة القيمة المضافة ([[VAT_RATE]]%):</td><td class="bi-val">[[VAT_AMT]] [[CURRENCY]]</td><td class="bi-en">VAT ([[VAT_RATE]]%):</td></tr>
                  <tr style="background:#f0f7f2;">
                    <td class="bi-ar" style="font-weight:bold;color:#1a5c35;">إجمالي الرسوم شامل الضريبة:</td>
                    <td class="bi-val" style="font-size:14px;color:#1a5c35;">[[TOTAL]] [[CURRENCY]]</td>
                    <td class="bi-en" style="font-weight:bold;color:#1a5c35;">Total Fees (Included VAT)</td>
                  </tr>
                  <tr><td class="bi-ar">إجمالي الرسوم كتابة</td><td class="bi-val">[[TOTAL_TEXT]]</td><td class="bi-en">Total fees in Writing</td></tr>
                  <tr><td class="bi-ar">وسيلة الدفع</td><td class="bi-val">[[PAY_METHOD]]</td><td class="bi-en">Payment Method</td></tr>
                </table>
              </div>
            </div>

            <div class="section-group">
              <div class="section-header">بيانات سداد الدفعات و تواريخ الاستحقاق</div>
              <div class="pay-block">
                <table class="pay-tbl" cellpadding="0" cellspacing="0">
                  <thead><tr><th>الرقم المسلسل</th><th>تاريخ الاستحقاق</th><th>نهاية تاريخ الاستحقاق</th><th>القيمة</th></tr></thead>
                  <tbody>[[INSTALLMENT_ROWS]]</tbody>
                </table>
              </div>
            </div>

            <div class="section-group">
              <div class="section-header">المادة الأولى</div>
              <div class="article-block">
                <p class="article-text">تعد البيانات المحددة في البنود من (1 إلى 7) أعلاه و الملحق أدناه جزءًا لا يتجزأ من هذا العقد ومفسيراً ومكملاً له</p>
              </div>
            </div>
            <div class="section-group">
              <div class="section-header">المادة الثانية: محل العقد</div>
              <div class="article-block">
                <p class="article-text">اتفق الطرفان على أن يقدم الطرف الأول رقم (2) للطالب/ـة المحددة بياناته/ـا في البند (5). وفقاً للأحكام و الشروط و الالتزامات المنصوص عليها في هذا العقد</p>
              </div>
            </div>
            <div class="section-group">
              <div class="section-header">المادة الثالثة: سريان العقد</div>
              <div class="article-block">
                <p class="article-text">يسري هذا العقد من تاريخ بداية العام الدراسي ويكون ملزماً للطرفين و ينتهي بنهاية العام الدراسي</p>
              </div>
            </div>
            <div class="section-group">
              <div class="section-header">المادة الرابعة: سداد الرسوم الدراسية</div>
              <div class="article-block">
                <p class="article-text">1/4 إجمالي الرسوم [[TOTAL]] [[CURRENCY]]. يلتزم الطرف الثاني بدفعها للطرف الأول في تاريخ الاستحقاق عبر وسيلة الدفع المعتمدة وبحسب ما هو محدد في البند رقم (7) من هذا العقد.</p>
                <p class="article-text">2/4 اتفق الطرفان على منح الطرف الثاني مهلة لسداد الدفعة المستحقة حسب جدول الدفعات الموضح في البند رقم (7) من هذا العقد. قبل اتخاذ أي إجراءات بموجب الفقرة (1/2) من المادة الثانية عشر من هذا العقد.</p>
              </div>
            </div>
            <div class="section-group">
              <div class="section-header">المادة الخامسة: التزامات الطرف الأول</div>
              <div class="article-block">
                <p class="article-text">يلتزم الطرف الأول بالآتي:</p>
                <p class="article-text">1/5 استصدار كافة التراخيص اللازمة حسب اشتراطات ولوائح وزارة التعليم.</p>
                <p class="article-text">2/5 تقديم البرنامج التعليمي للطالب الموضح في البند رقم (2) ويشمل ذلك توفير الكتب الدراسية. حسب أنظمة ولوائح وتعاميم وزارة التعليم</p>
                <p class="article-text">3/5 تقديم الخدمات الإضافية المنصوص عليها في البند رقم (2)</p>
                <p class="article-text">4/5 تسليم الشهادات الدراسية للطالب في كل الأحوال وبغض النظر عن الالتزام بسداد الرسوم الدراسية.</p>
                <p class="article-text">5/5 عدم منع الطالب من الحضور إلى الصفوف الدراسية نتيجة لظروفه الطارئة بعد نهاية مهلة السداد الواردة في البند (7).</p>
              </div>
            </div>
            <div class="section-group">
              <div class="section-header">المادة السادسة: التزامات الطرف الثاني</div>
              <div class="article-block">
                <p class="article-text">يلتزم الطرف الثاني بالآتي:</p>
                <p class="article-text">1/6 دفع إجمالي الرسوم الواردة في البند رقم (7) عبر المنصة في التواريخ المتفق عليها حسب البند رقم (7) من هذا العقد.</p>
                <p class="article-text">2/6 تسليم كافة الوثائق المطلوبة حسب متطلبات وزارة التعليم والخاصة بالطالب خلال مدة 7 أيام من تاريخ طلب الطرف الأول لها عبر المنصة.</p>
                <p class="article-text">3/6 اتخاذ الإجراءات اللازمة للتنفيذ بأنظمة وزارة التعليم ولوائح وتعليمات المدارس الأهلية وما تتضمنه قواعد السلوك والمواظبة المعتمدة.</p>
              </div>
            </div>
            <div class="section-group">
              <div class="section-header">المادة السابعة: شروط وأحكام العدول عن الدراسة</div>
              <div class="article-block">
                <p class="article-text">1/7 في حال العدول عن الدراسة قبل بداية العام / الفصل الدراسي تكون نسبة الخصم من إجمالي الرسوم وفق الجدول الآتي:</p>
              </div>
            </div>
            <div class="section-group">
              <div class="section-header">العدول قبل بداية الفصل الدراسي</div>
              <div class="pay-block">
                <table class="wd-tbl" cellpadding="0" cellspacing="0">
                  <thead><tr><th>الفصل الدراسي</th><th>فترة العدول</th><th>نسبة خصم الرسوم الإدارية</th><th>قيمة الخصم</th><th>إجمالي الرسوم</th></tr></thead>
                  <tbody>[[WD_BEFORE]]</tbody>
                </table>
              </div>
            </div>
            <div class="section-group">
              <div class="section-header">العدول بعد بداية الفصل الدراسي</div>
              <div class="pay-block">
                <table class="wd-tbl" cellpadding="0" cellspacing="0">
                  <thead><tr><th>الفصل الدراسي</th><th>فترة العدول</th><th>نسبة خصم الرسوم الإدارية</th><th>قيمة الخصم</th><th>إجمالي الرسوم</th></tr></thead>
                  <tbody>[[WD_AFTER]]</tbody>
                </table>
              </div>
            </div>
            <div class="article-block">
              <p class="article-text">4/7 يلتزم الطرف الأول برد المبلغ المتبقي من إجمالي الرسوم المدفوعة - مخصوماً منها الرسوم الإدارية الواردة في الفقرة (1/7) - عبر المنصة خلال مدة 15 يوم من تاريخ طلب العدول.</p>
              <p class="article-text">5/7 في حال العدول بعد الفترة المشار إليها في الفقرة (3/7) من بدء الفصل الدراسي، تكون الرسوم غير مستردة للفصل الذي عدل عنه.</p>
            </div>
            <div class="section-group">
              <div class="section-header">المادة الثامنة: القوة القاهرة</div>
              <div class="article-block">
                <p class="article-text">1/8 في حال تعرض أي من الطرفين للقوة القاهرة، فيلتزم الطرف المتأثر بإشعار الطرف الآخر عبر المنصة خلال مدة أقصاها 30 يوم من تاريخ التعرض للقوة القاهرة.</p>
                <p class="article-text">2/8 يلتزم الطرف الذي تعرض للقوة القاهرة ببذل الجهود المعقولة للوفاء بالتزاماته والبحث عن بدائل أخرى لاستكمال تنفيذ التزاماته.</p>
                <p class="article-text">3/8 يجوز للطرفين إنهاء العقد بالتراضي عبر المنصة.</p>
              </div>
            </div>
            <div class="section-group">
              <div class="section-header">المادة التاسعة: فسخ العقد</div>
              <div class="article-block">
                <p class="article-text">1/9 يجوز لأي طرف طلب فسخ هذا العقد في حال إخلال الطرف الآخر بأحد التزاماته بعد إعذاره ومضي مدة 30 يوم دون تصحيح.</p>
                <p class="article-text">2/9 لا يؤثر فسخ العقد على الحقوق والالتزامات التي ترتبت على طرفيه خلال مدة سريانه.</p>
              </div>
            </div>
            <div class="section-group">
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
            </div>
            <div class="section-group">
              <div class="section-header">المادة الحادية عشرة: آثار انتهاء العقد</div>
              <div class="article-block">
                <p class="article-text">1/11 يلتزم الطرف الأول برد ما تبقى من إجمالي الرسوم المدفوعة عند تحقق أي من الحالات المنصوص عليها في الفقرات (4) و (5) و (6) من المادة العاشرة، وذلك خلال 25 يوم من وقوع الحالة.</p>
                <p class="article-text">2/11 يلتزم الطرف الأول بتسليم الطرف الثاني كافة الوثائق والشهادات والنتائج خلال مدة 25 يوماً من تاريخ وقوع أي من الحالات المنصوص عليها في المادة العاشرة.</p>
              </div>
            </div>
            <div class="section-group">
              <div class="section-header">المادة الثانية عشرة: النظام واجب التطبيق وتسوية النزاعات</div>
              <div class="article-block">
                <p class="article-text">1/12 يخضع العقد وفقاً للأنظمة واللوائح المعمول بها في المملكة العربية السعودية.</p>
                <p class="article-text">2/12 يُعد هذا العقد سنداً تنفيذياً، وينعقد الاختصاص لمحكمة التنفيذ فيما يخص: الفقرة (1) من المادة السادسة، والفقرة (2) من المادة السابعة في حال العدول قبل بدء العام الدراسي، والفقرة (3) من المادة السابعة في حال العدول بعد بدء الفصل الدراسي.</p>
                <p class="article-text">3/12 فيما عدا ذلك، فإن أي نزاع يُحل بالطرق الودية خلال (30) يوماً، وإلا رُفعت الدعوى أمام المحكمة المختصة في المملكة العربية السعودية.</p>
              </div>
            </div>
            <div class="section-group">
              <div class="section-header">المادة الثالثة عشرة: العنوان الرسمي والمراسلات</div>
              <div class="article-block">
                <p class="article-text">تتم الإخطارات والإشعارات من خلال المنصة، ويحق للطرفين توجيه الإشعارات بواسطة العنوان الوطني أو البريد المسجل أو البريد الإلكتروني في حال عدم توفر خدمات المنصة.</p>
              </div>
            </div>
            <div class="section-group">
              <div class="section-header">المادة الرابعة عشرة: التاريخ المعمول به</div>
              <div class="article-block">
                <p class="article-text">يعمل بالتاريخ (الميلادي) في جميع ما يتعلق بتنفيذ هذا العقد</p>
              </div>
            </div>
            <div class="section-group">
              <div class="section-header">المادة الخامسة عشرة: لغة العقد</div>
              <div class="article-block">
                <p class="article-text">تعتبر اللغة العربية هي اللغة المعتمدة في تفسير وتنفيذ هذا العقد، وفي حال وجود اختلاف، فإن النص العربي هو المعتمد.</p>
              </div>
            </div>
            <div class="section-group">
              <div class="section-header">المادة السادسة عشرة: نسخ العقد</div>
              <div class="article-block">
                <p class="article-text">حُرر هذا العقد إلكترونياً ومصادقاً عليه من أطراف العقد عبر الوسائل الإلكترونية المعتمدة وقد تسلم كل طرف نسخته إلكترونياً للعمل بموجبها.</p>
              </div>
            </div>

            <div class="section-group">
              <div class="section-header">ملحق التعريفات</div>
              <div class="data-block">
                <table class="data-tbl" cellpadding="0" cellspacing="0">
                  <tr><td colspan="2" style="padding:8px 4px 4px;font-weight:bold;color:#1a5c35;font-size:13px;border-bottom:1px solid #d4e4d8;">المنصة / منصة:</td></tr>
                  <tr><td colspan="2" class="val" style="font-weight:normal;padding-bottom:10px;">المنصة الإلكترونية الموحدة التي يتم من خلالها إنشاء وتوثيق عقود تسجيل طالب أو طالبة لدى المنشأة التعليمية.</td></tr>
                  <tr><td colspan="2" style="padding:8px 4px 4px;font-weight:bold;color:#1a5c35;font-size:13px;border-bottom:1px solid #d4e4d8;">العام الدراسي:</td></tr>
                  <tr><td colspan="2" class="val" style="font-weight:normal;padding-bottom:10px;">يقصد به العام الدراسي الموضح في البند رقم (1) حسب التقويم الدراسي المعتمد من وزارة التعليم.</td></tr>
                  <tr><td colspan="2" style="padding:8px 4px 4px;font-weight:bold;color:#1a5c35;font-size:13px;border-bottom:1px solid #d4e4d8;">الفصل الدراسي:</td></tr>
                  <tr><td colspan="2" class="val" style="font-weight:normal;padding-bottom:10px;">يقصد به الفصل الدراسي الموضح في البند رقم (1) حسب التقويم الدراسي المعتمد من وزارة التعليم.</td></tr>
                  <tr><td colspan="2" style="padding:8px 4px 4px;font-weight:bold;color:#1a5c35;font-size:13px;border-bottom:1px solid #d4e4d8;">البرنامج التعليمي:</td></tr>
                  <tr><td colspan="2" class="val" style="font-weight:normal;padding-bottom:10px;">يقصد به الخدمة التعليمية التي يقدمها الطرف الأول وفق التقويم المعتمد من وزارة التعليم.</td></tr>
                  <tr><td colspan="2" style="padding:8px 4px 4px;font-weight:bold;color:#1a5c35;font-size:13px;border-bottom:1px solid #d4e4d8;">إجمالي الرسوم:</td></tr>
                  <tr><td colspan="2" class="val" style="font-weight:normal;padding-bottom:10px;">هي الرسوم التي يدفعها الطرف الثاني مقابل البرنامج التعليمي شاملة ضريبة القيمة المضافة وكافة الرسوم الأخرى.</td></tr>
                  <tr><td colspan="2" style="padding:8px 4px 4px;font-weight:bold;color:#1a5c35;font-size:13px;border-bottom:1px solid #d4e4d8;">القوة القاهرة:</td></tr>
                  <tr><td colspan="2" class="val" style="font-weight:normal;padding-bottom:10px;">كل حدث خارج عن إرادة أي من الطرفين لا يمكن توقعه عند إبرام العقد، ويمنعه من تنفيذ أي من التزاماته الواردة في هذا العقد.</td></tr>
                  <tr><td colspan="2" style="padding:8px 4px 4px;font-weight:bold;color:#1a5c35;font-size:13px;border-bottom:none;">الجهة المختصة:</td></tr>
                  <tr><td colspan="2" class="val" style="font-weight:normal;padding-bottom:16px;">وزارة التعليم والجهات التنظيمية والجهات القضائية وأي جهة مختصة أخرى.</td></tr>
                </table>
              </div>
            </div>

            [[SIGNATURE_BLOCK]]

            <div style="padding:16px 24px 20px; display:flex; 
                        justify-content:space-between; align-items:flex-end;">
                <div>[[QR_IMG]]</div>
                <div style="text-align:left;direction:ltr;font-size:11px;color:#555;line-height:1.8;">
                    رقم العقد: [[CONTRACT_NUMBER]]<br/>
                    تاريخ الإصدار: [[TODAY]]
                </div>
            </div>

            </body>
            </html>
            """;

            // ── Replace كل الـ placeholders ──────────────────────
            return html
                .Replace("[[TODAY]]", today)
                .Replace("[[HIJRI]]", hijriDisplay)
                .Replace("[[SCHOOL_NAME]]", schoolName)
                .Replace("[[PLACE]]", place)
                .Replace("[[CONTRACT_NUMBER]]", contractNumber)
                .Replace("[[GRADE_NAME]]", gradeName)
                .Replace("[[ACADEMIC_BADGES]]", academicSubSystemsBadges)
                .Replace("[[PAID_SERVICES]]", paidServices)
                .Replace("[[FP_DESC]]", fpDesc)
                .Replace("[[FP_COM_REG]]", fpComReg)
                .Replace("[[FP_TAX]]", fpTax)
                .Replace("[[FP_ADDR]]", fpAddr)
                .Replace("[[FP_REP_NAME]]", fpRepName)
                .Replace("[[FP_REP_POS]]", fpRepPos)
                .Replace("[[FP_REP_DOC]]", fpRepDoc)
                .Replace("[[FP_MOBILE]]", fpMobile)
                .Replace("[[FP_PHONE]]", fpPhone)
                .Replace("[[FP_EMAIL]]", fpEmail)
                .Replace("[[FP_ID_TYPE]]", fpIdType)
                .Replace("[[PARENT_NAME]]", parentName)
                .Replace("[[REL_TYPE]]", relType)
                .Replace("[[PARENT_NAT_ID]]", parentNatId)
                .Replace("[[PARENT_MOBILE]]", parentMobile)
                .Replace("[[PARENT_NAT]]", parentNat)
                .Replace("[[PARENT_EMAIL]]", parentEmail)
                .Replace("[[STUDENT_NAME]]", studentName)
                .Replace("[[CLASSROOM]]", classroomName)
                .Replace("[[STUDENT_NAT]]", studentNat)
                .Replace("[[STUDENT_NAT_ID]]", studentNatId)
                .Replace("[[DISABILITY]]", hasDisabilityText)
                .Replace("[[CURRENCY]]", currency)
                .Replace("[[TUITION]]", tuitionStr)
                .Replace("[[ADMIN_FEES]]", adminStr)
                .Replace("[[VAT_RATE]]", vatRateStr)
                .Replace("[[VAT_AMT]]", vatAmtStr)
                .Replace("[[TOTAL]]", totalStr)
                .Replace("[[TOTAL_TEXT]]", totalText)
                .Replace("[[PAY_METHOD]]", payMethod)
                .Replace("[[PAID_SERVICE_ROWS]]", paidServiceRows.ToString())
                .Replace("[[INSTALLMENT_ROWS]]", installmentRows.ToString())
                .Replace("[[WD_BEFORE]]", wdBeforeContent)
                .Replace("[[WD_AFTER]]", wdAfterContent)
                .Replace("[[SIGNATURE_BLOCK]]", signatureBlock)
                .Replace("[[QR_IMG]]", qrImg);

        }

        // ═══════════════════════════════════════════════════════
        //  BROWSER SINGLETON
        // ═══════════════════════════════════════════════════════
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
