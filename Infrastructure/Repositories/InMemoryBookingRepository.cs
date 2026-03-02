using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;
using Domain.Interfaces;

namespace Infrastructure.Repositories
{
    public class InMemoryBookingRepository : IBookingRepository
    {
        private readonly List<Booking> _bookings = new List<Booking>();

        public void Add(Booking booking)
        {
            _bookings.Add(booking);
        }

        public Booking GetById(Guid id)
        {
            return _bookings.FirstOrDefault(b => b.Id == id);
        }

        public List<Booking> GetAll()
        {
            return _bookings.ToList();
        }
    }
}
