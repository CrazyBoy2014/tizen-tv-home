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
using System.Linq;
using LibTVRefCommonPortable.DataModels;
using LibTVRefCommonPortable.Utils;
using Xamarin.Forms;

namespace TVHome.ViewModels
{
    public enum HomeStatus
    {
        Default = 0,
        MainPanelFocused,
        SubPanelFocused,
        UnPin,
        Move,
    };
    public enum HomeMenuItem
    {
        Recent = 0,
        Apps,
        Settings,
        NotSelected,
    };

    public class MainPageViewModel : INotifyPropertyChanged, IHomeViewModel
    {
        public IEnumerable<ShortcutInfo> MainList { get; set; }
        public IEnumerable<ShortcutInfo> RecentList { get; set; }
        public IEnumerable<ShortcutInfo> AppList { get; set; }
        public IEnumerable<ShortcutInfo> SettingsList { get; set; }

        public Command MainPanelFocusedCommand { get; set; }
        public Command SubPanelFocusedCommand { get; set; }
        public Command SetMoveStatusCommand { get; set; }
        public Command SetUnpinStatusCommand { get; set; }

        public HomeStatus CurrentStatus { get; private set; }
        public HomeMenuItem SelectedMenuName { get; private set; }

        public bool IsShowNoRecentContents { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;

        public MainPageViewModel()
        {
            Init();
            InitCommands();
            MakeMainMenuItems();
            MakeRecentButtons();

            DebuggingUtils.Dbg("Reading Apps list");
            TVHomeImpl.GetInstance.AppShortcutControllerInstance.GetDefaultShortcuts();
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

        private void Init()
        {
            CurrentStatus = HomeStatus.Default;
            SelectedMenuName = HomeMenuItem.NotSelected;
        }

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
        }

        private void MakeMainMenuItems()
        {
            string[] AppName = { "Recent", "Apps", "Settings" };
            // TODO : Revert this before release
            //string[] AppControlID = { "org.tizen.settings", "org.tizen.apps", "org.tizen.settings" };
            string[] AppControlID = { "org.tizen.example.TVApps.TizenTV", "org.tizen.example.TVApps.TizenTV", "org.tizen.settings" };
            string[] AppDefaultIconPath = { "ic_tizen_home_menu_recent_normal.png", "ic_tizen_home_menu_apps_normal.png", "ic_tizen_home_menu_settings_normal.png" };
            string[] AppFocusedIconPath = { "ic_tizen_home_menu_recent_focused.png", "ic_tizen_home_menu_apps_focused.png", "ic_tizen_home_menu_settings_focused.png" };
            string[] AppSelectedIconPath = { "ic_tizen_home_menu_recent_selected.png", "ic_tizen_home_menu_apps_selected.png", "ic_tizen_home_menu_settings_selected.png" };
            string[] AppUnselectIconPath = { "ic_tizen_home_menu_recent_unselect.png", "ic_tizen_home_menu_apps_unselect.png", "ic_tizen_home_menu_settings_unselect.png" };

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
                                IconPath = AppDefaultIconPath[i],
                                Action = new AppControlAction()
                                {
                                    AppID = AppControlID[i]
                                }
                            }
                        },
                        {
                            "focused",
                            new StateDescription
                            {
                                Label = AppName[i],
                                IconPath = AppFocusedIconPath[i],
                                Action = new AppControlAction()
                                {
                                    AppID = AppControlID[i]
                                }
                            }
                        },
                        {
                            "selected",
                            new StateDescription
                            {
                                Label = AppName[i],
                                IconPath = AppSelectedIconPath[i],
                                Action = new AppControlAction()
                                {
                                    AppID = AppControlID[i]
                                }
                            }
                        },
                        {
                            "unselect",
                            new StateDescription
                            {
                                Label = AppName[i],
                                IconPath = AppUnselectIconPath[i],
                                Action = new AppControlAction()
                                {
                                    AppID = AppControlID[i]
                                }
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

        private async void UpdateAppList(object sender, EventArgs e)
        {
            AppList = await TVHomeImpl.GetInstance.AppShortcutControllerInstance.GetPinnedAppsWithDefaultShortcuts();
            OnPropertyChanged("AppList");
        }

        private async void MakeRecentButtons()
        {
            RecentList = await TVHomeImpl.GetInstance.RecentShortcutControllerInstance.GetList();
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

        public void OnPropertyChanged(string name)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, new PropertyChangedEventArgs(name));
            }
        }

        public void ChangeCurrentStatus(HomeStatus newStatus)
        {
            if (CurrentStatus.CompareTo(newStatus) != 0)
            {
                CurrentStatus = newStatus;
                if (CurrentStatus.CompareTo(HomeStatus.MainPanelFocused) == 0)
                {
                    HomeMenuItem index = HomeMenuItem.Recent;
                    foreach (HomeMenuAppShortcutInfo item in MainList)
                    {
                        DebuggingUtils.Dbg(index.ToString());
                        if (index == SelectedMenuName)
                        {
                            DebuggingUtils.Dbg("To Focused");
                            item.ChangeStatus("focused");
                        }
                        else
                        {
                            DebuggingUtils.Dbg("To Default");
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
                        DebuggingUtils.Dbg(index.ToString());
                        if (index == SelectedMenuName)
                        {
                            DebuggingUtils.Dbg("To be selected");
                            item.ChangeStatus("selected");
                        }
                        else
                        {
                            DebuggingUtils.Dbg("To be unselect");
                            item.ChangeStatus("unselect");
                        }

                        index++;
                    }
                }

                OnPropertyChanged("CurrentStatus");
            }
        }

        public void ChangeSelectedPanelName(HomeMenuItem panelName)
        {
            if (SelectedMenuName.CompareTo(panelName) != 0)
            {
                SelectedMenuName = panelName;
                HomeMenuItem index = HomeMenuItem.Recent;
                foreach (HomeMenuAppShortcutInfo item in MainList)
                {
                    DebuggingUtils.Dbg(index.ToString());
                    if (index == panelName)
                    {
                        DebuggingUtils.Dbg("To Focused");
                        item.ChangeStatus("focused");
                    }
                    else
                    {
                        DebuggingUtils.Dbg("To Default");
                        item.ChangeStatus("default");
                    }

                    index++;
                }

                OnPropertyChanged("SelectedMenuName");
            }
        }
    }
}
