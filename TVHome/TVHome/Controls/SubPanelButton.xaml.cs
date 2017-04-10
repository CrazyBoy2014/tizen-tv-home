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
using Tizen.Xamarin.Forms.Extension;

namespace TVHome.Controls
{
    /// <summary>
    /// Custom Control for Button in Sub Panel
    /// </summary>
    public partial class SubPanelButton : PanelButton
    {
        /// <summary>
        /// A flag which enable showing a popup
        /// </summary>
        private bool isPopupShowing = false;

        /// <summary>
        /// SubPanel icon's transition height value when it focused.
        /// </summary>
        private int selectTransitionHeight = SizeUtils.GetHeightSize(22);

        /// <summary>
        /// SubPanel icon's transition height value when it focused.
        /// </summary>
        private int moveTransitionHeight = SizeUtils.GetHeightSize(130);

        /// <summary>
        /// Constructor
        /// </summary>
        public SubPanelButton()
        {
            InitializeComponent();

            ButtonBox.WidthRequest = SizeUtils.GetWidthSize(236);
            ButtonBox.HeightRequest = SizeUtils.GetHeightSize(240);
            ButtonTitle.FontSize = SizeUtils.GetFontSize(26);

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
            if (isPopupShowing)
            {
                return;
            }

            ContextPopup popup = new ContextPopup
            {
                IsAutoHidingEnabled = true,
                Orientation = ContextPopupOrientation.Vertical,
                DirectionPriorities = new ContextPopupDirectionPriorities(ContextPopupDirection.Down, ContextPopupDirection.Up, ContextPopupDirection.Right, ContextPopupDirection.Left)
            };

            popup.Items.Add(new ContextPopupItem("UNPIN"));
            popup.Items.Add(new ContextPopupItem("MOVE"));

            popup.SelectedIndexChanged += (sender, args) =>
            {
                var ctxPopup = sender as ContextPopup;
                if (ctxPopup.SelectedIndex == 0)
                {
                    OnUnpinCommand.Execute("");
                    ctxPopup.Dismiss();
                }
                else if (ctxPopup.SelectedIndex == 1)
                {
                    OnMoveFinishedCommand.Execute("");
                    ctxPopup.Dismiss();
                }
            };

            popup.Dismissed += (sender, args) =>
            {
                isPopupShowing = false;
            };

            popup.Show(View);
            isPopupShowing = true;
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
        public override async void ChangeMoveMode(bool moveMode)
        {
#pragma warning disable CS4014
            if (moveMode)
            {
                ButtonTitle.FadeTo(0, 300);
                View.TranslateTo(0, -moveTransitionHeight, 300);
                ButtonImage.ScaleTo(1, 300);
                isMoveMode = true;

                for (int i = 0; i < 2; i++)
                {
                    LeftBtnImg.FadeTo(1, 300);
                    await RightBtnImg.FadeTo(1, 300);
                    LeftBtnImg.FadeTo(0, 300);
                    await RightBtnImg.FadeTo(0, 300);
                }

                LeftBtnImg.FadeTo(1, 300);
                await RightBtnImg.FadeTo(1, 300);
            }
            else
            {
                isMoveMode = false;

                LeftBtnImg.FadeTo(0, 300);
                RightBtnImg.FadeTo(0, 300);
            }
#pragma warning restore CS4014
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
        /// Handles Button Focused event
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when button is focused</param>
        public override async void OnFocused(object sender, FocusEventArgs e)
        {
            isFocused = true;
            if (isMoveMode)
            {
                return;
            }

            if (OnFocusedCommand != null)
            {
                OnFocusedCommand.Execute("");
            }

#pragma warning disable CS4014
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
            isFocused = false;

            if (!isMoveMode)
            {
#pragma warning disable CS4014
                ButtonTitle.FadeTo(0.5, 300);
                ButtonTitle.TranslateTo(0, 0, 300);
#pragma warning restore CS4014
                await ButtonImage.ScaleTo(1, 300);
            }
        }

        /// <summary>
        /// A method is called when right navigation button is clicked
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when right navigation button is clicked</param>
        private void OnMoveToRightClicked(object sender, EventArgs e)
        {
            OnMoveCommand.Execute("right");
        }

        /// <summary>
        /// A method is called when left navigation button is clicked
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when left navigation button is clicked</param>
        private void OnMoveToLeftClicked(object sender, EventArgs e)
        {
            OnMoveCommand.Execute("left");
        }
    }
}