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
using TVHome.Views;

namespace TVHome.ViewModels
{

    /// <summary>
    /// A class for ViewModel of TV Home Recent Menu List
    /// </summary>
    public class MainPanelViewModel : INotifyPropertyChanged, IStateSubscriber
    {
        private static readonly Lazy<MainPanelViewModel> instance = new Lazy<MainPanelViewModel>(() => new MainPanelViewModel());

        public static MainPanelViewModel Instance
        {
            get
            {
                return instance.Value;
            }
        }

        private PanelState mainPanelState;
        public PanelState MainPanelState
        {
            get
            {
                return mainPanelState;
            }

            set
            {
                if (mainPanelState == value)
                {
                    return;
                }

                DebuggingUtils.Dbg("MainPanelState, set - " + value);
                mainPanelState = value;

                OnPropertyChanged("MainPanelState");
            }
        }

        private int focusedItemIndex;
        public int FocusedItemIndex
        {
            get
            {
                return focusedItemIndex;
            }

            set
            {
                /*
                if (focusedItemIndex == value)
                {
                    return;
                }
                */
                focusedItemIndex = value;
                DebuggingUtils.Dbg("FocusedItemIndex => " + value);

                switch (focusedItemIndex)
                {
                    case 0:
                        MainPageViewModel.Publisher.CurrentState = AppState.HomeMainPanelRecentFocused;
                        return;
                    case 1:
                        MainPageViewModel.Publisher.CurrentState = AppState.HomeMainPanelAppsFocused;
                        return;
                    case 2:
                        MainPageViewModel.Publisher.CurrentState = AppState.HomeMainPanelSettingsFocused;
                        return;
                }

                OnPropertyChanged("FocusedItemIndex");
            }
        }


        /// <summary>
        /// Gets or set MainList for MainPanel
        /// </summary>
        public IEnumerable<ShortcutInfo> MainList { get; set; }



        private MainPanelViewModel()
        {
            DebuggingUtils.Dbg("MainPanelViewModel");

            MakeMainMenuItems();

            //FocusedItemIndex = 1;

            MainPageViewModel.Instance.RegisterStateSubscriber(this);
        }


        /// <summary>
        /// A method for making MainMenu items and display in MainPanel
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
                    ShortcutType = ShortcutType.MainPanelItem,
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
        /// An event that is occurred when property of MainPageViewModel is changed
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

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

        public void OnStateChanged(AppState state)
        {
            //DebuggingUtils.Dbg("MainPanel OnStateChanged " + state);

            switch (state)
            {
                case AppState.HomeMainPanelAppsFocused:
                case AppState.HomeMainPanelRecentFocused:
                case AppState.HomeMainPanelSettingsFocused:
                    MainPanelState = PanelState.Focused;

                    foreach (var menuItem in MainList)
                    {
                        HomeMenuAppShortcutInfo homeMenuItem = menuItem as HomeMenuAppShortcutInfo;
                        homeMenuItem.ChangeStatus("default");
                    }

                    (MainList.ElementAt(FocusedItemIndex) as HomeMenuAppShortcutInfo)?.ChangeStatus("focused");
                    OnPropertyChanged("MainList");
                    break;

                case AppState.HomeSubPanelRecentFocused:
                case AppState.HomeSubPanelAppsFocused:
                case AppState.HomeSubPanelSettingsFocused:
                    foreach (var menuItem in MainList)
                    {
                        HomeMenuAppShortcutInfo homeMenuItem = menuItem as HomeMenuAppShortcutInfo;
                        homeMenuItem.ChangeStatus("unselect");
                    }

                    (MainList.ElementAt(FocusedItemIndex) as HomeMenuAppShortcutInfo)?.ChangeStatus("selected");
                    OnPropertyChanged("MainList");
                    MainPanelState = PanelState.Show;


                    break;

                case AppState.HomeShowOptions:
                    MainPanelState = PanelState.ShowingOption;
                    break;

                case AppState.HomeMove:
                    MainPanelState = PanelState.Moving;
                    break;

                case AppState.HomeIconified:
                    MainPanelState = PanelState.Iconified;
                    break;

                default:
                    MainPanelState = PanelState.Hide;
                    break;
            }
        }
    }
}
