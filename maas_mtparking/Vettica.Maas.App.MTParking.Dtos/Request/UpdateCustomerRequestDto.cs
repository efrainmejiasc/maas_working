namespace Vettica.Maas.App.MTParking.Dtos.Request
{
    public class UpdateCustomerRequestDto
    {
        //public string name { get; set; }//*
        //public string surName { get; set; }
        //public string identificationNumber { get; set; }
        //public string identificationType { get; set; }
        //public string phoneNumber { get; set; }
        //public string email { get; set; }
        //public string externalId { get; set; }
        //public string countryCode { get; set; }
        public bool autoAssign { get; set; }//*
        public bool automaticAccess { get; set; }//*                      
        public List<CredentialUpdateCustomerRequest> credentials { get; set; }

    }

    public class CredentialUpdateCustomerRequest
    {
        public string type { get; set; }
        public string localIdentifier { get; set; }
    }
}



//    name(string) :

//    Descripción: El nombre del cliente.
//    Tipo: Cadena de texto (string).

//   autoAssign (boolean):

//    Descripción: Indica si el cliente se asigna automáticamente a todas las instalaciones o no.
//    Tipo: Booleano (true o false).

//    automaticAccess(boolean) :

//    Descripción: Define si queremos habilitar o deshabilitar el acceso automático para el usuario.
//    Tipo: Booleano (true o false).

//    localIdentifier(string) :

//    Descripción: Un valor de texto libre que identifica el permiso o credencial.
//    Tipo: Cadena de texto(string).

//    type(enum):

//    Descripción: El tipo de credencial utilizada.
//    Tipo: Cadena de texto(string).