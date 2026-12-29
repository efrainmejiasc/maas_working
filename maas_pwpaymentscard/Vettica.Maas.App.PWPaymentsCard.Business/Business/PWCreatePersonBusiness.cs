using AutoMapper;
using Newtonsoft.Json;
using System.Linq.Expressions;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Common.Application;
using Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Request;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;
using Vettica.Maas.App.PWPaymentsCard.Infrastructure.IServices;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business
{
    public class PWCreatePersonBusiness : IPWCreatePersonBusiness
    {
        private readonly PWEndPointUrlSettings _endPointUrlSettings;
        private readonly IPWHttpRequestService _pwHttpRequestservice;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly IPWPersonRepository _pWPersonRepository;
        private readonly IMapper _mapper;
        public PWCreatePersonBusiness(IPWHttpRequestService pwHttpRequestservice,
                                      PWEndPointUrlSettings endPointUrlSettings,
                                      IAplicationRepository aplicationRepository,
                                      IPWPersonRepository pWPersonRepository,
                                      IMapper mapper)
        {
            this._pwHttpRequestservice = pwHttpRequestservice;
            this._endPointUrlSettings = endPointUrlSettings;
            this._aplicationRepository = aplicationRepository;
            this._pWPersonRepository = pWPersonRepository;
            this._mapper = mapper;
        }

        public async Task<CreatePersonResponseDto> CreatePersonBusinessAsync(CreatePersonRequestDto model)
        {
            var guidCognitoUserId = Guid.Parse(model.cognitoUserId);
            Expression<Func<UserMaasApp, bool>> um = e => e.CognitoUserId == guidCognitoUserId;
            var userMaasAppClient = await this._aplicationRepository.GetLastFirstOrDefaultAsync(um);
            if (userMaasAppClient == null)
                return SetNotCreatePerson(404, false, "El usuario no existe en la aplicacion");
            else if (!userMaasAppClient.IsEnable)
                return SetNotCreatePerson(422, false, "El usuario no esta activo en la aplicacion");
            else if (userMaasAppClient.Identification != model.identification)
                return SetNotCreatePerson(422, false, "El numero de identificacion del usuario no concuerda");


            var validate = ValidateRequestCreatePerson(model);
            if (validate != null)
                return validate;

            var modelRequest = this._mapper.Map<PWCreatePersonRequestDto>(model);

            var existsPerson = false;
            Expression<Func<PWPerson, bool>> ex = e => e.CognitoUserId == model.cognitoUserId;
            var personCreate = await this._aplicationRepository.GetFirstOrDefaultAsync(ex);
            if (personCreate != null)
                existsPerson = true;

            var objCreatePerson = await this._pwHttpRequestservice.PostHttpRequestApiTc<PWCreatePersonRequestDto,
                                                                                    PWCreatePersonResponseDto>
                                                                                    (this._endPointUrlSettings.CreatePerson,
                                                                                     modelRequest,
                                                                                     model.cognitoUserId);

            if (objCreatePerson.httpCode >= 200 && objCreatePerson.httpCode <= 299)
            {
                if (!string.IsNullOrEmpty(objCreatePerson.objJson))
                {
                    objCreatePerson.data = JsonConvert.DeserializeObject<CreatePersonResponse>(objCreatePerson.objJson);

                    var person = SetPWPersonDB(model, objCreatePerson.data.id);
                    if (!existsPerson)
                        await this._aplicationRepository.InsertAsync(person);
                    else
                        await this._pWPersonRepository.UpdatePwPersonAsync(model.cognitoUserId, person);
                }
                else
                    objCreatePerson.moreInformation = "Payments Way respondio OK, pero sin datos";
            }

            return this._mapper.Map<CreatePersonResponseDto>(objCreatePerson);
        }


        #region METODOS_PRIVADOS

        private PWPerson SetPWPersonDB(CreatePersonRequestDto x, string pwId)
        {
            var person = new PWPerson()
            {
                FirstName = x.firstname,
                LastName = x.lastname,
                IdenfificationType = x.ididentificationtype,
                IdentificationNumber = x.identification,
                Email = x.email,
                Phone = x.phone,
                CreateDate = Utilities.TimeColombia(),
                Enabled = Convert.ToInt32(pwId) > 0 ? true : false,
                PwResponsePersonId = pwId,
                CognitoUserId = x.cognitoUserId
            };

            return person;
        }


        private CreatePersonResponseDto ValidateRequestCreatePerson(CreatePersonRequestDto model)
        {
            var containSpecialCharacter = Utilities.ContainOnlyLetter((model.firstname + model.lastname).Replace(" ", ""));
            if (containSpecialCharacter)
                return SetNotCreatePerson(422, false, "Las propiedades de nombres solo pueden contener letras");

            var isEmailValid = Utilities.NotIsEmailValid(model.email);
            if (!isEmailValid)
                return SetNotCreatePerson(422, false, "El email no es valido");

            var containOnlyNumber = Utilities.ContainOnlyNumber(model.identification);
            if (containOnlyNumber)
                return SetNotCreatePerson(422, false, "El numero de identificacion solo debe contener numeros");

            return null;

        }


        public CreatePersonResponseDto SetNotCreatePerson(int httpCode, bool statusRequest, string moreInformation)
        {
            var createPerson = new CreatePersonResponseDto()
            {
                httpCode = httpCode,
                statusRequest = statusRequest,
                moreInformation = moreInformation
            };

            return createPerson;
        }

        #endregion


    }
}

