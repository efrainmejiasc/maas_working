using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Response
{
    public class RegisterManualResponse : CommonPropertyResponseDto
    {                  
       public string Id { get; set; }
       public string CognitoUserId { get; set; }
       public string Request { get; set; }
       public string Response { get; set; }
       public DateTime DateCreate { get; set; }       
    }
}
