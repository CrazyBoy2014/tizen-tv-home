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
using System.ComponentModel;
using System.Windows.Input;
using Tizen.Xamarin.Forms.Extension;
using Xamarin.Forms;

namespace TVHome.Controls
{
    /// <summary>
    /// A enumerations which is realizing Panel button state
    /// </summary>
    public enum PanelButtonState
    {
        /// <summary>
        /// Panel button is showing. But not focused.
        /// </summary>
        Show,
        /// <summary>
        /// Panel button is focusing.
        /// </summary>
        Focused,
        /// <summary>
        /// Panel button is now showing.
        /// </summary>
        Hide,
        /// <summary>
        /// Panel button is ready to move.
        /// </summary>
        Move,
        /// <summary>
        /// Panel button is moving with a animation.
        /// </summary>
        Moving,
        /// <summary>
        /// Panel button moving is canceled.
        /// </summary>
        MoveCanceled,
        /// <summary>
        /// Panel button is showing a option menu.
        /// </summary>
        ShowingOption,
    }


    /// <summary>
    /// TVHome has two panels, MainPanel and SubPanel. The panels have several panel buttons.
    /// The class for handling panel button's events
    /// </summary>
    public abstract class PanelButton : RelativeLayout
    {
        protected ContextPopup popup;

        private PanelButtonState previousPanelState = PanelButtonState.Hide;

        public static readonly BindableProperty PanelButtonStateProperty = BindableProperty.Create("PanelButtonState",
            typeof(PanelButtonState), typeof(PanelButton), PanelButtonState.Hide, BindingMode.TwoWay);

        public PanelButtonState PanelButtonState
        {
            get { return (PanelButtonState)GetValue(PanelButtonStateProperty); }
            set { SetValue(PanelButtonStateProperty, value); }
        }


        public bool IsButtonFocused
        {
            get
            {
                return PanelButtonState == PanelButtonState.Focused;
            }
        }

        public bool IsButtonMoving
        {
            get
            {
                return (PanelButtonState == PanelButtonState.Move ||
                    PanelButtonState == PanelButtonState.Moving);
            }
        }

        public bool IsOptionsShowing
        {
            get
            {
                return PanelButtonState == PanelButtonState.ShowingOption;
            }
        }

        public EventHandler<PanelButtonState> OnPanelButtonStateChanged;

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
        public ICommand OnMoveToggleCommand { get; set; }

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

        public abstract void OnMoveStarting();

        /// <summary>
        /// A method for handling the button when button is changed to move mode
        /// </summary>
        /// <param name="isMoveCanceled">A flag indicates whether moving is canceled or not</param>
        public abstract void OnMoveFinishing(bool isMoveCanceled = false);

        /// <summary>
        /// A method for showing context pop-up
        /// </summary>
        public abstract void ShowContextPopup();

        /// <summary>
        /// A method for changing context pop-up mode
        /// </summary>
        /// <param name="showOptions">Options for change context pop-up mode</param>
        public abstract void ChangeShowOptionsMode(bool showOptions);


        public PanelButton()
        {
            PropertyChanged += OnPropertyChanged;
        }

        /// <summary>
        /// An event handler for handling property changed event
        /// </summary>
        /// <param name="sender">A source of event</param>
        /// <param name="e">The event that is occurred when property is changed</param>
        private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName[0] == 'P' &&
                e.PropertyName == "PanelButtonState")
            {
                if (PanelButtonState == previousPanelState)
                {
                    DebuggingUtils.Dbg("[PanelButtonState] " + previousPanelState + " => " + PanelButtonState);
                    return;
                }

                DebuggingUtils.Dbg("[PanelButtonState] " + previousPanelState + " => " + PanelButtonState);
                switch (PanelButtonState)
                {
                    case PanelButtonState.Move:
                        if (previousPanelState != PanelButtonState.Moving)
                        {
                            OnMoveStarting();
                        }

                        break;

                    case PanelButtonState.ShowingOption:
                        ShowContextPopup();
                        ChangeShowOptionsMode(true);
                        break;
                }

                OnPanelButtonStateChanged?.Invoke(this, PanelButtonState);


                switch (previousPanelState)
                {
                    case PanelButtonState.ShowingOption:
                        popup?.Dismiss();
                        break;

                    case PanelButtonState.Move:
                        if (PanelButtonState != PanelButtonState.Moving)
                        {
                            OnMoveFinishing();
                        }

                        break;

                    case PanelButtonState.MoveCanceled:
                        OnMoveFinishing(true);
                        break;
                }

                previousPanelState = PanelButtonState;
            }
        }
    }
}
