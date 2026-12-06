using DiGi.Core.Classes;

namespace DiGi.Core
{
    public static partial class Query
    {
        /// <summary>
        /// Limits the given value to the interval from <paramref name="min"/> to <paramref name="max"/>, bounds included.
        /// The values are compared with the dynamic <c>&lt;</c> and <c>&gt;</c> operators, so a <typeparamref name="T"/>
        /// without them fails at run time, not at compile time.
        /// </summary>
        /// <typeparam name="T">The type of the values being clamped.</typeparam>
        /// <param name="value">The value to be clamped.</param>
        /// <param name="min">The minimal value the result may take.</param>
        /// <param name="max">The maximal value the result may take.</param>
        /// <returns><paramref name="min"/> when <paramref name="value"/> is less than <paramref name="min"/>, <paramref name="max"/> when <paramref name="value"/> is greater than <paramref name="max"/>, and <paramref name="value"/> itself when it already lies between the two bounds (bounds included).</returns>
        public static T Clamp<T>(this T value, T min, T max)
        {
            if ((dynamic)value! < (dynamic)min!)
            {
                return min;
            }

            if ((dynamic)value! > (dynamic)max!)
            {
                return max;
            }

            return value;
        }

        /// <summary>
        /// Limits both bounds of a <see cref="Range{T}"/> to the interval from <paramref name="min"/> to <paramref name="max"/>
        /// with <see cref="Clamp{T}(T, T, T)"/>.
        /// </summary>
        /// <typeparam name="T">The type of the range elements.</typeparam>
        /// <param name="range">The range to clamp.</param>
        /// <param name="min">The minimal value the clamped range may take.</param>
        /// <param name="max">The maximal value the clamped range may take.</param>
        /// <returns>A new <see cref="Range{T}"/> whose <see cref="Range{T}.Min"/> and <see cref="Range{T}.Max"/> are each limited to <paramref name="min"/> and <paramref name="max"/>, or <see langword="null"/> when <paramref name="range"/> is <see langword="null"/>.</returns>
        public static Range<T>? Clamp<T>(this Range<T>? range, T min, T max)
        {
            if (range is null)
            {
                return null;
            }

            return new Range<T>(Clamp(range.Min, min, max), Clamp(range.Max, min, max));
        }
    }
}