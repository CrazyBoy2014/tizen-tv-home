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
using Tizen.Xamarin.Forms.Extension;
using Xamarin.Forms;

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
        }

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
            ThumnailDimLayer.FadeTo(0.99, 300);
#pragma warning restore CS4014
            await View.ScaleTo(1.0, 300);
        }

        /// <summary>
        /// A method for handling the button when button is changed to move mode
        /// </summary>
        /// <param name="isMoveMode">A flag indicates whether the button is move mode or not</param>
        public override void ChangeMoveMode(bool isMoveMode)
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
                    OnMoveFinishedCommand.Execute("");
                    ctxPopup.Dismiss();
                }
                else if (ctxPopup.SelectedIndex == 1)
                {
                    OnUnpinCommand.Execute("");
                    ctxPopup.Dismiss();
                }
            };

            popup.Show(View);
        }
    }
}