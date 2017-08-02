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
        /// Identifies the CurrentState bindable property
        /// </summary>
        public static readonly BindableProperty CurrentStateProperty = BindableProperty.Create("CurrentState", typeof(AppState), typeof(MainPage), default(AppState), BindingMode.TwoWay);

        /// <summary>
        /// Gets or sets current status of MainPage
        /// </summary>
        // TODO : modify name to CurrentState
        public AppState CurrentState
        {
            get { return (AppState)GetValue(CurrentStateProperty); }
            set { SetValue(CurrentStateProperty, value); }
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
            //SubPanelDictionary[SelectedMenuName]?.ForceHidePanel();
#pragma warning disable CS4014
            SubPanelDictionary[SelectedMenuName]?.TranslateTo(0.0, SizeUtils.GetHeightSize(100), 150);
            SubPanelDictionary[SelectedMenuName]?.FadeTo(0, 150);
            DimmedBgImage.FadeTo(0.0, 150);
            PageMainPanel.TranslateTo(0.0, 0.0, 150);
#pragma warning restore CS4014
            await PageMainPanel.ScaleTo(0.0, 150);
            DependencyService.Get<IWindowAPIs>()?.SetIconified(true);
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
            DependencyService.Get<IWindowAPIs>()?.SetIconified(false);
        }

        /// <summary>
        /// Iconify/uniconify Home screen following current status
        /// </summary>
        private void ToggleIconified()
        {
            if (DependencyService.Get<IWindowAPIs>()?.GetIconified() == true)
            {
                PageMainPanel.InitialFocusing();
                Uniconified();
                PageMainPanel.InitialFocusing();
            }
            else
            {
                CurrentState = AppState.HomeIconified;
                Iconified();
                //CurrentState = AppState.HomeMainPanelAppsFocused;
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

            BindingContext = MainPageViewModel.Instance;

            SubPanelDictionary = new Dictionary<HomeMenuItem, Panel>();
            SubPanelDictionary.Add(HomeMenuItem.Recent, RecentSubPanel);
            SubPanelDictionary.Add(HomeMenuItem.Apps, AppsSubPanel);
            SubPanelDictionary.Add(HomeMenuItem.Settings, SettingsSubPanel);

            RecentSubPanel.OnPanelHiding();
            RecentSubPanel.BindingContext = RecentListViewModel.Instance;

            AppsSubPanel.OnPanelShowing();
            AppsSubPanel.BindingContext = AppListViewModel.Instance;

            SettingsSubPanel.OnPanelHiding();
            SettingsSubPanel.BindingContext = SettingsViewModel.Instance;

            PropertyChanged += MainPage_PropertyChanged;

            App.SetHomeKeyListener((e, arg) =>
            {
                if (AppsSubPanel.PanelState == PanelState.Moving)
                {
                    AppsSubPanel.ChangeToDefaultMode();
                }

                ToggleIconified();
            });

            App.SetMenuKeyListener((e, arg) =>
            {
                foreach (var subPanel in SubPanelDictionary.Values)
                {
                    if (subPanel.PanelState == PanelState.Focused)
                    {
                        subPanel.MenuKeyPressed();
                        break;
                    }
                }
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
                if (CurrentState != AppState.HomeMove)
                {
                    InitializeAppsSubPanelButtonFocusChain();
                }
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
            List<View> recentSubPanelButtons = new List<View>(RecentSubPanel.GetSubPanelButtons);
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
            List<View> appsSubPanelButtons = new List<View>(AppsSubPanel.SubPanelButtons);
            DebuggingUtils.Dbg("InitializeAppsSubPanelButtonFocusChain, buttons = " + appsSubPanelButtons.Count);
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
            List<View> settingSubPanelButtons = new List<View>(SettingsSubPanel.SubPanelButtons);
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
            DebuggingUtils.Dbg("MainPage_PropertyChanged, status = " + CurrentState + ", - " + e.PropertyName);
            if (e.PropertyName.CompareTo("CurrentState") == 0)
            {
                switch (CurrentState)
                {
                    case AppState.HomeIconified:
                        ToggleIconified();
                        break;
                }
            }
        }

        /// <summary>
        /// A task for handling BackKey event
        /// </summary>
        /// <returns>Always returns true</returns>
        protected override bool OnBackButtonPressed()
        {
            DebuggingUtils.Dbg("OnBackButtonPressed");

            switch (CurrentState)
            {
                case AppState.HomeMove:
                case AppState.HomeShowOptions:
                    AppsSubPanel.ChangeToDefaultMode();
                    // TODO : set panel focused for focused panel.
                    break;

                case AppState.HomeMainPanelAppsFocused:
                    // TODO : remove dependency of MainPanel
                    PageMainPanel.SetButtonFocus(1);
                    break;

                case AppState.HomeMainPanelRecentFocused:
                    // TODO :
                    PageMainPanel.SetButtonFocus(0);
                    break;

                case AppState.HomeMainPanelSettingsFocused:
                    // TODO :
                    PageMainPanel.SetButtonFocus(2);
                    break;

                default:
                    ToggleIconified();
                    break;
            }

            return true;
        }
    }
}