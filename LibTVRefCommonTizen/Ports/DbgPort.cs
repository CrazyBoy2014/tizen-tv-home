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

using Xamarin.Forms.Platform.Tizen.Native;
using Tizen;
using LibTVRefCommonPortable.Utils;
using System.Runtime.CompilerServices;
using System;

namespace LibTVRefCommonTizen.Ports
{
    /// <summary>
    /// Platform dependent implementation for the Logging and the Popup displaying
    /// DbgPort is implementing IDebuggingAPIs which is defined in Calculator shared project
    /// </summary>
    /// <remarks>
    /// Please refer to Xamarin Dependency Service
    /// https://developer.xamarin.com/guides/xamarin-forms/dependency-service/introduction/
    /// </remarks>
    public class DbgPort : IDebuggingAPIs
    {
        /// <summary>
        /// A TV Home Windows reference
        /// This is used to display a Dialog
        /// </summary>
        public static Xamarin.Forms.Platform.Tizen.Native.Window MainWindow
        {
            set;
            get;
        }

        /// <summary>
        /// A Logging Tag
        /// </summary>
        public static string TAG = "home";


        /// <summary>
        /// A flag which enables console log writting
        /// </summary>
        private static readonly bool IsNeedToShowInConsole = true;

        public static string Prefix
        {
            set;
            get;
        }

        /// <summary>
        /// Displays a log message which developer want to check
        /// </summary>
        /// <param name="message"> A debugging message </param>
        /// <param name="file"> A file name that debugging message is exist </param>
        /// <param name="func"> A function name that debugging message is exist </param>
        /// <param name="line"> A line number that debugging message is exist </param>
        public void Dbg(string message, String file, String func, Int32 line)
        {
            D(message, file, func, line);
        }

        /// <summary>
        /// </summary>
        /// <param name="message"> A debugging message </param>
        /// <param name="file"> A file name that debugging message is exist </param>
        /// <param name="func"> A function name that debugging message is exist </param>
        /// <param name="line"> A line number that debugging message is exist </param>
        public void Err(string message, String file, String func, Int32 line)
        {
            E(message, file, func, line);
        }

        /// <summary>
        /// Displays a dialog with a given message
        /// </summary>
        /// <param name="message"> A debugging message </param>
        public void Popup(string message)
        {
            if (MainWindow == null)
            {
                return;
            }
            //bool result = await Xamarin.Forms.Page.DisplayAlert("Calculator", message, "OK");

            Dialog toast = new Dialog(MainWindow);
            toast.Title = message;
            toast.Timeout = 2.3;
            toast.BackButtonPressed += (s, e) =>
            {
                toast.Dismiss();
            };
            toast.Show();
        }

        /// <summary>
        /// Displays a log message which developer want to check
        /// </summary>
        /// <param name="message"> A debugging message </param>
        /// <param name="file"> A file name that debugging message is exist </param>
        /// <param name="func"> A function name that debugging message is exist </param>
        /// <param name="line"> A line number that debugging message is exist </param>
        public static void D(string message, [CallerFilePath] System.String file = "", [CallerMemberName] System.String func = "", [CallerLineNumber] System.Int32 line = 0)
        {
            Log.Debug(TAG, Prefix + ", " + message, file, func, line);
            if (IsNeedToShowInConsole)
            {
                Console.WriteLine(String.Format("{0}, {1}:{2},{3}", message, file.Substring(file.LastIndexOf("\\")), line, func));
            }

        }

        /// <summary>
        /// Displays an error log message
        /// </summary>
        /// <param name="message"> A debugging message </param>
        /// <param name="file"> A file name that debugging message is exist </param>
        /// <param name="func"> A function name that debugging message is exist </param>
        /// <param name="line"> A line number that debugging message is exist </param>
        public static void E(string message, [CallerFilePath] System.String file = "", [CallerMemberName] System.String func = "", [CallerLineNumber] System.Int32 line = 0)
        {
            Log.Error(TAG, Prefix + ", " + message, file, func, line);
            if (IsNeedToShowInConsole)
            {
                Console.WriteLine(String.Format("{0}, {1}:{2},{3}", message, file.Substring(file.LastIndexOf("\\")), line, func));
            }
        }
    }
}