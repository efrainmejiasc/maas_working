using AutoMapper;
using System.Linq.Expressions;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Common.Application;
using Vettica.Maas.App.MTParking.Data.IRepositories;
using Vettica.Maas.App.MTParking.Data.ModelsContext;
using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.MTParking.Bussiness.Business
{
    public class RetrieveParkingCustomerActiveServiceBusiness : IRetrieveParkingCustomerActiveServiceBusiness
    {
        private readonly IMapper _mapper;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly IParkingSessionCustomerRepository _parkingSessionCustomerRepository;
        public RetrieveParkingCustomerActiveServiceBusiness(IMapper mapper,
                                                            IAplicationRepository aplicationRepository,
                                                            IParkingSessionCustomerRepository parkingSessionCustomerRepository)
        {
            this._mapper = mapper;
            this._aplicationRepository = aplicationRepository;
            this._parkingSessionCustomerRepository = parkingSessionCustomerRepository;
        }

        public async Task<RetrieveParkingCustomerActiveServiceAppResponseDto> RetrieveParkingCustomerActiveServiceBusinessAsync(string cognitoUserId)
        {
            Expression<Func<MTParkingCustomer, bool>> ex = e => e.CognitoUserId == cognitoUserId && e.Enabled;
            var customerRecord = await this._aplicationRepository.GetToListAsync(ex);
            if (customerRecord.Count == 0)
            {
                return new RetrieveParkingCustomerActiveServiceAppResponseDto
                {
                    httpCode = 404,
                    statusRequest = false,
                    moreInformation = "No existe registro en MTParkingCustomer"
                };
            }

            List<MTParkingCreateSession> activeServices = new();
            foreach (var customer in customerRecord)
            {
                var customerServices = await this._parkingSessionCustomerRepository.RetrieveParkingCustomerServiceActive(customer.Type, customer.LocalIdentifier);
                if (customerServices.Count > 0)
                    activeServices.AddRange(customerServices);
            }


            if (activeServices.Count == 0)
            {
                return new RetrieveParkingCustomerActiveServiceAppResponseDto
                {
                    httpCode = 404,
                    statusRequest = false,
                    moreInformation = "Sin servicios activos"
                };
            }

            var lstServicesActives = this._mapper.Map<List<RetrieveParkingCustomerActiveServiceResponse>>(activeServices);
            foreach (var item in lstServicesActives)
                item.EnlapsedTime = Utilities.GetElapsedHoursAndMinutes(Convert.ToDateTime(item.ActualStart), DateTime.Now);


            var result = new RetrieveParkingCustomerActiveServiceAppResponseDto
            {
                httpCode = 200,
                statusRequest = true,
                data = lstServicesActives
            };


            return result;
        }
    }
}
