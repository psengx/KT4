using System.Globalization;

namespace KT4form;
    public class PassengerInfo
    {
        public string PassengerName { get; set; } = string.Empty;
        public string FlightNumber { get; set; }
        public string DepartureTime { get; set; }
        public string TicketClass { get; set; } = string.Empty;
        public PassengerInfo() {}
        public PassengerInfo(string name, string flightNumber, string time, string Tclass) {
            PassengerName = name;
            FlightNumber = flightNumber;
            DepartureTime = time;
            TicketClass = Tclass;
        }
    }
