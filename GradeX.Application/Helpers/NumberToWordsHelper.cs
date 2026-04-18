namespace GradeX.Application.Helpers
{
    public static class NumberToWordsHelper
    {
        /// <summary>
        /// Helper class used to convert numeric values into their equivalent written form
        /// in Arabic or English based on the specified language.
        /// </summary>
        public static string Convert(decimal? number, bool isArabic)
        {
            if (number == null) return "";

            var intNumber = (int)number.Value;

            return isArabic
                ? NumberToArabicWords(intNumber)
                : NumberToEnglishWords(intNumber);
        }

        //English
        private static string NumberToEnglishWords(int number)
        {
            if (number == 0) return "Zero";

            if (number < 0)
                return "Minus " + NumberToEnglishWords(Math.Abs(number));

            string words = "";

            if ((number / 1000) > 0)
            {
                words += NumberToEnglishWords(number / 1000) + " Thousand ";
                number %= 1000;
            }

            if ((number / 100) > 0)
            {
                words += NumberToEnglishWords(number / 100) + " Hundred ";
                number %= 100;
            }

            if (number > 0)
            {
                string[] units = { "Zero","One","Two","Three","Four","Five","Six","Seven","Eight","Nine","Ten",
                               "Eleven","Twelve","Thirteen","Fourteen","Fifteen","Sixteen","Seventeen",
                               "Eighteen","Nineteen" };

                string[] tens = { "Zero", "Ten", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };

                if (number < 20)
                    words += units[number];
                else
                {
                    words += tens[number / 10];
                    if ((number % 10) > 0)
                        words += "-" + units[number % 10];
                }
            }

            return words.Trim();
        }

        //Arabic (simple version)
        private static string NumberToArabicWords(int number)
        {
            string[] units = { "", "واحد", "اثنان", "ثلاثة", "أربعة", "خمسة", "ستة", "سبعة", "ثمانية", "تسعة" };
            string[] tens = { "", "عشرة", "عشرون", "ثلاثون", "أربعون", "خمسون", "ستون", "سبعون", "ثمانون", "تسعون" };

            if (number == 0) return "صفر";

            if (number < 10) return units[number];

            if (number < 100)
            {
                if (number % 10 == 0)
                    return tens[number / 10];

                return units[number % 10] + " و " + tens[number / 10];
            }

            if (number < 1000)
            {
                var hundred = number / 100;
                var remainder = number % 100;

                var hundredText = hundred == 1 ? "مائة" :
                                  hundred == 2 ? "مائتان" :
                                  units[hundred] + " مائة";

                if (remainder == 0)
                    return hundredText;

                return hundredText + " و " + NumberToArabicWords(remainder);
            }

            if (number < 1000000)
            {
                var thousand = number / 1000;
                var remainder = number % 1000;

                var thousandText = thousand == 1 ? "ألف" :
                                   thousand == 2 ? "ألفان" :
                                   NumberToArabicWords(thousand) + " ألف";

                if (remainder == 0)
                    return thousandText;

                return thousandText + " و " + NumberToArabicWords(remainder);
            }

            return number.ToString();
        }
    }
}
