using DiGi.Core.Enums;

namespace DiGi.Core.Interfaces
{
    /// <summary>
    /// Location described by a postal address.
    /// </summary>
    public interface IAddress : ILocation
    {
        /// <summary>
        /// Gets the street part of the address, or null when it is not set.
        /// </summary>
        string? Street { get; }
        /// <summary>
        /// Gets the city of the address, or null when it is not set.
        /// </summary>
        string? City { get; }
        /// <summary>
        /// Gets the postal code of the address, or null when it is not set.
        /// </summary>
        string? PostalCode { get; }
        /// <summary>
        /// Gets the code of the country of the address.
        /// </summary>
        CountryCode CountryCode { get; }
    }
}