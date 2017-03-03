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
using TVHome.DataModels;
using TVHome.ViewModels;
using Xamarin.Forms;
using TVHome.Utils;

namespace TVHome.Views
{
    /// <summary>
    /// Sub Panel in Main Page
    /// </summary>
    public partial class SubPanel : ContentView
    {
        public static readonly BindableProperty ItemsSourceProperty = BindableProperty.Create("ItemsSource", typeof(IEnumerable<ShortcutInfo>), typeof(SubPanel));

        public IEnumerable<ShortcutInfo> ItemsSource
        {
            get { return (IEnumerable<ShortcutInfo>)GetValue(ItemsSourceProperty); }
            set { SetValue(ItemsSourceProperty, value); }
        }

        public static readonly BindableProperty ItemTemplateProperty = BindableProperty.Create("ItemTemplate", typeof(DataTemplate), typeof(SubPanel));

        public DataTemplate ItemTemplate
        {
            get { return (DataTemplate)GetValue(ItemTemplateProperty); }
            set { SetValue(ItemTemplateProperty, value); }
        }

        private bool isFocused;

        public SubPanel()
        {
            InitializeComponent();
            isFocused = false;
            PropertyChanged += OnItemsSourcePropertyChanged;
        }

        private void OnItemsSourcePropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName != "ItemsSource")
            {
                return;
            }

            PanelButtonStack.Children.Clear();

            foreach (ShortcutInfo item in ItemsSource)
            {
                var button = ItemTemplate.CreateContent() as PanelButton;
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

        public async void HidePanel()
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

        public async void ShowPanel()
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

        public async void FocusPanel()
        {
            if (isFocused)
            {
                return;
            }

            isFocused = true;
            var button = PanelButtonStack.Children[1] as RelativeLayout;
            button.FindByName<Button>("ButtonFocusArea").Focus();

#pragma warning disable CS4014
            this.TranslateTo(0, -140, 300);
#pragma warning restore CS4014
            await this.FadeTo(0.99, 300);
        }
    }
}