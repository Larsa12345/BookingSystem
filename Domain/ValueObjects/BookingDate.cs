namespace Domain.ValueObjects
{
    public class BookingDate
    {
        public DateTime Value { get; }

        public BookingDate(DateTime value)
        {
            if (value < DateTime.Now)
                throw new ArgumentException("Booking date cannot be in the past.");

            Value = value;
        }

        public override bool Equals(object obj)
        {
            if (obj is not BookingDate other)
                return false;

            return Value.Date == other.Value.Date;
        }

        public override int GetHashCode()
        {
            return Value.Date.GetHashCode();
        }
    }
}
