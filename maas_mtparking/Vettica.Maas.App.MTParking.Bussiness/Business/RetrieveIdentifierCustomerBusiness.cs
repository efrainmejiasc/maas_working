using AutoMapper;
using Microsoft.AspNetCore.Http;
using System.Linq.Expressions;
using System.Security.Claims;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Data.IRepositories;
using Vettica.Maas.App.MTParking.Data.ModelsContext;
using Vettica.Maas.App.MTParking.Dtos.Response;

namespace Vettica.Maas.App.MTParking.Bussiness.Business
{
    public class RetrieveIdentifierCustomerBusiness : IRetrieveIdentifierCustomerBusiness
    {
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly IRetrieveCustomerStatusBusiness retrieveCustomerStatusBusiness;
        public RetrieveIdentifierCustomerBusiness(IMapper mapper,
                                                  IAplicationRepository aplicationRepository,
                                                  IHttpContextAccessor httpContextAccessor,
                                                  IRetrieveCustomerStatusBusiness retrieveCustomerStatusBusiness)
        {
            this._mapper = mapper;
            this._aplicationRepository = aplicationRepository;
            this._httpContextAccessor = httpContextAccessor;
            this.retrieveCustomerStatusBusiness = retrieveCustomerStatusBusiness;
        }

        public async Task<RetrieveIdentifierCustomerResponseDto> RetrieveIdentifierCustomerBusinessAsync(string identifier = "")
        {
            var api_key = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var customerRecords = await RetrieveActiveCustomerAsync(identifier);
            if (customerRecords.Count == 0)
                return SetResponse(404, false, "There are no records stored");

            var customer = customerRecords.FirstOrDefault(customerRecords => !string.IsNullOrEmpty(customerRecords.CognitoUserId));
            if ( customer == null)
                return SetResponse(404, false, "There are no records user maasapp");

            if(await RetrieveActiveServiceAsync(identifier))
                return SetResponse(400, false, "There is an active service for this customer");

            if(await RetrievePendingServiceAsync(identifier))
                return SetResponse(400, false, "There is a pending service for this customer");

            var customerStatus = await this.retrieveCustomerStatusBusiness.RetrieveCustomerStatusBusinessAsync(customer.CognitoUserId);
            if (!customerStatus)
                return SetResponse(404, false, "The customer is not active");

            var customerRecordsResponse = this._mapper.Map<List<MTParkingCustomerResponse>>(customerRecords);
            return SetResponse (200,true, "Success", customerRecordsResponse);
        }



        private RetrieveIdentifierCustomerResponseDto  SetResponse(int httpCode, 
                                                                   bool statusRequest, 
                                                                   string moreInformation, 
                                                                   List<MTParkingCustomerResponse> data = null)
        {
          return new RetrieveIdentifierCustomerResponseDto
          {
              httpCode = httpCode,
              statusRequest = statusRequest,
              moreInformation = moreInformation,
              data = data
          };
        }

        public async Task<List<MTParkingCustomer>> RetrieveActiveCustomerAsync(string identifier)
        {
            Expression<Func<MTParkingCustomer, bool>> ex = e => e.LocalIdentifier == identifier && e.Enabled;
            var customerRecords = await this._aplicationRepository.GetToListAsync(ex);

            return customerRecords;
        }

        public async Task<bool> RetrieveActiveServiceAsync (string identifier)
        {
            Expression<Func<MTParkingCreateSession, bool>> ex = e => e.LocalIdentifier == identifier && e.EndedSession == false;
            var openSession = await this._aplicationRepository.GetFirstOrDefaultAsync(ex);
            if (openSession != null)
                return true;

            return false;
        }

        public async Task<bool> RetrievePendingServiceAsync(string identifier)
        {
            Expression<Func<MTParkingEndedSession, bool>> ex = e => e.LocalIdentifier == identifier && 
                                                                   (e.PaymentStatus == null || !e.PaymentStatus.Contains("PAID"));
            var pendingSession = await this._aplicationRepository.GetFirstOrDefaultAsync(ex);
            if (pendingSession != null)
                return true;

            return false;
        }
    }
}
