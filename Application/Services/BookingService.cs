using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services
{
    public class BookingService
    {
        private readonly IBookingRepository _bookingRepository;

        public BookingService(IBookingRepository bookingRepository)
        {
            _bookingRepository = bookingRepository;
        }

        public Booking CreateBooking(DateTime date, string customerName)
        {
            var booking = Factories.BookingFactory.CreateBooking(date, customerName);
            _bookingRepository.Add(booking);
            return booking;
        }

        public void CancelBooking(Guid id)
        {
            var booking = _bookingRepository.GetById(id);
            if (booking == null)
                throw new KeyNotFoundException("Booking not found.");

            booking.Cancel();
        }

        public List<Booking> GetAllBookings()
        {
            return _bookingRepository.GetAll();
        }
    }
}
