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
using System.Diagnostics;
using System.Windows.Input;
using LibTVRefCommonPortable.DataModels;
using LibTVRefCommonPortable.Models;
using LibTVRefCommonPortable.Utils;
using Xamarin.Forms;
using TVHome.ViewModels;
using System.Linq;

namespace TVHome.Views
{
    /// <summary>
    /// Root Page of TV Home Application
    /// </summary>
    public partial class MainPage : ContentPage
    {
        public static readonly BindableProperty CurrentStatusProperty = BindableProperty.Create("CurrentStatus", typeof(HomeStatus), typeof(MainPage), default(HomeStatus));
        public HomeStatus CurrentStatus
        {
            get { return (HomeStatus)GetValue(CurrentStatusProperty); }
            set { SetValue(CurrentStatusProperty, value); }
        }

        public static readonly BindableProperty SelectedMenuNameProperty = BindableProperty.Create("SelectedMenuName", typeof(HomeMenuItem), typeof(MainPage), default(HomeMenuItem));
        public HomeMenuItem SelectedMenuName
        {
            get { return (HomeMenuItem)GetValue(SelectedMenuNameProperty); }
            set { SetValue(SelectedMenuNameProperty, value); }
        }

        private Dictionary<HomeMenuItem, Panel> SubPanelDictionary;

        private async void Iconified()
        {
#pragma warning disable CS4014
            SubPanelDictionary[SelectedMenuName]?.TranslateTo(0.0, 100, 150);
            DimmedBgImage.FadeTo(0.0, 150);
#pragma warning restore CS4014
            await PageMainPanel.ScaleTo(0.0, 150);
            DependencyService.Get<IWindowAPIs>().SetIconified(true);
        }

        private async void Uniconified()
        {
#pragma warning disable CS4014
            SubPanelDictionary[SelectedMenuName]?.TranslateTo(0.0, 0.0, 150);
            DimmedBgImage.FadeTo(0.5, 150);
#pragma warning restore CS4014
            await PageMainPanel.ScaleTo(1.0, 150);
            DependencyService.Get<IWindowAPIs>().SetIconified(false);
        }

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
                ToggleIconified();
            });

            // TODO : this is for the unpin test.
            App.SetMenuKeyListener((e, arg) =>
            {
                AppShortcutInfo item = null;
                item = AppsSubPanel.GetFocusedItem() as AppShortcutInfo;

                DebuggingUtils.Dbg("Menu key is pressed : " + item.AppID);
                if (item != null && item.AppID != null)
                {
                    UnpinAppShortcutInfo(item.AppID);
                }
            });

            AppsSubPanel.OnUnpinCommand = new Command<string>((appId) =>
            {
                //UnpinAppShortcutInfo(appId);
            });

            MessagingCenter.Subscribe<App, TVHomeStatus>(this, App.AppStatus, (sender, arg) =>
            {
                if (arg == TVHomeStatus.OnSleep)
                {
                    PageMainPanel.InitialFocusing();
                }
            });
        }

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

        private void SetCurrentStatus(HomeStatus status)
        {
            switch (status)
            {
                case HomeStatus.MainPanelFocused:
                    PageMainPanel.ShowPanel();
                    SelectMenu(SelectedMenuName);
                    break;
                case HomeStatus.SubPanelFocused:
                    PageMainPanel.SelectPanel();
                    break;
            }
        }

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

        private void UnpinAppShortcutInfo(string appId)
        {
            RemovePinnedApp(appId);
        }

        private void UpdatePinnedApps(Dictionary<string, string> PinnedApps)
        {
            List<AppShortcutInfo> pinnedAppList = new List<AppShortcutInfo>();
            foreach (var item in PinnedApps)
            {
                pinnedAppList.Add(new AppShortcutInfo()
                {
                    AppID = item.Key,
                });
            }

            TVHomeImpl.GetInstance.AppShortcutControllerInstance.UpdatePinnedApps(pinnedAppList);
        }

        private async void RemovePinnedApp(string AppID)
        {
            Dictionary<string, string> PinnedApps = await TVHomeImpl.GetInstance.AppShortcutControllerInstance.GetPinnedAppsAppIDs();
            if (PinnedApps.ContainsKey(AppID))
            {
                PinnedApps.Remove(AppID);
                UpdatePinnedApps(PinnedApps);
            }
        }

        protected override bool OnBackButtonPressed()
        {
            ToggleIconified();
            return true;
        }
    }
}