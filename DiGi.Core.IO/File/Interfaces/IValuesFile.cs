using System.Collections.Generic;

namespace DiGi.Core.IO.File.Interfaces
{
    /// <summary>
    /// File that stores a collection of values.
    /// </summary>
    public interface IValuesFile : IFile
    {
    }

    /// <summary>
    /// File that stores a collection of values of type <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">The type of the stored values.</typeparam>
    public interface IValuesFile<T> : IValuesFile
    {
        /// <summary>
        /// Gets or sets the values stored in the file, or null when it holds none.
        /// </summary>
        IEnumerable<T?>? Values { get; set; }
    }
}