using System;
using System.Runtime.InteropServices;

namespace CoreApp
{
    /// <summary>
    /// Sniper InterOp class for getting application's screen-shot.
    /// </summary>
    internal static partial class InterOp
    {
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void CallbackAddedRemoved(string appId, string instanceId);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void CallbackUpdated(string appId, string instanceId, string filename);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate int CallbackSkipUpdate(string appid, string instanceId, string filename);

        [StructLayout(LayoutKind.Sequential)]
        public struct SniperCallback
        {
            public CallbackAddedRemoved Added;
            public CallbackAddedRemoved Removed;
            public CallbackUpdated Updated;
            public CallbackSkipUpdate SkipUpdate;
        }

        [DllImport("sniper", CharSet = CharSet.Ansi)]
        internal static extern int sniper_init(IntPtr win, SniperCallback callbacks, string path, int w, int h);

        [DllImport("sniper", CharSet = CharSet.Ansi)]
        internal static extern int sniper_request_update(string instanceId);

        [DllImport("sniper", CharSet = CharSet.Ansi)]
        internal static extern int sniper_fini();
    }
}

/* End of a file */
