using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;

namespace MovieLibrary
{
    public class Movie
    {
        public string MovieName { get; set; }
        public int Duration { get; set; }

        public Movie(string name,int duration)
        {
            this.MovieName = name;  
            this.Duration = duration;
        }
    }
    public class Customer
    {
        public string CustomerName { get; set; }

        public Customer(string cname)
        {
                CustomerName = cname;   
        }
    }

   public  abstract class Payment
    {
        public double Amount { get; set; }
        public  abstract void MakePayment();
    
    }

    public class Gpay:Payment
    {
        
        public override void MakePayment()
        {
         
            Console.WriteLine($"Paymnet received...");
        }
    }

    public class Booking
    {
        //Booking composed-----Movie,Customer,Payment

        
        public Movie MovieDetails { get; set; }
        public Customer CustomerDetails { get; set; }

        public Payment GetPayment { get; set; }


        public Booking(Movie m,Customer c,Payment p)
        {
            MovieDetails = m;
            CustomerDetails = c;    
            GetPayment = p;

        }

        public void ConfirmBooking()
        {
            Console.WriteLine($"Booking confirmed for {MovieDetails.MovieName} for {CustomerDetails.CustomerName} with Amount of Rs. {GetPayment.Amount}");
            
            GetPayment.MakePayment();
        
        }
    }



}
