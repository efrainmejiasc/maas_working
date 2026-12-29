using AutoMapper;
using Newtonsoft.Json;
using System.Linq.Expressions;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Common.Application;
using Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Request;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;
using Vettica.Maas.App.PWPaymentsCard.Infrastructure.IServices;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business
{
    public class PWDisableCardBusiness : IPWDisableCardBusiness
    {
        private readonly PWEndPointUrlSettings _endPointUrlSettings;
        private readonly IPWHttpRequestService _pwHttpRequestservice;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly IMapper _mapper;

        public PWDisableCardBusiness(IPWHttpRequestService pwHttpRequestservice,
                                     PWEndPointUrlSettings endPointUrlSettings,
                                     IAplicationRepository aplicationRepository,
                                     IMapper mapper)
        {
            this._pwHttpRequestservice = pwHttpRequestservice;
            this._endPointUrlSettings = endPointUrlSettings;
            this._aplicationRepository = aplicationRepository;
            this._mapper = mapper;
        }


        public async Task<PWDisableCardResponseDto> DisableCardBusinessAsync(string idCard, string cognitoUserId)
        {
            var disableCard = new PWDisableCardRequestDto();

            var objDisableCard = await this._pwHttpRequestservice.PostHttpRequestApiTc<PWDisableCardRequestDto,
                                                                                       PWDisableCardResponseDto>
                                                                                      (string.Format(this._endPointUrlSettings.DisableCard, idCard),
                                                                                      disableCard,
                                                                                      cognitoUserId);

            if (objDisableCard.httpCode >= 200 && objDisableCard.httpCode <= 299)
            {
                if (!string.IsNullOrEmpty(objDisableCard.objJson))
                {
                    objDisableCard.data = JsonConvert.DeserializeObject<DisableCardResponseDto>(objDisableCard.objJson);
                    await SetInsertPwDisableCardToDbAsync(objDisableCard.data, idCard, cognitoUserId);
                }
                else
                    objDisableCard.moreInformation = "Payments Way respondio OK, pero sin datos";
            }

            return objDisableCard;
        }


        #region METODOS_PRIVADOS

        private async Task<PWDisableCard> SetInsertPwDisableCardToDbAsync(DisableCardResponseDto res, string idCard, string cognitoUserId)
        {
            Expression<Func<PWTokenizeCustomerCard, bool>> ex = e => e.PwResponseTokenizeId == idCard;
            var tokenize = await this._aplicationRepository.GetFirstOrDefaultAsync(ex);

            var disableCard = new PWDisableCard()
            {
                CardId = idCard,
                CreateDate = Utilities.TimeColombia(),
                CognitoUserId = cognitoUserId,
                PwResponseMessage = res.message,
                PwResponseStatus = res.success,
                PwResponseTransactionId = tokenize != null ? tokenize.PwResponseTransactionId : string.Empty,
            };

            await this._aplicationRepository.InsertAsync(disableCard);
            await this._aplicationRepository.DeleteAsync(ex);

            return disableCard;
        }

        #endregion

    }
}
