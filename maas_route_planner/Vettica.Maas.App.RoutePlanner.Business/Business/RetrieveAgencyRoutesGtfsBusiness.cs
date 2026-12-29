using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Business.IBusiness;
using Vettica.Maas.App.RoutePlanner.Constants.ConfigSectionClass;
using Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest;
using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Vettica.Maas.App.RoutePlanner.Business.Business
{
    public class RetrieveAgencyRoutesGtfsBusiness: IRetrieveAgencyRoutesGtfsBusiness
    {
        private readonly AppGtfsFilesSettings _appGtfsFilesSettings;

        public  RetrieveAgencyRoutesGtfsBusiness(AppGtfsFilesSettings appGtfsFilesSettings)
        {
            this._appGtfsFilesSettings = appGtfsFilesSettings;
        }

        public async Task<RetrieveAgencyRoutesGtfsResponseDto> RetrieveAgencyRoutesAsync(RetrieveAgencyRoutesGtfsRequestDto model)
        {
            // Leer y cargar los datos de los archivos de manera asíncrona
            var agencies = await LoadAgenciesFromFileAsync(GetPathFile(this._appGtfsFilesSettings.basePath + this._appGtfsFilesSettings.agencyFile));
            var routes = await LoadRoutesFromFileAsync(GetPathFile(this._appGtfsFilesSettings.basePath + this._appGtfsFilesSettings.routesFile));

            IEnumerable<AgencyRoutesResponse> query1;
            IEnumerable<AgencyRoutesResponse> query2;

            if (string.IsNullOrEmpty(model.route_id))
            {
                var normalizedDescription = NormalizeRouteSearch(model.route_description);

                query1 = from a in agencies
                        join r in routes on a.agency_id equals r.agency_id
                        where r.route_type == model.route_type &&
                             (NormalizeRouteSearch(r.route_short_name).Contains(normalizedDescription))
                        select new AgencyRoutesResponse
                        {
                            agencyId = a.agency_id,
                            agencyName = a.agency_name,
                            route = r
                        };

                query2 = from a in agencies
                         join r in routes on a.agency_id equals r.agency_id
                         where r.route_type == model.route_type &&
                              (NormalizeRouteSearch(r.route_long_name).Contains(normalizedDescription))
                         select new AgencyRoutesResponse
                         {
                             agencyId = a.agency_id,
                             agencyName = a.agency_name,
                             route = r
                         };

                query2 = query2.Concat(query1).DistinctBy(x => x.route.route_id);
            }
            else
            {
                var lst = model.route_id.Split(',').ToList();
                query2 = from a in agencies
                        join r in routes on a.agency_id equals r.agency_id
                        where lst.Contains(r.route_id) 
                        select new AgencyRoutesResponse
                        {
                            agencyId = a.agency_id,
                            agencyName = a.agency_name,
                            route = r
                        };
            }
                

            // Ordenar los resultados para que las coincidencias más relevantes aparezcan primero
            List<AgencyRoutesResponse> data = new();
            // Ordenar los resultados para que las coincidencias más relevantes aparezcan primero
            var orderedQuery = query2.OrderByDescending(x => x.route.route_long_name.Contains(model.route_description) ||
                                                            x.route.route_short_name.Contains(model.route_description));

            // Aplicar Take si es necesario
            data = model.maxNum > 0 ? orderedQuery.Take(model.maxNum).ToList() : orderedQuery.ToList();

            return data.Count() > 0 ? SetRetrieveAgencyRoutesGtfsResponse(200, true, data) : SetRetrieveAgencyRoutesGtfsResponse(404, false, data);

        }

        private async Task<List<AgencyResponse>> LoadAgenciesFromFileAsync(string filePath)
        {
            var agencies = new List<AgencyResponse>();

            // Leer todas las líneas del archivo de manera asíncrona y saltar la primera (encabezados)
            var lines = (await File.ReadAllLinesAsync(filePath)).Skip(1);

            foreach (var line in lines)
            {
                var columns = line.Split(',');
                agencies.Add(new AgencyResponse
                {
                    agency_id = int.Parse(columns[0]),
                    agency_name = columns[1],
                    agency_url = columns[2],
                    agency_timezone = columns[3],
                    agency_lang = columns[4],
                    agency_phone = columns[5],
                    agency_fare_url = columns[6]
                });
            }

            return agencies;
        }

        private async Task<List<RouteResponse>> LoadRoutesFromFileAsync(string filePath)
        {
            var routes = new List<RouteResponse>();

            // Leer todas las líneas del archivo de manera asíncrona y saltar la primera (encabezados)
            var lines = (await File.ReadAllLinesAsync(filePath)).Skip(1);

            foreach (var line in lines)
            {
                var columns = line.Split(',');
                var routeLongName = columns[3].Trim('"'); // Eliminar comillas alrededor del valor

                routes.Add(new RouteResponse
                {
                    agency_id = int.Parse(columns[0]),
                    route_color = columns[1],
                    route_id = columns[2],
                    route_long_name = routeLongName, // Usar el valor sin comillas
                    route_short_name = columns[4],
                    route_text_color = columns[5],
                    route_type = int.Parse(columns[6])
                });
            }

            return routes;
        }

        private string GetPathFile(string path)
        {
             return Path.Combine(Directory.GetCurrentDirectory(), path);
        }

        private RetrieveAgencyRoutesGtfsResponseDto SetRetrieveAgencyRoutesGtfsResponse(int httpCode, bool statusRequest, List<AgencyRoutesResponse> data)
        {
            return new RetrieveAgencyRoutesGtfsResponseDto
            {
                httpCode = httpCode,
                statusRequest = statusRequest,
                data = data
            };
        }

        private string NormalizeRouteSearch(string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            // Eliminar caracteres no alfanuméricos y convertir a mayúsculas
            return Regex.Replace(input, "[^a-zA-Z0-9]", "").ToUpperInvariant();
        }
    }
}

