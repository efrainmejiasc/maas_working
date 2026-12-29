using AutoMapper;
using System.Linq.Expressions;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Constants.ConfigSectionClass;
using Vettica.Maas.App.MTParking.Data.IRepositories;
using Vettica.Maas.App.MTParking.Data.ModelsContext;
using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.MTParking.Bussiness.Business
{
    public class RetrieveMTParkingCutomerRecordBusiness : IRetrieveMTParkingCutomerRecordBusiness
    {
        private readonly IMapper _mapper;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly RestrictionSettings _restrictionSettings;
        public RetrieveMTParkingCutomerRecordBusiness(IMapper mapper,
                                                      IAplicationRepository aplicationRepository,
                                                      RestrictionSettings restrictionSettings)
        {
            this._mapper = mapper;
            this._aplicationRepository = aplicationRepository;
            this._restrictionSettings = restrictionSettings;
        }

        public async Task<RetrieveMTParkingCustomerRecordAppResponseDto> RetrieveMTParkingCutomerRecordBusinessAsync(string cognitoUserId)
        {
            Expression<Func<MTParkingCustomer, bool>> ex = e => e.CognitoUserId == cognitoUserId  && e.Enabled;
            var customerRecord = await this._aplicationRepository.GetToListAsync(ex);
            var records = customerRecord.Count;

            if (records  == 0)
            {
                return SetResponse(404, false, "No existen registros en MTParkingCustomer", records, false, this._restrictionSettings.NumRestrictionAddPlateCar);
            }

            var data = this._mapper.Map<List<RetrieveMTParkingCustomerRecordAppResponse>>(customerRecord);

            return  SetResponse(200, true, "Ok", records, records >= this._restrictionSettings.NumRestrictionAddPlateCar, this._restrictionSettings.NumRestrictionAddPlateCar, data);
        }


        public static RetrieveMTParkingCustomerRecordAppResponseDto SetResponse(int httpcode,
                                                                                bool statusRequuest,
                                                                                string moreInformation,
                                                                                int numAddPlateCars,
                                                                                bool isMaxCarsLimitReached,
                                                                                int numRestrictionAddPlateCar, 
                                                                                List<RetrieveMTParkingCustomerRecordAppResponse> data = null)
        {            
            return new RetrieveMTParkingCustomerRecordAppResponseDto
            {
                httpCode = httpcode ,
                statusRequest = statusRequuest,
                moreInformation = moreInformation,
                data = data,
                numAddPlateCars = numAddPlateCars,
                isMaxCarsLimitReached = isMaxCarsLimitReached,
                numRestrictionAddPlateCar = numRestrictionAddPlateCar
            };
        }
    }
}
