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
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Input;
using System.Threading.Tasks;
using LibTVRefCommonPortable.DataModels;
using LibTVRefCommonPortable.Utils;
using Xamarin.Forms;

namespace TVHome.ViewModels
{
    public class MainPageViewModel : INotifyPropertyChanged
    {
        public IEnumerable<ShortcutInfo> MainList { get; set; }
        public IEnumerable<ShortcutInfo> RecentList { get; set; }
        public IEnumerable<ShortcutInfo> AppList { get; set; }
        public IEnumerable<ShortcutInfo> SettingsList { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, new PropertyChangedEventArgs(name));
            }
        }

        public MainPageViewModel()
        {
            string[] AppName = { "Recent", "Apps", "Settings" };
            // TODO : Revert this before release
            //string[] AppControlID = { "org.tizen.settings", "org.tizen.apps", "org.tizen.settings" };
            string[] AppControlID = { "org.tizen.settings", "org.tizen.example.TVApps.TizenTV", "org.tizen.settings" };
            string[] AppIconPath = { "ic_tizen_home_menu_recent_normal.png", "ic_tizen_home_menu_apps_normal.png", "ic_tizen_home_menu_settings_normal.png" };

            List<ShortcutInfo> TempList = new List<ShortcutInfo>();
            for (int i = 0; i < 3; i++)
            {
                ShortcutInfo shortcutInfo = new HomeMenuAppShortcutInfo()
                {
                    StateDescriptions =
                    {
                        {
                            "default",
                            new StateDescription
                            {
                                Label = AppName[i],
                                IconPath = AppIconPath[i],
                                Action = new AppControlAction()
                                {
                                    AppID = AppControlID[i]
                                }
                            }
                        },
                    }
                };
                shortcutInfo.UpdateState();
                TempList.Add(shortcutInfo);
            }

            MainList = TempList;
            OnPropertyChanged("MainList");

            MakeRecentButtons();

            DebuggingUtils.Dbg("Reading Apps list");
            AppList = TVHomeImpl.GetInstance.AppShortcutControllerInstance.GetDefaultShortcuts();
            OnPropertyChanged("AppList");
            UpdateAppList(null, null);

            //SettingsList = TVHomeImpl.GetInstance.AppShortcutControllerInstnace.ReadFromFile();
            SettingsList = TVHomeImpl.GetInstance.SettingShortcutControllerInstance.GetList();
            OnPropertyChanged("SettingsList");

            TVHomeImpl.GetInstance.AppShortcutControllerInstance.AddFileSystemChangedListener(UpdateAppList);

            App.SetAppPinnedNotificationListener((s, e) =>
            {
                // TODO : Make this for Move a pinned app/Show pinned apps(scroll to last)
                if (e.arg.Length > 0)
                {
                    DebuggingUtils.Dbg("Move, AppID : " + e.arg);
                }
                else
                {
                    DebuggingUtils.Dbg("Show, Pinned Apps");
                }
            });
        }


        private async void UpdateAppList(object sender, EventArgs e)
        {
            AppList = await TVHomeImpl.GetInstance.AppShortcutControllerInstance.GetPinnedAppsWithDefaultShortcuts();
            OnPropertyChanged("AppList");
        }

        private async void MakeRecentButtons()
        {
            RecentList = await TVHomeImpl.GetInstance.RecentShortcutControllerInstance.GetList();
            if (RecentList != null)
            {
                OnPropertyChanged("RecentList");
            }
        }

    }
}
