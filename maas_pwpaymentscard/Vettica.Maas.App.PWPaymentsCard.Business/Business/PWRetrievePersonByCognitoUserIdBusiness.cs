using AutoMapper;
using System.Linq.Expressions;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business
{
    public class PWRetrievePersonByCognitoUserIdBusiness : IPWRetrievePersonByCognitoUserIdBusiness
    {
        private readonly IAplicationRepository _aplicationRepository;
        private readonly IMapper _mapper;
        public PWRetrievePersonByCognitoUserIdBusiness(IAplicationRepository aplicationRepository,
                                                 IMapper mapper)
        {
            this._aplicationRepository = aplicationRepository;
            this._mapper = mapper;
        }


        public async Task<RetrievePersonByCognitoResponseDto> RetrievePersonByCognitoUserIdAsync(string cognitoUserId)
        {
            Expression<Func<PWPerson, bool>> ex = e => e.CognitoUserId == cognitoUserId && e.Enabled;
            var person = await this._aplicationRepository.GetFirstOrDefaultAsync(ex);

            if (person == null)
                return SetRetrievePersonByCognito(404, false, "Usuario no encontrado en tabla PWPerson");


            var dataPerson = this._mapper.Map<RetrievePersonResponseApp>(person);
            return SetRetrievePersonByCognito(200, true, string.Empty, dataPerson);
        }


        #region METODOS_PRIVADOS

        private RetrievePersonByCognitoResponseDto SetRetrievePersonByCognito(int httpCode,
                                                                      bool statusRequest,
                                                                      string moreInformation = "",
                                                                      RetrievePersonResponseApp data = null)
        {
            return new RetrievePersonByCognitoResponseDto()
            {
                httpCode = httpCode,
                statusRequest = statusRequest,
                moreInformation = moreInformation,
                data = data
            };
        }

        #endregion

    }
}
