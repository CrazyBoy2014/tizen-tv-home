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

namespace LibTVRefCommonPortable.Utils
{
    /// <summary>
    /// An interface for the Window management.
    /// </summary>
    public interface IWindowAPIs
    {
        /// <summary>
        /// A method minimizes the app's window.
        /// </summary>
        /// <param name="iconified">A minimize status</param>
        void SetIconified(bool iconified);

        /// <summary>
        /// A method provides a minimized status of the App.
        /// </summary>
        /// <returns>A status of minimized of app.</returns>
        bool GetIconified();

        void Active();
    }
}
