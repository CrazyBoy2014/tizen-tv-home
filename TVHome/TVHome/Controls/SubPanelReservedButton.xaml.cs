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
using LibTVRefCommonPortable.Utils;
using Xamarin.Forms;

namespace TVHome.Controls
{
    /// <summary>
    /// Custom Control for Button in Sub Panel
    /// </summary>
    public partial class SubPanelReservedButton : PanelButton
    {
        /// <summary>
        /// Constructor
        /// </summary>
        public SubPanelReservedButton()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Handles Button Clicked event
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when button is clicked</param>
        public override async void OnClicked(object sender, EventArgs e)
        {
            if (OnClickedCommand != null)
            {
                OnClickedCommand.Execute("");
            }

            await View.FadeTo(0.99, 300);
        }

        /// <summary>
        /// Handles Button Focused event
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when button is focused</param>
        public override async void OnFocused(object sender, FocusEventArgs e)
        {
            if (OnFocusedCommand != null)
            {
                OnFocusedCommand.Execute("");
            }

#pragma warning disable CS4014
            ButtonTitle.FadeTo(0.99, 300);
            ButtonTitle.TranslateTo(0, 51.0145, 300);
            ButtonImage.ScaleTo(1.3, 300);
#pragma warning restore CS4014
            await ButtonBgImage.ScaleTo(1.3, 300);
        }

        /// <summary>
        /// Handles Button Unfocused event
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when button is unfocused</param>
        public override async void OnUnfocused(object sender, FocusEventArgs e)
        {
#pragma warning disable CS4014
            ButtonTitle.FadeTo(0.5, 300);
            ButtonTitle.TranslateTo(0, 0, 300);
            ButtonImage.ScaleTo(1, 300);
#pragma warning restore CS4014
            await ButtonBgImage.ScaleTo(1, 300);
        }
    }
}