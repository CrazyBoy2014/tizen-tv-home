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
    /// <summary>
    /// A enumeration for status of TV Apps
    /// </summary>
    public enum AppsStatus
    {
        Default = 0,
        Pin,
        Delete,
        LongPress,
    };

    /// <summary>
    /// A enumeration for flag how to sort
    /// </summary>
    public enum SortingOptions
    {
        RecentlyInstalled = 0,
        RecentlyUsed,
        Ascending,
        Descending,
    };

    /// <summary>
    /// A class for ViewModel of TV Apps
    /// </summary>
    class MainPageViewModel : INotifyPropertyChanged, IAppsViewModel
    {
        /// <summary>
        /// A instance of AppsHolder for getting application list
        /// </summary>
        AppsHolder appsHolder;

        /// <summary>
        /// Gets AppShortcutInfo list of installed applications from AppsHolder
        /// </summary>
        public List<AppShortcutInfo> InstalledAppList
        {
            get
            {
                return appsHolder.InstalledApps;
            }
        }

        /// <summary>
        /// Gets count of checked applications from AppsHolder
        /// </summary>
        public int SumOfCheckedApp
        {
            get
            {
                return appsHolder.PinnedApps.Count;
            }
        }

        /// <summary>
        /// Gets or sets the app label to display at the delete popup
        /// </summary>
        public string DeletePopupAppLabel
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets whether delete popup is displayed
        /// </summary>
        public bool IsEnabledDeletePopup
        {
            get;
            set;
        }

        /// <summary>
        /// A command will be executed if the cancel button in FooterDeleteStatus is clicked
        /// </summary>
        /// <see cref="FooterDeleteStatus"/>
        public Command ButtonDeleteCancelCommand { get; set; }

        /// <summary>
        /// A command will be executed if the pin button in FooterNormalStatus is clicked
        /// </summary>
        /// <see cref="FooterNormalStatus"/>
        public Command ButtonPinAppCommand { get; set; }

        /// <summary>
        /// A command will be executed if the delete button in FooterNormalStatus is clicked
        /// </summary>
        /// <see cref="FooterNormalStatus"/>
        public Command ButtonDeleteAppCommand { get; set; }

        /// <summary>
        /// A command will be executed if the ok button in FooterPinStatus is clicked
        /// </summary>
        /// <see cref="FooterPinStatus"/>
        public Command ButtonPinOkCommand { get; set; }

        /// <summary>
        /// A command will be executed if the cancel button in FooterPinStatus is clicked
        /// </summary>
        /// <see cref="FooterPinStatus"/>
        public Command ButtonPinCancelCommand { get; set; }

        /// <summary>
        /// Gets and Sets current status of MainPageViewModel
        /// </summary>
        /// <see cref="AppsStatus"/>
        public AppsStatus CurrentStatus { get; private set; }

        /// <summary>
        /// A command will be executed if the button of the delete popup is clicked
        /// </summary>
        public Command DeletePopupCommand { get; set; }

        /// <summary>
        /// Gets and Sets current sorting option of AppsHolder
        /// </summary>
        /// <see cref="AppsHolder"/>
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

        /// <summary>
        /// Title text font size
        /// </summary>
        int titleTextSize;

        /// <summary>
        /// Title text font size
        /// </summary>
        public int TitleTextSize
        {
            get
            {
                if (titleTextSize == 0)
                {
                    titleTextSize = SizeUtils.GetFontSize(84);
                }

                return titleTextSize;
            }
        }

        /// <summary>
        /// Regular text font size
        /// </summary>
        int regularFontSize;

        /// <summary>
        /// Regular text font size
        /// </summary>
        public int RegularFontSize
        {
            get
            {
                if (regularFontSize == 0)
                {
                    regularFontSize = SizeUtils.GetFontSize(28);
                }

                return regularFontSize;
            }
        }

        /// <summary>
        /// Gets and Sets current sorting option index
        /// If change SortingOption index, AppsHolder sorts list
        /// </summary>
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

        /// <summary>
        /// Gets or Sets ShortcutInfo of Focused AppItemCell
        /// </summary>
        public ShortcutInfo FocusedItem { get; set; }

        /// <summary>
        /// A event that is occurred when property of MainPageViewModel is changed
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// A flag indicates whether pin app is requested or not
        /// If TV Home requests pin app to TV Apps, IsPinAppRequested will be true
        /// </summary>
        private bool IsPinAppRequested;

        /// <summary>
        /// Constructor
        /// Initialize Commands and EventListeners
        /// </summary>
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
                    // TODO : check pinned apps and a number of pinned apps
                    AppControlUtils.SendAppAddedNotificationToHome("org.tizen.settings");
                    AppControlUtils.SelfTerminate();
                }
            });

            ButtonPinCancelCommand = new Command(() =>
            {
                appsHolder.ResetPinnedApps();
                ChangeCurrentStatus(AppsStatus.Default);

                OnPropertyChanged("SumOfCheckedApp");

                if (IsPinAppRequested)
                {
                    AppControlUtils.SelfTerminate();
                }
            });

            DeletePopupCommand = new Command<Dictionary<string, string>>(async (arg) =>
            {
                string answer;
                if (!arg.TryGetValue("answer", out answer))
                {
                    DebuggingUtils.Err("Failed to get delete popup answer");

                    IsEnabledDeletePopup = false;
                    OnPropertyChanged("IsEnabledDeletePopup");

                    return;
                }

                DebuggingUtils.Dbg("DeletePopup answer : " + answer);
                if (answer.Equals("no"))
                {
                    IsEnabledDeletePopup = false;
                    OnPropertyChanged("IsEnabledDeletePopup");

                    return;
                }

                string appLabel;
                if (!arg.TryGetValue("AppLabel", out appLabel))
                {
                    DebuggingUtils.Err("Failed to get the app label to delete");

                    IsEnabledDeletePopup = false;
                    OnPropertyChanged("IsEnabledDeletePopup");

                    return;
                }

                string appId = await ApplicationManagerUtils.GetAppIDbyAppLabel(appLabel);
                if (appId == null)
                {
                    DebuggingUtils.Err("Failed to get the app ID by app label : " + appLabel);

                    IsEnabledDeletePopup = false;
                    OnPropertyChanged("IsEnabledDeletePopup");

                    return;
                }

                appsHolder.DeleteApp(appId);

                IsEnabledDeletePopup = false;
                OnPropertyChanged("IsEnabledDeletePopup");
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

            MessagingCenter.Subscribe<AppShortcutInfo, string>(this, "OptionMenuPinToggle", (sender, arg) =>
            {
                appsHolder.OptionMenuPinToggle(arg);
            });

            MessagingCenter.Subscribe<AppShortcutInfo, string>(this, "OptionMenuDelete", (sender, arg) =>
            {
                appsHolder.CheckDeleteApp(arg);
            });

            TVHomeImpl.GetInstance.AppShortcutControllerInstance.AddFileSystemChangedListener((sender, arg) =>
            {
                RefreshView();
            });

            DebuggingUtils.Dbg("<MainPageViewModel - End");
        }

        /// <summary>
        /// A method creates AppsHolder instance and initializes Sorting Option, Current Status to default
        /// </summary>
        private void Init()
        {
            appsHolder = new AppsHolder(this);

            // TODO : set default value as RecentlyInstalled
            SortingOption = SortingOptions.Ascending;
            ChangeCurrentStatus(AppsStatus.Default);
        }

        /// <summary>
        /// A method for refresh the MainPageViewModel
        /// </summary>
        private void RefreshView()
        {
            appsHolder.ResetPinnedApps();
            ChangeCurrentStatus(CurrentStatus);
        }

        /// <summary>
        /// A method changes CurrentStatus to parameter
        /// </summary>
        /// <param name="newStatus">The next status name</param>
        public void ChangeCurrentStatus(AppsStatus newStatus)
        {
            CurrentStatus = newStatus;
            appsHolder.UpdateStateDescription(CurrentStatus);
            OnPropertyChanged("CurrentStatus");
        }

        /// <summary>
        /// Show the delete popup
        /// </summary>
        /// <param name="appLabel">The app label to display at the delete popup</param>
        public void ShowDeletePopup(string appLabel)
        {
            DeletePopupAppLabel = appLabel;
            OnPropertyChanged("DeletePopupAppLabel");

            IsEnabledDeletePopup = true;
            OnPropertyChanged("IsEnabledDeletePopup");
        }

        /// <summary>
        /// A method for invoking PropertyChanged event
        /// </summary>
        /// <param name="name">The name of property</param>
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
