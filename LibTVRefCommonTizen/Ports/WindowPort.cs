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
using LibTVRefCommonPortable.Utils;
using Xamarin.Forms.Platform.Tizen.Native;

namespace LibTVRefCommonTizen.Ports
{
    /// <summary>
    /// Handles Window APIs
    /// </summary>
    public class WindowPort : IWindowAPIs
    {
        internal class ElmWindow
        {
            [DllImport("libelementary.so.1", EntryPoint = "elm_win_keygrab_set", CallingConvention = CallingConvention.Cdecl)]
            internal static extern IntPtr ElmWinKeygrabSet(IntPtr obj, string key, ulong modifiers, ulong not_modifiers, int proirity, int grab_mode);

            [DllImport("libelementary.so.1", EntryPoint = "elm_win_iconified_set", CallingConvention = CallingConvention.Cdecl)]
            internal static extern void ElmWinIconfiedSet(IntPtr obj, bool iconified);

            [DllImport("libelementary.so.1", EntryPoint = "elm_win_iconified_get", CallingConvention = CallingConvention.Cdecl)]
            internal static extern bool ElmWinIconifiedGet(IntPtr obj);
        }

        /// <summary>
        /// The main window of the App
        /// </summary>
        static private Window mainWindow;
        public Window MainWindow
        {
            set
            {
                mainWindow = value;
            }
        }

        /// <summary>
        /// Sets the keygrab of the Elm_Win object
        /// </summary>
        /// <param name="key">
        /// keyname string to set keygrab
        /// </param>
        public void SetKeyGrabExclusively(string key)
        {
            if (mainWindow != null)
            {
                ElmWindow.ElmWinKeygrabSet((IntPtr)mainWindow, key, 0, 0, 0, 1024);
            }
        }

        /// <summary>
        /// Sets the iconified state of a window
        /// </summary>
        /// <param name="iconified">
        /// If true the window is iconified, otherwise false
        /// </param>
        public void SetIconified(bool iconified)
        {
            if (mainWindow != null)
            {
                ElmWindow.ElmWinIconfiedSet((IntPtr)mainWindow, iconified);
            }
        }

        /// <summary>
        /// Gets the iconified state of a window
        /// </summary>
        /// <returns>
        /// true if the window is iconified, otherwise false
        /// </returns>
        public bool GetIconified()
        {
            return (mainWindow != null) ? ElmWindow.ElmWinIconifiedGet((IntPtr)mainWindow) : false;
        }

        /// <summary>
        /// Activates the window object
        /// </summary>
        /// <remarks>
        /// This is just a request that a Window Manager may ignore, so calling this function does not ensure in any way that the window is going to be the active one after it
        /// </remarks>
        public void Active()
        {
            if (mainWindow != null)
            {
                mainWindow.Active();
            }
        }
    }
}
