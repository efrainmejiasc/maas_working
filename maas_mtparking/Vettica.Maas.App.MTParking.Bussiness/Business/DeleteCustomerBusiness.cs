using Newtonsoft.Json;
using System.Linq.Expressions;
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
    public class DeleteCustomerBusiness : IDeleteCustomerBusiness
    {
        private readonly MTEndPointUrlSettings _mtEndPointUrlSettings;
        private readonly IMTHttpRequestService _mtHttpRequestService;
        private readonly IAplicationRepository _aplicationRepository;

        public DeleteCustomerBusiness(IMTHttpRequestService mtHttpRequestService,
                                      IAplicationRepository aplicationRepository,
                                      MTEndPointUrlSettings mtEndPointUrlSettings)
        {
            this._mtHttpRequestService = mtHttpRequestService;
            this._mtEndPointUrlSettings = mtEndPointUrlSettings;
            this._aplicationRepository = aplicationRepository;
        }

        // BORRADO LOGICO O FISICO?
        public async Task<DeleteCustomerResponseDto> DeleteCustomerBusinessAsync(DeleteCustomerRequestAppDto model)
        {

            await this._aplicationRepository.DeleteLogicAsync(model.customerId);

            return new DeleteCustomerResponseDto
            {
                httpCode = 200,
                statusRequest = true,
                moreInformation = "Eliminado correctamente"
            };

        }

        public async Task<MTParkingCustomer> DeleteLogicMTParkingCustomerAsync(MTParkingCustomer customerToDeleteLogic)
        {
            if (customerToDeleteLogic != null)
            {
                var updateCustomer = new MTParkingCustomer
                {
                    MTParkingCustomerId = customerToDeleteLogic.MTParkingCustomerId,
                    Name = customerToDeleteLogic.Name,
                    ExternalId = customerToDeleteLogic.ExternalId,
                    CustomerId = customerToDeleteLogic.CustomerId,
                    ChannelId = customerToDeleteLogic.ChannelId,
                    CognitoUserId = customerToDeleteLogic.CognitoUserId,
                    LocalIdentifier = customerToDeleteLogic.LocalIdentifier,
                    Type = customerToDeleteLogic.Type,
                    AutoAssign = customerToDeleteLogic.AutoAssign,
                    Enabled = false,
                    CreateDate = customerToDeleteLogic.CreateDate

                };

                updateCustomer = await this._aplicationRepository.UpdateAsync(updateCustomer);
                return updateCustomer;
            }

            return customerToDeleteLogic;
        }



    }
}
