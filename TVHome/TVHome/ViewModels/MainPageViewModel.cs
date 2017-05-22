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
using System.ComponentModel;
using System.Linq;
using LibTVRefCommonPortable.DataModels;
using LibTVRefCommonPortable.Utils;
using Xamarin.Forms;
using LibTVRefCommonPortable.Models;

namespace TVHome.ViewModels
{
    /// <summary>
    /// A HomeStatus type enumeration
    /// </summary>
    public enum HomeStatus
    {
        Default = 0,
        MainPanelFocused,
        SubPanelFocused,
        UnPin,
        Move,
    };

    /// <summary>
    /// A HomeMenuItem type enumeration
    /// </summary>
    public enum HomeMenuItem
    {
        Recent = 0,
        Apps,
        Settings,
        NotSelected,
    };

    /// <summary>
    /// A class for ViewModel of TV Home
    /// </summary>
    public class MainPageViewModel : INotifyPropertyChanged, IHomeViewModel
    {
        /// <summary>
        /// Gets or set MainList for MainPanel
        /// </summary>
        public IEnumerable<ShortcutInfo> MainList { get; set; }

        /// <summary>
        /// Gets or set RecentList for Recent SubPanel
        /// </summary>
        public IEnumerable<ShortcutInfo> RecentList { get; set; }

        /// <summary>
        /// Gets or set AppList for Apps SubPanel
        /// </summary>
        public IEnumerable<ShortcutInfo> AppList { get; set; }

        /// <summary>
        /// Gets or set SettingsList for Settings SubPanel
        /// </summary>
        public IEnumerable<ShortcutInfo> SettingsList { get; set; }

        /// <summary>
        /// A command for executing when MainPanel is focused.
        /// </summary>
        public Command MainPanelFocusedCommand { get; set; }

        /// <summary>
        /// A command for executing when SubPanel is focused.
        /// </summary>
        public Command SubPanelFocusedCommand { get; set; }

        /// <summary>
        /// A command for changing the status to Move status
        /// </summary>
        public Command SetMoveStatusCommand { get; set; }

        /// <summary>
        /// A command for changing the status to Unpin status
        /// </summary>
        public Command SetUnpinStatusCommand { get; set; }

        /// <summary>
        /// A command for moving item in sub panel
        /// </summary>
        public Command OnMoveCommand { get; set; }

        /// <summary>
        /// A command for unpin item in sub panel
        /// </summary>
        public Command OnUnpinCommand { get; set; }

        /// <summary>
        /// A command for delete a recent item
        /// </summary>
        public Command OnClearCommand { get; set; }

        /// <summary>
        /// A command for delete all recent items
        /// </summary>
        public Command OnClearAllCommand { get; set; }

        /// <summary>
        /// Gets or set CurrentStatus of HomeStatus
        /// </summary>
        public HomeStatus CurrentStatus { get; private set; }

        /// <summary>
        /// Gets or set SelectedMenuName of HomeMenuItem
        /// </summary>
        public HomeMenuItem SelectedMenuName { get; private set; }

        /// <summary>
        /// A flag indicates whether "No recent info" in Recent SubPanel to be displayed or not
        /// </summary>
        public bool IsShowNoRecentContents { get; set; }

        /// <summary>
        /// An event that is occurred when property of MainPageViewModel is changed
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Main panel icon's width
        /// </summary>
        public int MainPanelIconWidth
        {
            get
            {
                return SizeUtils.GetWidthSize(236);
            }
        }

        /// <summary>
        /// Sub panel's padding size
        /// </summary>
        public Thickness SubPanelPadding
        {
            get
            {
                int lr = SizeUtils.GetWidthSize(74);
                return new Thickness(lr, 0, lr, SizeUtils.GetWidthSize(26));
            }
        }

        /// <summary>
        /// Apps, Settings sub panel's spacing size
        /// </summary>
        public int SubPanelSpacing
        {
            get
            {
                // TODO : set proper size
                return SizeUtils.GetWidthSize(34);
            }
        }

        /// <summary>
        /// Recent sub panel's spacing size
        /// </summary>
        public double SubThumbPanelSpacing
        {
            get
            {
                // TODO : set proper size
                return SizeUtils.GetWidthSizeDouble(27.5);
            }
        }

        /// <summary>
        /// Information text font size.
        /// </summary>
        public int NoContentInformationFontSize
        {
            get
            {
                return SizeUtils.GetFontSize(28);
            }
        }

        /// <summary>
        /// Sub thumbnail panel's padding size
        /// </summary>
        public Thickness SubThumbNailPanelPadding
        {
            get
            {
                return new Thickness(SizeUtils.GetWidthSize(96), SizeUtils.GetWidthSize(32));
            }
        }

