using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp17
{
    internal abstract class Ticket : IPrintable, IBookable, ICloneable
    {
        #region Part 2
        //private static int counter = 1;

        //public int TicketId { get; set; }
        //public string MovieName { get; set; }
        //public decimal Price { get; set; }
        //public bool IsBooked { get; set; }

        //public Ticket(string movieName, decimal price)
        //{
        //    TicketId = counter++;
        //    MovieName = movieName;
        //    Price = price;
        //}

        //public virtual decimal CalculatePriceAfterTax()
        //{
        //    return Price * 1.14m;
        //}

        //public bool Book()
        //{
        //    if (IsBooked)
        //        return false;

        //    IsBooked = true;
        //    return true;
        //}

        //public bool Cancel()
        //{
        //    if (!IsBooked)
        //        return false;

        //    IsBooked = false;
        //    return true;
        //}

        //public abstract void PrintDetails();

        //public abstract object Clone();
        #endregion
    }
}
