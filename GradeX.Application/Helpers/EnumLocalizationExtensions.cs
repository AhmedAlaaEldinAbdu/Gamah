namespace GradeX.Application.Helpers
{
    public static class EnumLocalizationExtensions
    {
        // ── Description ──────────────────────────────────────
        public static string Localize(this Description description, AppLanguage lang)
        {
            return description switch
            {
                Description.Company => lang == AppLanguage.Arabic ? "شركة" : "Company",
                Description.Establishment => lang == AppLanguage.Arabic ? "مؤسسة" : "Establishment",
                _ => description.ToString()
            };
        }

        // ── IdentityType ──────────────────────────────────────
        public static string Localize(this IdentityType identityType, AppLanguage lang)
        {
            return identityType switch
            {
                IdentityType.NationalId => lang == AppLanguage.Arabic ? "الرقم القومي" : "National ID",
                IdentityType.Passport => lang == AppLanguage.Arabic ? "جواز السفر" : "Passport",
                IdentityType.DrivingLicense => lang == AppLanguage.Arabic ? "رخصة القيادة" : "Driving License",
                IdentityType.MilitaryId => lang == AppLanguage.Arabic ? "الهوية العسكرية" : "Military ID",
                IdentityType.ResidenceId => lang == AppLanguage.Arabic ? "إقامة للأجانب" : "Residence ID",
                _ => identityType.ToString()
            };
        }

        // ── Semester ──────────────────────────────────────────
        public static string Localize(this Semester semester, AppLanguage lang)
        {
            return semester switch
            {
                Semester.FirstSemester => lang == AppLanguage.Arabic ? "الفصل الدراسي الأول" : "First Semester",
                Semester.SecondSemester => lang == AppLanguage.Arabic ? "الفصل الدراسي الثاني" : "Second Semester",
                _ => semester.ToString()
            };
        }

        // ── RelationshipType ──────────────────────────────────
        public static string Localize(this RelationshipType relationship, AppLanguage lang)
        {
            return relationship switch
            {
                RelationshipType.Father => lang == AppLanguage.Arabic ? "أب" : "Father",
                RelationshipType.Mother => lang == AppLanguage.Arabic ? "أم" : "Mother",
                RelationshipType.Brother => lang == AppLanguage.Arabic ? "أخ" : "Brother",
                RelationshipType.Sister => lang == AppLanguage.Arabic ? "أخت" : "Sister",
                RelationshipType.GrandFather => lang == AppLanguage.Arabic ? "جد" : "Grandfather",
                RelationshipType.GrandMother => lang == AppLanguage.Arabic ? "جدة" : "Grandmother",
                RelationshipType.UncleFromFather => lang == AppLanguage.Arabic ? "عم" : "Paternal Uncle",
                RelationshipType.UncleFromMother => lang == AppLanguage.Arabic ? "خال" : "Maternal Uncle",
                RelationshipType.AuntFromFather => lang == AppLanguage.Arabic ? "عمة" : "Paternal Aunt",
                RelationshipType.AuntFromMother => lang == AppLanguage.Arabic ? "خالة" : "Maternal Aunt",
                _ => relationship.ToString()
            };
        }

        // ── WithdrawalTime ────────────────────────────────────
        public static string Localize(this WithdrawalTime withdrawalTime, AppLanguage lang)
        {
            return withdrawalTime switch
            {
                WithdrawalTime.BeforeSemesterStart => lang == AppLanguage.Arabic ? "قبل بداية الفصل" : "Before Semester Start",
                WithdrawalTime.AfterSemesterStart => lang == AppLanguage.Arabic ? "بعد بداية الفصل" : "After Semester Start",
                _ => withdrawalTime.ToString()
            };
        }
    }
}