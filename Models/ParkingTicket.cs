using System;

namespace ParkNRent.Models
{
    public class ParkingTicket
    {
        // Matches SQL: TicketId
        public int TicketId { get; set; }

        // Matches SQL: LicensePlate
        public string LicensePlate { get; set; }

        // Matches SQL: EntryTime
        public DateTime EntryTime { get; set; }

        // Matches SQL: ExitTime (Nullable DateTime '?' because it's null while parked)
        public DateTime? ExitTime { get; set; }

        // Matches SQL: AmountPaid
        public decimal AmountPaid { get; set; }

        // Matches SQL: Status ("Active", "Paid")
        public string Status { get; set; }

        public ParkingTicket()
        {
            EntryTime = DateTime.Now;
            Status = "Active";
        }
    }
}