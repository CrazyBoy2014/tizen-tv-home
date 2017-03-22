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

namespace LibTVRefCommonTizen.Ports
{
    public class ElmPort
    {
        internal class Elm
        {
            internal delegate bool EcoreEventHanlderCallback(IntPtr data, int type, IntPtr ei);

            [DllImport("libelementary.so.1", EntryPoint = "elm_win_keygrab_set", CallingConvention = CallingConvention.Cdecl)]
            internal static extern IntPtr elm_win_keygrab_set(IntPtr obj, string key, ulong modifiers, ulong  not_modifiers, int proirity, int grab_mode);

            [DllImport("libelementary.so.1", EntryPoint = "elm_win_iconified_set", CallingConvention = CallingConvention.Cdecl)]
            internal static extern void elm_win_iconified_set(IntPtr obj, bool iconified);

            [DllImport("libelementary.so.1", EntryPoint = "elm_win_iconified_get", CallingConvention = CallingConvention.Cdecl)]
            internal static extern bool elm_win_iconified_get(IntPtr obj);
        }

        public static void SetKeyGrabExclusively(IntPtr window, string key)
        {
            DebuggingPort.D("Grab Key Event for :" + key);
            Elm.elm_win_keygrab_set(window, key, 0, 0, 0, 1024);
        }

        public static void SetIconified(IntPtr window, bool iconified)
        {
            DebuggingPort.D("Iconified :" + iconified);
            Elm.elm_win_iconified_set(window, iconified);
        }

        public static bool GetIconified(IntPtr window)
        {
            return Elm.elm_win_iconified_get(window);
        }
    }
}