        /// <summary>
        /// Constructor
        /// Initialize MainPanel, SubPanel, Command and EventListeners
        /// </summary>
        public MainPageViewModel()
        {
            // Init sequence
            // MainPage ( MainPageViewModel -> MainPanel -> SubPanel )
            MakeMainMenuItems();
            InitStatus();
            InitCommands();
            MakeSettingsButtons();

            UpdateAppList(null, null);

            TVHomeImpl.GetInstance.AppShortcutControllerInstance.AddFileSystemChangedListener(UpdateAppList);

            App.SetAppPinnedNotificationListener((s, e) =>
            {
                // TODO : Make this for Move a pinned app/Show pinned apps(scroll to last)
                ChangeSelectedPanelName(HomeMenuItem.Apps);
                if (e.arg.Length > 0)
                {
                    DebuggingUtils.Dbg("Move, AppID : " + e.arg);
                }
                else
                {
                    DebuggingUtils.Dbg("Show, Pinned Apps");
                }
            });

            MessagingCenter.Subscribe<App, TVHomeStatus>(this, App.AppStatus, (sender, arg) =>
            {
                switch (arg)
                {
                    case TVHomeStatus.OnResume:
                        MakeRecentButtons();
                        break;
                    case TVHomeStatus.OnSleep:
                        ChangeCurrentStatus(HomeStatus.Default, true);
                        break;
                }
            });
        }

        /// <summary>
        /// A method for initializing HomeStatus to Default
        /// </summary>
        private void InitStatus()
        {
            ChangeCurrentStatus(HomeStatus.Default, true);
        }

        /// <summary>
        /// A method for initializing commands
        /// </summary>
        private void InitCommands()
        {
            MainPanelFocusedCommand = new Command<HomeMenuItem>((key) =>
            {
                DebuggingUtils.Dbg(key.ToString());
                ChangeCurrentStatus(HomeStatus.MainPanelFocused);
                ChangeSelectedPanelName(key);
            });

            SubPanelFocusedCommand = new Command(() =>
            {
                ChangeCurrentStatus(HomeStatus.SubPanelFocused);
            });

            SetMoveStatusCommand = new Command(() =>
            {
                ChangeCurrentStatus(HomeStatus.Move);
            });

            SetUnpinStatusCommand = new Command(() =>
            {
                ChangeCurrentStatus(HomeStatus.UnPin);
            });

            OnMoveCommand = new Command<List<View>>((moveList) =>
            {
                MoveAppShortcutInfo(moveList);
            });

            OnUnpinCommand = new Command<string>((appId) =>
            {
                UnpinAppShortcutInfo(appId);
            });

            OnClearCommand = new Command<string>((appId) =>
            {
                RemoveRecentApplication(appId);
            });

            OnClearAllCommand = new Command(() =>
            {
                ClearAllRecentApplications();
            });
        }

        /// <summary>
        /// A method for makeing MainMenu items and display in MainPanel
        /// </summary>
        private void MakeMainMenuItems()
        {
            string[] AppName = { "Recent", "Apps", "Settings" };
            string[] AppControlID = { ManagedApps.TVAppsAppID, ManagedApps.TVAppsAppID, ManagedApps.SettingsAppID };
            string[] AppIconPath =
                {
                "ic_home_menu_{0}_normal.png",
                "ic_home_menu_{0}_focused.png",
                "ic_home_menu_{0}_selected.png",
                "ic_home_menu_{0}_unselected.png"
            };

            List<ShortcutInfo> TempList = new List<ShortcutInfo>();
            for (int i = 0; i < AppName.Length; i++)
            {
                AppControlAction appControlAction = new AppControlAction()
                {
                    AppID = AppControlID[i]
                };

                ShortcutInfo shortcutInfo = new HomeMenuAppShortcutInfo()
                {
                    StateDescriptions =
                    {
                        {
                            "default",
                            new StateDescription
                            {
                                Label = AppName[i],
                                IconPath = String.Format(AppIconPath[0], AppName[i].ToLower()),
                                Action = appControlAction,
                            }
                        },
                        {
                            "focused",
                            new StateDescription
                            {
                                Label = AppName[i],
                                IconPath = String.Format(AppIconPath[1], AppName[i].ToLower()),
                                Action = appControlAction,
                            }
                        },
                        {
                            "selected",
                            new StateDescription
                            {
                                Label = AppName[i],
                                IconPath = String.Format(AppIconPath[2], AppName[i].ToLower()),
                                Action = appControlAction,
                            }
                        },
                        {
                            "unselect",
                            new StateDescription
                            {
                                Label = AppName[i],
                                IconPath = String.Format(AppIconPath[3], AppName[i].ToLower()),
                                Action = appControlAction,
                            }
                        },
                    },
                };
                shortcutInfo.UpdateState();
                TempList.Add(shortcutInfo);
            }

            MainList = TempList;
            OnPropertyChanged("MainList");
        }

