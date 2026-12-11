using Project.Network;
using UnityEngine;

namespace Project.Events.Steps
{
    public static class EventGate
    {
        static int running;
        static bool failed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
            running = 0;
            failed = false;
        }

        public static bool Running
        {
            get { return running > 0; }
        }

        public static async Awaitable<ApiException> Watch(Awaitable<ApiException> call)
        {
            if (running == 0)
            {
                failed = false;
            }
            running++;
            var failure = await call;
            running--;
            failed |= failure != null;
            return failure;
        }

        public static bool TakeFailure()
        {
            var value = failed;
            failed = false;
            return value;
        }
    }
}
