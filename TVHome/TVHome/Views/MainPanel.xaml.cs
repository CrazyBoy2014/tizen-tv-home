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
using LibTVRefCommonPortable.Utils;
using System;

namespace TVHome.Views
{
    /// <summary>
    /// A MainPanel view in Main Page
    /// </summary>
    public partial class MainPanel : Panel
    {
        public static readonly BindableProperty FocusedItemIndexProperty = BindableProperty.Create("FocusedItemIndex", typeof(int), typeof(MainPanel), default(int), BindingMode.TwoWay);

        public int FocusedItemIndex
        {
            get { return (int)GetValue(FocusedItemIndexProperty); }
            set { SetValue(FocusedItemIndexProperty, value); }
        }

        /// <summary>
        /// Main panel icon's width
        /// </summary>
        private int mainPanelIconWidth = SizeUtils.GetWidthSize(236);

        /// <summary>
        /// Main panel icon's width
        /// </summary>
        private int mainPanelColumnSpacing = SizeUtils.GetWidthSize(-94);

        /// <summary>
        /// MainPanel icon's transition height value when it focused.
        /// </summary>
        private int selectTransitionHeight = SizeUtils.GetHeightSize(-78);

        /// <summary>
        /// Constructor
        /// </summary>
        public MainPanel()
        {
            BindingContext = MainPanelViewModel.Instance;
            InitializeComponent();
            InitializeSize();
            PropertyChanged += OnPropertyChanged;
        }

        private void InitializeSize()
        {
            PanelButtonGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            PanelButtonGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(mainPanelIconWidth) });
            PanelButtonGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(mainPanelIconWidth) });
            PanelButtonGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            PanelButtonGrid.ColumnSpacing = mainPanelColumnSpacing;

            PanelButtonGrid.ForceLayout();
        }

        /// <summary>
        /// An event handler for handling property changed event
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when property is changed</param>
        private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "ItemsSource")
            {
                HomeMenuItem menuIndex = HomeMenuItem.Apps;
                var index = 0;
                PanelButtonGrid.Children.Clear();

                foreach (ShortcutInfo item in ItemsSource)
                {
                    int buttonIndex = index;
                    var button = new MainPanelButton();

                    button.BindingContext = item;
                    HomeMenuItem ItemName = menuIndex;
                    var thisButtonInfo = item as HomeMenuAppShortcutInfo;
                    button.OnFocusedCommand = new Command(() =>
                    {
                        DebuggingUtils.Dbg("FocusedItemIndex = " + FocusedItemIndex);
                        DebuggingUtils.Dbg("New FocusedItemIndex = " + buttonIndex);
                        // TODO : fix
                        if (FocusedItemIndex == buttonIndex)
                        {
                            FocusedItemIndex = 999;
                        }

                        SelectedItem = item;
                        FocusedItemIndex = buttonIndex;

                        DebuggingUtils.Dbg(ItemName + " focused");

                        foreach (var info in ItemsSource)
                        {
                            var homeButtonInfo = info as HomeMenuAppShortcutInfo;
                            homeButtonInfo.ChangeStatus("default");
                        }

                        thisButtonInfo.ChangeStatus("focused");
                        PanelState = PanelState.Focused;
                        DebuggingUtils.Dbg("End callback.........");
                    });
                    button.OnClickedCommand = new Command(() =>
                    {
                        DebuggingUtils.Dbg(ItemName + " clicked");
                        thisButtonInfo.ChangeStatus("selected");

                        if (ItemName == HomeMenuItem.Apps)
                        {
                            MainPageViewModel.Publisher.CurrentState = AppState.HomeMainPanelAppsSelected;
                        }
                        else
                        {
                            MainPageViewModel.Publisher.CurrentState = AppState.HomeMainPanelSettingsSelected;
                        }
                    });
                    PanelButtonGrid.Children.Add(button, index + 1, 0);

                    index++;
                    menuIndex++;
                }

                PanelButtonGrid.ForceLayout();
            }
        }

        /// <summary>
        /// A method for initializing focus of MainPanel item
        /// </summary>
        public void InitialFocusing()
        {
            DebuggingUtils.Dbg("InitialFocusing -----------=============");
            if (PanelButtonGrid.Children.Count < 2)
            {
                DebuggingUtils.Dbg("InitialFocusing, ignored");
                return;
            }

            DebuggingUtils.Dbg("======= Set Focus!");
            var button = PanelButtonGrid.Children[0];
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
        /// <param name="shouldBeFirstItemFocused">If this flag is true, the first item should be focused.</param>
        public override void OnPanelFocusing(bool shouldBeFirstItemFocused = true)
        {
            Scale = 1;
            AnimationExtensions.AbortAnimation(this, "PanelAnimation");
            var currentTranslationY = TranslationY;
            Animation animation = new Animation();
            Animation translateAnimation = new Animation(v => TranslationY = (currentTranslationY * (1 - v)));
            animation.Add(0, 1, translateAnimation);
            animation.Commit(this, "PanelAnimation", length: 300);
        }

        /// <summary>
        /// A method for scaling panel when panel is hided
        /// </summary>
        public override async void OnPanelHiding()
        {
            await this.ScaleTo(0, 0);
        }

        /// <summary>
        /// A method for scaling the panel when the panel is showed
        /// </summary>
        public override void OnPanelShowing()
        {
            Scale = 1;
            DebuggingUtils.Dbg("SelectPanel!!!");
            AnimationExtensions.AbortAnimation(this, "PanelAnimation");
            var currentTranslationY = TranslationY;
            var diff = selectTransitionHeight - currentTranslationY;
            Animation animation = new Animation();
            Animation translateAnimation = new Animation(v => TranslationY = (currentTranslationY + diff * v));
            animation.Add(0.5, 1, translateAnimation);
            animation.Commit(this, "PanelAnimation", length: 600);
        }

        public override void OnOptionMenuShowing()
        {
            this.FadeTo(0, 300);
            IsVisible = false;
        }

        public override void OnOptionMenuHiding()
        {
            this.FadeTo(1, 300);
            IsVisible = true;
        }

        public override void OnMoveStarting()
        {
            IsVisible = false;
        }

        public override void OnMoveFinishing()
        {
            IsVisible = true;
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
        public override void OnPanelForcelyHiding()
        {
        }
    }
}