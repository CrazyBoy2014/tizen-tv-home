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

using LibTVRefCommonPortable.Utils;
using System;
using System.Xml.Serialization;
using Xamarin.Forms;

namespace LibTVRefCommonPortable.DataModels
{
    /// <summary>
    /// A class defines App Shortcut button
    /// </summary>
    public class AppShortcutInfo : ShortcutInfo
    {
        /// <summary>
        /// An application ID of the App Shortcut.
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// An App Shortcut status.
        /// </summary>
        [XmlIgnore]
        public string Status { get; set; }

        /// <summary>
        /// A flag indicates that a App Shortcut is checked or not.
        /// </summary>
        [XmlIgnore]
        private bool isChecked;

        /// <summary>
        /// A flag indicates that a App Shortcut is checked or not.
        /// </summary>
        [XmlIgnore]
        public bool IsChecked
        {
            get
            {
                return isChecked;
            }

            set
            {
                if (isChecked != value)
                {
                    isChecked = value;
                    OnPropertyChanged("IsChecked");
                }
            }
        }

        /// <summary>
        /// A flag indicates that a App Shortcut is pinned or not.
        /// </summary>
        [XmlIgnore]
        private bool isPinned;

        /// <summary>
        /// A flag indicates that a App Shortcut is pinned or not.
        /// </summary>
        [XmlIgnore]
        public bool IsPinned
        {
            get
            {
                return isPinned;
            }

            set
            {
                if (isPinned != value)
                {
                    isPinned = value;
                    OnPropertyChanged("IsPinned");
                }
            }
        }

        /// <summary>
        /// A flag indicates that a App Shortcut can be removed.
        /// </summary>
        [XmlIgnore]
        public bool IsRemovable { get; set; }

        /// <summary>
        /// A flag indicates that a App Shortcut is focused or not.
        /// </summary>
        [XmlIgnore]
        private bool isFocused;

        /// <summary>
        /// A flag indicates that a App Shortcut is focused or not.
        /// </summary>
        [XmlIgnore]
        public bool IsFocused
        {
            get
            {
                return isFocused;
            }

            set
            {
                if (isFocused != value)
                {
                    isFocused = value;
                    OnPropertyChanged("IsFocused");
                }
            }
        }

        /// <summary>
        /// A flag indicates that a App Shortcut is dimmed or not.
        /// </summary>
        [XmlIgnore]
        private bool isDim;

        /// <summary>
        /// A flag indicates that a App Shortcut is dimmed or not.
        /// </summary>
        [XmlIgnore]
        public bool IsDim
        {
            get
            {
                return isDim;
            }

            set
            {
                if (isDim != value)
                {
                    isDim = value;
                    OnPropertyChanged("IsDim");
                }
            }
        }

        /// <summary>
        /// A flag indicates that a App Shortcut is showing options or not.
        /// </summary>
        [XmlIgnore]
        private bool isShowOptions;

        /// <summary>
        /// A flag indicates that a App Shortcut is showing options or not.
        /// </summary>
        [XmlIgnore]
        public bool IsShowOptions
        {
            get
            {
                return isShowOptions;
            }

            set
            {
                if (isShowOptions != value)
                {
                    isShowOptions = value;
                    OnPropertyChanged("IsShowOptions");
                }
            }
        }

        /// <summary>
        /// An app installed time.
        /// </summary>
        [XmlIgnore]
        public DateTime Installed { get; set; }

        /// <summary>
        /// A pin command of the Option menu.
        /// </summary>
        [XmlIgnore]
        public Command OptionMenuPinToggleCommand { get; set; }

        /// <summary>
        /// A deleting app command of the Option menu.
        /// </summary>
        [XmlIgnore]
        public Command OptionMenuDeleteCommand { get; set; }

        [XmlIgnore]
        public Command ToDefaultCommand { get; set; }

        /// <summary>
        /// A Constructor.
        /// Initializes AppShortcutInfo.
        /// </summary>
        public AppShortcutInfo()
        {
            OptionMenuPinToggleCommand = new Command(() =>
            {
                MessagingCenter.Send<AppShortcutInfo, string>(this, "OptionMenuPinToggle", AppID);
            });

            OptionMenuDeleteCommand = new Command(() =>
            {
                MessagingCenter.Send<AppShortcutInfo, string>(this, "OptionMenuDelete", AppID);
            });

            ToDefaultCommand = new Command(() =>
            {
                MessagingCenter.Send<AppShortcutInfo>(this, "ChangeToDefaultMode");
            });
        }

        /// <summary>
        /// Update State of a shortcut.
        /// </summary>
        public override void UpdateState()
        {
            SetCurrentState("default");
        }
    }
}
