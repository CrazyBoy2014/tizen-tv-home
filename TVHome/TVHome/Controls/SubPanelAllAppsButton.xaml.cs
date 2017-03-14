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

using LibTVRefCommmonPortable.Utils;

using Xamarin.Forms;

namespace TVHome.Controls
{
    /// <summary>
    /// haha
    /// </summary>
    public partial class SubPanelAllAppsButton : PanelButton
    {
        public SubPanelAllAppsButton()
        {
            InitializeComponent();
        }

        public override async void OnClicked(object sender, EventArgs e)
        {
            if (OnClickedCommand != null)
            {
                OnClickedCommand.Execute("");
            }

            await View.FadeTo(0.99, 300);
        }

        public override async void OnFocused(object sender, FocusEventArgs e)
        {
            DebuggingUtils.Dbg(View.Width.ToString() + ", " + View.Height.ToString());
            if (OnFocusedCommand != null)
            {
                OnFocusedCommand.Execute("");
            }

#pragma warning disable CS4014
            ButtonTitle.FadeTo(0.8, 300);
            ButtonTitle.TranslateTo(0, 22, 300);
            ButtonImage.ScaleTo(1.3, 300);
#pragma warning restore CS4014
            await ButtonBgImage.ScaleTo(1.3, 300);
        }

        public override async void OnUnfocused(object sender, FocusEventArgs e)
        {
            DebuggingUtils.Dbg(View.Width.ToString() + ", " + View.Height.ToString());
#pragma warning disable CS4014
            ButtonTitle.FadeTo(0.6, 300);
            ButtonTitle.TranslateTo(0, 0, 300);
            ButtonImage.ScaleTo(1.0, 300);
#pragma warning restore CS4014
            await ButtonBgImage.ScaleTo(1, 300);
        }
    }
}
