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

using System.Collections.Generic;
using LibTVRefCommonPortable.Utils;
using Xamarin.Forms;
using TVHome.ViewModels;
using Xamarin.Forms.PlatformConfiguration.TizenSpecific;

namespace TVHome.Views
{
    using Tizen = Xamarin.Forms.PlatformConfiguration.Tizen;
    /// <summary>
    /// A custom view for displaying main page of TV Home
    /// </summary>
    public partial class MainPage : ContentPage
    {
        /// <summary>
        /// Identifies the CurrentStatus bindable property
        /// </summary>
        public static readonly BindableProperty CurrentStatusProperty = BindableProperty.Create("CurrentStatus", typeof(HomeStatus), typeof(MainPage), default(HomeStatus));

        /// <summary>
        /// Gets or sets current status of MainPage
        /// </summary>
        public HomeStatus CurrentStatus
        {
            get { return (HomeStatus)GetValue(CurrentStatusProperty); }
            set { SetValue(CurrentStatusProperty, value); }
        }

        /// <summary>
        /// Identifies the SelectedMenuName bindable property
        /// </summary>
        public static readonly BindableProperty SelectedMenuNameProperty = BindableProperty.Create("SelectedMenuName", typeof(HomeMenuItem), typeof(MainPage), default(HomeMenuItem), defaultBindingMode: BindingMode.TwoWay);

        /// <summary>
        /// Gets or sets selected HomeMenuItem
        /// </summary>
        public HomeMenuItem SelectedMenuName
        {
            get { return (HomeMenuItem)GetValue(SelectedMenuNameProperty); }
            set { SetValue(SelectedMenuNameProperty, value); }
        }

        /// <summary>
        /// A list of SubPanels
        /// </summary>
        private Dictionary<HomeMenuItem, Panel> SubPanelDictionary;

        /// <summary>
        /// Iconifies the Home screen(Minimizes the Home screen)
        /// </summary>
        private async void Iconified()
        {
            SubPanelDictionary[SelectedMenuName]?.ForceHidePanel();
#pragma warning disable CS4014
            SubPanelDictionary[SelectedMenuName]?.TranslateTo(0.0, SizeUtils.GetHeightSize(100), 150);
            SubPanelDictionary[SelectedMenuName]?.FadeTo(0, 150);
            DimmedBgImage.FadeTo(0.0, 150);
            PageMainPanel.TranslateTo(0.0, 0.0, 150);
#pragma warning restore CS4014
            await PageMainPanel.ScaleTo(0.0, 150);
            DependencyService.Get<IWindowAPIs>().SetIconified(true);
        }

        /// <summary>
        /// Uniconifies the Home screen(Maximizes the Home screen)
        /// </summary>
        private async void Uniconified()
        {
#pragma warning disable CS4014
            SubPanelDictionary[SelectedMenuName]?.TranslateTo(0.0, 0.0, 150);
            SubPanelDictionary[SelectedMenuName]?.FadeTo(1.0, 150);
            DimmedBgImage.FadeTo(1, 150);
            PageMainPanel.TranslateTo(0.0, 0.0, 150);
#pragma warning restore CS4014
            await PageMainPanel.ScaleTo(1.0, 150);
            DependencyService.Get<IWindowAPIs>().SetIconified(false);
        }

        /// <summary>
        /// Iconify/uniconify Home screen following current status
        /// </summary>
        private void ToggleIconified()
        {
            if (DependencyService.Get<IWindowAPIs>().GetIconified() == true)
            {
                PageMainPanel.InitialFocusing();
                Uniconified();
            }
            else
            {
                Iconified();
            }
        }

