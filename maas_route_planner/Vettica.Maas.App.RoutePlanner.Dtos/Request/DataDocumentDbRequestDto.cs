using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;


namespace Vettica.Maas.App.RoutePlanner.Dtos.Request
{
    public class DataDocumentDbRequestDto
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public ObjectId Id { get; set; }
        [BsonElement("Cognito_User_Id")]
        public string CognitoUserId { get; set; }
        [BsonElement("Request")]
        public string Request { get; set; }
        [BsonElement("Response")]
        public string Response { get; set; }
        [BsonElement("Date_Create")]
        public DateTime DateCreate { get; set; }

    }
}
