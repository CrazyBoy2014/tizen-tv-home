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
using System.Xml.Serialization;
using LibTVRefCommmonPortable.Utils;

namespace LibTVRefCommmonPortable.DataModels
{
    public abstract class ShortcutInfo : INotifyPropertyChanged
    {
        [XmlIgnore]
        private Dictionary<String, StateDescription> stateDescriptions = new Dictionary<String, StateDescription>();

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            var handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        [XmlIgnore]
        public Dictionary<String, StateDescription> StateDescriptions
        {
            get
            {
                return stateDescriptions;
            }
        }

        [XmlIgnore]
        public StateDescription CurrentStateDescription
        {
            get;
            set;
        }

        protected bool SetCurrentState(string state)
        {
            if (stateDescriptions.ContainsKey(state) == false)
            {
                DebuggingUtils.Err(state + " is doesn't exists!!!");
                return false;
            }

            if (CurrentStateDescription != null &&
                CurrentStateDescription == stateDescriptions[state])
            {
                return true;
            }

            // TODO : remove, for debugging purpose
            foreach (var item in stateDescriptions)
            {
                if (item.Value.Equals(CurrentStateDescription))
                {
                    DebuggingUtils.Dbg("[" + item.Key + "] => [" + state + "]");
                    break;
                }
            }

            CurrentStateDescription = stateDescriptions[state];
            OnPropertyChanged("CurrentStateDescription");
            return true;
        }

        abstract public void UpdateState();

        public bool DoAction()
        {
            if (CurrentStateDescription == null)
            {
                DebuggingUtils.Err("Current state is not set!!!");
                return false;
            }

            String newState = CurrentStateDescription.Action.Execute();
            if (newState == null)
            {
                DebuggingUtils.Err("Invalid State returned!!!");
                return false;
            }

            return SetCurrentState(newState);
        }
    }
}
