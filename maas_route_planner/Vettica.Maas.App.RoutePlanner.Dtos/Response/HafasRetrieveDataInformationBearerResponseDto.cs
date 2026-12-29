using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Response
{
    public class HafasRetrieveDataInformationBearerResponseDto : CommonPropertyResponseDto
    {
        public RetrieveDataInformationBearerResponse data {  get; set; }
    }

    public class RetrieveDataInformationBearerResponse
    {
        public List<OperatorDataInformationBearerResponse> Operator { get; set; }
        public List<ProductDataInformationBearerResponse> Product { get; set; }
        public List<ProductCategoryDataInformationBearerResponse> ProductCategory { get; set; }
        public TechnicalMessagesDataInformationBearerResponse TechnicalMessages { get; set; }
        public string serverVersion { get; set; }
        public string dialectVersion { get; set; }
        public DateTime planRtTs { get; set; }
        public string requestId { get; set; }
        public string begin { get; set; }
        public string end { get; set; }

        public string errorCode { get; set; }
        public string errorText { get; set; }
        public string internalErrorCode { get; set; }
    }

    public class IconDataInformationBearerResponse
    {
        public string res { get; set; }
    }

    public class OperatorDataInformationBearerResponse
    {
        public List<string> administration { get; set; }
        public string name { get; set; }
        public string nameS { get; set; }
        public string nameN { get; set; }
        public string nameL { get; set; }
        public string id { get; set; }
    }

    public class ProductDataInformationBearerResponse
    {
        public IconDataInformationBearerResponse icon { get; set; }
        public string name { get; set; }
        public string internalName { get; set; }
        public string catOut { get; set; }
        public string catIn { get; set; }
        public string cls { get; set; }
        public string catOutL { get; set; }
    }

    public class ProductCategoryDataInformationBearerResponse
    {
        public List<ProductDataInformationBearerResponse> Product { get; set; }
        public string name { get; set; }
        public string cls { get; set; }
    }



    public class TechnicalMessageDataInformationBearerResponse
    {
        public string value { get; set; }
        public string key { get; set; }
    }

    public class TechnicalMessagesDataInformationBearerResponse
    {
        public List<TechnicalMessageDataInformationBearerResponse> TechnicalMessage { get; set; }
    }

}
