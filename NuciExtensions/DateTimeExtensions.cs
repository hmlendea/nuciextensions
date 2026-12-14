using System;
using System.Globalization;

namespace NuciExtensions
{
    /// <summary>
    /// Provides extension methods for converting between <see cref="DateTime"/> and UNIX timestamps.
    /// </summary>
    public static class DateTimeExtensions
    {
        /// <summary>
        /// The UNIX epoch start date, January 1st, 1970, at midnight UTC.
        /// </summary>
        private static readonly DateTime Jan1st1970 = new(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        /// <summary>
        /// Converts a <see cref="DateTime"/> to a UNIX timestamp representing the elapsed time since the UNIX epoch.
        /// </summary>
        /// <param name="time">The date and time to convert.</param>
        /// <returns>A TimeSpan representing the elapsed time since the UNIX epoch.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if the date is before the UNIX epoch (January 1, 1970).</exception>
        public static TimeSpan GetElapsedUnixTime(DateTime time)
        {
            DateTime timeInUtc = new(
                time.Year,
                time.Month,
                time.Day,
                time.Hour,
                time.Minute,
                time.Second,
                time.Millisecond,
                DateTimeKind.Utc);

            if (timeInUtc < Jan1st1970)
            {
                throw new ArgumentOutOfRangeException(nameof(time));
            }

            return timeInUtc - Jan1st1970;
        }

        /// <summary>
        /// Converts a UNIX timestamp to a <see cref="DateTime"/>.
        /// </summary>
        /// <param name="unixTimestamp">The UNIX timestamp as a string.</param>
        /// <returns>The corresponding <see cref="DateTime"/> in UTC.</returns>
        /// <exception cref="ArgumentException">Thrown if the string is not a valid UNIX timestamp.</exception>
        /// <exception cref="ArgumentNullException">Thrown if the string is null.</exception>
        public static DateTime FromUnixTime(string unixTimestamp)
        {
            ArgumentNullException.ThrowIfNull(unixTimestamp);

            if (!double.TryParse(unixTimestamp, NumberStyles.Float, CultureInfo.InvariantCulture, out double unixTime))
            {
                throw new ArgumentException("The specified string is not a valid UNIX timestamp.", nameof(unixTimestamp));
            }

            return FromUnixTime(unixTime);
        }

        /// <summary>
        /// Converts a UNIX timestamp to a <see cref="DateTime"/>.
        /// </summary>
        /// <param name="unixTime">The UNIX timestamp as a double.</param>
        /// <returns>The corresponding <see cref="DateTime"/> in UTC.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if the timestamp is negative (before UNIX epoch).</exception>
        public static DateTime FromUnixTime(double unixTime)
        {
            if (unixTime < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(unixTime), "The UNIX timestamp cannot be negative.");
            }

            return Jan1st1970.AddSeconds(unixTime);
        }
    }
}
