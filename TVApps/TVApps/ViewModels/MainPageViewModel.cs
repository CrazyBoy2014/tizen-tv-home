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

using LibTVRefCommonPortable.DataModels;
using LibTVRefCommonPortable.Utils;
using System.Collections.Generic;
using System.ComponentModel;
using Xamarin.Forms;
using System;
using TVApps.Views;

namespace TVApps.ViewModels
{
    public enum AppsStatus
    {
        Default = 0,
        Pin,
        Delete,
        LongPress,
    };

    public enum SortingOptions
    {
        RecentlyInstalled = 0,
        RecentlyUsed,
        Ascending,
        Descending,
    };

    class MainPageViewModel : INotifyPropertyChanged, IAppsViewModel
    {
        AppsHolder appsHolder;

        public List<AppShortcutInfo> InstalledAppList
        {
            get
            {
                return appsHolder.InstalledApps;
            }
        }

        public Command OptionCommand { get; set; }
        public Command ButtonDeleteCancelCommand { get; set; }
        public Command ButtonPinAppCommand { get; set; }
        public Command ButtonDeleteAppCommand { get; set; }
        public Command ButtonPinOkCommand { get; set; }
        public Command ButtonPinCancelCommand { get; set; }

        //This command is temporary for option menu test
        public Command SetLongPressCommand { get; set; }
        //This command is temporary for option menu test
        public Command UnSetLongPressCommand { get; set; }

        public AppsStatus CurrentStatus { get; private set; }

        private SortingOptions SortingOption
        {
            get
            {
                return appsHolder.SortingOption;
            }

            set
            {
                appsHolder.SortingOption = value;
            }
        }

        public int SortOptionIndex
        {
            get
            {
                return Convert.ToInt32(SortingOption);
            }

            set
            {
                SortingOptions newSortingOption = (SortingOptions)Enum.ToObject(typeof(SortingOptions), value);
                if (newSortingOption != SortingOption)
                {
                    SortingOption = newSortingOption;
                    if (InstalledAppList != null)
                    {
                        appsHolder.SortApps(SortingOption);
                    }
                }
            }
        }

        public ShortcutInfo FocusedItem { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;

        private bool IsPinAppRequested;

        public MainPageViewModel()
        {
            DebuggingUtils.Dbg(">MainPageViewModel - Start");

            Init();

            ButtonDeleteCancelCommand = new Command(() =>
            {
                ChangeCurrentStatus(AppsStatus.Default);
            });

            ButtonPinAppCommand = new Command(() =>
            {
                ChangeCurrentStatus(AppsStatus.Pin);
            });

            ButtonDeleteAppCommand = new Command(() =>
            {
                ChangeCurrentStatus(AppsStatus.Delete);
            });

            ButtonPinOkCommand = new Command(() =>
            {
                appsHolder.UpdatePinnedApps();
                ChangeCurrentStatus(AppsStatus.Default);

                if (IsPinAppRequested)
                {
                    // TODO : check pinneed apps and a number of pinned apps
                    AppControlUtils.SendAppAddedNotificationToHome("org.tizen.settings");
                    AppControlUtils.SelfTerminate();
                }
            });

            ButtonPinCancelCommand = new Command(() =>
            {
                appsHolder.ResetPinnedApps();
                ChangeCurrentStatus(AppsStatus.Default);

                if (IsPinAppRequested)
                {
                    AppControlUtils.SelfTerminate();
                }
            });

            SetLongPressCommand = new Command((appId) =>
            {
                DebuggingUtils.Dbg(" === Set LongPress AppID : " + appId);

                // 1. Change Apps status to LongPress
                // LongPress of AppsStatus will change ItemCell to be dimmed
                ChangeCurrentStatus(AppsStatus.LongPress);

                // 2. The selected icon on apps list will be moved
                appsHolder.ShowLongPressOption(appId.ToString());

                // 3. The option menu will be shown

            });

            UnSetLongPressCommand = new Command((appId) =>
            {
                DebuggingUtils.Dbg(" === Unset LongPress AppID : " + appId);

                // 1. change Apps status to Default
                // Default of AppsStatus will change ItemCell to be normal
                // 2. The option menu will be hidden
                ChangeCurrentStatus(AppsStatus.Default);

                // 3. The selected icon will be moved
                //appsHolder.HideLongPressOption(appId.ToString());

            });


            App.SetPinAppRequestListener((s, e) =>
            {
                // TODO : check concurrency
                IsPinAppRequested = true;
                ChangeCurrentStatus(AppsStatus.Pin);
            });

            // TODO : Need to double check this view dependency violates the MVVM policy
            MessagingCenter.Subscribe<MainPage, string>(this, "ChangeCurrentStatus", (sender, arg) =>
            {
                try
                {
                    AppsStatus newStatus = (AppsStatus)Enum.Parse(typeof(AppsStatus), arg);
                    ChangeCurrentStatus(newStatus);
                }
                catch (Exception e)
                {
                    DebuggingUtils.Err("Invalid argument!!!, " + arg + ", " + e.Message);
                }

            });
            DebuggingUtils.Dbg("<MainPageViewModel - End");
        }

        private void Init()
        {
            appsHolder = new AppsHolder(this);

            // TODO : set default value as RecentlyInstalled
            SortingOption = SortingOptions.Ascending;
            ChangeCurrentStatus(AppsStatus.Default);
        }

        public void ChangeCurrentStatus(AppsStatus newStatus)
        {
            CurrentStatus = newStatus;
            appsHolder.UpdateStateDescription(CurrentStatus);
            OnPropertyChanged("CurrentStatus");
        }

        public void OnPropertyChanged(string name)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, new PropertyChangedEventArgs(name));
            }
        }


    }
}
