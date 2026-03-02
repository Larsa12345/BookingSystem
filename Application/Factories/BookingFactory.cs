using Domain.Entities;
using Domain.ValueObjects;

namespace Application.Factories
{
    public static class BookingFactory
    {
        public static Booking CreateBooking(DateTime date, string customerName)
        {
            var bookingDate = new BookingDate(date);
            var customer = new Customer(customerName);

            return new Booking(bookingDate, customer);
        }
    }
}
