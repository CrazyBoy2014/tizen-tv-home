/*
 * Copyright (c) 2017 Samsung Electronics Co., Ltd
 *
 * Licensed under the Flora License, Version 1.1 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://floralicense.org/license/
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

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
