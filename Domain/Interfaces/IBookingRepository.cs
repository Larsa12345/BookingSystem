using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IBookingRepository
    {
        void Add(Booking booking);
        Booking GetById(Guid id);
        List<Booking> GetAll();
    }
}
