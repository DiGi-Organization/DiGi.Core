using System;

namespace DiGi.Core.IO.File.Interfaces
{
    /// <summary>
    /// File that can be opened from and saved to a path on disk.
    /// </summary>
    public interface IFile : IDisposable
    {
        /// <summary>
        /// Opens the file from its current path.
        /// </summary>
        /// <returns>true if the file was opened; otherwise, false (for example when the path is empty or the file does not exist).</returns>
        bool Open();

        /// <summary>
        /// Sets the path of the file and opens the file from it.
        /// </summary>
        /// <param name="path">The path of the file to open.</param>
        /// <returns>true if the file was opened; otherwise, false.</returns>
        bool Open(string path);

        /// <summary>
        /// Saves the file to its current path.
        /// </summary>
        /// <returns>true if the file was saved; otherwise, false (for example when the path is empty).</returns>
        bool Save();

        /// <summary>
        /// Sets the path of the file and saves the file to it.
        /// </summary>
        /// <param name="path">The path to save the file to.</param>
        /// <returns>true if the file was saved; otherwise, false.</returns>
        bool SaveAs(string path);
    }

    /// <summary>
    /// File that holds a value of type <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">The type of the held value.</typeparam>
    public interface IFile<T> : IFile
    {
        /// <summary>
        /// Gets or sets the value held by the file.
        /// </summary>
        T Value { get; set; }
    }
}