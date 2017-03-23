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

        private Animation SelectedAnimation;
        private Animation[] SelectedAnimationFrames;

        public MainPanelButton()
        {
            InitializeComponent();
            PropertyChanged += MainPanelButton_PropertyChanged;
        }

        private void SetSelecetedAnimation()
        {
            SelectedAnimation = new Animation();
            SelectedAnimationFrames = new Animation[10];
            SelectedAnimationFrames[0] = new Animation((v) =>
            {
                ButtonBlurImage.Opacity = 0.99;
            });

            for (int i = 1; i <= 8; i++)
            {
                var index = i;
                SelectedAnimationFrames[i] = new Animation((v) =>
                {
                    DebuggingUtils.Dbg("" + index);
                    ButtonBlurImage.Source = "home_icon_bg_0" + index + ".png";
                });
            }

            SelectedAnimationFrames[9] = new Animation((v) =>
            {
                ButtonBlurImage.Opacity = 0;
                ButtonBgImage.Opacity = 0;
                ButtonTitle.Opacity = 0;
                ButtonBlurImage.Source = "home_icon_bg_01.png";
            });

            SelectedAnimation.Add(0.000, 0.001, SelectedAnimationFrames[0]);
            SelectedAnimation.Add(0.111, 0.112, SelectedAnimationFrames[1]);
            SelectedAnimation.Add(0.222, 0.223, SelectedAnimationFrames[2]);
            SelectedAnimation.Add(0.333, 0.334, SelectedAnimationFrames[3]);
            SelectedAnimation.Add(0.444, 0.445, SelectedAnimationFrames[4]);
            SelectedAnimation.Add(0.555, 0.556, SelectedAnimationFrames[5]);
            SelectedAnimation.Add(0.666, 0.667, SelectedAnimationFrames[6]);
            SelectedAnimation.Add(0.777, 0.778, SelectedAnimationFrames[7]);
            SelectedAnimation.Add(0.888, 0.889, SelectedAnimationFrames[8]);
            SelectedAnimation.Add(0.999, 1.000, SelectedAnimationFrames[9]);
        }

        private void MainPanelButton_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName.CompareTo("Status") == 0)
            {
#pragma warning disable CS4014
                switch (Status)
                {
                    case "selected":
                        SetSelecetedAnimation();
                        SelectedAnimation.Commit(ButtonBlurImage, "SelectedAnimation", 16, 300);
                        break;
                    case "focused":
                        ButtonTitle.FadeTo(0.8, 100);
                        ButtonBgImage.FadeTo(0.99, 100);
                        ButtonBgImage.ScaleTo(1.0, 100);
                        ButtonBlurImage.ScaleTo(1.0, 100);
                        View.FadeTo(0.6, 100);
                        break;
                    default:
                        ButtonTitle.FadeTo(0, 100);
                        ButtonBgImage.FadeTo(0, 100);
                        ButtonBgImage.ScaleTo(0.01, 100);
                        ButtonBlurImage.ScaleTo(0.01, 100);
                        View.FadeTo(0.3, 100);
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
