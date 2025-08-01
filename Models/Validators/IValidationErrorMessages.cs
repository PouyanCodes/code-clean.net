
namespace Code.Clean.net.RazorPages.Models.Validators
{
    // ---- Customizable Based On The Project ----

    public interface IValidationErrorMessages
    {
        string InvalidText { get; }
        string InvalidUrl { get; }
        string InvalidSlug { get; }
        string InvalidImage { get; }
        string InvalidPosNumber { get; }
        string RequiredTitle { get; }
        string RequiredIntroduction { get; }
        string RequiredDescription { get; }
        string RequiredSlug { get; }
        string RequiredUrl { get; }
        string RequiredPrice { get; }
        string TitleMaxLengthExceeded(int maxLength);
        string DescriptionMaxLengthExceeded(int maxLength);
        string IntroductionMaxLengthExceeded(int maxLength);
        string SlugMaxLengthExceeded(int maxLength);
        string UrlMaxLengthExceeded(int maxLength);
        string ImageMaxSizeExceeded(int size);
    }

    #region Persian Validation Error Messages

    public class PersianValidationErrorMessages : IValidationErrorMessages
    {
        public string InvalidText { get; } = "از کاراکتر مجاز استفاده کنید";

        public string InvalidUrl { get; } = "لطفا از url معتبر استفاده کنید";

        public string InvalidSlug { get; } = "لطفا از کاراکتر مجاز ( حروف کوچک اینگلیسی بدون فاصله ) استفاده کنید";

        public string InvalidImage { get; } = "لطفا تصویری معتبر وارد کنید";

        public string InvalidPosNumber { get; } = "از اعداد صحیح مثبت استفاده کنید";

        public string RequiredTitle { get; } = "لطفا عنوان را وارد کنید";

        public string RequiredIntroduction { get; } = "لطفا مقدمه را وارد کنید";

        public string RequiredDescription { get; } = "لطفا توضیحات را وارد کنید";

        public string RequiredSlug { get; } = "لطفا نامک را وارد کنید";

        public string RequiredUrl { get; } = "لطفا url را وارد کنید";

        public string RequiredPrice { get; } = "لطفا قیمت را وارد کنید";


        public string TitleMaxLengthExceeded(int maxLength)
        {
            return $"جهت سئوی بهتر از عنوان کمتر از {maxLength} کاراکتر استفاده کنید";
        }

        public string DescriptionMaxLengthExceeded(int maxLength)
        {
            return $"جهت سئوی بهتر از توضیحات کمتر از {maxLength} کاراکتر استفاده کنید";
        }

        public string IntroductionMaxLengthExceeded(int maxLength)
        {
            return $"جهت سئوی بهتر از مقدمه کمتر از {maxLength} کاراکتر استفاده کنید";
        }

        public string SlugMaxLengthExceeded(int maxLength)
        {
            return $"جهت سئوی بهتر از نامک کمتر از {maxLength} کاراکتر استفاده کنید";
        }

        public string UrlMaxLengthExceeded(int maxLength)
        {
            return $"جهت سئوی بهتر از url کمتر از {maxLength} کاراکتر استفاده کنید";
        }

        public string ImageMaxSizeExceeded(int size)
        {
            return $"تصویر شما نباید بیشتر از {size} باشد";
        }
    }

    #endregion

    #region English Validation Error Messages

    public class EnglishValidationErrorMessages : IValidationErrorMessages
    {
        public string InvalidText { get; } = "Please Use Valid Characters";

        public string InvalidUrl { get; } = "Please Use Valid Url";

        public string InvalidSlug { get; } = "Please Use Valid Characters ( Lowercase English Letters Without Spaces )";

        public string InvalidImage { get; } = "Please Use Valid Poster";

        public string InvalidPosNumber { get; } = "Use Positive Whole Numbers";

        public string RequiredTitle { get; } = "Please Enter a Title";

        public string RequiredIntroduction { get; } = "Please Enter an Introduction";

        public string RequiredDescription { get; } = "Please Enter a Description";

        public string RequiredSlug { get; } = "Please Enter a Slug";

        public string RequiredUrl { get; } = "Please Enter a Url";

        public string RequiredPrice { get; } = "Please Enter a Price";

        public string TitleMaxLengthExceeded(int maxLength)
        {
            return $"For Better SEO, Use Less Than {maxLength} Characters For The Title";
        }

        public string DescriptionMaxLengthExceeded(int maxLength)
        {
            return $"For Better SEO, Use Less Than {maxLength} Characters For The Description";
        }

        public string IntroductionMaxLengthExceeded(int maxLength)
        {
            return $"For Better SEO, Use Less Than {maxLength} Characters For The Introduction";
        }

        public string SlugMaxLengthExceeded(int maxLength)
        {
            return $"For Better SEO, Use Less Than {maxLength} Characters For The Slug";
        }

        public string UrlMaxLengthExceeded(int maxLength)
        {
            return $"For Better SEO, Use Less Than {maxLength} Characters For The Url";
        }

        public string ImageMaxSizeExceeded(int size)
        {
            return $"Your Image Must Not Exceed {size}";
        }
    }

    #endregion
}
