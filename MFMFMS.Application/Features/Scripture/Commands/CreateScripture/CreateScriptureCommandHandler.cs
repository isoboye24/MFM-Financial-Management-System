using MFMFMS.Application.Contracts.Persistence;
using MFMFMS.Application.Contracts.Repositories;
using MFMFMS.Application.Exceptions;
using MFMFMS.Application.Utilities;

namespace MFMFMS.Application.Features.Scripture.Commands.CreateScripture
{
    public class CreateScriptureCommandHandler : IRequestHandler<CreateScriptureCommand, Guid>
    {
        private readonly IScriptureRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateScriptureCommandHandler(IScriptureRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(CreateScriptureCommand request)
        {
            bool exists = await _repository.Exists();

            if (exists)
            {
                throw new CustomValidationException("The scripture already exists.");
            }
            else
            {
                var scripture = new MFMFMS.Domain.Entities.Scripture(request.ScriptureText, request.ScriptureReference);

                try
                {
                    var result = await _repository.Add(scripture);
                    await _unitOfWork.Commit();
                    return result.Id;
                }
                catch (Exception)
                {
                    await _unitOfWork.Rollback();
                    throw;
                }
            }   
        }
    }
}
