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
using System.Runtime.CompilerServices;

namespace TVApps.ViewModels
{
    /// <summary>
    /// An enumeration for status of TV Apps
    /// </summary>
    public enum AppsStatus
    {
        Default = 0,
        Pin,
        Delete,
        LongPress,
    };

    /// <summary>
    /// An enumeration for flag how to sort
    /// </summary>
    public enum SortingOptions
    {
        Newest = 0,
        Ascending,
        Descending,
    };

    /// <summary>
    /// A class for ViewModel of TV Apps
    /// </summary>
    class MainPageViewModel : INotifyPropertyChanged, IAppsViewModel, IStatePublisher
    {
        /// <summary>
        /// An instance of AppsHolder for getting application list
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
        /// Gets or sets recently pinned application name
        /// </summary>
        public string PinnedAppName
        {
            get
            {
                return appsHolder.PinnedAppName;
            }
        }

        /// <summary>
        /// Gets or sets recently unpinned application name
        /// </summary>
        public string UnpinnedAppName
        {
            get
            {
                return appsHolder.UnpinnedAppName;
            }
        }

        /// <summary>
        /// Gets or sets a flag indicates whether the number of pinned applications is over 10 or not
        /// </summary>
        public bool IsSelectedExceeds
        {
            get
            {
                return appsHolder.IsSelectedExceeds;
            }
        }

        /// <summary>
        /// Gets or sets a flag indicates whether the option button is needed to focus or not
        /// </summary>
        public bool SetFocusOptionButton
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
        /// A command will be executed if the done button in FooterPinStatus is clicked
        /// </summary>
        /// <see cref="FooterPinStatus"/>
        public Command ButtonPinDoneCommand { get; set; }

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
        /// A command will be executed if the Sort DropdownList item is selected
        /// </summary>
        public Command<int> SortOptionIndexCommand { get; set; }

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
        /// Additional info font size
        /// </summary>
        int addtionalInfoTextSize;

        /// <summary>
        /// Additional info font size
        /// </summary>
        public int AddtionalInfoTextSize
        {
            get
            {
                if (addtionalInfoTextSize == 0)
                {
                    addtionalInfoTextSize = SizeUtils.GetFontSize(32);
                }

                return addtionalInfoTextSize;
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
        /// Gets or Sets ShortcutInfo of Focused AppItemCell
        /// </summary>
        public ShortcutInfo FocusedItem { get; set; }

        /// <summary>
        /// An event that is occurred when property of MainPageViewModel is changed
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// A flag indicates whether pin app is requested or not
        /// </summary>
        private bool isPinAppRequested = false;

        /// <summary>
        /// If TV Home requests pin app to TV Apps, IsPinAppRequested will be true
        /// </summary>
        public bool IsPinAppRequested
        {
            get
            {
                return isPinAppRequested;
            }

            set
            {
                isPinAppRequested = value;
                OnPropertyChanged();
            }
        }

        public AppState CurrentState { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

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

            ButtonPinDoneCommand = new Command(() =>
            {
                ChangeCurrentStatus(AppsStatus.Default);

                if (IsPinAppRequested)
                {
                    AppControlUtils.SendAppAddedNotificationToHome("org.tizen.settings");
                    AppControlUtils.SelfTerminate();
                }

                SetFocusOptionButton = true;
                OnPropertyChanged("SetFocusOptionButton");

            });

            SortOptionIndexCommand = new Command<int>((sortingOption) =>
            {
                appsHolder.SortApps((SortingOptions)Enum.ToObject(typeof(SortingOptions), sortingOption));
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

                string appId = await ApplicationManagerUtils.Instance.GetAppIDbyAppLabel(appLabel);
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

            MessagingCenter.Subscribe<AppShortcutInfo>(this, "ChangeToDefaultMode", (sender) =>
            {
                appsHolder.ChangeToDefaultStatus();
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

            appsHolder.SortingOption = SortingOptions.Newest;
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
        /// <param name="propertyName">The name of property</param>
        public void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
