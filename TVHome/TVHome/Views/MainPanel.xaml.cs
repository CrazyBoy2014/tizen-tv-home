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
using LibTVRefCommonPortable.DataModels;
using LibTVRefCommonPortable.Utils;
using TVHome.ViewModels;
using Xamarin.Forms;
using System.Threading.Tasks;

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

            HomeMenuItem menuIndex = HomeMenuItem.Recent;
            var index = 1;
            PanelButtonGrid.Children.Clear();
            foreach (ShortcutInfo item in ItemsSource)
            {
                var button = new MainPanelButton();
                button.View.BindingContext = item;
                button.SetBinding(MainPanelButton.StatusProperty, new Binding("BindingContext.Status", source: button.View));
                HomeMenuItem ItemName = menuIndex;
                button.OnFocusedCommand = new Command(() =>
                {
                    PanelButtonGrid.RaiseChild(button.View);
                    FocusPanel();
                    OnFocusedCommand.Execute(ItemName);
                });
                button.OnClickedCommand = new Command(() =>
                {
                    item.DoAction();
                });
                PanelButtonGrid.Children.Add(button.View,index,0);

                index++;
                menuIndex++;
            }
            PanelButtonGrid.ForceLayout();
        }

        public void InitialFocusing()
        {
            var button = PanelButtonGrid.Children[1];
            button.FindByName<Button>("ButtonFocusArea").Focus();
        }

        public override async void FocusPanel()
        {
            await this.TranslateTo(0, 0, 300);
        }

        public override async void HidePanel()
        {
            await this.ScaleTo(0, 0);
        }

        public async void SelectPanel()
        {
            await Task.Delay(300);
            await this.TranslateTo(0, -78, 300);
        }

        public override async void ShowPanel()
        {
            await this.ScaleTo(1, 0);
        }
    }
}