        /// <summary>
        /// Gets the AppList for displaying items and updates the list to Apps SubPanel
        /// </summary>
        /// <param name="sender">The source of event</param>
        /// <param name="e">The event that is occurred pinned app file is changed</param>
        private async void UpdateAppList(object sender, EventArgs e)
        {
            AppList = await TVHomeImpl.GetInstance.AppShortcutControllerInstance.GetPinnedAppsWithDefaultShortcuts();
            OnPropertyChanged("AppList");
        }

        /// <summary>
        /// Gets the SettingsList for displaying items and updates the list to Settings SubPanel
        /// </summary>
        private void MakeSettingsButtons()
        {
            string[] ShortCutLabel = { "Brightness", "Contrast", "Color", "Tint" };

            List<ShortcutInfo> TempList = new List<ShortcutInfo>();

            ShortcutInfo Settings = new SettingShortcutInfo()
            {
                StateDescriptions =
                {
                    {
                        "default",
                        new StateDescription
                        {
                            Label = "All Settings",
                            IconPath = "ic_home_settings_all_138.png",
                            Action = new AppControlAction()
                            {
                                AppID = "org.tizen.settings"
                            }
                        }
                    },
                    {
                        "focused",
                        new StateDescription
                        {
                            Label = "All Settings",
                            IconPath = "ic_home_settings_all_182.png",
                            Action = new AppControlAction()
                            {
                                AppID = "org.tizen.settings"
                            }
                        }
                    },
                }
            };
            Settings.UpdateState();
            TempList.Add(Settings);

            for (int i = 0; i < ShortCutLabel.Length; i++)
            {
                AppControlAction appControlAction = new AppControlAction()
                {
                    AppID = "org.tizen.settings",
                };
                appControlAction.ExtraData.Add("subview", ShortCutLabel[i].ToLower());

                ShortcutInfo shortcutInfo = new SettingShortcutInfo()
                {
                    StateDescriptions =
                    {
                        {
                            "default",
                            new StateDescription
                            {
                                Label = ShortCutLabel[i],
                                IconPath = "ic_home_settings_" + ShortCutLabel[i].ToLower() + "_138.png",
                                Action = appControlAction,
                            }
                        },
                        {
                            "focused",
                            new StateDescription
                            {
                                Label = ShortCutLabel[i],
                                IconPath = "ic_home_settings_" + ShortCutLabel[i].ToLower() + "_182.png",
                                Action = appControlAction,
                            }
                        },
                    },
                };
                shortcutInfo.UpdateState();
                TempList.Add(shortcutInfo);
            }

            SettingsList = TempList;
            OnPropertyChanged("SettingsList");
        }

        /// <summary>
        /// Gets the RecentList for displaying items and updates the list to Recent SubPanel
        /// </summary>
        private void MakeRecentButtons()
        {
            RecentList = TVHomeImpl.GetInstance.RecentShortcutControllerInstance.GetList();
            if (RecentList.Count<ShortcutInfo>() > 0)
            {
                IsShowNoRecentContents = false;
                OnPropertyChanged("RecentList");
            }
            else
            {
                IsShowNoRecentContents = true;
            }

            OnPropertyChanged("IsShowNoRecentContents");
        }

        /// <summary>
        /// Clears all recent applications and updates the list to Recent SubPanel
        /// </summary>
        private void ClearAllRecentApplications()
        {
            TVHomeImpl.GetInstance.RecentShortcutControllerInstance.RemoveAll();
            MakeRecentButtons();
        }

