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
using LibTVRefCommonPortable.Utils;
using Xamarin.Forms;
using Tizen.Xamarin.Forms.Extension;
using Xamarin.Forms.PlatformConfiguration.TizenSpecific;

namespace TVHome.Controls
{
    /// <summary>
    /// Custom Control for Button in Sub Panel
    /// </summary>
    public partial class SubPanelButton : PanelButton
    {
        /// <summary>
        /// SubPanel icon's transition height value when it focused.
        /// </summary>
        private int selectTransitionHeight = SizeUtils.GetHeightSize(22);

        /// <summary>
        /// SubPanel icon's transition height value when it focused.
        /// </summary>
        private int moveTransitionHeight = SizeUtils.GetHeightSize(128);

        /// <summary>
        /// Constructor
        /// </summary>
        public SubPanelButton()
        {
            InitializeComponent();

            WidthRequest = SizeUtils.GetWidthSize(182);
            HeightRequest = SizeUtils.GetHeightSize(230);
            ButtonTitle.FontSize = SizeUtils.GetFontSize(26);
            ButtonTitle.On<Xamarin.Forms.PlatformConfiguration.Tizen>().SetFontWeight(FontWeight.Normal);

            // TODO : make this subscribe when it is in the move mode.
            MessagingCenter.Subscribe<App, string>(this, "NavigationKeyPressed", (sender, e) =>
            {
                if (IsButtonMoving)
                {
                    OnMoveCommand?.Execute(e);
                }
            });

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
                DirectionPriorities = new ContextPopupDirectionPriorities(ContextPopupDirection.Down, ContextPopupDirection.Up, ContextPopupDirection.Right, ContextPopupDirection.Left)
            };

            PanelButtonState = PanelButtonState.ShowingOption;

            popup.Items.Add(new ContextPopupItem("MOVE"));
            popup.Items.Add(new ContextPopupItem("UNPIN"));

            popup.SelectedIndexChanged += (sender, args) =>
            {
                var ctxPopup = sender as ContextPopup;
                DebuggingUtils.Dbg("popup SelectedIndexChanged = " + ctxPopup.SelectedIndex);
                switch (ctxPopup.SelectedIndex)
                {
                    case 0:
                        OnMoveToggleCommand.Execute("");
                        ctxPopup.Dismiss();
                        break;

                    case 1:
                        OnUnpinCommand.Execute("");
                        ctxPopup.Dismiss();
                        break;
                }
            };

            popup.Dismissed += (sender, args) =>
            {
                DebuggingUtils.Dbg("popup dismissed, " + PanelButtonState);
                var ctxPopup = sender as ContextPopup;
                if (ctxPopup.SelectedIndex == -1)
                {
                    OnDefaultModeCommand.Execute(string.Empty);
                }

                popup = null;
                if (!IsButtonMoving)
                {
                    PanelButtonState = PanelButtonState.Focused;
                }
            };

            popup.Show(this, Width / 2, Height - (moveTransitionHeight + selectTransitionHeight));
            ButtonTitle.FadeTo(0, 300);
        }

        /// <summary>
        /// Handles Button Clicked event
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when button is clicked</param>
        public override async void OnClicked(object sender, EventArgs e)
        {
            DebuggingUtils.Dbg("OnClicked, moving = " + IsButtonMoving);
            if (!IsButtonMoving)
            {
                OnClickedCommand?.Execute("");

                await this.FadeTo(0.99, 300);
            }
            else
            {
                OnMoveToggleCommand.Execute("");
            }
        }

        public override async void OnMoveStarting()
        {
            DebuggingUtils.Dbg("OnMoveStarting");

#pragma warning disable CS4014
            ButtonTitle.FadeTo(0, 300);

            for (int i = 0; i < 2; i++)
            {
                LeftBtnImg.FadeTo(1, 300);
                await RightBtnImg.FadeTo(1, 300);
                LeftBtnImg.FadeTo(0, 300);
                await RightBtnImg.FadeTo(0, 300);
            }
#pragma warning restore CS4014
        }

        /// <summary>
        /// A method for handling the button when button is changed to move mode
        /// </summary>
        /// <param name="isMoveCanceled">A flag indicates whether moving is canceled or not</param>
        public override async void OnMoveFinishing(bool isMoveCanceled = false)
        {
            DebuggingUtils.Dbg($"OnMoveFinishing, isMoveCanceled = {isMoveCanceled}");

#pragma warning disable CS4014
            if (!isMoveCanceled)
            {
                await this.TranslateTo(SizeUtils.GetWidthSize((int)TranslationX), 0, 300);
            }
            else
            {
                await this.TranslateTo(0, SizeUtils.GetHeightSize((int)TranslationY), 0);
                await this.TranslateTo(0, 0, 300);
            }

            OnFocused(null, null);
#pragma warning restore CS4014
        }

        /// <summary>
        /// A method for changing context popup mode
        /// </summary>
        /// <param name="showOptions">Options for change context popup mode</param>
        public override async void ChangeShowOptionsMode(bool showOptions)
        {
            DebuggingUtils.Dbg("ChangeShowOptionsMode, showOptions = " + showOptions);

            if (showOptions)
            {
#pragma warning disable CS4014
                this.TranslateTo(0, -moveTransitionHeight, 300);
                ButtonImage.ScaleTo(1, 300);
#pragma warning restore CS4014
            }
            else
            {
                await this.TranslateTo(0, 0, 300);
                OnFocused(null, null);
            }
        }

        /// <summary>
        /// Handles Button Focused event
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when button is focused</param>
        public override async void OnFocused(object sender, FocusEventArgs e)
        {
            DebuggingUtils.Dbg("SubPanelButton " + ButtonTitle.Text + " - OnFocused");

            if (IsOptionsShowing || IsButtonMoving)
            {
                DebuggingUtils.Dbg("SubPanelButton " + ButtonTitle.Text + " - OnFocused - IGNORE");
                return;
            }

            PanelButtonState = PanelButtonState.Focused;

            DebuggingUtils.Dbg("OnFocusedCommand = " + OnFocusedCommand.ToString());

            OnFocusedCommand?.Execute("");

#pragma warning disable CS4014
            ButtonTitle.On<Xamarin.Forms.PlatformConfiguration.Tizen>().SetFontWeight(FontWeight.Medium);
            ButtonTitle.FadeTo(0.8, 300);
            ButtonTitle.TranslateTo(0, selectTransitionHeight, 300);
#pragma warning restore CS4014
            await ButtonImage.ScaleTo(1.235, 300);
            ButtonDimmedImage.Scale = 1.235;
        }

        /// <summary>
        /// Handles Button Unfocused event
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when button is unfocused</param>
        public override async void OnUnfocused(object sender, FocusEventArgs e)
        {
            DebuggingUtils.Dbg("SubPanelButton " + ButtonTitle.Text + " - OnUnfocused");

            if (IsOptionsShowing || IsButtonMoving)
            {
                DebuggingUtils.Dbg("SubPanelButton " + ButtonTitle.Text + " - OnUnfocused - IGNORE");
                return;
            }

            PanelButtonState = PanelButtonState.Show;

#pragma warning disable CS4014
            ButtonTitle.On<Xamarin.Forms.PlatformConfiguration.Tizen>().SetFontWeight(FontWeight.Normal);
            ButtonTitle.FadeTo(0.6, 300);
            ButtonTitle.TranslateTo(0, 0, 300);
#pragma warning restore CS4014
            await ButtonImage.ScaleTo(1, 300);
            ButtonDimmedImage.Scale = 1.0;
        }
    }
}