using Microsoft.VisualBasic;
using MongoDB.Bson;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Business.IBusiness;
using Vettica.Maas.App.RoutePlanner.Common.Application;
using Vettica.Maas.App.RoutePlanner.DataDocumentalModel.IRepositories;
using Vettica.Maas.App.RoutePlanner.DataDocumentalModel.Repositories;
using Vettica.Maas.App.RoutePlanner.Dtos.Request;
using Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest;
using Vettica.Maas.App.RoutePlanner.Dtos.Response;

namespace Vettica.Maas.App.RoutePlanner.Business.Business
{
    public class RegisterManualDocumentDBBusiness : IRegisterManualDocumentDBBusiness
    {
        private readonly IAplicationDocumentalRepository<DataDocumentDbRequestDto> _aplicationDocumentalRepository;
        public RegisterManualDocumentDBBusiness(IAplicationDocumentalRepository<DataDocumentDbRequestDto> aplicationDocumentalRepository) 
        { 
         _aplicationDocumentalRepository = aplicationDocumentalRepository;
        }

        public async Task<RegisterManualResponse> RegisterManualDocumentDBAsync(RegisterDocumentDBRequestDto model)
        {

            var resquest = new DataDocumentDbRequestDto
            {
                Id = ObjectId.GenerateNewId(),
                CognitoUserId = model.CognitoUserId,
                Request = model.Request,
                Response = model.Response,
                DateCreate = DateTime.Now,
            };

            var registerResponse = await this._aplicationDocumentalRepository.InsertAsync(resquest);

            return new RegisterManualResponse
            {
                httpCode = 200,
                moreInformation = "Registro insertado con exito",
            };

        }

        public async Task<RegisterManualResponse> GetManualDocumentDBAsync(string cognito)
        {
            var registerResponse = await _aplicationDocumentalRepository.GetFirstOrDefaultAsync(x => x.CognitoUserId == cognito);

            if (registerResponse == null)
            {
                return new RegisterManualResponse
                {
                    Id = null,
                    CognitoUserId = null,
                    Request = null,
                    Response = null,
                    DateCreate = default,
                    httpCode = 404, // Código HTTP para recurso no encontrado
                };
            }

            var response = new RegisterManualResponse
            {
                Id = registerResponse.Id.ToString(),
                CognitoUserId = registerResponse.CognitoUserId,
                Request = registerResponse.Request,
                Response = registerResponse.Response,
                DateCreate = registerResponse.DateCreate,
                httpCode = 200,
            };

            return response;
        }
    }
}
