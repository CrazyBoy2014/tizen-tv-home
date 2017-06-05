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
using System.Windows.Input;
using Xamarin.Forms;

namespace LibTVRefCommonPortable.DataModels
{
    /// <summary>
    /// A Action class which can invoke a Command
    /// </summary>
    public class CommandAction : IAction
    {
        /// <summary>
        /// A next description after invocation of the Command.
        /// </summary>
        public string NextStateDescription { get; set; }

        /// <summary>
        /// A Command to be executed
        /// </summary>
        public event EventHandler<String> Command;

        /// <summary>
        /// A Command parameter.
        /// </summary>
        public string CommandParameter { get; set; }

        /// <summary>
        /// A method execute a action.
        /// </summary>
        /// <returns>A next statue of a Shortcut.</returns>
        public string Execute()
        {
            Command?.Invoke(this, CommandParameter);
            return NextStateDescription;
        }
    }
}
