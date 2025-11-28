using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieLibrary
{
    public interface ICustomer
    {
        void BrowseMovies();

        void AddToCart(Movie movie);
        void PlaceOrder(Payment payment,double Amt);
        void WriteReview(Movie movie, string review);

    }

    public class VIPCustomer : ICustomer
    {
        public string CustomerName { get; set; }

        public VIPCustomer(string name)
        {
              CustomerName = name;  
        }
        public void AddToCart(Movie movie)
        {
            Console.WriteLine($"Adding {movie.MovieName} to  VIP cart");
        }

        public void BrowseMovies()
        {
            Console.WriteLine("Browsing all premium Movies");
        }

        public void PlaceOrder(Payment payment,double amt)
        {
            //  throw new NotImplementedException();
            Console.WriteLine("Place orders for PRime delivery");
            payment.Amount = amt;
            payment.MakePayment();
        }

        public void WriteReview(Movie movie,string review)
        {
            Console.WriteLine($"Write a detailed review for {movie.MovieName}");
        }
    }

    public class RegularCustomer : ICustomer
    {
        public string CustomerName { get; set; }

        public RegularCustomer(string name)
        {
                CustomerName= name; 
        }
        public void AddToCart(Movie movie )
        {
            // throw new NotImplementedException();
            Console.WriteLine($"Adding movie to cart {movie.MovieName}");
        }

        public void BrowseMovies()
        {
            //  throw new NotImplementedException();
            Console.WriteLine("Browse all regular mvoies");
        }

        public void PlaceOrder(Payment payment,double amt)
        {
            //throw new NotImplementedException();
            Console.WriteLine("Place order for standard delivery");
            payment.Amount = amt;
            payment.MakePayment();
        }

        public void WriteReview(Movie movie,string review)
        {
            //  throw new NotImplementedException();
            Console.WriteLine($"Short review  for {movie.MovieName}");
        }
    }

    public class MovieBooking
    {
        public Movie MovieDetails { get; set; }
        public ICustomer Customer { get; set; }
        public Payment PaymentMethod { get; set; }

        public MovieBooking(Movie m, ICustomer c, Payment p)
        {
                MovieDetails=m;
            Customer=c;
            PaymentMethod=p;
        }

        public void ConfirmMovieBooking()
        {
            Customer.BrowseMovies();
         
            Customer.AddToCart(MovieDetails);
            Customer.PlaceOrder(PaymentMethod,PaymentMethod.Amount);
            Console.WriteLine($"Booking confirmed with amount of Rs {PaymentMethod.Amount}");
        
        }

    }



}