        /// <summary>
        /// Removes specified recent application and updates the list to Recent SubPanel
        /// </summary>
        /// <param name="appId">An application ID</param>
        private void RemoveRecentApplication(string appId)
        {
            TVHomeImpl.GetInstance.RecentShortcutControllerInstance.Remove(appId);
            MakeRecentButtons();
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

        /// <summary>
        /// A method for changing CurrentStatus according to parameter
        /// </summary>
        /// <param name="newStatus">The next status name</param>
        /// <param name="isForceUpdate">A flag indicates whether CurrentStatus to be changed or not</param>
        public void ChangeCurrentStatus(HomeStatus newStatus, bool isForceUpdate = false)
        {
            if (isForceUpdate ||
                CurrentStatus.CompareTo(newStatus) != 0)
            {
                CurrentStatus = newStatus;
                if (CurrentStatus.CompareTo(HomeStatus.Default) == 0)
                {
                    foreach (HomeMenuAppShortcutInfo item in MainList)
                    {
                        if (item.CurrentStateDescription.Label.CompareTo("Apps") == 0)
                        {
                            DebuggingUtils.Dbg(item.CurrentStateDescription.Label + " To Focused");
                            item.ChangeStatus("focused");
                        }
                        else
                        {
                            DebuggingUtils.Dbg(item.CurrentStateDescription.Label + " To Default");
                            item.ChangeStatus("default");
                        }
                    }

                    ChangeSelectedPanelName(HomeMenuItem.Apps, isForceUpdate);
                }
                else if (CurrentStatus.CompareTo(HomeStatus.MainPanelFocused) == 0)
                {
                    HomeMenuItem index = HomeMenuItem.Recent;
                    foreach (HomeMenuAppShortcutInfo item in MainList)
                    {
                        if (index == SelectedMenuName)
                        {
                            DebuggingUtils.Dbg(index.ToString() + " To Focused");
                            item.ChangeStatus("focused");
                        }
                        else
                        {
                            DebuggingUtils.Dbg(index.ToString() + " To Default");
                            item.ChangeStatus("default");
                        }

                        index++;
                    }
                }
                else if (CurrentStatus.CompareTo(HomeStatus.SubPanelFocused) == 0)
                {
                    HomeMenuItem index = HomeMenuItem.Recent;
                    foreach (HomeMenuAppShortcutInfo item in MainList)
                    {
                        if (index == SelectedMenuName)
                        {
                            DebuggingUtils.Dbg(index.ToString() + " To be selected");
                            item.ChangeStatus("selected");
                        }
                        else
                        {
                            DebuggingUtils.Dbg(index.ToString() + " To be unselect");
                            item.ChangeStatus("unselect");
                        }

                        index++;
                    }
                }

                OnPropertyChanged("CurrentStatus");
            }
        }

        /// <summary>
        /// A method for changing selected HomeMenuItem according to parameter
        /// </summary>
        /// <param name="panelName">Selected menu name in MainPanel</param>
        /// <param name="isForceUpdate">A flag indicates whether selected menu name to be changed or not</param>
        public void ChangeSelectedPanelName(HomeMenuItem panelName, bool isForceUpdate = false)
        {
            if (isForceUpdate ||
                SelectedMenuName.CompareTo(panelName) != 0)
            {
                SelectedMenuName = panelName;
                HomeMenuItem index = HomeMenuItem.Recent;
                foreach (HomeMenuAppShortcutInfo item in MainList)
                {
                    if (index == panelName)
                    {
                        //DebuggingUtils.Dbg(index.ToString() + " To Focused");
                        item.ChangeStatus("focused");
                    }
                    else
                    {
                        //DebuggingUtils.Dbg(index.ToString() + " To Default");
                        item.ChangeStatus("default");
                    }

                    index++;
                }

                OnPropertyChanged("SelectedMenuName");
            }
        }

        /// <summary>
        /// A method for unpin application
        /// </summary>
        /// <param name="appId">An application ID for unpin</param>
        private void UnpinAppShortcutInfo(string appId)
        {
            RemovePinnedApp(appId);
        }

        /// <summary>
        /// A method for updating pinned applications
        /// </summary>
        /// <param name="pinnedApps">A list of pinned application</param>
        private void UpdatePinnedApps(Dictionary<string, string> pinnedApps)
        {
            List<AppShortcutInfo> pinnedAppList = new List<AppShortcutInfo>();
            foreach (var item in pinnedApps)
            {
                pinnedAppList.Add(new AppShortcutInfo()
                {
                    AppID = item.Key,
                });
            }

            TVHomeImpl.GetInstance.AppShortcutControllerInstance.UpdatePinnedApps(pinnedAppList);
        }

        /// <summary>
        /// A method for remove pinned application
        /// </summary>
        /// <param name="appID">An ID of application for removing from pinned application list</param>
        private async void RemovePinnedApp(string appID)
        {
            Dictionary<string, string> PinnedApps = await TVHomeImpl.GetInstance.AppShortcutControllerInstance.GetPinnedAppsAppIDs();
            if (PinnedApps.ContainsKey(appID))
            {
                PinnedApps.Remove(appID);
                UpdatePinnedApps(PinnedApps);
                return;
            }
        }

        /// <summary>
        /// A method for updating reordered list
        /// </summary>
        /// <param name="moveList">A list of reordered views</param>
        private void MoveAppShortcutInfo(List<View> moveList)
        {
            List<AppShortcutInfo> pinnedAppList = new List<AppShortcutInfo>();
            AppShortcutInfo appShortcut;

            foreach (var item in moveList)
            {
                appShortcut = (AppShortcutInfo)item.BindingContext;
                if (appShortcut.AppID != null && appShortcut.AppID.Length > 0)
                {
                    pinnedAppList.Add(new AppShortcutInfo()
                    {
                        AppID = appShortcut.AppID,
                    });
                }
            }

            TVHomeImpl.GetInstance.AppShortcutControllerInstance.UpdatePinnedApps(pinnedAppList);
        }
    }
}
