using DiGi.Core.Enums;
using DiGi.Core.Interfaces;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Core.Classes
{
    /// <summary>
    /// Provides a base class for background tasks that can be canceled during execution.
    /// </summary>
    [SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable", Justification = "The token source exists only for one run: Start disposes the previous one and Cleanup disposes it when the run ends.")]
    public abstract class CancelableBackgroundTask : BackgroundTask, ICancelableBackgroundTask
    {
        /// <summary>
        /// Source for controlling cancellation of the background task.
        /// </summary>
        private CancellationTokenSource? cancellationTokenSource;

        /// <summary>
        /// Indicates whether the last run was cancelled through this task's own source.
        /// </summary>
        private bool isCanceled;

        /// <summary>
        /// Indicates whether a cancellation requested through <see cref="Stop"/> or <see cref="StopAsync"/> is still draining.
        /// </summary>
        private bool isCancelling;

        /// <summary>
        /// Occurs when the task has been canceled.
        /// </summary>
        public event EventHandler? Canceled;

        /// <summary>
        /// Occurs when the task is being canceled.
        /// </summary>
        public event EventHandler? Cancelling;

        /// <summary>
        /// Gets the current status of the cancelable background task.
        /// <para>A run whose stop is still draining reports <see cref="CancelableBackgroundTaskStatus.Cancelling"/>.</para>
        /// <para>A run stopped by <see cref="Stop"/> or <see cref="StopAsync"/> reports
        /// <see cref="CancelableBackgroundTaskStatus.Canceled"/> until the next <see cref="Start"/>.</para>
        /// </summary>
        public CancelableBackgroundTaskStatus CancelableBackgroundTaskStatus
        {
            get
            {
                if (IsRunning)
                {
                    if (IsCancelling)
                    {
                        return CancelableBackgroundTaskStatus.Cancelling;
                    }

                    return CancelableBackgroundTaskStatus.Running;
                }

                if (IsCompleted)
                {
                    if (IsCanceled)
                    {
                        return CancelableBackgroundTaskStatus.Canceled;
                    }

                    if (Exception is not null || !IsSucceeded)
                    {
                        return CancelableBackgroundTaskStatus.Failed;
                    }

                    return CancelableBackgroundTaskStatus.Completed;
                }

                return CancelableBackgroundTaskStatus.Idle;
            }
        }

        /// <summary>
        /// Gets a value indicating whether the task was cancelled before it reported failure.
        /// <para>Read while the run is still finishing - its source is cleaned up in a continuation that runs only
        /// after the run has ended - so a run stopped by its operator is recognized as cancelled and
        /// is not wrapped as a <see cref="BackgroundTaskFailureException"/> for having returned false.</para>
        /// <para>Only a cancellation requested through this task's own source counts: an
        /// <see cref="OperationCanceledException"/> raised inside the run for another reason, such as a request
        /// timeout, is a failure and is kept in <see cref="BackgroundTask.Exception"/>.</para>
        /// </summary>
        protected override bool WasCanceled => cancellationTokenSource?.IsCancellationRequested ?? false;

        /// <summary>
        /// Gets a value indicating whether the last run ended because <see cref="Stop"/> or <see cref="StopAsync"/>
        /// requested its cancellation.
        /// <para>A fault is not a cancellation: an <see cref="OperationCanceledException"/> this task's source did not
        /// request, such as a request timeout, leaves it false. Reset by <see cref="Start"/>.</para>
        /// </summary>
        public bool IsCanceled
        {
            get
            {
                lock (lockObject)
                {
                    return isCanceled;
                }
            }
        }

        /// <summary>
        /// Gets a value indicating whether a cancellation requested through <see cref="Stop"/> or <see cref="StopAsync"/> is still draining (DiGi.Core#15).
        /// <para>True from the request until the run has finished and its cancellation source has been cleaned up; a task stopped by its operator reports <see cref="CancelableBackgroundTaskStatus.Cancelling"/> for as long as it holds. Reset by <see cref="Start"/>.</para>
        /// </summary>
        public bool IsCancelling
        {
            get
            {
                lock (lockObject)
                {
                    return isCancelling;
                }
            }
        }

        /// <summary>
        /// Starts the background task execution synchronously.
        /// </summary>
        public override void Start()
        {
            lock (lockObject)
            {
                if (IsRunning)
                {
                    return;
                }

                // A run that completed on its own was never cleaned up by Stop/StopAsync - dispose its source
                // before it is replaced, or every restart after a natural completion leaks one.
                cancellationTokenSource?.Dispose();

                isCanceled = false;
                isCancelling = false;
                cancellationTokenSource = new CancellationTokenSource();

                base.Start();
            }
        }

        /// <summary>
        /// Requests cancellation of the background task and returns without waiting for the run to finish (DiGi.Core#15).
        /// <para>The run drains in the background: <see cref="IsCancelling"/> stays true until it ends, the <see cref="Cancelling"/> event fires here and the <see cref="Canceled"/> event once the drain has completed.</para>
        /// </summary>
        public void Stop()
        {
            RequestStop();
        }

        /// <summary>
        /// Requests cancellation of the background task and returns without waiting for the run to finish (DiGi.Core#15).
        /// <para>Same as <see cref="Stop"/>; the returned task completes once the cancellation request has been made, not when the drained run ends.</para>
        /// </summary>
        /// <returns>A task that completes once cancellation has been requested; observe <see cref="IsCancelling"/>, the <see cref="Canceled"/> event or <see cref="BackgroundTask.Stopped"/> for the end of the drain.</returns>
        public Task StopAsync()
        {
            RequestStop();

            return Task.CompletedTask;
        }

        /// <summary>
        /// Executes the background task with cancellation support.
        /// <para>An <see cref="OperationCanceledException"/> is treated as a cancellation only when this task's
        /// source requested it (<see cref="Stop"/> or <see cref="StopAsync"/>). Any other one - a request timeout,
        /// a callee's own linked source - is stored in <see cref="BackgroundTask.Exception"/> like any fault, so
        /// the real cause reaches the task row instead of the generic <see cref="BackgroundTaskFailureException"/>.</para>
        /// </summary>
        /// <returns>True if the task succeeded; otherwise, false.</returns>
        protected override async Task<bool> ExecuteAsync()
        {
            if (cancellationTokenSource == null)
            {
                return false;
            }

            try
            {
                bool result = await ExecuteAsync(cancellationTokenSource.Token);
                if (cancellationTokenSource.IsCancellationRequested)
                {
                    // The run noticed the stop and returned without throwing.
                    MarkCanceled();
                }

                return result;
            }
            catch (OperationCanceledException) when (cancellationTokenSource.IsCancellationRequested)
            {
                // Canceled by Stop/StopAsync - reported through Canceled, not as a fault.
                MarkCanceled();
            }
            catch (Exception exception_Temp)
            {
                // Includes an OperationCanceledException this task's source did not request, such as a request
                // timeout: a failure the operator has to see, not a cancellation.
                exception = exception_Temp;
            }

            return false;
        }

        /// <summary>
        /// When overridden in a derived class, defines the work to be executed with a cancellation token.
        /// </summary>
        /// <param name="token">The cancellation token to observe.</param>
        /// <returns>True if the task succeeded; otherwise, false.</returns>
        protected abstract Task<bool> ExecuteAsync(CancellationToken token);

        /// <summary>
        /// Ends the current run as canceled from inside it: the run's own cancellation source is cancelled, so the run completes as <see cref="CancelableBackgroundTaskStatus.Canceled"/> with no <see cref="BackgroundTask.Exception"/> once <see cref="ExecuteAsync(CancellationToken)"/> returns.
        /// <para>For a run the operator declined before it did any work, such as a cancelled options dialog: returning false alone reads as a refusal and is wrapped in a <see cref="BackgroundTaskFailureException"/>, which a host logs as a failure (DiGi-Organization/DiGi.GIS.PostgreSQL.UI#61). Call it and then return; the <see cref="Canceled"/> event is not raised, as it is only for a stop requested from outside. Outside a run it does nothing.</para>
        /// </summary>
        protected void CancelRun()
        {
            CancellationTokenSource? cancellationTokenSource_Temp;

            lock (lockObject)
            {
                cancellationTokenSource_Temp = cancellationTokenSource;
            }

            cancellationTokenSource_Temp?.Cancel();
        }

        /// <summary>
        /// Raises the Canceled event.
        /// </summary>
        protected virtual void OnCanceled() => Canceled?.Invoke(this, EventArgs.Empty);

        /// <summary>
        /// Raises the Cancelling event.
        /// </summary>
        protected virtual void OnCancelling() => Cancelling?.Invoke(this, EventArgs.Empty);

        /// <summary>
        /// Disposes the cancellation token source.
        /// <para>The completed task is kept, so the status reports the outcome of the last run until the next
        /// <see cref="Start"/>.</para>
        /// </summary>
        private void Cleanup()
        {
            lock (lockObject)
            {
                cancellationTokenSource?.Dispose();
                cancellationTokenSource = null;
            }
        }

        /// <summary>
        /// Records that the current run was cancelled through this task's own source.
        /// </summary>
        private void MarkCanceled()
        {
            lock (lockObject)
            {
                isCanceled = true;
            }
        }

        /// <summary>
        /// Requests cancellation once: a repeated stop is a no-op, a run that already finished on its own is only cleaned up, then <see cref="Cancelling"/> is raised, the source cancelled and the drain handed to <see cref="CompleteStopAsync"/> (DiGi.Core#15).
        /// </summary>
        private void RequestStop()
        {
            CancellationTokenSource? cancellationTokenSource_Temp;
            Task? task_Temp;

            lock (lockObject)
            {
                cancellationTokenSource_Temp = cancellationTokenSource;
                task_Temp = Task;

                if (cancellationTokenSource_Temp == null || task_Temp == null || isCancelling)
                {
                    return;
                }

                if (task_Temp.IsCompleted)
                {
                    // The run finished on its own and its source only waits for the next Start: disposing it here is
                    // cleanup, not a cancellation - raising Canceled would report a stop nobody requested (DiGi.Core#15).
                    Cleanup();
                    return;
                }

                isCancelling = true;
            }

            OnCancelling();
            cancellationTokenSource_Temp.Cancel();

            _ = CompleteStopAsync(cancellationTokenSource_Temp, task_Temp);
        }

        /// <summary>
        /// Awaits the drained run, then - only while its source is still the current one - cleans it up, clears <see cref="IsCancelling"/> and raises <see cref="Canceled"/> (DiGi.Core#15).
        /// </summary>
        /// <param name="cancellationTokenSource_Temp">The source the stop was requested on.</param>
        /// <param name="task_Temp">The run to drain.</param>
        /// <returns>A task that completes once the drain has been finished and reported.</returns>
        private async Task CompleteStopAsync(CancellationTokenSource cancellationTokenSource_Temp, Task task_Temp)
        {
            try
            {
                await task_Temp;
            }
            catch (Exception)
            {
                // The run records its own outcome; a fault here must not escape as an unobserved continuation task.
            }

            bool raiseCanceled;

            lock (lockObject)
            {
                // A restart can replace the source between the run's end and this continuation: then Start owns the
                // cleanup and the new run's state, and a Canceled for the old run would be stale.
                if (!ReferenceEquals(cancellationTokenSource, cancellationTokenSource_Temp))
                {
                    return;
                }

                raiseCanceled = cancellationTokenSource_Temp.IsCancellationRequested;

                Cleanup();
                isCancelling = false;
            }

            if (raiseCanceled)
            {
                OnCanceled();
            }
        }
    }
}