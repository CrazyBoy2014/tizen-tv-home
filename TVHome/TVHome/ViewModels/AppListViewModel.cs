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
    public class AppListViewModel : INotifyPropertyChanged, IStateSubscriber
    {
        private static readonly Lazy<AppListViewModel> instance = new Lazy<AppListViewModel>(() => new AppListViewModel());

        public static AppListViewModel Instance
        {
            get
            {
                return instance.Value;
            }
        }

        private PanelState appsSubPanelState;
        public PanelState AppsSubPanelState
        {
            set
            {
                if (appsSubPanelState == value)
                {
                    return;
                }

                DebuggingUtils.Dbg("AppsSubPanelState, set - " + value);

                switch (value)
                {
                    case PanelState.Focused:
                        MainPageViewModel.Publisher.CurrentState = AppState.HomeSubPanelAppsFocused;
                        break;

                    case PanelState.ShowingOption:
                        MainPageViewModel.Publisher.CurrentState = AppState.HomeShowOptions;
                        break;

                    case PanelState.Moving:
                        MainPageViewModel.Publisher.CurrentState = AppState.HomeMove;
                        break;

                    case PanelState.Iconified:
                        MainPageViewModel.Publisher.CurrentState = AppState.HomeIconified;
                        break;
                }



                appsSubPanelState = value;
                OnPropertyChanged("AppsSubPanelState");
            }

            get
            {
                return appsSubPanelState;
            }
        }

        /// <summary>
        /// Gets or set AppList for Apps SubPanel
        /// </summary>
        public IEnumerable<ShortcutInfo> AppList { get; set; }

        /// <summary>
        /// A command for moving item in sub panel
        /// </summary>
        public Command OnMoveCommand { get; set; }

        /// <summary>
        /// A command for unpin item in sub panel
        /// </summary>
        public Command OnUnpinCommand { get; set; }

        private AppListViewModel()
        {
            DebuggingUtils.Dbg("AppListViewModel");

            MainPageViewModel.Instance.RegisterStateSubscriber(this);

            UpdateAppList(null, null);
            TVHomeImpl.GetInstance.AppShortcutControllerInstance.AddFileSystemChangedListener(UpdateAppList);

            OnMoveCommand = new Command<List<View>>((moveList) =>
            {
                DebuggingUtils.Dbg("OnMoveCommand");
                MoveAppShortcutInfo(moveList);
            });

            OnUnpinCommand = new Command<string>((appId) =>
            {
                DebuggingUtils.Dbg("OnUnpinCommand ");
                UnpinAppShortcutInfo(appId);
            });


        }

        /// <summary>
        /// Gets the AppList for displaying items and updates the list to Apps SubPanel
        /// </summary>
        /// <param name="sender">The source of event</param>
        /// <param name="e">The event that is occurred pinned app file is changed</param>
        private async void UpdateAppList(object sender, EventArgs e)
        {
            DebuggingUtils.Dbg("UpdateAppList");
            AppList = await TVHomeImpl.GetInstance.AppShortcutControllerInstance.GetPinnedAppsWithDefaultShortcuts();
            OnPropertyChanged("AppList");
        }

        /// <summary>
        /// A method for updating reordered list
        /// </summary>
        /// <param name="moveList">A list of reordered views</param>
        private void MoveAppShortcutInfo(List<View> moveList)
        {
            DebuggingUtils.Dbg("MoveAppShortcutInfo");
            List<AppShortcutInfo> pinnedAppList = new List<AppShortcutInfo>();
            AppShortcutInfo appShortcut;

            foreach (var item in moveList)
            {
                appShortcut = (AppShortcutInfo)item.BindingContext;
                if (!string.IsNullOrEmpty(appShortcut.AppID))
                {
                    pinnedAppList.Add(new AppShortcutInfo()
                    {
                        AppID = appShortcut.AppID,
                    });
                }
            }

            TVHomeImpl.GetInstance.AppShortcutControllerInstance.UpdatePinnedApps(pinnedAppList);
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
            //DebuggingUtils.Dbg("AppPanel OnStateChanged " + state);

            switch (state)
            {
                case AppState.HomeMainPanelAppsFocused:
                    AppsSubPanelState = PanelState.Show;
                    break;

                case AppState.HomeSubPanelAppsFocused:
                    AppsSubPanelState = PanelState.Focused;
                    break;

                case AppState.HomeShowOptions:
                case AppState.HomeMove:
                    break;

                case AppState.HomeIconified:
                    AppsSubPanelState = PanelState.Iconified;
                    break;

                default:
                    AppsSubPanelState = PanelState.Hide;
                    break;

            }
        }


    }
}
