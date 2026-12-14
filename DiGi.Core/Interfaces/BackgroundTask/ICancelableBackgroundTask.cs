using DiGi.Core.Enums;
using System.Threading.Tasks;

namespace DiGi.Core.Interfaces
{
    /// <summary>Defines a contract for a background task that can be cancelled.</summary>
    public interface ICancelableBackgroundTask : IBackgroundTask
    {
        /// <summary>Gets the current cancellation status of the background task.</summary>
        CancelableBackgroundTaskStatus CancelableBackgroundTaskStatus { get; }

        /// <summary>Gets a value indicating whether a cancellation requested through <see cref="StopAsync"/> is still draining in the background (DiGi.Core#15).</summary>
        bool IsCancelling { get; }

        /// <summary>Requests cancellation of the background task and returns without waiting for the run to finish (DiGi.Core#15).</summary>
        /// <returns>A task that completes once cancellation has been requested, not when the drained run ends; observe <see cref="IsCancelling"/> or the run's completion for the end of the drain.</returns>
        Task StopAsync();
    }
}