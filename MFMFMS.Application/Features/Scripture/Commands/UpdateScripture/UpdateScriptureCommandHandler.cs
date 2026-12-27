using MFMFMS.Application.Contracts.Persistence;
using MFMFMS.Application.Contracts.Repositories;
using MFMFMS.Application.Exceptions;
using MFMFMS.Application.Utilities;

namespace MFMFMS.Application.Features.Scripture.Commands.UpdateScripture
{
    public class UpdateScriptureCommandHandler : IRequestHandler<UpdateScriptureCommand>
    {
        private readonly IScriptureRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        public UpdateScriptureCommandHandler(IScriptureRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(UpdateScriptureCommand request)
        {
            var scripture = await _repository.GetById(request.Id);

            if (scripture is null)
            {
                throw new NotFoundException("Scripture is required");
            }
            scripture.UpdateScripture(request.ScriptureText);
            scripture.UpdateScriptureReference(request.ScriptureReference);

            try
            {
                await _repository.Update(scripture);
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
