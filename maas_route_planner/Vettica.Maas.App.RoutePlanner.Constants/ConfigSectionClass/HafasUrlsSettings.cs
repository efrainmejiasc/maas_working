using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.RoutePlanner.Constants.ConfigSectionClass
{
    public class HafasUrlsSettings
    {
        public string UrlBase { get; set; }
        public string LocationSearchByName { get; set; }
        public string LocationSearchByProduct { get; set; }
        public string LocationSearchInBoundingBox { get; set; }
        public string LocationSearchNearby { get; set; }
        public string DepartureBoard { get; set; }
        public string ArrivalBoard { get; set; }
        public string TripSearchStation2Station { get; set; }
        public string TripSearchDoor2Door { get; set; }
        public string TripSearchDoor2DoorIndividual { get; set; }
        public string GisRoute { get; set; }
        public string JourneyDetail { get; set; }
        public string JourneyPos { get; set; }
        public string LocationSearchHelper { get; set; }
        public string TimeTableInformation { get; set; }
        public string DataInformationBearer { get; set; }
        public string DataInformation { get; set; }
    }
}
