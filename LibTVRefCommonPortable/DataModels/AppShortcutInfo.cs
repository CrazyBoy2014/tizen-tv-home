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
    public class AppShortcutInfo : ShortcutInfo
    {
        public string AppID { get; set; }

        [XmlIgnore]
        public string Status { get; set; }

        [XmlIgnore]
        private bool isChecked;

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

        [XmlIgnore]
        private bool isPinned;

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

        [XmlIgnore]
        public bool IsRemovable { get; set; }

        [XmlIgnore]
        private bool isFocused;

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

        [XmlIgnore]
        private bool isDim;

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

        [XmlIgnore]
        private bool isShowOptions;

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

        [XmlIgnore]
        public DateTime Installed { get; set; }

        [XmlIgnore]
        public DateTime LastUsed { get; set; }

        [XmlIgnore]
        public Command OptionMenuPinToggleCommand { get; set; }

        [XmlIgnore]
        public Command OptionMenuDeleteCommand { get; set; }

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
        }

        public override void UpdateState()
        {
            SetCurrentState("default");
        }
    }
}
