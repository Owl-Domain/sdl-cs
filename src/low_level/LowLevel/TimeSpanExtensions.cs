namespace OwlDomain.SDL3.LowLevel;

/// <summary>
/// Contains various extensions related to the <see cref="TimeSpan"/>.
/// </summary>
public static class TimeSpanExtensions
{
	extension(TimeSpan)
	{
		#region Functions
		/// <summary>Creates a new <see cref="TimeSpan"/> value from the given total amount of <paramref name="nanoseconds"/>.</summary>
		/// <param name="nanoseconds">The total amount of nanoseconds.</param>
		/// <returns>The created <see cref="TimeSpan"/> value.</returns>
		public static TimeSpan FromNanoseconds(double nanoseconds)
		{
			long ticks = (long)nanoseconds / TimeSpan.NanosecondsPerTick;
			return TimeSpan.FromTicks(ticks);
		}
		#endregion
	}
}
