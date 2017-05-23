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

            ButtonBox.WidthRequest = SizeUtils.GetWidthSize(182);
            ButtonBox.HeightRequest = SizeUtils.GetHeightSize(230);
            ButtonTitle.FontSize = SizeUtils.GetFontSize(26);
            ButtonTitle.On<Xamarin.Forms.PlatformConfiguration.Tizen>().SetFontWeight(FontWeight.Normal);

            MessagingCenter.Subscribe<App, string>(this, "NavigationKeyPressed", (sender, e) =>
            {
                if (isMoveMode && IsEnabled)
                {
                    OnMoveCommand?.Execute(e);
                }
            });

            //InitializeLongTapGesture();
        }

        /*
        private void InitializeLongTapGesture()
        {
            var longTapGesture = new LongTapGestureRecognizer
            {
                Timeout = 0.5
            };
            longTapGesture.TapCompleted += (sender, args) =>
            {
                ShowContextPopup();
            };

            View.GestureRecognizers.Add(longTapGesture);
        }
        */
        /// <summary>
        /// A method for showing Context popup
        /// </summary>
        public override void ShowContextPopup()
        {
            if (isShowOptions)
            {
                return;
            }

            ContextPopup popup = new ContextPopup
            {
                IsAutoHidingEnabled = true,
                Orientation = ContextPopupOrientation.Vertical,
                DirectionPriorities = new ContextPopupDirectionPriorities(ContextPopupDirection.Down, ContextPopupDirection.Up, ContextPopupDirection.Right, ContextPopupDirection.Left)
            };

            popup.Items.Add(new ContextPopupItem("MOVE"));
            popup.Items.Add(new ContextPopupItem("UNPIN"));

            popup.SelectedIndexChanged += (sender, args) =>
            {
                var ctxPopup = sender as ContextPopup;
                if (ctxPopup.SelectedIndex == 0)
                {
                    OnMoveFinishedCommand.Execute("");
                }
                else if (ctxPopup.SelectedIndex == 1)
                {
                    OnUnpinCommand.Execute("");
                }

                popup.Dismiss();
            };

            popup.Dismissed += (sender, args) =>
            {
                var ctxPopup = sender as ContextPopup;
                isShowOptions = false;

                if (ctxPopup.SelectedIndex == -1)
                {
                    OnDefaultModeCommand.Execute("");
                }
                else if (ctxPopup.SelectedIndex == 1)
                {
                    OnShowOptionsCommand?.Execute(isShowOptions);
                }
            };

            popup.Show(View, View.Width / 2, View.Height - (moveTransitionHeight + selectTransitionHeight));
            ButtonTitle.FadeTo(0, 300);
            isShowOptions = true;
        }


        /// <summary>
        /// Handles Button Clicked event
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when button is clicked</param>
        public override async void OnClicked(object sender, EventArgs e)
        {
            if (!isMoveMode)
            {
                if (OnClickedCommand != null)
                {
                    OnClickedCommand.Execute("");
                }

                await View.FadeTo(0.99, 300);
            }
            else
            {
                OnMoveFinishedCommand.Execute("");
            }
        }

        /// <summary>
        /// A method for handling the button when button is changed to move mode
        /// </summary>
        /// <param name="moveMode">A flag indicates whether the button is move mode or not</param>
        /// <param name="isDefault">A flag indicates whether this method is called by ChangeToDefaultMode method</param>
        public override async void ChangeMoveMode(bool moveMode, bool isDefault)
        {
            isMoveMode = moveMode;

#pragma warning disable CS4014
            if (moveMode)
            {
                ButtonTitle.FadeTo(0, 300);

                for (int i = 0; i < 2; i++)
                {
                    LeftBtnImg.FadeTo(1, 300);
                    await RightBtnImg.FadeTo(1, 300);
                    LeftBtnImg.FadeTo(0, 300);
                    await RightBtnImg.FadeTo(0, 300);
                }
            }
            else
            {
                if (!isDefault)
                {
                    await View.TranslateTo(SizeUtils.GetWidthSize((int)View.TranslationX), 0, 300);
                }
                else
                {
                    await View.TranslateTo(0, SizeUtils.GetHeightSize((int)View.TranslationY), 0);
                    await View.TranslateTo(0, 0, 300);
                }

                OnFocused(null, null);
            }

            OnShowOptionsCommand?.Execute(moveMode);
#pragma warning restore CS4014
        }

        /// <summary>
        /// A method for changing context popup mode
        /// </summary>
        /// <param name="showOptions">Options for change context popup mode</param>
        public override async void ChangeShowOptionsMode(bool showOptions)
        {
            if (showOptions)
            {
#pragma warning disable CS4014
                View.TranslateTo(0, -moveTransitionHeight, 300);
                ButtonImage.ScaleTo(1, 300);
#pragma warning restore CS4014
            }
            else
            {
                await View.TranslateTo(0, 0, 300);
                OnFocused(null, null);
            }

            OnShowOptionsCommand?.Execute(showOptions);
        }

        /// <summary>
        /// Handles Button Focused event
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when button is focused</param>
        public override async void OnFocused(object sender, FocusEventArgs e)
        {
            isFocused = true;
            if (isMoveMode || isShowOptions)
            {
                return;
            }

            if (OnFocusedCommand != null)
            {
                OnFocusedCommand.Execute("");
            }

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
            isFocused = false;

            if (!isMoveMode && !isShowOptions)
            {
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
}