        /// <summary>
        /// A constructor
        /// Makes SubPanel list
        /// Adds PropertyChanged event handler
        /// Adds HomeKey and MenuKey event listener
        /// </summary>
        public MainPage()
        {
            InitializeComponent();
            SubPanelDictionary = new Dictionary<HomeMenuItem, Panel>();
            SubPanelDictionary.Add(HomeMenuItem.Recent, RecentSubPanel);
            SubPanelDictionary.Add(HomeMenuItem.Apps, AppsSubPanel);
            SubPanelDictionary.Add(HomeMenuItem.Settings, SettingsSubPanel);

            RecentSubPanel.HidePanel();
            AppsSubPanel.ShowPanel();
            SettingsSubPanel.HidePanel();

            PropertyChanged += MainPage_PropertyChanged;

            App.SetHomeKeyListener((e, arg) =>
            {
                if (AppsSubPanel.isMoveMode)
                {
                    AppsSubPanel.ChangeToDefaultMode();
                }

                ToggleIconified();
            });

            App.SetMenuKeyListener((e, arg) =>
            {
                if (AppsSubPanel.isFocused)
                {
                    AppsSubPanel.MenuKeyPressed();
                }
                else if (RecentSubPanel.isFocused)
                {
                    RecentSubPanel.MenuKeyPressed();
                }
            });

            AppsSubPanel.OnShowOptionsCommand = new Command<bool>((isShowOptions) =>
            {
                var bounds = AppsSubPanel.Bounds;
                if (isShowOptions)
                {
                    PageMainPanel.FadeTo(0, 300);
                    PageMainPanel.IsVisible = false;
                    bounds.Height += 300;
                    bounds.Y -= 300;
                }
                else
                {
                    PageMainPanel.FadeTo(1, 300);
                    bounds.Height -= 300;
                    bounds.Y += 300;
                    PageMainPanel.IsVisible = true;
                }

                AppsSubPanel.LayoutTo(bounds, 0);
            });

            MessagingCenter.Subscribe<App, TVHomeStatus>(this, App.AppStatus, (sender, arg) =>
            {
                switch (arg)
                {
                    case TVHomeStatus.OnResume:
                        InitializeRecentSubPanelButtonFocusChain();
                        break;
                    case TVHomeStatus.OnSleep:
                        PageMainPanel.InitialFocusing();
                        break;
                }
            });
            PageMainPanel.OnItemFocusedHandler += (selectedItem) =>
            {
                SelectedMenuName = selectedItem;
                DebuggingUtils.Dbg("test" + SelectedMenuName);
            };

            PageMainPanel.OnItemSelectedHandler += (selectedItem) =>
            {
                switch (selectedItem)
                {
                    case HomeMenuItem.Recent:
                        RecentSubPanel.FocusPanel();
                        AppsSubPanel.HidePanel();
                        SettingsSubPanel.HidePanel();
                        break;
                    case HomeMenuItem.Apps:
                        RecentSubPanel.HidePanel();
                        AppsSubPanel.FocusPanel();
                        SettingsSubPanel.HidePanel();
                        break;
                    case HomeMenuItem.Settings:
                        RecentSubPanel.HidePanel();
                        AppsSubPanel.HidePanel();
                        SettingsSubPanel.FocusPanel();
                        break;
                }
            };
            AppsSubPanel.OnItemClickEventHandler += () =>
            {
                ToggleIconified();
            };
            RecentSubPanel.OnItemClickEventHandler += () =>
            {
                ToggleIconified();
            };
            SettingsSubPanel.OnItemClickEventHandler += () =>
            {
                ToggleIconified();
            };
        }

        /// <summary>
        /// A method for customizing behavior immediately prior to the Page becoming visible
        /// Sets focus chain and Moves focus to Apps icon in Main Panel
        /// </summary>
        protected override void OnAppearing()
        {
            base.OnAppearing();

            AppsSubPanel.ItemSourceChanged += (s, e) =>
            {
                InitializeAppsSubPanelButtonFocusChain();
            };

            InitializeMainPanelButtonFocusChain();
            InitializeAppsSubPanelButtonFocusChain();
            InitializeSettingsSubPanelButtonFocusChain();
            PageMainPanel.InitialFocusing();
        }

        /// <summary>
        /// A method for setting focus chain in Main Panel
        /// </summary>
        private void InitializeMainPanelButtonFocusChain()
        {
            Button recentMainPanelButton = PageMainPanel.GetButtonToFocusing(0);
            Button appsMainPanelButton = PageMainPanel.GetButtonToFocusing(1);
            Button settingMainPanelButton = PageMainPanel.GetButtonToFocusing(2);

            recentMainPanelButton.On<Tizen>().SetNextFocusLeftView(recentMainPanelButton);
            recentMainPanelButton.On<Tizen>().SetNextFocusRightView(appsMainPanelButton);
            appsMainPanelButton.On<Tizen>().SetNextFocusLeftView(recentMainPanelButton);
            appsMainPanelButton.On<Tizen>().SetNextFocusRightView(settingMainPanelButton);
            settingMainPanelButton.On<Tizen>().SetNextFocusLeftView(appsMainPanelButton);
            settingMainPanelButton.On<Tizen>().SetNextFocusRightView(settingMainPanelButton);
        }

        /// <summary>
        /// A method for setting focus chain in Recent Sub Panel
        /// </summary>
        private void InitializeRecentSubPanelButtonFocusChain()
        {
            List<View> recentSubPanelButtons = new List<View>(RecentSubPanel.GetSubPanelButtons());
            Button recentMainPanelButton = PageMainPanel.GetButtonToFocusing(0);

            if (recentSubPanelButtons.Count > 1)
            {
                recentMainPanelButton.On<Tizen>().SetNextFocusDownView(recentSubPanelButtons[0].FindByName<Button>("ButtonFocusArea"));
            }

            foreach (var item in recentSubPanelButtons)
            {
                item.FindByName<Button>("ButtonFocusArea").On<Tizen>().SetNextFocusUpView(recentMainPanelButton);
            }

            for (var i = 0; i < recentSubPanelButtons.Count; i++)
            {
                if (i != 0)
                {
                    recentSubPanelButtons[i].FindByName<Button>("ButtonFocusArea").On<Tizen>().SetNextFocusLeftView(recentSubPanelButtons[i - 1].FindByName<Button>("ButtonFocusArea"));
                }

                if (i != recentSubPanelButtons.Count - 1)
                {
                    recentSubPanelButtons[i].FindByName<Button>("ButtonFocusArea").On<Tizen>().SetNextFocusRightView(recentSubPanelButtons[i + 1].FindByName<Button>("ButtonFocusArea"));
                }
            }
        }

