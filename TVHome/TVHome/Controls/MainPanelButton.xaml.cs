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
using System.Threading.Tasks;

namespace TVHome.Controls
{
    /// <summary>
    /// Custom Control for Button in Main Panel
    /// </summary>
    public partial class MainPanelButton : PanelButton
    {
        public static readonly BindableProperty StatusProperty = BindableProperty.Create("Status", typeof(string), typeof(PanelButton), default(string));

        public string Status
        {
            get { return (string)GetValue(StatusProperty); }
            set { SetValue(StatusProperty, value); }
        }

        public MainPanelButton()
        {
            InitializeComponent();
            PropertyChanged += MainPanelButton_PropertyChanged;
        }

        private async void MainPanelButton_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName.CompareTo("Status") == 0)
            {
#pragma warning disable CS4014
                switch (Status)
                {
                    case "selected":

                        ButtonBlurImage.Source = "home_icon_bg_01.png";
                        ButtonBgImage.FadeTo(0.875, 1);
                        await ButtonBlurImage.FadeTo(0.99, 1);

                        ButtonBlurImage.Source = "home_icon_bg_02.png";
                        ButtonBgImage.FadeTo(0.750, 1);
                        await ButtonBlurImage.FadeTo((1.0 - 0.01 * 2), 1);

                        ButtonBlurImage.Source = "home_icon_bg_03.png";
                        ButtonBgImage.FadeTo(0.625, 1);
                        await ButtonBlurImage.FadeTo((1.0 - 0.01 * 3), 1);

                        ButtonBlurImage.Source = "home_icon_bg_04.png";
                        ButtonBgImage.FadeTo(0.500, 1);
                        await ButtonBlurImage.FadeTo((1.0 - 0.01 * 4), 1);

                        ButtonBlurImage.Source = "home_icon_bg_05.png";
                        ButtonBgImage.FadeTo(0.375, 1);
                        await ButtonBlurImage.FadeTo((1.0 - 0.01 * 5), 1);

                        ButtonBlurImage.Source = "home_icon_bg_06.png";
                        ButtonBgImage.FadeTo(0.250, 1);
                        await ButtonBlurImage.FadeTo((1.0 - 0.01 * 6), 1);

                        ButtonBlurImage.Source = "home_icon_bg_07.png";
                        ButtonBgImage.FadeTo(0.125, 1);
                        await ButtonBlurImage.FadeTo((1.0 - 0.01 * 7), 1);

                        ButtonBlurImage.Source = "home_icon_bg_08.png";
                        ButtonBgImage.FadeTo(0.0, 1);
                        ButtonTitle.FadeTo(0.0, 1);
                        await ButtonBlurImage.FadeTo(0.0, 1);
                        break;
                    case "focused":
                        ButtonTitle.FadeTo(0.8, 100);
                        ButtonBgImage.FadeTo(0.99, 100);
                        ButtonBgImage.ScaleTo(1.0, 100);
                        await View.FadeTo(0.6, 100);
                        break;
                    default:
                        ButtonTitle.FadeTo(0, 100);
                        ButtonBgImage.FadeTo(0, 100);
                        ButtonBgImage.ScaleTo(0.01, 100);
                        await View.FadeTo(0.3, 100);
                        break;
                }
#pragma warning restore CS4014
            }
        }

        public override void OnFocused(object sender, FocusEventArgs e)
        {
            if (OnFocusedCommand != null)
            {
                OnFocusedCommand.Execute("");
            }
        }

        public override void OnUnfocused(object sender, FocusEventArgs e)
        {
        }

        public override void OnClicked(object sender, EventArgs e)
        {
            if (OnClickedCommand != null)
            {
                OnClickedCommand.Execute("");
            }
        }
    }
}
