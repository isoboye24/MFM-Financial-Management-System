using MFMFMS.Application.Utilities;

namespace MFMFMS.Application.Features.Documents.Queries.GetDocumentExist
{
    public class GetDocumentExistQuery : IRequest<bool>
    {
        public string Name { get; set; } = string.Empty;
    }
}
