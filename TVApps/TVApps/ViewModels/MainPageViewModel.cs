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

using LibTVRefCommmonPortable.DataModels;
using LibTVRefCommmonPortable.Utils;
using LibTVRefCommonPortable.DataModels;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Xamarin.Forms;
using System;

namespace TVApps.ViewModels
{
    public enum AppsStatus
    {
        Launch,
        Pin,
        Delete,
    };

    public enum BackKeyInfo
    {
        Back,
        Front,
        Quit,
    };

    public enum SortingOptions
    {
        RecentlyInstalled = 0,
        RecentlyUsed,
        Ascending,
        Descending,
    };

    class MainPageViewModel : INotifyPropertyChanged
    {
        private List<AppShortcutInfo> installedAppList;
        public List<AppShortcutInfo> InstalledAppList
        {
            get
            {
                return installedAppList;
            }
        }

        public List<AppShortcutInfo> PinnedAppList { get; private set; }

        public Command OptionCommand { get; set; }
        public Command ButtonDelCommand { get; set; }
        public Command ButtonPinCommand { get; set; }

        public AppsStatus CurrentStatus { get; private set; }

        private SortingOptions SortingOption { get; set; }

        public int SortOptionIndex
        {
            get
            {
                return Convert.ToInt32(SortingOption);
            }

            set
            {
                SortingOption = (SortingOptions)Enum.ToObject(typeof(SortingOptions), value);
                if (installedAppList != null)
                {
                    AppsListSorter.GetSortedAppsList(SortingOption, ref installedAppList);
                    OnPropertyChanged("AppList");
                }
            }
        }

        public BackKeyInfo BackKeyStatus { get; private set; }

        public ShortcutInfo FocusedItem { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;

        public MainPageViewModel()
        {
            Init();

            GetInstalledApps();

            OptionCommand = new Command((optionType) =>
            {
                // 1. Change current status by optionType
                CurrentStatus = AppsStatus.Pin;
                foreach (AppShortcutInfo item in installedAppList)
                {
                    item.CurrentStateDescription = item.StateDescriptions["pin"];
                    item.SetChecked(item.IsPinned);
                    item.SetPinned(false);
                }

                OnPropertyChanged("CurrentStatus");
            });

            ButtonDelCommand = new Command(() =>
            {
                CurrentStatus = AppsStatus.Launch;
                foreach (AppShortcutInfo item in installedAppList)
                {
                    item.CurrentStateDescription = item.StateDescriptions["default"];
                    item.SetPinned(item.IsChecked);
                    item.SetChecked(false);
                }

                OnPropertyChanged("CurrentStatus");
            });

            ButtonPinCommand = new Command(() =>
            {
                CurrentStatus = AppsStatus.Delete;
                OnPropertyChanged("CurrentStatus");
            });
        }

        private void Init()
        {
            BackKeyStatus = BackKeyInfo.Back;
            // TODO : set default value as RecentlyInstalled
            SortingOption = SortingOptions.Ascending;
            SortOptionIndex = (int)SortingOption;
            CurrentStatus = AppsStatus.Launch;

            installedAppList = new List<AppShortcutInfo>();
            PinnedAppList = new List<AppShortcutInfo>();
        }

        protected void OnPropertyChanged(string name)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, new PropertyChangedEventArgs(name));
            }
        }

        private async void GetInstalledApps()
        {
            var pinnedApps = TVHomeImpl.GetInstance.AppShortcutControllerInstance.GetInstalledApps();
            var installedApps = await TVHomeImpl.GetInstance.AppShortcutControllerInstance.GetInstalledApps();

            foreach (AppShortcutInfo item in installedApps)
            {
                var pinStateDescription = new StateDescription()
                {
                    Label = item.CurrentStateDescription.Label,
                    IconPath = item.CurrentStateDescription.IconPath,
                    Action = new CommandAction()
                    {
                        Command = new Command<string>((key) =>
                        {
                            PinToggle(key);
                        }),
                        CommandParameter = item.AppID
                    }
                };

                item.StateDescriptions.Add("pin", pinStateDescription);

                var deleteStateDescription = new StateDescription()
                {
                    Label = item.CurrentStateDescription.Label,
                    IconPath = item.CurrentStateDescription.IconPath,
                    Action = new CommandAction()
                    {
                        Command = new Command<string>((key) =>
                        {
                            DeleteApp(key);
                        }),
                        CommandParameter = item.AppID
                    }
                };

                item.StateDescriptions.Add("delete", deleteStateDescription);
            }

            foreach (AppShortcutInfo item in pinnedApps.Result)
            {
                var app = installedApps.First(a => a.AppID == item.AppID);
                if (app != null)
                {
                    installedApps.First(a => a.AppID == item.AppID).SetPinned(true);
                }
            }

            installedAppList = installedApps.ToList();
            PinnedAppList = pinnedApps.Result.ToList();

            if (installedAppList != null)
            {
                OnPropertyChanged("InstalledAppList");
            }
        }

        private void PinToggle(string key)
        {
            if (PinnedAppList.Exists(a => a.AppID == key))
            {
                DebuggingUtils.Dbg("UnPin!");
                installedAppList.FirstOrDefault(a => a.AppID == key).SetChecked(false);
                PinnedAppList.Remove(PinnedAppList.FirstOrDefault(a => a.AppID == key));
            }
            else
            {
                DebuggingUtils.Dbg("Pin!");
                installedAppList.FirstOrDefault(a => a.AppID == key).SetChecked(true);
                PinnedAppList.Add(installedAppList.FirstOrDefault(a => a.AppID == key));
            }
        }

        public void DeleteApp(string AppId)
        {
            // 1. Check the property of the app
            // 1-1. If the app is pinned, call UnsetPinnedApp(AppId)
            // 2. Show Popup(Delete message)
            // 2-1. OK : Call the AppFW API to remove the app
            // 2-2. Cancel : Change AppsStatus to Normal
        }
    }
}
