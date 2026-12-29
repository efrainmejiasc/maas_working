using AutoMapper;
using System.Linq.Expressions;
using System.Net;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Constants.ConfigSectionClass;
using Vettica.Maas.App.MTParking.Data.IRepositories;
using Vettica.Maas.App.MTParking.Data.ModelsContext;
using Vettica.Maas.App.MTParking.Dtos.Request;
using Vettica.Maas.App.MTParking.Dtos.Request.AppRequest;
using Vettica.Maas.App.MTParking.Dtos.Response;
using Vettica.Maas.App.MTParking.Infrastructure.IServices;

namespace Vettica.Maas.App.MTParking.Bussiness.Business
{
    public class UpdateCustomerBusiness : IUpdateCustomerBusiness
    {

        private readonly IAplicationRepository _aplicationRepository;
        private readonly RestrictionSettings _restrictionSettings;

        public UpdateCustomerBusiness(IAplicationRepository aplicationRepository,
                                      RestrictionSettings restrictionSettings)
        {
            this._restrictionSettings = restrictionSettings;
            this._aplicationRepository = aplicationRepository;
        }

        public async Task<UpdateCustomerResponseDto> UpdateCustomerBusinessAsync(UpdateCustomerRequestAppDto model)
        {
            if (model.credentials == null || model.credentials.Count == 0)
                return ResponseUpdateCustomer(400, false, "No se enviaron credenciales para actualizar", null);

            if (string.IsNullOrEmpty(model.credentials[0].currentLocalIdentifier) || string.IsNullOrEmpty(model.credentials[0].currentType))
                return ResponseUpdateCustomer(400, false, "Faltan las credenciales actuales", null);

            if (await RetrieveServiceActive(model.credentials[0].currentLocalIdentifier, model.credentials[0].currentType))
                return ResponseUpdateCustomer(422, false, "El usuario tiene un servicio activo", null);

            Expression<Func<MTParkingCustomer, bool>> ex = e => e.CognitoUserId == model.cognitoUserId;
            var records = await this._aplicationRepository.GetToListAsync(ex);
            if (records.Count == 0)
                return ResponseUpdateCustomer(404, false, "No existen registros en MTParkingCustomer", null);


            var modeToUpdate = ModeToUpdate(model.credentials[0]);
            if (modeToUpdate)
            {
                var validateRestrictionAddPlateCar = await ValidateRestrictionAddPlateCar(model.cognitoUserId);
                if (validateRestrictionAddPlateCar)
                    return ResponseUpdateCustomer(422, false, "No es posible actualizar las credenciales debido a restricciones");

                Expression<Func<MTParkingCustomer, bool>> ez = e => e.LocalIdentifier == model.credentials[0].localIdentifier &&
                                                                    e.Type == model.credentials[0].type && e.Enabled;
                var identifiers = await this._aplicationRepository.GetToListAsync(ez);
                var restrictionIdentifier = identifiers.FirstOrDefault(x => x.CognitoUserId != model.cognitoUserId && x.Enabled);
                if (restrictionIdentifier != null)
                    return ResponseUpdateCustomer(422, false, "Las credenciales ya estan asociadas a otro usuario", null);

                var checkCredetialRepeatForUser = records.FirstOrDefault(x => x.LocalIdentifier == model.credentials[0].localIdentifier &&
                                                                               x.Type == model.credentials[0].type);
                if (checkCredetialRepeatForUser != null)
                    return ResponseUpdateCustomer(422, false, "El usuario tiene las nuevas credenciales en un registro existente", null);

                if (await RetrieveServiceActive(model.credentials[0].localIdentifier, model.credentials[0].type))
                    return ResponseUpdateCustomer(422, false, "Las nuevas credenciales tienen servicio activo", null);
            }

            var parkingCustomer = records.FirstOrDefault(s => s.LocalIdentifier == model.credentials[0].currentLocalIdentifier &&
                                                              s.Type == model.credentials[0].currentType &&
                                                              s.IdentificationNumber == model.identificationNumber &&
                                                              s.IdentificationType == model.identificationType);

            if (parkingCustomer == null)
                return ResponseUpdateCustomer(404, false, "El usuario no tiene asociadas las credenciales", null);


            model.customerId = parkingCustomer.CustomerId;
            await this._aplicationRepository.UpdateAsync(SetMTPatrkingCustomer(model, parkingCustomer));

            return ResponseUpdateCustomer(200, true, "Actualizacion exitosa", parkingCustomer.CustomerId);

        }

        #region METODOS_PRIVADOS


        private static bool ModeToUpdate(CredentialUpdateCustomerAppRequest credential)
        {
            return credential != null &&
                   !string.IsNullOrEmpty(credential.type) &&
                   !string.IsNullOrEmpty(credential.localIdentifier);
        }

        private UpdateCustomerResponseDto ResponseUpdateCustomer(int httpCode,
                                                                 bool statusRequest,
                                                                 string moreInformation,
                                                                 string customerId = null) =>
            new UpdateCustomerResponseDto
            {
                httpCode = httpCode,
                statusRequest = statusRequest,
                moreInformation = moreInformation,
                data = new UpdateCustomerResponse
                {
                    customerId = customerId
                }
            };


        private MTParkingCustomer SetMTPatrkingCustomer(UpdateCustomerRequestAppDto model, MTParkingCustomer single)
        {
            return new MTParkingCustomer
            {
                MTParkingCustomerId = single.MTParkingCustomerId,
                Name = single.Name,
                SurName = single.SurName,
                IdentificationNumber = !string.IsNullOrEmpty(model.identificationNumber) ? model.identificationNumber : single.IdentificationNumber,
                IdentificationType = !string.IsNullOrEmpty(model.identificationType) ? model.identificationType : single.IdentificationType,
                PhoneNumber = single.PhoneNumber,
                Email = single.Email,
                CountryCode = single.CountryCode,
                ExternalId = single.ExternalId,
                ChannelId = single.ChannelId,
                CognitoUserId = model.cognitoUserId,
                LocalIdentifier = string.IsNullOrEmpty(model.credentials[0].localIdentifier) ? model.credentials[0].currentLocalIdentifier : model.credentials[0].localIdentifier,
                Type = string.IsNullOrEmpty(model.credentials[0].type) ? model.credentials[0].currentType : model.credentials[0].type,
                AutoAssign = true,
                Enabled = model.automaticAccess,
                CreateDate = single.CreateDate,
                CustomerId = single.CustomerId,
                CustomerName = model.customerName
            };
        }

        private async Task<bool> RetrieveServiceActive(string localIdentifier, string type)
        {
            Expression<Func<MTParkingCreateSession, bool>> ez = e => e.LocalIdentifier == localIdentifier &&
                                                                     e.CredentialType == type &&
                                                                    !e.EndedSession;

            var serviceActive = await this._aplicationRepository.GetFirstOrDefaultAsync(ez);
            if (serviceActive != null)
                return true;

            return false;
        }

        private async Task<bool> ValidateRestrictionAddPlateCar(string cognitoUserId)
        {
            Expression<Func<MTParkingCustomer, bool>> ex = e => e.CognitoUserId == cognitoUserId && e.Enabled;
            var customerRecord = await this._aplicationRepository.GetToListAsync(ex);
            var records = customerRecord.Count;
            return records >= this._restrictionSettings.NumRestrictionAddPlateCar;
        }

        #endregion 

    }
}
