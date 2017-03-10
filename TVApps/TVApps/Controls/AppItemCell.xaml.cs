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
using System.ComponentModel;
using System.Windows.Input;
using Xamarin.Forms;

namespace TVApps.Controls
{
    /// <summary>
    /// hahaha
    /// </summary>
    public partial class AppItemCell : ViewCell
    {
        public static readonly BindableProperty OnClickedCommandProperty = BindableProperty.Create("OnClickedCommand", typeof(ICommand), typeof(AppItemCell), default(ICommand));
        public ICommand OnClickedCommand
        {
            get { return (ICommand)GetValue(OnClickedCommandProperty); }
            set { SetValue(OnClickedCommandProperty, value); }
        }

        public AppItemCell()
        {
            InitializeComponent();
        }

        private void OnClicked(object sender, EventArgs e)
        {
            OnClickedCommand.Execute("");
        }

        private void OnFocused(object sender, EventArgs e)
        {
            ButtonImage.ScaleTo(1.32, 300);
            ButtonTitle.TranslateTo(0, 26, 300);
        }

        private void OnUnFocused(object sender, EventArgs e)
        {
            ButtonImage.ScaleTo(1.0, 300);
            ButtonTitle.TranslateTo(0, 0, 300);
        }
    }
}
