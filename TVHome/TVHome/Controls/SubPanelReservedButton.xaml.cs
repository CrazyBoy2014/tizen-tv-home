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
using Xamarin.Forms.PlatformConfiguration.TizenSpecific;

namespace TVHome.Controls
{
    /// <summary>
    /// Custom Control for Button in Sub Panel
    /// </summary>
    public partial class SubPanelReservedButton : PanelButton
    {
        /// <summary>
        /// SubPanel icon's transition height value when it focused.
        /// </summary>
        private int selectTransitionHeight = SizeUtils.GetHeightSize(22);

        /// <summary>
        /// Constructor
        /// </summary>
        public SubPanelReservedButton()
        {
            InitializeComponent();

            ButtonBox.WidthRequest = SizeUtils.GetWidthSize(182);
            ButtonBox.HeightRequest = SizeUtils.GetHeightSize(230);
            ButtonTitle.FontSize = SizeUtils.GetFontSize(26);
            ButtonTitle.On<Xamarin.Forms.PlatformConfiguration.Tizen>().SetFontWeight(FontWeight.Normal);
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
            ButtonTitle.On<Xamarin.Forms.PlatformConfiguration.Tizen>().SetFontWeight(FontWeight.Medium);
            ButtonTitle.FadeTo(0.99, 300);
            ButtonTitle.TranslateTo(0, selectTransitionHeight, 300);
#pragma warning restore CS4014
            await ButtonImage.ScaleTo(1.3, 300);
        }

        /// <summary>
        /// Handles Button Unfocused event
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when button is unfocused</param>
        public override async void OnUnfocused(object sender, FocusEventArgs e)
        {
#pragma warning disable CS4014
            ButtonTitle.On<Xamarin.Forms.PlatformConfiguration.Tizen>().SetFontWeight(FontWeight.Normal);
            ButtonTitle.FadeTo(0.5, 300);
            ButtonTitle.TranslateTo(0, 0, 300);
#pragma warning restore CS4014
            await ButtonImage.ScaleTo(1, 300);
        }

        /// <summary>
        /// A method for handling the button when button is changed to move mode
        /// </summary>
        /// <param name="isMoveMode">A flag indicates whether the button is move mode or not</param>
        /// <param name="isDefault">A flag indicates whether this method is called by ChangeToDefaultMode method</param>
        public override void ChangeMoveMode(bool isMoveMode, bool isDefault)
        {

        }

        /// <summary>
        /// A method for changing the button's LayoutOptions according to parameter
        /// </summary>
        /// <param name="isMoveMode">A flag indicates whether the SubPanel is MoveMode or not</param>
        public override void ChangeLayoutOptions(bool isMoveMode)
        {
            if (isMoveMode)
            {
                View.VerticalOptions = LayoutOptions.End;
            }
            else
            {
                View.VerticalOptions = LayoutOptions.Start;
            }

            View.TranslateTo(0, 0, 0);
        }

        /// <summary>
        /// A method for showing Context popup
        /// </summary>
        public override void ShowContextPopup()
        {
        }
    }
}