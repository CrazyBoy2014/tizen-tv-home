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

using Xamarin.Forms;

namespace TVApps.Controls
{
    /// <summary>
    /// A custom control for TVButton to get pressed/release status
    /// </summary>
    public partial class CustomButton : Button
    {
        /// <summary>
        /// A event handler for button released event
        /// </summary>
        public EventHandler OnButtonUp;

        /// <summary>
        /// A event handler for button pressed event
        /// </summary>
        public EventHandler OnButtonDown;

        /// <summary>
        /// A constructor
        /// </summary>
        public CustomButton()
        {
            InitializeComponent();
        }
    }
}
