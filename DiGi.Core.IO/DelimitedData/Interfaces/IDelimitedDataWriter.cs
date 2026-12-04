using DiGi.Core.IO.DelimitedData.Classes;
using System.Collections.Generic;

namespace DiGi.Core.IO.DelimitedData.Interfaces
{
    /// <summary>
    /// Interface for writing delimited data files.
    /// </summary>
    public interface IDelimitedDataWriter
    {
        /// <summary>
        /// Gets the character written between values within a row.
        /// </summary>
        char Separator { get; }

        /// <summary>
        /// Writes a single row.
        /// </summary>
        /// <param name="DelimitedDataRow">The row to write.</param>
        void WriteRow(DelimitedDataRow DelimitedDataRow);

        /// <summary>
        /// Writes the specified rows in order.
        /// </summary>
        /// <param name="DelimitedDataRows">The rows to write.</param>
        void WriteRows(IEnumerable<DelimitedDataRow> DelimitedDataRows);
    }
}