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
using LibTVRefCommonPortable.Utils;

namespace LibTVRefCommonPortable.DataModels
{
    /// <summary>
    /// TVHome and TVApps has several buttons that represent Apps, Contents, Settings.
    /// The ShortcutInfo is a model for those buttons with detail information of the represented object.
    /// </summary>
    public abstract class ShortcutInfo : INotifyPropertyChanged
    {
        /// <summary>
        /// An event handler for handing property changed. </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// State descriptions of Shortcut. </summary>
        [XmlIgnore]
        private Dictionary<String, StateDescription> stateDescriptions = new Dictionary<String, StateDescription>();

        /// <summary>
        /// State descriptions of Shortcut. </summary>
        [XmlIgnore]
        public Dictionary<String, StateDescription> StateDescriptions
        {
            get
            {
                return stateDescriptions;
            }
        }

        /// <summary>
        /// A method notifies property changed event. </summary>
        /// <param name="propertyName"> A property name.</param>
        protected void OnPropertyChanged(string propertyName)
        {
            var handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        /// <summary>
        /// A current state description of a Shortcut. </summary>
        [XmlIgnore]
        public StateDescription CurrentStateDescription
        {
            get;
            set;
        }

        /// <summary>
        /// A current state description of a Shortcut. </summary>
        /// <param name="state"> A property name.</param>
        /// <returns> A result of state transition</returns>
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
                    //DebuggingUtils.Dbg("[" + item.Key + "] => [" + state + "]");
                    break;
                }
            }

            CurrentStateDescription = stateDescriptions[state];
            OnPropertyChanged("CurrentStateDescription");
            return true;
        }

        /// <summary>
        /// Initialize State of a shortcut.
        /// </summary>
        abstract public void UpdateState();

        /// <summary>
        /// A method executes a action.
        /// After execution of the action, status will be changed if returned status is available. </summary>
        /// <returns> A result of action invocation. </returns>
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
