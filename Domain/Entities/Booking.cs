
using Domain.ValueObjects;

namespace Domain.Entities
{
    public class Booking
    {
        public Guid Id { get; private set; }
        public BookingDate Date { get; private set; }
        public Customer Customer { get; private set; }  
        public bool IsCancelled { get; private set; }

        public Booking(BookingDate date, Customer customer)
        {
            Id = Guid.NewGuid();
            Date = date;
            Customer = customer;
            IsCancelled = false;
        }

        public void Cancel()
        {
            if (IsCancelled)
                throw new InvalidOperationException("Booking already cancelled.");

            IsCancelled = true;
        }
    }
}
