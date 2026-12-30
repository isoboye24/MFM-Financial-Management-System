using MFMFMS.Application.Utilities;

namespace MFMFMS.Application.Features.Categories.Queries.GetCategoryExist
{
    public class GetCategoryExistQuery : IRequest<bool>
    {
        public string Name { get; set; } = string.Empty;
        public Guid? ExcludeId { get; set; }
    }
}
