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
using System.Collections.Generic;
using System.ComponentModel;
using Xamarin.Forms;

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
        Newest,
        Ascending,
        Descending,
    };

    class MainPageViewModel : INotifyPropertyChanged
    {
        public Command SortCommand { get; set; }
        public Command OptionCommand { get; set; }
        public Command ButtonDelCommand { get; set; }
        public Command ButtonPinCommand { get; set; }

        public AppsStatus CurrentStatus { get; private set; }

        public SortingOptions SortingOption { get; private set; }

        public BackKeyInfo BackKeyStatus { get; private set; }

        public IEnumerable<ShortcutInfo> AppList { get; private set; }

        public ShortcutInfo FocusedItem { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
        public MainPageViewModel()
        {
            init();

            GetInstalledApps();

            SortCommand = new Command((sortType) =>
            {
                // 1. SortType = sortType;
                // 2. Sorting AppsList
                // 3. OnPropertyChanged("AppList");
            });

            OptionCommand = new Command((optionType) =>
            {
                // 1. Change current status by optionType
                CurrentStatus = AppsStatus.Pin;
                OnPropertyChanged("CurrentStatus");
            });

            ButtonDelCommand = new Command(() =>
            {
                CurrentStatus = AppsStatus.Launch;
                OnPropertyChanged("CurrentStatus");
            });

            ButtonPinCommand = new Command(() =>
            {
                CurrentStatus = AppsStatus.Delete;
                OnPropertyChanged("CurrentStatus");
            });
        }

        private void init()
        {
            BackKeyStatus = BackKeyInfo.Back;
            SortingOption = SortingOptions.Newest;
            CurrentStatus = AppsStatus.Launch;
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
            AppList = await TVHomeImpl.GetInstance.AppShortcutControllerInstance.GetInstalledApps();
            if (AppList != null)
            {
                OnPropertyChanged("AppList");
            }
        }

        public void SetPinnedApp(string AppId)
        {
            // 1. Add XML attribute by AppID
            // 2. Show a pinned icon
        }

        public void UnsetPinnedApp(string AppId)
        {
            // 1. Remove XML attribute
            // 2. Hide a pinned icon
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
