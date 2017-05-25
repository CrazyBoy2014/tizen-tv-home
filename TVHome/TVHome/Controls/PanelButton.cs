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
using System.Windows.Input;
using Xamarin.Forms;

namespace TVHome.Controls
{
    /// <summary>
    /// TVHome has two panels, MainPanel and SubPanel. The panels have several panel buttons.
    /// The class for handling panel button's events
    /// </summary>
    public abstract class PanelButton : RelativeLayout
    {
        public bool isMoveMode;
        public bool isFocused;
        public bool isShowOptions;
        public bool rightMoving;
        public bool leftMoving;
        /// <summary>
        /// A Command will be executed the button is focused.
        /// </summary>
        public ICommand OnFocusedCommand { get; set; }

        /// <summary>
        /// A Command will be executed the button is clicked.
        /// </summary>
        public ICommand OnClickedCommand { get; set; }

        /// <summary>
        /// A Command will be executed the button is moved.
        /// </summary>
        public ICommand OnMoveCommand { get; set; }

        /// <summary>
        /// A Command will be executed when the button moving is finished
        /// </summary>
        public ICommand OnMoveFinishedCommand { get; set; }

        /// <summary>
        /// A Command will be executed the button is unpinned.
        /// </summary>
        public ICommand OnUnpinCommand { get; set; }

        /// <summary>
        /// A Command will be executed the recent is removed.
        /// </summary>
        public ICommand OnClearCommand { get; set; }

        /// <summary>
        /// A Command will be executed the all recent are cleared.
        /// </summary>
        public ICommand OnClearAllCommand { get; set; }

        /// <summary>
        /// A Command changes Panel Button to default mode.
        /// </summary>
        public ICommand OnDefaultModeCommand { get; set; }

        /// <summary>
        /// A Command will be executed the option menus are showed.
        /// </summary>
        public ICommand OnShowOptionsCommand { get; set; }

        /// <summary>
        /// Handles Button Focused event
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when button is focused</param>
        public abstract void OnFocused(object sender, FocusEventArgs e);

        /// <summary>
        /// Handles Button Unfocused event
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when button is unfocused</param>
        public abstract void OnUnfocused(object sender, FocusEventArgs e);

        /// <summary>
        /// Handles Button Clicked event
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when button is clicked</param>
        public abstract void OnClicked(object sender, EventArgs e);

        /// <summary>
        /// A method for handling the button when button is changed to move mode
        /// </summary>
        /// <param name="isMoveMode">A flag indicates whether the button is move mode or not</param>
        /// <param name="isDefault">A flag indicates whether this method is called by ChangeToDefaultMode method</param>
        public abstract void ChangeMoveMode(bool isMoveMode, bool isDefault);

        /// <summary>
        /// A method for showing context popup
        /// </summary>
        public abstract void ShowContextPopup();

        /// <summary>
        /// A method for changing context popup mode
        /// </summary>
        /// <param name="showOptions">Options for change context popup mode</param>
        public abstract void ChangeShowOptionsMode(bool showOptions);
    }
}
