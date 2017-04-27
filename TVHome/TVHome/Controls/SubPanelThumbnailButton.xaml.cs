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
        /// A flag which will enable showing a popup.
        /// </summary>
        private bool isPopupShowing = false;

        /// <summary>
        /// Constructor
        /// </summary>
        public SubPanelThumbnailButton()
        {
            InitializeComponent();

            ButtonBox.WidthRequest = SizeUtils.GetWidthSize(320);
            ButtonBox.HeightRequest = SizeUtils.GetHeightSize(180);
            ThumbnailTitle.FontSize = SizeUtils.GetFontSize(26);
            ThumbnailTitle.On<Xamarin.Forms.PlatformConfiguration.Tizen>().SetFontWeight(FontWeight.Normal);

            //InitializeLongTapGesture();
        }

        /*
        private void InitializeLongTapGesture()
        {
            var longTapGesture = new LongTapGestureRecognizer
            {
                Timeout = 0.5
            };

            var tapGesture = new TapGestureRecognizer
            {
                NumberOfTapsRequired = 1
            };

            tapGesture.Tapped += (sender, args) =>
            {
                if (!isMoveMode)
                {
                    if (OnClickedCommand != null)
                    {
                        OnClickedCommand.Execute("");
                    }

                    View.FadeTo(0.99, 300);
                }
                else
                {
                    OnMoveFinishedCommand.Execute("");
                }
            };

            longTapGesture.TapCompleted += (sender, args) =>
            {
                ShowContextPopup();
                //OnMoveFinishedCommand.Execute("");
            };

            View.GestureRecognizers.Add(longTapGesture);
            //View.GestureRecognizers.Add(tapGesture);
        }
        */


        private void AnimationInitialize(object sender, EventArgs e)
        {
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

            await View.FadeTo(0.9, 300);
        }

        /// <summary>
        /// Handles Button Focused event
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when button is focused</param>
        public override async void OnFocused(object sender, FocusEventArgs e)
        {
            isFocused = true;

            if (OnFocusedCommand != null)
            {
                OnFocusedCommand.Execute("");
            }
            // Height, Width 확장 Animiation
            //var Animation = new Animation();
            //var viewHeightAnimation = new Animation(v => View.HeightRequest = v, 180, 216);
            //var viewWidthAnimation = new Animation(v => View.WidthRequest = v, 320, 384);
            //var imageWidthAnimation = new Animation(v => ThumbnailImage.Scale = v, 1, 1.2);
            //var imagePositionAnimation = new Animation(v => ThumbnailImage.TranslationX = v, 0, 32);
            //var titleAnimation = new Animation(v => ThumbnailTitle.Opacity = v, 0, 0.99);
            //Animation.Add(0, 1, viewHeightAnimation);
            //Animation.Add(0, 1, viewWidthAnimation);
            //Animation.Add(0, 1, imageWidthAnimation);
            //Animation.Add(0, 1, imagePositionAnimation);
            //Animation.Add(0, 1, titleAnimation);
            //Animation.Commit(ThumbnailTitle, "FocusedAnimation", 16, 300);

#pragma warning disable CS4014
            ThumbnailGradient.Source = "ic_list_thumbnail_gradient_focused.9.png";
            ThumbnailTitle.On<Xamarin.Forms.PlatformConfiguration.Tizen>().SetFontWeight(FontWeight.Medium);
            //ThumbnailTitle.FadeTo(0.8, 300);
            ThumnailDimLayer.FadeTo(0.0, 300);
#pragma warning restore CS4014
            await View.ScaleTo(1.11, 300);
        }

        /// <summary>
        /// Handles Button Unfocused event
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when button is unfocused</param>
        public override async void OnUnfocused(object sender, FocusEventArgs e)
        {
            isFocused = false;
            // Height, Width 확장 Animiation
            //var Animation = new Animation();
            //var viewHeightAnimation = new Animation(v => View.HeightRequest = v, 216, 180);
            //var viewWidthAnimation = new Animation(v => View.WidthRequest = v, 384, 320);
            //var imageWidthAnimation = new Animation(v => ThumbnailImage.Scale = v, 1.2, 1);
            //var imagePositionAnimation = new Animation(v => ThumbnailImage.TranslationX = v, 32, 0);
            //var titleAnimation = new Animation(v => ThumbnailTitle.Opacity = v, 0.99, 0);
            //Animation.Add(0, 1, viewHeightAnimation);
            //Animation.Add(0, 1, viewWidthAnimation);
            //Animation.Add(0, 1, imageWidthAnimation);
            //Animation.Add(0, 1, imagePositionAnimation);
            //Animation.Add(0, 1, titleAnimation);
            //Animation.Commit(ThumbnailTitle, "UnfocusedAnimation", 16, 300);

#pragma warning disable CS4014
            //ThumbnailTitle.FadeTo(0.3, 300);
            ThumbnailGradient.Source = "ic_list_thumbnail_gradient_normal.9.png";
            ThumbnailTitle.On<Xamarin.Forms.PlatformConfiguration.Tizen>().SetFontWeight(FontWeight.Normal);
            ThumnailDimLayer.FadeTo(0.99, 300);
#pragma warning restore CS4014
            await View.ScaleTo(1.0, 300);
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
        }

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

            popup.Items.Add(new ContextPopupItem("REMOVE"));
            popup.Items.Add(new ContextPopupItem("CLEAR ALL"));

            popup.SelectedIndexChanged += (sender, args) =>
            {
                var ctxPopup = sender as ContextPopup;
                if (ctxPopup.SelectedIndex == 0)
                {
                    OnClearCommand.Execute("");
                    ctxPopup.Dismiss();
                }
                else if (ctxPopup.SelectedIndex == 1)
                {
                    OnClearAllCommand.Execute("");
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
    }
}