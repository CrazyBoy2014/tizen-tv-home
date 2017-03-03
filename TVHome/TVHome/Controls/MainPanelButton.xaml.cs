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
using TVHome.Utils;
using Xamarin.Forms;

namespace TVHome.Controls
{
    /// <summary>
    /// Custom Control for Button in Main Panel
    /// </summary>
    public partial class MainPanelButton : PanelButton
    {
        public BindableProperty OnFocusedCommandProperty = BindableProperty.Create("OnFocusedCommand", typeof(ICommand), typeof(MainPanelButton));

        public ICommand OnFocusedCommand
        {
            get { return (ICommand)GetValue(OnFocusedCommandProperty); }
            set { SetValue(OnFocusedCommandProperty, value); }
        }

        public BindableProperty OnClickedCommandProperty = BindableProperty.Create("OnClickedCommand", typeof(ICommand), typeof(MainPanelButton));

        public ICommand OnClickedCommand
        {
            get { return (ICommand)GetValue(OnClickedCommandProperty); }
            set { SetValue(OnClickedCommandProperty, value); }
        }

        public MainPanelButton()
        {
            InitializeComponent();
        }

        public override async void OnFocused(object sender, FocusEventArgs e)
        {
            if (OnFocusedCommand != null)
            {
                OnFocusedCommand.Execute("");
            }

            if (ButtonTitle.Text.Equals("Apps"))
            {
                ButtonImage.Source = "ic_tizen_home_menu_apps_focused.png";
            }
            else if (ButtonTitle.Text.Equals("Recent"))
            {
                ButtonImage.Source = "ic_tizen_home_menu_recent_focused.png";
            }
            else
            {
                ButtonImage.Source = "ic_tizen_home_menu_settings_focused.png";
            }

            ButtonTitle.FadeTo(0.8, 300);
            ButtonBgImage.FadeTo(0.99, 300);
            ButtonBgImage.ScaleTo(1.0, 300);
            await View.FadeTo(0.6, 300);
        }

        public override async void OnUnfocused(object sender, FocusEventArgs e)
        {
            if (ButtonTitle.Text.Equals("Apps"))
            {
                ButtonImage.Source = "ic_tizen_home_menu_apps_normal.png";
            }
            else if (ButtonTitle.Text.Equals("Recent"))
            {
                ButtonImage.Source = "ic_tizen_home_menu_recent_normal.png";
            }
            else
            {
                ButtonImage.Source = "ic_tizen_home_menu_settings_normal.png";
            }

            ButtonTitle.FadeTo(0, 300);
            ButtonBgImage.FadeTo(0, 300);
            ButtonBgImage.ScaleTo(0.01, 300);
            await View.FadeTo(0.3, 300);
        }

        public override async void OnClicked(object sender, EventArgs e)
        {
            if (OnClickedCommand != null)
            {
                OnClickedCommand.Execute("");
            }

            await View.FadeTo(0.9, 300);
        }
    }
}
