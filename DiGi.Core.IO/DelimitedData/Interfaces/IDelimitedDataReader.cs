using DiGi.Core.IO.DelimitedData.Classes;
using System.Collections.Generic;

namespace DiGi.Core.IO.DelimitedData.Interfaces
{
    /// <summary>
    /// Interface for reading delimited data files.
    /// </summary>
    public interface IDelimitedDataReader
    {
        /// <summary>
        /// Gets the character that separates values within a row.
        /// </summary>
        char Separator { get; }

        /// <summary>
        /// Reads the next row; a quoted value may span several lines.
        /// </summary>
        /// <returns>The row read, or null when the end of the data is reached.</returns>
        DelimitedDataRow? ReadRow();

        /// <summary>
        /// Reads all remaining rows.
        /// </summary>
        /// <returns>The rows read; empty when the end of the data was already reached.</returns>
        List<DelimitedDataRow>? ReadRows();
    }
}