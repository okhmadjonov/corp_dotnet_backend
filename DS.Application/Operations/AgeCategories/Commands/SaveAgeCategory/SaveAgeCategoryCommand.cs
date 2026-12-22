using DS.Application.Operations.AgeCategories.Common;
using MediatR;

namespace DS.Application.Operations.AgeCategories.Commands.SaveAgeCategory
{
    /// <summary>Yaratish (Id = null) yoki tahrirlash</summary>
    public class SaveAgeCategoryCommand : IRequest<AdminAgeCategoryVm>
    {
        public Guid? Id { get; set; }
        public Guid GenderId { get; set; }
        public Dictionary<string, string> Name { get; set; } = new();
        public int? MinAgeMonths { get; set; }
        public int? MaxAgeMonths { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
