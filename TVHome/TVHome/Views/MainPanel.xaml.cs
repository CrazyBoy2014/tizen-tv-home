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
using System.ComponentModel;
using System.Windows.Input;
using TVHome.Controls;
using LibTVRefCommmonPortable.DataModels;
using LibTVRefCommmonPortable.Utils;
using TVHome.ViewModels;
using Xamarin.Forms;

namespace TVHome.Views
{
    /// <summary>
    /// Main Panel in Main Page
    /// </summary>
    public partial class MainPanel : Panel
    {
        public MainPanel()
        {
            InitializeComponent();
            PropertyChanged += OnItemsSourcePropertyChanged;
        }

        private void OnItemsSourcePropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName != "ItemsSource")
            {
                return;
            }

            var index = 0;
            PanelButtonGrid.Children.Clear();
            foreach (ShortcutInfo item in ItemsSource)
            {
                var button = new MainPanelButton();
                button.View.BindingContext = item;
                button.OnFocusedCommand = new Command(() =>
                {
                    FocusPanel();
                    OnFocusedCommand.Execute(item.StateDescriptions["default"].Label);
                });
                button.OnClickedCommand = new Command(() =>
                {
                    item.DoAction();
                });
                PanelButtonGrid.Children.Add(button.View, index++, 0);
            }
        }

        public void InitialFocusing()
        {
            var button = PanelButtonGrid.Children[1];
            button.FindByName<Button>("ButtonFocusArea").Focus();
        }

        public override async void FocusPanel()
        {
            await PanelButtonGrid.TranslateTo(0, 0);
        }

        public override async void HidePanel()
        {
            await PanelButtonGrid.ScaleTo(0, 0);
        }

        public async void SelectPanel()
        {
            await PanelButtonGrid.TranslateTo(0, -78);
        }

        public override async void ShowPanel()
        {
            await PanelButtonGrid.ScaleTo(1, 0);
        }
    }
}