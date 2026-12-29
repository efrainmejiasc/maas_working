using AutoMapper;
using Newtonsoft.Json;
using System;
using System.Linq.Expressions;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Common.Application;
using Vettica.Maas.App.MTParking.Constants.ConfigSectionClass;
using Vettica.Maas.App.MTParking.Data.IRepositories;
using Vettica.Maas.App.MTParking.Data.ModelsContext;
using Vettica.Maas.App.MTParking.Dtos.Request;
using Vettica.Maas.App.MTParking.Dtos.Request.AppRequest;
using Vettica.Maas.App.MTParking.Dtos.Response;
using Vettica.Maas.App.MTParking.Infrastructure.IServices;

namespace Vettica.Maas.App.MTParking.Bussiness.Business
{
    public class CreateCustomerBusiness : ICreateCustomerBusiness
    {
        private readonly IAplicationRepository _aplicationRepository;
        private readonly RestrictionSettings _restrictionSettings;

        public CreateCustomerBusiness(IAplicationRepository aplicationRepository,
                                      RestrictionSettings restrictionSettings)
        {
            this._aplicationRepository = aplicationRepository;
            this._restrictionSettings = restrictionSettings;
        }


        public async Task<CreateCustomerResponseDto> CreateCustomerBusinessAsync(CreateCustomerRequestAppDto model)
        {

            if (model.credentials == null || model.credentials.Count == 0)
                return ResponseCreateCustomer(400, false, "Las credenciales no pueden ser null o vacias ", null);

            List<string> typeIdentifier = new List<string> { "BARCODE", "BLUETOOTH", "ETICKET", "LICENSE_PLATE", "PERMIT", "QR_CODE", "TICKET", "RFID" };
            var containsValue = typeIdentifier.Contains(model.credentials[0].type);
            if (!containsValue)
                return ResponseCreateCustomer(400, false, "No existe el tipo de identificacion: " + model.credentials[0].type);

            List<string> typeDocument = new List<string> { "CC", "NIT" };
            containsValue = typeDocument.Contains(model.identificationType);
            if (!containsValue)
                return ResponseCreateCustomer(400, false, "No existe el tipo de documento: " + model.identificationType);

            var validateRestrictionAddPlateCar = await ValidateRestrictionAddPlateCar(model.cognitoUserId);
            if (validateRestrictionAddPlateCar)
                return ResponseCreateCustomer(422, false, "Se ha alcanzado el límite máximo de placas permitidas");

            //Validar si existe la placa y este activa 
            Expression<Func<MTParkingCustomer, bool>> ez = e => e.LocalIdentifier == model.credentials[0].localIdentifier && e.Type == model.credentials[0].type && e.Enabled;
            var identifier = await this._aplicationRepository.GetFirstOrDefaultAsync(ez);
            if (identifier != null && identifier.CognitoUserId != model.cognitoUserId)
                return ResponseCreateCustomer(422, false, "Las credenciales ya estan asociadas a otro usuario : " + model.credentials[0].type + " : " + model.credentials[0].localIdentifier);


            //Obtener todas las del usuario
            Expression<Func<MTParkingCustomer, bool>> ex = e => e.CognitoUserId == model.cognitoUserId;
            var customer = await this._aplicationRepository.GetToListAsync(ex);
            if (customer.Count != 0)
            {
                //Validar si la placa esta asociada al usuario
                var single = customer.FirstOrDefault(s => s.LocalIdentifier == model.credentials[0].localIdentifier &&
                                                          s.Type == model.credentials[0].type &&
                                                          s.IdentificationNumber == model.identificationNumber);
                if (single != null)
                {
                    //validar si la placa activa 
                    if (single.Enabled)
                        return ResponseCreateCustomer(422, false, "La placa ya esta creada y activa para ese usuario");

                    var updatedCustomer = await UpdateCustomerAsync(model, single);
                    return ResponseCreateCustomer(200, true, "Usuario actualizado correctamente", SetDataResponseCreateCustomer(updatedCustomer));
                }
            }

            //Creacion de un nuevo registro
            model.externalId = Guid.NewGuid().ToString();
            var newCustomer = await this._aplicationRepository.InsertAsync(SetMTParkingCustomer(model));

            return ResponseCreateCustomer(200, true, "Usuario creado correctamente", SetDataResponseCreateCustomer(newCustomer));

        }

        private MTParkingCustomer SetMTParkingCustomer(CreateCustomerRequestAppDto sol)
        {
            return new MTParkingCustomer
            {
                Name = sol.name,
                SurName = sol.surname,
                Email = sol.email,
                ExternalId = Guid.NewGuid().ToString(),
                CustomerId = Guid.NewGuid().ToString(),
                ChannelId = Guid.NewGuid().ToString(),
                CognitoUserId = sol.cognitoUserId,
                LocalIdentifier = sol.credentials[0].localIdentifier,
                Type = sol.credentials[0].type,
                AutoAssign = sol.autoAssign,
                Enabled = true,
                CreateDate = Utilities.TimeColombia(),
                IdentificationNumber = sol.identificationNumber,
                IdentificationType = sol.identificationType,
                CountryCode = "CO",
                PhoneNumber = sol.phoneNumber,
                CustomerName = sol.customerName
            };
        }

        private CreateCustomerResponse SetDataResponseCreateCustomer(MTParkingCustomer single) =>
                     new CreateCustomerResponse
                     {
                         customerId = single.CustomerId,
                         channelId = single.ChannelId,
                         name = single.Name,
                         surName = single.SurName,
                         customerName = single.CustomerName,
                         externalId = single.ExternalId
                     };

        private CreateCustomerResponseDto ResponseCreateCustomer(int httpCode,
                                                                 bool statusRequest,
                                                                 string moreInformation,
                                                                 CreateCustomerResponse data = null) =>
            new CreateCustomerResponseDto
            {
                httpCode = httpCode,
                statusRequest = statusRequest,
                moreInformation = moreInformation,
                data = data 
            };


        private async Task<MTParkingCustomer> UpdateCustomerAsync (CreateCustomerRequestAppDto model, MTParkingCustomer identifier)
        {
            identifier.MTParkingCustomerId = identifier.MTParkingCustomerId;
            identifier.Name = model.name;
            identifier.CustomerId = identifier.CustomerId;
            identifier.ExternalId = identifier.ExternalId;
            identifier.ChannelId = identifier.ChannelId;    
            identifier.CognitoUserId = identifier.CognitoUserId;
            identifier.LocalIdentifier = identifier.LocalIdentifier;
            identifier.Type = identifier.Type;
            identifier.AutoAssign = true;
            identifier.Enabled = true;
            identifier.CreateDate = identifier.CreateDate;
            identifier.IdentificationNumber = identifier.IdentificationNumber;
            identifier.IdentificationType = identifier.IdentificationType;
            identifier.CountryCode = identifier.CountryCode;
            identifier.SurName = model.surname;
            identifier.Email = model.email;
            identifier.PhoneNumber = model.phoneNumber;
            identifier.CustomerName =  model.customerName;

            return await this._aplicationRepository.UpdateEntityNotTrackingAsync(identifier);
        }

        private async Task<bool> ValidateRestrictionAddPlateCar (string cognitoUserId)
        {
            Expression<Func<MTParkingCustomer, bool>> ex = e => e.CognitoUserId == cognitoUserId  && e.Enabled;
            var customerRecord = await this._aplicationRepository.GetToListAsync(ex);
            var records = customerRecord.Count; 
            return records >= this._restrictionSettings.NumRestrictionAddPlateCar;
        }
    }
}
