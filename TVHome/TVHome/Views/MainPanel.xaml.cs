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
using TVHome.ViewModels;
using Xamarin.Forms;
using System.Threading.Tasks;
using LibTVRefCommonPortable.Utils;
using System;

namespace TVHome.Views
{
    /// <summary>
    /// A MainPanel view in Main Page
    /// </summary>
    public partial class MainPanel : Panel
    {
        public delegate void SelectEventHandler(HomeMenuItem item);

        /// <summary>
        /// A EventHandler for Item selected event
        /// </summary>
        public SelectEventHandler OnItemSelectedHandler;

        /// <summary>
        /// MainPanel icon's transition height value when it focused.
        /// </summary>
        private int selectTransitionHeight = SizeUtils.GetHeightSize(-78);

        /// <summary>
        /// Constructor
        /// </summary>
        public MainPanel()
        {
            InitializeComponent();
            PropertyChanged += OnItemsSourcePropertyChanged;
        }

        /// <summary>
        /// An event handler for handling property changed event
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when property is changed</param>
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
                button.BindingContext = item;
                HomeMenuItem ItemName = menuIndex;
                button.OnFocusedCommand = new Command(() =>
                {
                    FocusPanel();
                    OnFocusedCommand.Execute(ItemName);
                });
                button.OnClickedCommand = new Command(() =>
                {
                    OnItemSelectedHandler?.Invoke(ItemName);
                    //item.DoAction();
                });
                PanelButtonGrid.Children.Add(button, index, 0);

                index++;
                menuIndex++;
            }

            PanelButtonGrid.ForceLayout();
        }

        /// <summary>
        /// A method for initializing focus of MainPanel item
        /// </summary>
        public void InitialFocusing()
        {
            var button = PanelButtonGrid.Children[1];
            button.FindByName<Button>("ButtonFocusArea").Focus();
        }

        /// <summary>
        /// A method for getting focusable element of Panel Button
        /// </summary>
        /// <param name="index">An index of panel button to get</param>
        /// <returns>A Button element of Panel Button</returns>
        public Button GetButtonToFocusing(int index)
        {
            var button = PanelButtonGrid.Children[index];
            return button.FindByName<Button>("ButtonFocusArea");
        }

        /// <summary>
        /// A method for translating when panel is focused
        /// </summary>
        public override async void FocusPanel()
        {
            await this.TranslateTo(0, 0, 300);
        }

        /// <summary>
        /// A method for scaling panel when panel is hided
        /// </summary>
        public override async void HidePanel()
        {
            await this.ScaleTo(0, 0);
        }

        /// <summary>
        /// A method for translating when panel is selected
        /// </summary>
        public void SelectPanel()
        {
            AnimationExtensions.AbortAnimation(this,"PanelAnimation");
            var currentTranslationY = TranslationY;
            var diff = selectTransitionHeight - currentTranslationY;
            Animation animation = new Animation();
            Animation translateAnimation = new Animation(v => TranslationY = (currentTranslationY + diff * v));
            animation.Add(0.5, 1, translateAnimation);
            animation.Commit(this, "PanelAnimation", length: 600);
        }

        /// <summary>
        /// A method for scaling the panel when the panel is showed
        /// </summary>
        public override void ShowPanel()
        {
            Scale = 1;
        }

        /// <summary>
        /// A method for setting focus to Panel Button
        /// </summary>
        /// <param name="index">An index of Panel Button to set focus</param>
        public void SetButtonFocus(int index)
        {
            var button = PanelButtonGrid.Children[index];
            button.FindByName<Button>("ButtonFocusArea").Focus();
        }

        /// <summary>
        /// A method for handling when menu key is pressed
        /// </summary>
        public override void MenuKeyPressed()
        {
        }

        /// <summary>
        ///  A method for handling to hide panel without animation
        /// </summary>
        public override void ForceHidePanel()
        {
        }
    }
}