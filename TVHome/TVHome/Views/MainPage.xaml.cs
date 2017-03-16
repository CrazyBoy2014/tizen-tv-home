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

namespace TVHome.Views
{
    /// <summary>
    /// Root Page of Application
    /// </summary>
    public partial class MainPage : ContentPage
    {

        private Dictionary<string, Panel> SubPanelDictionary;
        private Panel currentSubPanel;
        public ICommand ChangeSubPanelCommand;

        private async void PlayHideAnimation()
        {
            currentSubPanel?.TranslateTo(0.0, 100, 150);
            await PageMainPanel.ScaleTo(0.0, 150);
        }

        private async void PlayShowAnimation()
        {
            currentSubPanel?.TranslateTo(0.0, 0.0, 150);
            await PageMainPanel.ScaleTo(1.0, 150);
        }

        public MainPage()
        {
            InitializeComponent();
            SubPanelDictionary = new Dictionary<string, Panel>();
            SubPanelDictionary.Add("Recent", RecentSubPanel);
            SubPanelDictionary.Add("Apps", AppsSubPanel);
            SubPanelDictionary.Add("Settings", SettingsSubPanel);

            App.SetHomeKeyListener((e, arg) => {
                DebuggingUtils.Dbg("FIRED!!");
                if (IsVisible)
                {
                    PlayHideAnimation();
                    IsVisible = !IsVisible;
                }
                else
                {
                    IsVisible = !IsVisible;
                    PageMainPanel.InitialFocusing();
                    PlayShowAnimation();
                }
            });

            PageMainPanel.OnFocusedCommand = new Command<string>((key) =>
            {
                DebuggingUtils.Dbg("MainPage : " + key);
                foreach (KeyValuePair<string, Panel> aPair in SubPanelDictionary)
                {
                    if (aPair.Key != key)
                        aPair.Value.HidePanel();
                    else
                    {
                        currentSubPanel = aPair.Value;
                        currentSubPanel.ShowPanel();
                    }
                }
            });

            RecentSubPanel.OnFocusedCommand = new Command(() =>
            {
                PageMainPanel.SelectPanel();
            });

            AppsSubPanel.OnFocusedCommand = new Command(() =>
            {
                PageMainPanel.SelectPanel();
            });

            AppsSubPanel.OnUnpinCommand = new Command<string>((appId) =>
            {
                UnpinAppShortcutInfo(appId);
            });

            SettingsSubPanel.OnFocusedCommand = new Command(() =>
            {
                PageMainPanel.SelectPanel();
            });
        }

        private void OnAppearing(object sender, EventArgs e)
        {
            PageMainPanel.InitialFocusing();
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

        public async void RemovePinnedApp(string AppID)
        {
            Dictionary<string, string> PinnedApps = await TVHomeImpl.GetInstance.AppShortcutControllerInstance.GetPinnedAppsAppIDs();
            if (PinnedApps.ContainsKey(AppID))
            {
                PinnedApps.Remove(AppID);
                UpdatePinnedApps(PinnedApps);
            }
        }
    }
}
