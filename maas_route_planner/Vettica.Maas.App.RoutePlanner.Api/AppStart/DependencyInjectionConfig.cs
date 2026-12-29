
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Configuration;
using Vettica.Maas.App.RoutePlanner.Api.AppStart;
using Vettica.Maas.App.RoutePlanner.Api.SecurityToken;
using Vettica.Maas.App.RoutePlanner.Business.Business;
using Vettica.Maas.App.RoutePlanner.Business.IBusiness;
using Vettica.Maas.App.RoutePlanner.Business.MapperProfile;
using Vettica.Maas.App.RoutePlanner.Constants.ConfigSectionClass;
using Vettica.Maas.App.RoutePlanner.DataDocumentalModel.ContextDb;
using Vettica.Maas.App.RoutePlanner.DataDocumentalModel.IRepositories;
using Vettica.Maas.App.RoutePlanner.DataDocumentalModel.Repositories;
using Vettica.Maas.App.RoutePlanner.DataRelationalModel.ContextDb;
using Vettica.Maas.App.RoutePlanner.DataRelationalModel.IRepositories;
using Vettica.Maas.App.RoutePlanner.DataRelationalModel.Repositories;
using Vettica.Maas.App.RoutePlanner.Infrastructure.IServices;
using Vettica.Maas.App.RoutePlanner.Infrastructure.Services;

