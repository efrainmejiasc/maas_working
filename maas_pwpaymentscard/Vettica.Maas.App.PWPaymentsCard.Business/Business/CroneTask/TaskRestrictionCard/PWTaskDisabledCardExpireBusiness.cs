using Quartz;
using System.Linq.Expressions;
using Vettica.Maas.App.PWPaymentsCard.Business.IAwsBusiness;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business.CroneTask.TaskRestrictionCard
{

    public class PWTaskDisabledCardExpireBusiness : IJob
    {
        private readonly IMTParkingRepository _mtParkingRepository;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly IAppCryptographySecurityBussiness _appCryptographySecurityBussiness;

        public PWTaskDisabledCardExpireBusiness(IMTParkingRepository mtParkingRepository,
                                                IAplicationRepository aplicationRepository,
                                                IAppCryptographySecurityBussiness appCryptographySecurityBussiness)
        {
            _mtParkingRepository = mtParkingRepository;
            _aplicationRepository = aplicationRepository;
            _appCryptographySecurityBussiness = appCryptographySecurityBussiness;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            try
            {
                Expression<Func<PWCustomerCard, bool>> ex = e => e.Enabled;
                var lstCard = await _aplicationRepository.GetToListAsync(ex);
                if (!lstCard.Any())
                    return;

                var cognitosUserIds = lstCard.Select(c => c.CognitoUserId)
                                             .Distinct().ToList();

                var lstCardsNoServiceActive = await _mtParkingRepository.FilterCardsWithoutActiveServiceAsync(lstCard, cognitosUserIds);
                if (!lstCardsNoServiceActive.Any())
                    return;

                var now = DateTime.Now;
                var cardsToUpdate = new List<PWCustomerCard>();
                int currentYearShort = now.Year % 100;

                foreach (var card in lstCardsNoServiceActive)
                {
                    var cardExpiration = _appCryptographySecurityBussiness.Decrypted(card.CardExpiration);
                    var parts = cardExpiration.Split('/');

                    if (parts.Length != 2 || !int.TryParse(parts[0], out int month) || !int.TryParse(parts[1], out int year))
                        continue;

                    int fullYear = year >= currentYearShort ? 2000 + year : 2100 + year;
                    var expirationDate = new DateTime(fullYear, month, DateTime.DaysInMonth(fullYear, month), 0, 0, 0, DateTimeKind.Unspecified);

                    if (expirationDate < now.Date)
                    {
                        card.Enabled = false;
                        cardsToUpdate.Add(card);

                        Expression<Func<ModulePaymentMethodUserCard, bool>> ez = e => e.CognitoUserId == card.CognitoUserId && e.PwCustomerCardId == card.PwCustomerCardId;
                        var modulePaymentMethodUserCard = await _aplicationRepository.GetFirstOrDefaultAsync(ez);
                        if (modulePaymentMethodUserCard != null)
                        {
                            modulePaymentMethodUserCard.Enabled = false;
                            await _aplicationRepository.UpdateAsync(modulePaymentMethodUserCard);
                        }
                    }
                }

                if (cardsToUpdate.Any())
                    await _aplicationRepository.UpdateAsync(cardsToUpdate);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: PWTaskDisabledCardExpireBusiness \n {ex.StackTrace.ToString()}");
            }
        }
    }
}
