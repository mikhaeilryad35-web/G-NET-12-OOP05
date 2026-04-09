using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp17
{
    internal class VIPTicket : Ticket
    {
        #region Part 2
        //public bool HasLoungeAccess { get; set; }
        //public decimal ExtraFee { get; set; }

        //public VIPTicket(string movieName, decimal price, bool hasLoungeAccess, decimal extraFee) : base(movieName, price)
        //{
        //    HasLoungeAccess = hasLoungeAccess;
        //    ExtraFee = extraFee;
        //}

        //public override decimal CalculatePriceAfterTax()
        //{
        //    return (Price + ExtraFee) * 1.14m;
        //}

        //public override void PrintDetails()
        //{
        //    Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | VIP | Lounge: {(HasLoungeAccess ? "Yes" : "No")} | Fee: {ExtraFee} | Price: {Price} | After Tax: {CalculatePriceAfterTax()} | Booked: {(IsBooked ? "Yes" : "No")}");
        //}

        //public override object Clone()
        //{
        //    return new VIPTicket(MovieName, Price, HasLoungeAccess, ExtraFee);
        //}
        #endregion
    }
}
