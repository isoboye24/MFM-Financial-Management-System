using MFMFMS.Application.Contracts.Persistence;
using MFMFMS.Application.Contracts.Repositories;
using MFMFMS.Application.Exceptions;
using MFMFMS.Application.Utilities;

namespace MFMFMS.Application.Features.Scripture.Commands.PermanentDeleteScripture
{
    public class PermanentDeleteScriptureCommandHandler : IRequestHandler<PermanentDeleteScriptureCommand>
    {
        private readonly IScriptureRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public PermanentDeleteScriptureCommandHandler(IScriptureRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(PermanentDeleteScriptureCommand request)
        {
            var scripture = await _repository.GetById(request.Id);

            if (scripture is null)
            {
                throw new NotFoundException("Scripture not found");
            }

            try
            {
                await _repository.DeletePermanently(scripture);
                await _unitOfWork.Commit();
            }
            catch (Exception)
            {
                await _unitOfWork.Rollback();
                throw;
            }
        }
    }
}
