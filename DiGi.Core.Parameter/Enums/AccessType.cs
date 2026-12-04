namespace DiGi.Core.Parameter.Enums
{
    /// <summary>
    /// Defines the access level for a parameter.
    /// <para>Stored as an integer by <c>ExternalParameterDefinition</c>, so <see cref="Undefined"/> is <c>-1</c> and the
    /// members after it keep their values (<see cref="Read"/> = 0, <see cref="Write"/> = 1, <see cref="ReadWrite"/> = 2).</para>
    /// </summary>
    public enum AccessType
    {
        /// <summary>Undefined access; neither readable nor writable.</summary>
        Undefined = -1,

        /// <summary>Read-only access</summary>
        Read,

        /// <summary>Write-only access</summary>
        Write,

        /// <summary>Read and write access</summary>
        ReadWrite
    }
}