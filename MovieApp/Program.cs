using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MovieLibrary;

//Customer books a movie ticket and makes payment
namespace MovieApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Movie movie = new Movie("Dashavatar",3);
            //ICustomer cust = new VIPCustomer("JAck");
            ICustomer cust = new RegularCustomer("JAck");
            Payment payment = new Gpay();
            payment.Amount = 1000;
            MovieBooking booking = new MovieBooking(movie, cust, payment);
            booking.ConfirmMovieBooking();

            //Booking booking=new Booking(movie,cust, payment);
            //booking.ConfirmBooking();

        }
    }
}
