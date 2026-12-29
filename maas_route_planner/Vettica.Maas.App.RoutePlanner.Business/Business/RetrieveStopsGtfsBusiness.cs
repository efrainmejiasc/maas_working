using MongoDB.Bson.IO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Business.IBusiness;
using Vettica.Maas.App.RoutePlanner.Constants.ConfigSectionClass;
using Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest;
using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.RoutePlanner.Business.Business
{
    public class RetrieveStopsGtfsBusiness : IRetrieveStopsGtfsBusiness
    {
        private readonly AppGtfsFilesSettings _appGtfsFilesSettings;
        public RetrieveStopsGtfsBusiness(AppGtfsFilesSettings appGtfsFilesSettings)
        {
            this._appGtfsFilesSettings = appGtfsFilesSettings;
        }


        public async Task<RetrieveStopsGtfsResponseDto> RetrieveStopsGtfsAsync(RetrieveStopsGtfsRequestDto model)
        {
            // Ruta del archivo stops.txt
            var filePath = GetPathFile(this._appGtfsFilesSettings.basePath + this._appGtfsFilesSettings.stopsFile);

            // Leer el archivo y obtener las paradas sin filtrar (de manera asíncrona)
            var allStops = await LoadStopsFromFileAsync(filePath);

            IEnumerable<StopsResponse> filteredStops = new List<StopsResponse>();

            if (string.IsNullOrEmpty(model.stop_id))
            {
                // Aplicar el filtrado común y proyectar a StopsResponse
                filteredStops = from stop in allStops // "allStops" es la lista en memoria
                                where stop.locationType == model.location_type.ToString() &&
                                      (stop.stopCode.IndexOf(model.stop_description, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                       stop.stopName.IndexOf(model.stop_description, StringComparison.OrdinalIgnoreCase) >= 0)
                                select new StopsResponse
                                {
                                    stopId = stop.stopId,
                                    stopName = stop.stopName,
                                    stopCode = stop.stopCode,
                                    locationType = stop.locationType,
                                    parentStation = stop.parentStation,
                                    stopLat = stop.stopLat,
                                    stopLon = stop.stopLon,
                                    wheelchairBoarding = stop.wheelchairBoarding,
                                    zoneId = stop.zoneId
                                };
            }

            else
            {
                var lst = model.stop_id.Split(',').ToList();
                filteredStops = from stop in allStops // "allStops" es la lista en memoria
                                where lst.Contains(stop.stopId)
                                select new StopsResponse
                                {
                                    stopId = stop.stopId,
                                    stopName = stop.stopName,
                                    stopCode = stop.stopCode,
                                    locationType = stop.locationType,
                                    parentStation = stop.parentStation,
                                    stopLat = stop.stopLat,
                                    stopLon = stop.stopLon,
                                    wheelchairBoarding = stop.wheelchairBoarding,
                                    zoneId = stop.zoneId
                                };
            }
            // Aplicar Take si es necesario y convertir a lista
            var data = model.maxNum > 0 ? filteredStops.Take(model.maxNum).ToList() :filteredStops.ToList();

            // Construir la respuesta
            return data.Count () > 0 ? SetRetrieveStopsGtfsResponse(200,true,data): SetRetrieveStopsGtfsResponse(404, false, data);
        }

        private async Task<List<StopsResponse>> LoadStopsFromFileAsync(string filePath)
        {
            var stops = new List<StopsResponse>();

            // Leer todas las líneas del archivo de manera asíncrona y saltar la primera (encabezados)
            var lines = (await File.ReadAllLinesAsync(filePath)).Skip(1);

            foreach (var line in lines)
            {
                var columns = line.Split(',');

                // Crear el objeto StopsResponse
                stops.Add(new StopsResponse
                {
                    locationType = columns[0],
                    parentStation = columns[1],
                    stopCode = columns[2],
                    stopId = columns[3],
                    stopLat = columns[4],
                    stopLon = columns[5],
                    stopName = columns[6].Trim('"'), // Eliminar comillas alrededor del valor
                    wheelchairBoarding = columns[7],
                    zoneId = columns.Length > 8 ? columns[8] : null // Manejar casos donde ZoneId puede estar vacío
                });
            }

            return stops;
        }

        private string GetPathFile(string path)
        {
            return Path.Combine(Directory.GetCurrentDirectory(), path);
        }

        private RetrieveStopsGtfsResponseDto SetRetrieveStopsGtfsResponse(int httpCode, bool statusRequest, List<StopsResponse> data)
        {
            return  new RetrieveStopsGtfsResponseDto
            {
                httpCode = httpCode,
                statusRequest = statusRequest,
                data = data
            };
        }

    }
}
