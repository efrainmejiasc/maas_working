namespace Vettica.Maas.App.MTParking.Bussiness.IBusiness
{
    public interface ISessionNotificationsRequestBusiness
    {
        Task<bool> SessionNotificationsRequestBusinessAsync(string url, string payload);
    }
}
