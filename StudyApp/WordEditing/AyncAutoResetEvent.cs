using System.Collections.Generic;
using System.Threading.Tasks;

namespace StudyApp.WordEditing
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
                    isSignaled = false;
                    return COMPLETED;
                }
                else
                {
                    var tcs = new TaskCompletionSource<bool>();
                    waitingQueue.Enqueue(tcs);
                    return tcs.Task;
                }
            }
        }

        public void Set()
        {
            TaskCompletionSource<bool> toRelease = null;

            lock (waitingQueue)
            {
                if (waitingQueue.Count > 0)
                    toRelease = waitingQueue.Dequeue();
                else if (!isSignaled)
                    isSignaled = true;
            }

            toRelease?.SetResult(true);
        }
    }
}