namespace ttica.Maas.App.RoutePlanner.Api.AppStart
{
    public static class DependencyInjectionConfig
    {
        public static void RegisterDependecyInjectionConfig(this IServiceCollection services, IConfiguration Configuration)
        {
            services.AddHttpClient();
            services.AddHttpContextAccessor();
            services.AddMvc();

            var connectionStringSettings = EnvironmentToOptionsConfigurer.ConfigureFromEnvironment(new ConnectionStrings(), "ConnectionStrings", Configuration);
            services.AddSingleton(connectionStringSettings);

            services.AddDbContext<ApplicationContext>(options =>
            {
                options.UseNpgsql(connectionStringSettings.DefaultConnection);
                options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
            });
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

            services.AddLogging(logBuilder =>
            {
                logBuilder.AddConsole();
                logBuilder.AddDebug();
                logBuilder.AddFilter("Microsoft", LogLevel.Warning);
            });


           // AGREGAR MAPEO ENTRE CLASES
            var mapperConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new AutoMapperProfile());
            });
            IMapper mapper = mapperConfig.CreateMapper();
            services.AddSingleton(mapper);


            //Add section class appsettings.json
            var hafasUrlsSettings = EnvironmentToOptionsConfigurer.ConfigureFromEnvironment(new HafasUrlsSettings(), "HafasUrlsSettings", Configuration);
            services.AddSingleton(hafasUrlsSettings);
            var hafasAuthSettings = EnvironmentToOptionsConfigurer.ConfigureFromEnvironment(new HafasAuthSettings(), "HafasAuthSettings", Configuration);
            services.AddSingleton(hafasAuthSettings);
            var jwtBearerTokenSettings = EnvironmentToOptionsConfigurer.ConfigureFromEnvironment(new JwtBearerTokenSettings(), "JwtBearerTokenSettings", Configuration);
            services.AddSingleton(jwtBearerTokenSettings);
            var appCryptographySecuritySettings = EnvironmentToOptionsConfigurer.ConfigureFromEnvironment(new AppCryptographySecuritySettings(), "AppCryptographySecuritySettings", Configuration);
            services.AddSingleton(appCryptographySecuritySettings);
            var connectionStrings = EnvironmentToOptionsConfigurer.ConfigureFromEnvironment(new ConnectionStrings(), "ConnectionStrings", Configuration);
            services.AddSingleton(connectionStrings);
            var appGtfsFilesSettings = EnvironmentToOptionsConfigurer.ConfigureFromEnvironment(new AppGtfsFilesSettings(), "AppGtfsFilesSettings", Configuration);
            services.AddSingleton(appGtfsFilesSettings);

            //Add to container - resolve dependency injection
            services.AddTransient<ITokenProvider, TokenProvider>();
            services.AddScoped<IAuthClientBusiness, AuthClientBusiness>();
            services.AddScoped<IHttpRequestService, HttpRequestService>();
            services.AddScoped<IAplicationRepository, AplicationRepository>();
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddScoped<IRetrieveStopsGtfsBusiness, RetrieveStopsGtfsBusiness>();
            services.AddScoped<ICreateCustomerTripBusiness, CreateCustomerTripBusiness>();
            services.AddScoped<IRetrieveCustomerTripBusiness, RetrieveCustomerTripBusiness>();
            services.AddScoped<IHafasRetrieveGisRouteBusiness, HafasRetrieveGisRouteBusiness>();
            services.AddScoped<IHafasRetrieveJourneyPosBusiness, HafasRetrieveJourneyPosBusiness>();
            services.AddScoped<IRetrieveAgencyRoutesGtfsBusiness, RetrieveAgencyRoutesGtfsBusiness>();
            services.AddScoped<IHafasRetrieveArrivalBoardBusiness, HafasRetrieveArrivalBoardBusiness>();
            services.AddTransient<IAppCryptographySecurityBussiness, AppCryptographySecurityBussiness>();
            services.AddScoped<IHafasRetrieveJourneyDetailBusiness, HafasRetrieveJourneyDetailBusiness>();
            services.AddScoped<IHafasRetrieveDepartureBoardBusiness, HafasRetrieveDepartureBoardBusiness>();
            services.AddScoped<IHafasRetrieveLocationByNameBusiness, HafasRetrieveLocationByNameBusiness>();
            services.AddScoped<ICreateCustomerFavoritePlaceBusiness, CreateCustomerFavoritePlaceBusiness>();
            services.AddScoped<IUpdateCustomerFavoritePlaceBusiness, UpdateCustomerFavoritePlaceBusiness>();
            services.AddScoped<IDeleteCustomerFavoritePlaceBusiness, DeleteCustomerFavoritePlaceBusiness>();
            services.AddScoped<IHafasRetrieveDataInformationBusiness, HafasRetrieveDataInformationBusiness>();
            services.AddScoped<IRetrieveCustomerFavoritePlaceBusiness, RetrieveCustomerFavoritePlaceBusiness>();
            services.AddScoped<IHafasRetrieveTripSearchDoor2DoorBusiness, HafasRetrieveTripSearchDoor2DoorBusiness>();
            services.AddScoped<IHafasRetrieveTimeTableInformationBusiness, HafasRetrieveTimeTableInformationBusiness>();
            services.AddScoped<IHafasRetrieveLocationSearchNearbyBusiness, HafasRetrieveLocationSearchNearbyBusiness>();
            services.AddScoped<IHafasRetrieveLocationSearchHelperBusiness, HafasRetrieveLocationSearchHelperBusiness>();
            services.AddScoped<IHafasRetrieveJourneyDetailRealTimeBusiness, HafasRetrieveJourneyDetailRealTimeBusiness>();
            services.AddScoped<IHafasRetrieveDataInformationBearerBusiness, HafasRetrieveDataInformationBearerBusiness>();
            services.AddScoped<IHafasRetrieveLocationByProductFilterBusiness, HafasRetrieveLocationByProductFilterBusiness>();
            services.AddScoped<IHafasRetrieveTripSearchStation2StationBusiness, HafasRetrieveTripSearchStation2StationBusiness>();
            services.AddScoped<IHafasRetrieveLocationSearchInBoundingBoxBusiness, HafasRetrieveLocationSearchInBoundingBoxBusiness>();
            services.AddScoped<IHafasRetrieveTripSearchDoor2DoorIndividualBusiness, HafasRetrieveTripSearchDoor2DoorIndividualBusiness>();

            ///
            services.AddScoped<IRegisterManualDocumentDBBusiness, RegisterManualDocumentDBBusiness>();
            services.AddScoped(typeof(IAplicationDocumentalRepository<>), typeof(AplicationDocumentalRepository<>));
            services.AddScoped<AplicationDocumentalContext, AplicationDocumentalContext>();
        }

        public static string GetEnvironment(this IConfiguration configuration, string section, string name)
        {
            var value = string.IsNullOrEmpty(section) ? configuration[name] : configuration?.GetSection(section)[name];

            if (string.IsNullOrEmpty(value))
            {
                return null;
            }

            if (value.StartsWith("$(") && value.EndsWith(")"))
            {
                var envVariableName = value.Substring(2, value.Length - 3);
                value = Environment.GetEnvironmentVariable(envVariableName);
            }

            return value;
        }
    }
    
}
