using DS.Domain.Constants;
using FluentValidation;

namespace DS.Application.Common.Localization
{
    public static class TranslationRules
    {
        /// <summary>{ uz, uz-Cyrl, ru, en }: o'zbekcha majburiy, noma'lum til kodi taqiqlangan, uzunlik chegarasi</summary>
        public static IRuleBuilderOptions<T, Dictionary<string, string>> TranslatedName<T>(this IRuleBuilder<T, Dictionary<string, string>> rule, int maxLength) =>
            rule.NotNull().WithMessage("Nomini kiriting")
                .Must(TranslationInput.OnlyKnownCodes).WithMessage("Tillar: " + string.Join(", ", LanguageCodes.All))
                .Must(TranslationInput.HasRequiredUz).WithMessage("O'zbekcha (lotin) nom majburiy")
                .Must(v => v == null || v.Values.All(s => (s ?? string.Empty).Trim().Length <= maxLength))
                .WithMessage($"Nom {maxLength} belgidan oshmasin");

        public static IRuleBuilderOptions<T, Dictionary<string, string>?> TranslatedText<T>(this IRuleBuilder<T, Dictionary<string, string>?> rule, int maxLength) =>
            rule.Must(TranslationInput.OnlyKnownCodes).WithMessage("Tillar: " + string.Join(", ", LanguageCodes.All))
                .Must(v => v == null || v.Values.All(s => (s ?? string.Empty).Trim().Length <= maxLength))
                .WithMessage($"Matn {maxLength} belgidan oshmasin");
    }
}
