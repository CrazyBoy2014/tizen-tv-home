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
    public class RecentListViewModel : INotifyPropertyChanged, IStateSubscriber
    {
        private static readonly Lazy<RecentListViewModel> instance = new Lazy<RecentListViewModel>(() => new RecentListViewModel());

        public static RecentListViewModel Instance
        {
            get
            {
                return instance.Value;
            }
        }

        private PanelState recentSubPanelState;
        public PanelState RecentSubPanelState
        {
            set
            {
                if (recentSubPanelState == value)
                {
                    return;
                }

                DebuggingUtils.Dbg("RecentSubPanelState, set - " + value);

                switch (value)
                {
                    case PanelState.Focused:
                        if (MainPageViewModel.Publisher.CurrentState == AppState.HomeMainPanelRecentFocused)
                        {
                            MainPageViewModel.Publisher.CurrentState = AppState.HomeSubPanelRecentFocused;
                        }

                        break;

                    case PanelState.Iconified:
                        MainPageViewModel.Publisher.CurrentState = AppState.HomeIconified;
                        break;
                }

                recentSubPanelState = value;
                OnPropertyChanged("RecentSubPanelState");
            }

            get
            {
                return recentSubPanelState;
            }
        }



        /// <summary>
        /// Gets or set RecentList for Recent SubPanel
        /// </summary>
        public IEnumerable<ShortcutInfo> RecentList { get; set; }


        /// <summary>
        /// A command for delete a recent item
        /// </summary>
        public Command OnClearCommand { get; set; }

        /// <summary>
        /// A command for delete all recent items
        /// </summary>
        public Command OnClearAllCommand { get; set; }

        private RecentListViewModel()
        {
            DebuggingUtils.Dbg("RecentListViewModel");

            MakeRecentButtons();

            DebuggingUtils.Dbg("RecentListViewModel");

            MainPageViewModel.Instance.RegisterStateSubscriber(this);

            DebuggingUtils.Dbg("RecentListViewModel");


            OnClearCommand = new Command<string>((appId) =>
            {
                RemoveRecentApplication(appId);
            });

            DebuggingUtils.Dbg("RecentListViewModel");


            OnClearAllCommand = new Command(() =>
            {
                ClearAllRecentApplications();
            });

            DebuggingUtils.Dbg("RecentListViewModel");


            MessagingCenter.Subscribe<App, TVHomeStatus>(this, App.AppStatus, (sender, arg) =>
            {
                switch (arg)
                {
                    case TVHomeStatus.OnResume:
                        MakeRecentButtons();
                        break;
                }
            });
        }

        /// <summary>
        /// Gets the RecentList for displaying items and updates the list to Recent SubPanel
        /// </summary>
        private void MakeRecentButtons()
        {
            RecentList = TVHomeImpl.GetInstance?.RecentShortcutControllerInstance?.GetList();
            OnPropertyChanged("RecentList");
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
        /// An event that is occurred when property of MainPageViewModel is changed
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// A method for invoking PropertyChanged event
        /// </summary>
        /// <param name="name">The name of property</param>
        public void OnPropertyChanged(string name)
        {
            DebuggingUtils.Dbg("RecentListViewModel OnPropertyChanged " + name);
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, new PropertyChangedEventArgs(name));
            }
        }

        public void OnStateChanged(AppState state)
        {
            DebuggingUtils.Dbg("RecentListViewModel OnStateChanged " + state);

            switch (state)
            {
                case AppState.HomeMainPanelRecentFocused:
                    RecentSubPanelState = PanelState.Show;
                    break;

                case AppState.HomeSubPanelRecentFocused:
                    RecentSubPanelState = PanelState.Focused;
                    break;

                case AppState.HomeShowOptions:
                case AppState.HomeMove:
                    break;

                case AppState.HomeIconified:
                    RecentSubPanelState = PanelState.Iconified;
                    break;

                default:
                    RecentSubPanelState = PanelState.Hide;
                    break;

            }
        }
    }
}
