namespace Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response
{
    public class PWCreatePersonResponseDto : CommonPropertyResponseDto
    {
        public CreatePersonResponse data { get; set; }
    }

    public class CreatePersonResponse
    {
        public string firstname { get; set; }
        public string lastname { get; set; }
        public string identification { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public string id { get; set; }
        public CreatePersonIdidentificationtypeRespose ididentificationtype { get; set; }


        public string state { get; set; }
        public string city { get; set; }
        public string address { get; set; }
        public string zipcode { get; set; }
        public object borndate { get; set; }
        public DateTime? createdat { get; set; }
        public object treatment { get; set; }
        public object gender { get; set; }
        public object updatedat { get; set; }
        public object deletedat { get; set; }

    }

    public class CreatePersonIdidentificationtypeRespose
    {
        public int id { get; set; }
        public string nombre { get; set; }
        public string code { get; set; }
        public DateTime createdat { get; set; }
        public object updatedat { get; set; }
        public string iddavivienda { get; set; }
        public bool status { get; set; }
    }
}


