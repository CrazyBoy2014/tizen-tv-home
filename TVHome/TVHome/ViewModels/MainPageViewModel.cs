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
    public class MainPageViewModel : INotifyPropertyChanged, IStatePublisher
    {
        private static readonly Lazy<MainPageViewModel> instance = new Lazy<MainPageViewModel>();

        public static MainPageViewModel Instance
        {
            get
            {
                return instance.Value;
            }
        }

        public static IStatePublisher Publisher
        {
            get
            {
                return instance.Value;
            }
        }


        private AppState currentState;

        public AppState CurrentState
        {
            get
            {
                return currentState;
            }

            set
            {
                if (value == currentState)
                {
                    return;
                }

                DebuggingUtils.Dbg("----------------------------------");
                DebuggingUtils.Dbg("MPVM state = " + currentState + " ==> " + value);
                DebuggingUtils.Dbg("----------------------------------");

                currentState = value;

                // TODO : asynchronously
                foreach (var sub in stateSubscriber)
                {
                    sub.OnStateChanged(currentState);
                }

                OnPropertyChanged("CurrentState");
            }
        }

        private List<IStateSubscriber> stateSubscriber = new List<IStateSubscriber>();

        public void RegisterStateSubscriber(IStateSubscriber subscriber)
        {
            stateSubscriber.Add(subscriber);
        }


        /// <summary>
        /// Constructor
        /// Initialize MainPanel, SubPanel, Command and EventListeners
        /// </summary>
        public MainPageViewModel()
        {
            // Init sequence
            // MainPage ( MainPageViewModel -> MainPanel -> SubPanel )

            App.SetAppPinnedNotificationListener((s, e) =>
            {
                DebuggingUtils.Dbg("Show, Pinned Apps");
            });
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

    }
}
