using System.Collections.Generic;
using System.Threading.Tasks;

namespace StudySystem.Controls.Words
{
    internal class AsyncAutoResetEvent
    {
        private static readonly Task COMPLETED = Task.FromResult(true);
        private readonly Queue<TaskCompletionSource<bool>> waitingQueue = new Queue<TaskCompletionSource<bool>>();
        private bool isSignaled;

        public AsyncAutoResetEvent(bool isSignaled)
        {
            this.isSignaled = isSignaled;
        }

        public Task WaitAsync()
        {
            lock (waitingQueue)
            {
                if (isSignaled)
                {
                    // It is signaled, no reason to wait
                    isSignaled = false;
                    return COMPLETED;
                }
                else
                {
                    // It is not signaled, start waiting async mode
                    var tcs = new TaskCompletionSource<bool>();
                    waitingQueue.Enqueue(tcs);
                    return tcs.Task;
                }
            }
        }

        public void Set()
        {
            TaskCompletionSource<bool>? toRelease = null;

            lock (waitingQueue)
            {
                if (waitingQueue.Count > 0)
                    // Don't set it to signaled, empty the queue first
                    toRelease = waitingQueue.Dequeue();
                else if (!isSignaled)
                    // Nobody is currently waiting and it is not signaled
                    isSignaled = true;
                else
                {
                    // It is already signaled
                }
            }

            toRelease?.SetResult(true); // This should move into the first if block
        }
    }
}
