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

using System.ComponentModel;
using TVHome.Controls;
using LibTVRefCommonPortable.DataModels;
using Xamarin.Forms;
using System.Threading.Tasks;

namespace TVHome.Views
{
    /// <summary>
    /// Sub Panel in Main Page
    /// </summary>
    public partial class SubPanel : Panel
    {
        /// <summary>
        /// A focused item in panel
        /// </summary>
        private ShortcutInfo focusedItem;

        /// <summary>
        /// Constructor
        /// </summary>
        public SubPanel()
        {
            InitializeComponent();
            isFocused = false;
            PropertyChanged += OnItemsSourcePropertyChanged;
        }

        /// <summary>
        /// A method provides focused item in panel
        /// </summary>
        /// <returns>A focused item</returns>
        public ShortcutInfo GetFocusedItem()
        {
            return focusedItem;
        }

        /// <summary>
        /// A event handler for handling property changed event
        /// </summary>
        /// <param name="sender">A source of event</param>
        /// <param name="e">The event that is occurred when property is changed</param>
        private void OnItemsSourcePropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName != "ItemsSource")
            {
                return;
            }

            PanelButtonStack.Children.Clear();
            foreach (ShortcutInfo item in ItemsSource)
            {
                PanelButton button;

                if (item.StateDescriptions["default"].Label.Equals("All apps")
                    || item.StateDescriptions["default"].Label.Equals("Add pin")
                    || item.StateDescriptions["default"].Label.Equals("Settings"))
                {
                    button = new SubPanelAllAppsButton();
                }
                else if (item.StateDescriptions["default"].Label.Equals("Media Hub"))
                {
                    button = new SubPanelReservedButton();
                }
                else
                {
                    button = new SubPanelButton();
                }

                button.View.BindingContext = item;
                button.OnFocusedCommand = new Command(() =>
                {
                    focusedItem = item;
                    FocusPanel();
                });
                button.OnClickedCommand = new Command(() =>
                {
                    item.DoAction();
                });
                PanelButtonStack.Children.Add(button.View);
            }

            if (!isFocused)
            {
                ShowPanel();
            }
            else
            {
                isFocused = false;
                FocusPanel();
            }

        }

        /// <summary>
        /// A method for hiding the panel
        /// </summary>
        public override async void HidePanel()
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

        /// <summary>
        /// A method for showing the panel
        /// </summary>
        public override async void ShowPanel()
        {
            isFocused = false;
            foreach (var item in PanelButtonStack.Children)
            {
                item.IsEnabled = true;
                item.FindByName<Image>("ButtonDimmedImage").Opacity = 0.99;
            }

#pragma warning disable CS4014
            this.TranslateTo(0, 0, 300);
#pragma warning restore CS4014
            await this.FadeTo(0.3, 300);
        }

        /// <summary>
        /// A method for handling panel focused event
        /// </summary>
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

            foreach (var item in PanelButtonStack.Children)
            {
                item.FindByName<Image>("ButtonDimmedImage").Opacity = 0;
            }

            await Task.Delay(300);
#pragma warning disable CS4014
            this.TranslateTo(0, -146, 300);
#pragma warning restore CS4014
            await this.FadeTo(0.99, 300);
        }
    }
}