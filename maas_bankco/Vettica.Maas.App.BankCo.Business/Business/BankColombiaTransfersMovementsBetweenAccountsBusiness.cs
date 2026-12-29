using AutoMapper;
using Vettica.Maas.App.BankCo.Business.Interfaces;
using Vettica.Maas.App.BankCo.Data.IRepositories;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;

namespace Vettica.Maas.App.BankCo.Business.Business
{
    public class BankColombiaTransfersMovementsBetweenAccountsBusiness : IBankColombiaTransfersMovementsBetweenAccountsBusiness
    {
        private readonly IMapper _mapper;
        private readonly IBankcoWalletPaymentRepository _bankCoWalletPaymentsRepository;
        public BankColombiaTransfersMovementsBetweenAccountsBusiness(IMapper mapper,
                                                                     IBankcoWalletPaymentRepository bankCoWalletPaymentsRepository) 
        {
            this._mapper = mapper;
            this._bankCoWalletPaymentsRepository = bankCoWalletPaymentsRepository;
        }


        public async Task <List<BankCoTransfersMovementsBetweenAccountsResponseDto>> RetrieveTransfersMovementsBetweenAccountsAsync (bool voidedTransaction,string relationShipId)
        {
            var modelresponse = new List<BankCoTransfersMovementsBetweenAccountsResponseDto>();
            var lstMovements = await this._bankCoWalletPaymentsRepository.GetBankCoWalletPaymentsByRelationShipIdListAsync(voidedTransaction,relationShipId);

            if (lstMovements.Count > 0)
                modelresponse = this._mapper.Map<List<BankCoTransfersMovementsBetweenAccountsResponseDto>>(lstMovements);

            return modelresponse;
        }
    }
}
