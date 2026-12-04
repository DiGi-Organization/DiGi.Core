namespace DiGi.Core.IO.File.Interfaces
{
    /// <summary>
    /// File that stores a single value.
    /// </summary>
    public interface IValueFile : IFile
    {
    }

    /// <summary>
    /// File that stores a single value of type <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">The type of the stored value.</typeparam>
    public interface IValueFile<T> : IValueFile
    {
        /// <summary>
        /// Gets or sets the value stored in the file, or null when it holds none.
        /// </summary>
        T? Value { get; set; }
    }
}