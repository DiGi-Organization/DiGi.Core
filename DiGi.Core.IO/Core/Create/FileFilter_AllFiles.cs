using DiGi.Core.IO.Classes;

namespace DiGi.Core.IO
{
    public static partial class Create
    {
        /// <summary>
        /// Creates a file filter that includes all files.
        /// </summary>
        /// <returns>A FileFilter that matches all files.</returns>
        public static FileFilter FileFilter_AllFiles()
        {
            return FileFilter("All files", "*");
        }
    }
}