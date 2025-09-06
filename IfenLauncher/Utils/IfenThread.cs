using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace IfenLauncher
{
    public class IfenThread
    {
        public interface Listener
        {
            void OnThreadUpdate(int fps);
        }

        public bool IsDefault = true;
        public Listener listener;
        public int fps { get; private set; }

        public IfenThread(int fps)
        {
            this.fps = fps;
        }

        CancellationTokenSource ts;
        public void Update()
        {
            if (IsDefault) return;

            int count = 0;
            int sleepMills = 1000 / fps;

            Stop();

            ts = new CancellationTokenSource();
            CancellationToken ct = ts.Token;
            Task.Factory.StartNew(() =>
            {
                while (true)
                {
                    if (!IsDefault)
                        Thread.Sleep(sleepMills);

                    //listener.OnThreadUpdate(fps);

                    count++;

                    if (ct.IsCancellationRequested)
                    {
                        // another thread decided to cancel
                        Console.WriteLine("task canceled");
                        break;
                    }
                }
            }, ct);
        }


        public void Stop()
        {
            if (ts != null)
                ts.Cancel();
        }

        public void UpdateFps(int fps)
        {
            this.fps = fps;
        }
    }
}
