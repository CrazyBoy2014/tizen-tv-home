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
using Xamarin.Forms;
using Xamarin.Forms.PlatformConfiguration.TizenSpecific;

namespace TVHome.Controls
{
    /// <summary>
    /// Custom Control for Button in Main Panel
    /// </summary>
    public partial class MainPanelButton : PanelButton
    {
        /// <summary>
        /// The property for checking button's status
        /// </summary>
        public static readonly BindableProperty StatusProperty = BindableProperty.Create("Status", typeof(string), typeof(PanelButton), default(string));

        /// <summary>
        /// Gets or sets status of Main Panel
        /// </summary>
        public string Status
        {
            get { return (string)GetValue(StatusProperty); }
            set { SetValue(StatusProperty, value); }
        }

        /// <summary>
        /// The constructor of this class
        /// </summary>
        public MainPanelButton()
        {
            InitializeComponent();

            ButtonBox.WidthRequest = SizeUtils.GetWidthSize(236);
            ButtonBox.HeightRequest = SizeUtils.GetHeightSize(260);
            ButtonTitle.FontSize = SizeUtils.GetFontSize(26);
            ButtonTitle.On<Xamarin.Forms.PlatformConfiguration.Tizen>().SetFontWeight(FontWeight.Medium);

            PropertyChanged += MainPanelButton_PropertyChanged;
        }

        /// <summary>
        /// Handles MainPanelButton Property Changed event
        /// Runs animation according to property change of MainPanelButton
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when property of MainPanelButton is changed</param>
        private void MainPanelButton_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName.CompareTo("Status") == 0)
            {
#pragma warning disable CS4014
                switch (Status)
                {
                    case "selected":
                        ButtonBlurImage.Opacity = 0.99;
                        ButtonBlurImage.Animate("ImageChange", v =>
                        {
                            var imageIndex = (int)(1 + 7 * v);
                            ButtonBlurImage.Source = "home_icon_bg_0" + imageIndex + ".png";
                        },
                        length: 200,
                        finished: (d, b) =>
                        {
                            ButtonBlurImage.Opacity = 0;
                            ButtonBgImage.Opacity = 0;
                            ButtonTitle.Opacity = 0;
                        }, easing: Easing.SinIn);
                        break;
                    case "focused":
                        ButtonTitle.FadeTo(0.8, 100);
                        ButtonBgImage.FadeTo(0.99, 100);
                        ButtonBgImage.ScaleTo(1.0, 100);
                        ButtonBlurImage.ScaleTo(1.0, 100);
                        break;
                    default:
                        ButtonTitle.FadeTo(0, 100);
                        ButtonBgImage.FadeTo(0, 100);
                        ButtonBgImage.ScaleTo(0.01, 100);
                        ButtonBlurImage.ScaleTo(0.01, 100);
                        break;
                }
#pragma warning restore CS4014
            }
        }

        /// <summary>
        /// Handles Button Focused event
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when button is focused</param>
        public override void OnFocused(object sender, FocusEventArgs e)
        {
            if (OnFocusedCommand != null)
            {
                OnFocusedCommand.Execute("");
            }
        }

        /// <summary>
        /// Handles Button Unfocused event
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when button is unfocused</param>
        public override void OnUnfocused(object sender, FocusEventArgs e)
        {
        }

        /// <summary>
        /// Handles Button Clicked event
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when button is clicked</param>
        public override void OnClicked(object sender, EventArgs e)
        {
            if (OnClickedCommand != null)
            {
                OnClickedCommand.Execute("");
            }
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
        /// A method for showing context popup
        /// </summary>
        public override void ShowContextPopup()
        {
        }
    }
}
