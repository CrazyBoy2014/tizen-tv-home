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
using LibTVRefCommonPortable.Utils;
using System;
using Tizen.Xamarin.Forms.Extension;
using Xamarin.Forms;
using Xamarin.Forms.PlatformConfiguration.TizenSpecific;

namespace TVHome.Controls
{
    /// <summary>
    /// Custom Control for Thumbnail Button in Sub Panel
    /// </summary>
    public partial class SubPanelThumbnailButton : PanelButton
    {
        /// <summary>
        /// Constructor
        /// </summary>
        public SubPanelThumbnailButton()
        {
            InitializeComponent();

            WidthRequest = SizeUtils.GetWidthSize(320);
            HeightRequest = SizeUtils.GetHeightSize(180);
            ThumbnailTitle.FontSize = SizeUtils.GetFontSize(26);
            ThumbnailTitle.On<Xamarin.Forms.PlatformConfiguration.Tizen>().SetFontWeight(FontWeight.Normal);

        }

        /// <summary>
        /// Handles Button Clicked event
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when button is clicked</param>
        public override async void OnClicked(object sender, EventArgs e)
        {
            OnClickedCommand?.Execute("");

            await this.FadeTo(0.9, 300);
        }

        /// <summary>
        /// Handles Button Focused event
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when button is focused</param>
        public override async void OnFocused(object sender, FocusEventArgs e)
        {
            DebuggingUtils.Dbg("SubPanelThumbnailButton " + ThumbnailTitle.Text + " - OnFocused");

            PanelButtonState = PanelButtonState.Focused;

            OnFocusedCommand?.Execute("");

#pragma warning disable CS4014
            ThumbnailGradient.Source = "ic_list_thumbnail_gradient_focused.9.png";
            ThumbnailTitle.On<Xamarin.Forms.PlatformConfiguration.Tizen>().SetFontWeight(FontWeight.Medium);
            //ThumbnailTitle.FadeTo(0.8, 300);
#pragma warning restore CS4014
            await this.ScaleTo(1.2, 300);
        }

        /// <summary>
        /// Handles Button Unfocused event
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when button is unfocused</param>
        public override async void OnUnfocused(object sender, FocusEventArgs e)
        {
            DebuggingUtils.Dbg("SubPanelThumbnailButton " + ThumbnailTitle.Text + " - OnUnfocused");

            if (!IsOptionsShowing)
            {
                PanelButtonState = PanelButtonState.Show;
            }

#pragma warning disable CS4014
            //ThumbnailTitle.FadeTo(0.3, 300);
            ThumbnailGradient.Source = "ic_list_thumbnail_gradient_normal.9.png";
            ThumbnailTitle.On<Xamarin.Forms.PlatformConfiguration.Tizen>().SetFontWeight(FontWeight.Normal);
#pragma warning restore CS4014
            await this.ScaleTo(1.0, 300);
        }

        public override void OnMoveStarting()
        {

        }

        /// <summary>
        /// A method for handling the button when button is changed to move mode
        /// </summary>
        /// <param name="isMoveCanceled">A flag indicates whether moving is canceled or not</param>
        public override void OnMoveFinishing(bool isMoveCanceled)
        {

        }

        /// <summary>
        /// A method for showing Context popup
        /// </summary>
        public override void ShowContextPopup()
        {
            if (popup != null)
            {
                return;
            }

            popup = new ContextPopup
            {
                IsAutoHidingEnabled = true,
                Orientation = ContextPopupOrientation.Vertical,
                DirectionPriorities = new ContextPopupDirectionPriorities(ContextPopupDirection.Down, ContextPopupDirection.Up, ContextPopupDirection.Right, ContextPopupDirection.Left)
            };

            PanelButtonState = PanelButtonState.ShowingOption;

            popup.Items.Add(new ContextPopupItem("REMOVE"));
            popup.Items.Add(new ContextPopupItem("CLEAR ALL"));

            popup.SelectedIndexChanged += (sender, args) =>
            {
                var ctxPopup = sender as ContextPopup;
                switch (ctxPopup.SelectedIndex)
                {
                    case 0:
                        OnClearCommand.Execute("");
                        ctxPopup.Dismiss();
                        break;

                    case 1:
                        OnClearAllCommand.Execute("");
                        ctxPopup.Dismiss();
                        break;
                }
            };

            popup.Dismissed += (sender, args) =>
            {
                popup = null;
            };

            DebuggingUtils.Dbg("auto hiding = " + popup.IsAutoHidingEnabled);

            popup.Show(this);
        }

        /// <summary>
        /// A method for changing context popup mode
        /// </summary>
        /// <param name="showOptions">Options for change context popup mode</param>
        public override void ChangeShowOptionsMode(bool showOptions)
        {
        }
    }
}