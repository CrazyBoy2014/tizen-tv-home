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
    public class SettingsViewModel : INotifyPropertyChanged, IStateSubscriber
    {
        private static readonly Lazy<SettingsViewModel> instance = new Lazy<SettingsViewModel>(() => new SettingsViewModel());

        public static SettingsViewModel Instance
        {
            get
            {
                return instance.Value;
            }
        }


        private PanelState settingsSubPanelState;
        public PanelState SettingsSubPanelState
        {
            set
            {
                if (settingsSubPanelState == value)
                {
                    return;
                }

                DebuggingUtils.Dbg("SettingsSubPanelState, set - " + value);

                switch (value)
                {
                    case PanelState.Focused:
                        if (settingsSubPanelState != PanelState.Focused)
                        {
                            MainPageViewModel.Publisher.CurrentState = AppState.HomeSubPanelSettingsFocused;
                        }

                        break;

                    case PanelState.Iconified:
                        MainPageViewModel.Publisher.CurrentState = AppState.HomeIconified;
                        break;
                }

                settingsSubPanelState = value;
                OnPropertyChanged("SettingsSubPanelState");
            }

            get
            {
                return settingsSubPanelState;
            }
        }


        /// <summary>
        /// Gets or set SettingsList for Settings SubPanel
        /// </summary>
        public IEnumerable<ShortcutInfo> SettingsList { get; set; }


        private SettingsViewModel()
        {
            DebuggingUtils.Dbg("SettingsViewModel");

            MakeSettingsButtons();

            MainPageViewModel.Instance.RegisterStateSubscriber(this);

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
                ShortcutType = ShortcutType.Setting,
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
                    ShortcutType = ShortcutType.Setting,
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
        /// An event that is occurred when property of MainPageViewModel is changed
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// A method for invoking PropertyChanged event
        /// </summary>
        /// <param name="name">The name of property</param>
        public void OnPropertyChanged(string name)
        {
            DebuggingUtils.Dbg("OnPropertyChanged - " + name);
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, new PropertyChangedEventArgs(name));
            }
        }

        public void OnStateChanged(AppState state)
        {
            //DebuggingUtils.Dbg("SettingsSubPanel OnStateChanged " + state);

            switch (state)
            {
                case AppState.HomeMainPanelSettingsFocused:
                    SettingsSubPanelState = PanelState.Show;
                    break;

                case AppState.HomeSubPanelSettingsFocused:
                    SettingsSubPanelState = PanelState.Focused;
                    break;

                case AppState.HomeShowOptions:
                case AppState.HomeMove:
                    break;

                case AppState.HomeIconified:
                    SettingsSubPanelState = PanelState.Iconified;
                    break;

                default:
                    SettingsSubPanelState = PanelState.Hide;
                    break;
            }
        }
    }
}
