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
using System.Collections.Generic;
using System.Windows.Input;
using System.ComponentModel;
using TVHome.Controls;
using LibTVRefCommonPortable.DataModels;
using TVHome.ViewModels;
using Xamarin.Forms;
using LibTVRefCommonPortable.Utils;

namespace TVHome.Views
{
    /// <summary>
    /// Sub Panel in Main Page
    /// </summary>
    public partial class SubThumbnailPanel : Panel
    {
        public static readonly BindableProperty ShowNoContentsInfoProperty = BindableProperty.Create("ShowNoContentsInfo", typeof(bool), typeof(SubThumbnailPanel), default(bool));
        public bool ShowNoContentsInfo
        {
            get { return (bool)GetValue(ShowNoContentsInfoProperty); }
            set { SetValue(ShowNoContentsInfoProperty, value); }
        }

        public SubThumbnailPanel()
        {
            InitializeComponent();
            isFocused = false;
            PropertyChanged += OnItemsSourcePropertyChanged;
        }

        private void OnItemsSourcePropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "ShowNoContentsInfo")
            {
                if (ShowNoContentsInfo)
                {
                    PanelScrollView.IsVisible = false;
                    NoContentInfo.IsVisible = true;
                    HidePanel();
                    return;
                }
                else
                {
                    PanelScrollView.IsVisible = true;
                    NoContentInfo.IsVisible = false;
                }
            }
            else if (e.PropertyName != "ItemsSource")
            {
                return;
            }

            PanelButtonStack.Children.Clear();
            foreach (ShortcutInfo item in ItemsSource)
            {
                PanelButton button = new SubPanelThumbnailButton();
                button.View.BindingContext = item;
                button.OnFocusedCommand = new Command(() =>
                {
                    FocusPanel();
                });
                button.OnClickedCommand = new Command(() =>
                {
                    item.DoAction();
                });
                PanelButtonStack.Children.Add(button.View);
            }

            HidePanel();
        }

        public override async void HidePanel()
        {
            if (NoContentInfo.IsVisible)
            {
#pragma warning disable CS4014
                this.TranslateTo(0, 1, 0);
#pragma warning restore CS4014
                await this.FadeTo(0, 0);
            }
            else
            {
                isFocused = false;
                foreach (var item in PanelButtonStack.Children)
                {
                    item.IsEnabled = false;
                }

#pragma warning disable CS4014
                PanelScrollView.ScrollToAsync(0, 0, true);
                this.TranslateTo(0, 1, 0);
#pragma warning restore CS4014
                await this.FadeTo(0, 0);
            }
        }

        public override async void ShowPanel()
        {
            if (NoContentInfo.IsVisible)
            {
                NoContentInfo.IsEnabled = false;
                await this.FadeTo(0.8, 0);
            }
            else
            {
                isFocused = false;
                foreach (var item in PanelButtonStack.Children)
                {
                    item.IsEnabled = true;
                }

#pragma warning disable CS4014
                this.TranslateTo(0, 0, 0);
#pragma warning restore CS4014
                await this.FadeTo(0.3, 0);
            }
        }

        public override async void FocusPanel()
        {
            if (isFocused)
            {
                return;
            }

            OnFocusedCommand.Execute("");

            isFocused = true;
            var button = PanelButtonStack.Children[1];
            button.FindByName<Button>("ButtonFocusArea").Focus();

#pragma warning disable CS4014
            this.TranslateTo(0, -140, 300);
#pragma warning restore CS4014
            await this.FadeTo(0.99, 300);
        }
    }
}