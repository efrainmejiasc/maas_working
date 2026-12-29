using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vettica.Maas.App.BankCo.Business.Exceptions;
using Vettica.Maas.App.BankCo.Business.Interfaces.UserWallet;
using Vettica.Maas.App.BankCo.Constants;
using Vettica.Maas.App.BankCo.Data.ContextDb;
using Vettica.Maas.App.BankCo.Data.IRepositories;
using Vettica.Maas.App.BankCo.Data.ModelsContext;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response.UserWallet;

namespace Vettica.Maas.App.BankCo.Business.Business.UserWallet
{
    public class PostEventCounterBusiness : IPostEventCounterBusiness
    {
        private readonly IEventCounterRepository _eventCounterRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<PostEventCounterBusiness> _logger;

        public PostEventCounterBusiness(IEventCounterRepository eventCounterRepository, 
                                        IHttpContextAccessor httpContextAccessor, 
                                        IUnitOfWork unitOfWork,
                                        IMapper mapper, 
                                        ILogger<PostEventCounterBusiness> logger)
        {
            _eventCounterRepository = eventCounterRepository;
            _httpContextAccessor = httpContextAccessor;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PostEventCounterResponse> EventCounter(string eventName, CancellationToken cancellationToken)
        {
            try
            {
                var cognitoUserId = GetCongnitoUserId();

                var eventCounter = await _eventCounterRepository.Get(x => x.CognitoUserId == cognitoUserId && x.EventName == eventName).FirstOrDefaultAsync(cancellationToken);
                if (eventCounter == null)
                {
                    eventCounter = new EventCounter()
                    {
                        CognitoUserId = cognitoUserId,
                        EventName = eventName,
                        Counter = 1,
                        LastUpdateDate = DateTime.Now,
                    };
                    _eventCounterRepository.Add(eventCounter);
                }
                else
                {
                    eventCounter.Counter++;
                    eventCounter.LastUpdateDate = DateTime.Now;
                    _eventCounterRepository.Update(eventCounter);
                }
                _logger.LogInformation("eventCounter: {0}", eventCounter);

                await _unitOfWork.SaveChangesAsync(cancellationToken);

                return _mapper.Map<PostEventCounterResponse>(eventCounter);

            }
            catch (Exception ex)
            {
                _logger.LogError("Message Error: {0}", ex.Message);
                throw;
            }
        }

        private Guid GetCongnitoUserId()
        {
            if (!_httpContextAccessor.HttpContext.Request.Headers.TryGetValue(EventLogConstants.CognitoUserIdHeaderName, out var headerCognitoUserIdValue))
                throw new BusinessException("CognitoUserIdHeader Required", StatusCodes.Status422UnprocessableEntity);

            var cognitoUserId = headerCognitoUserIdValue.FirstOrDefault() ?? null;

            if (cognitoUserId == null)
                throw new BusinessException("CognitoUserIdHeader Required", StatusCodes.Status422UnprocessableEntity);

            return Guid.Parse(cognitoUserId);
        }
    }
}