        /// <summary>
        /// A method for setting focus chain in Apps Sub Panel
        /// </summary>
        private void InitializeAppsSubPanelButtonFocusChain()
        {
            List<View> appsSubPanelButtons = new List<View>(AppsSubPanel.GetSubPanelButtons());
            DebuggingUtils.Dbg("test" + appsSubPanelButtons.Count);
            Button appsMainPanelButton = PageMainPanel.GetButtonToFocusing(1);

            if (appsSubPanelButtons.Count > 2)
            {
                appsMainPanelButton.On<Tizen>().SetNextFocusDownView(appsSubPanelButtons[1].FindByName<Button>("ButtonFocusArea"));
            }

            foreach (var item in appsSubPanelButtons)
            {
                item.FindByName<Button>("ButtonFocusArea").On<Tizen>().SetNextFocusUpView(appsMainPanelButton);
            }

            for (var i = 0; i < appsSubPanelButtons.Count; i++)
            {
                if (i != 0)
                {
                    appsSubPanelButtons[i].FindByName<Button>("ButtonFocusArea").On<Tizen>().SetNextFocusLeftView(appsSubPanelButtons[i - 1].FindByName<Button>("ButtonFocusArea"));
                }

                if (i != appsSubPanelButtons.Count - 1)
                {
                    appsSubPanelButtons[i].FindByName<Button>("ButtonFocusArea").On<Tizen>().SetNextFocusRightView(appsSubPanelButtons[i + 1].FindByName<Button>("ButtonFocusArea"));
                }
            }
        }

        /// <summary>
        /// A method for setting focus chain in Settings Sub Panel
        /// </summary>
        private void InitializeSettingsSubPanelButtonFocusChain()
        {
            List<View> settingSubPanelButtons = new List<View>(SettingsSubPanel.GetSubPanelButtons());
            Button settingMainPanelButton = PageMainPanel.GetButtonToFocusing(2);

            if (settingSubPanelButtons.Count > 2)
            {
                settingMainPanelButton.On<Tizen>().SetNextFocusDownView(settingSubPanelButtons[1].FindByName<Button>("ButtonFocusArea"));
            }

            foreach (var item in settingSubPanelButtons)
            {
                item.FindByName<Button>("ButtonFocusArea").On<Tizen>().SetNextFocusUpView(settingMainPanelButton);
            }
        }

        /// <summary>
        /// This method is called when the properties of MainPage is changed
        /// </summary>
        /// <param name="sender">The source of event</param>
        /// <param name="e">The event that is occurred when property is changed</param>
        private void MainPage_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName.CompareTo("CurrentStatus") == 0)
            {
                SetCurrentStatus(CurrentStatus);
            }
            else if (e.PropertyName.CompareTo("SelectedMenuName") == 0)
            {
                SelectMenu(SelectedMenuName);
            }
        }

        /// <summary>
        /// A method sets current status according to parameter
        /// </summary>
        /// <param name="status">The next status name</param>
        private void SetCurrentStatus(HomeStatus status)
        {
            switch (status)
            {
                case HomeStatus.MainPanelFocused:
                    PageMainPanel.FocusPanel();
                    SelectMenu(SelectedMenuName);
                    break;
                case HomeStatus.SubPanelFocused:
                    PageMainPanel.SelectPanel();
                    break;
            }
        }

        /// <summary>
        /// A method sets selected HomeMenuItem according to parameter
        /// </summary>
        /// <param name="panelName">Selected HomeMenuItem</param>
        private void SelectMenu(HomeMenuItem panelName)
        {
            foreach (var panelItem in SubPanelDictionary)
            {
                panelItem.Value.HidePanel();
            }

            if (panelName == HomeMenuItem.NotSelected)
            {
                return;
            }

            SubPanelDictionary[panelName].ShowPanel();
        }
        /// <summary>
        /// A task for handling BackKey event
        /// </summary>
        /// <returns>Always returns true</returns>
        protected override bool OnBackButtonPressed()
        {
            if (AppsSubPanel.isMoveMode || AppsSubPanel.isShowOptions)
            {
                AppsSubPanel.ChangeToDefaultMode();
            }
            else if (AppsSubPanel.isFocused)
            {
                PageMainPanel.SetButtonFocus(1);
            }
            else if (RecentSubPanel.isFocused)
            {
                PageMainPanel.SetButtonFocus(0);
            }
            else if (SettingsSubPanel.isFocused)
            {
                PageMainPanel.SetButtonFocus(2);
            }
            else
            {
                ToggleIconified();
            }

            return true;
        }
    }
}