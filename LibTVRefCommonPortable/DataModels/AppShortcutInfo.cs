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
using System.Xml.Serialization;


namespace LibTVRefCommonPortable.DataModels
{
    public class AppShortcutInfo : ShortcutInfo
    {
        public string AppID { get; set; }

        [XmlIgnore]
        public bool IsChecked { get; set; }

        [XmlIgnore]
        public bool IsPinned { get; set; }

        [XmlIgnore]
        public bool IsRemovable { get; set; }

        [XmlIgnore]
        public bool IsVisible { get; set; } = true;

        [XmlIgnore]
        public bool IsDim { get; set; }

        [XmlIgnore]
        public bool IsShowOptions { get; set; }

        [XmlIgnore]
        public DateTime Installed { get; set; }

        [XmlIgnore]
        public DateTime LastUsed { get; set; }

        public override void UpdateState()
        {
            SetCurrentState("default");
        }

        public void SetChecked(bool value)
        {
            IsChecked = value;
            OnPropertyChanged("IsChecked");
        }

        public void SetPinned(bool value)
        {
            IsPinned = value;
            OnPropertyChanged("IsPinned");
        }

        public void SetVisible(bool value)
        {
            IsVisible = value;
            OnPropertyChanged("IsVisible");
        }

        public void SetDim(bool value)
        {
            IsDim = value;
            OnPropertyChanged("IsDim");
        }

        public void  ShowOptions()
        {
            IsShowOptions = true;
            OnPropertyChanged("IsShowOptions");
        }

        public void HideOptions()
        {
            IsShowOptions = false;
            OnPropertyChanged("IsShowOptions");
        }
    }
}
