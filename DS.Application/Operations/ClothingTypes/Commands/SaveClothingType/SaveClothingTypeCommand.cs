using DS.Application.Operations.ClothingTypes.Common;
using MediatR;

namespace DS.Application.Operations.ClothingTypes.Commands.SaveClothingType
{
    public class SaveClothingTypeCommand : IRequest<AdminClothingTypeVm>
    {
        public Guid? Id { get; set; }
        /// <summary>Bo'sh bo'lsa o'zbekcha nomdan yasaladi</summary>
        public string? Slug { get; set; }
        public Dictionary<string, string> Name { get; set; } = new();
        public int SortOrder { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
