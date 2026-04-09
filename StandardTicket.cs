using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp17
{
    internal class StandardTicket : Ticket
    {
        #region Part 2
        //public string SeatNumber { get; set; }

        //public StandardTicket(string movieName, decimal price, string seatNumber) : base(movieName, price)
        //{
        //    SeatNumber = seatNumber;
        //}

        //public override void PrintDetails()
        //{
        //    Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | Standard | Seat: {SeatNumber} | Price: {Price} | After Tax: {CalculatePriceAfterTax()} | Booked: {(IsBooked ? "Yes" : "No")}");
        //}

        //public override object Clone()
        //{
        //    return new StandardTicket(MovieName, Price, SeatNumber);
        //}
        #endregion
    }
}
