namespace Vettica.Maas.App.BankCo.Dtos.Application.Response
{
    public class GenericResponseDto
    {
        public int Id { get; set; }
        public bool Ok { get; set; }
        public int ErrorCode { get; set; }
        public string Mensaje { get; set; }
        public  string Track {  get; set; } 

        /// <summary>
        /// ////////////////////
        /// </summary>
        public string  HttpCode { get; set; }
        public string HttpMessage { get; set; }
        public string MoreInformation { get; set; }

    }
}
