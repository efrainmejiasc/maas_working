using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest
{
    public class RegisterDocumentDBRequestDto
    {
        [JsonIgnore]
        public string Id { get; set; }
        public string CognitoUserId { get; set; }
        public string Request { get; set; }
        public string Response { get; set; }
        [JsonIgnore]
        public DateTime DateCreate { get; set; }
    }
}
