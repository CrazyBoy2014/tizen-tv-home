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

using System.Collections.Generic;
using System.Windows.Input;
using LibTVRefCommonPortable.DataModels;
using Xamarin.Forms;
using System;
using LibTVRefCommonPortable.Utils;
using System.ComponentModel;

namespace TVHome.Views
{
    /// <summary>
    /// A enumerations which is realizing Panel status.
    /// </summary>
    public enum PanelState
    {
        /// <summary>
        /// Panel is iconified.
        /// </summary>
        Iconified,
        /// <summary>
        /// Panel is showing.
        /// </summary>
        Show,
        /// <summary>
        /// Panel is focused.
        /// </summary>
        Focused,
        /// <summary>
        /// Panel is hidden.
        /// </summary>
        Hide,
        /// <summary>
        /// Panel's button is pinning.
        /// </summary>
        Pining,
        /// <summary>
        /// One of panel button is moving.
        /// </summary>
        Moving,
        /// <summary>
        /// A option menu of a panel button is showing.
        /// </summary>
        ShowingOption,
    }
    /// <summary>
    /// The Panel is a view for MainPanel and SubPanel of TV Home
    /// </summary>
    public abstract class Panel : ContentView
    {

        public static readonly BindableProperty PanelStateProperty = BindableProperty.Create("PanelState",
            typeof(PanelState), typeof(Panel), PanelState.Iconified, BindingMode.TwoWay);

        public PanelState PanelState
        {
            get { return (PanelState)GetValue(PanelStateProperty); }
            set { SetValue(PanelStateProperty, value); }
        }

        public PanelState PreviousPanelState
        {
            get;
            private set;
        }

        /// <summary>
        /// Identifies the OnUnpinVMCommand bindable property
        /// </summary>
        public static readonly BindableProperty OnUnpinVMCommandProperty = BindableProperty.Create("OnUnpinVMCommand", typeof(ICommand), typeof(SubPanel));

        /// <summary>
        /// A command is executed when item is unpinned
        /// </summary>
        public ICommand OnUnpinVMCommand
        {
            get { return (ICommand)GetValue(OnUnpinVMCommandProperty); }
            set { SetValue(OnUnpinVMCommandProperty, value); }
        }

        /// <summary>
        /// Identifies the OnMoveVMCommand bindable property
        /// </summary>
        public static readonly BindableProperty OnMoveVMCommandProperty = BindableProperty.Create("OnMoveVMCommand", typeof(ICommand), typeof(SubPanel));

        /// <summary>
        /// A command is executed when item is moved
        /// </summary>
        public ICommand OnMoveVMCommand
        {
            get { return (ICommand)GetValue(OnMoveVMCommandProperty); }
            set { SetValue(OnMoveVMCommandProperty, value); }
        }

        /// <summary>
        /// Identifies the OnClearVMCommand bindable property
        /// </summary>
        public static readonly BindableProperty OnClearVMCommandProperty = BindableProperty.Create("OnClearVMCommand", typeof(ICommand), typeof(SubThumbnailPanel));

        /// <summary>
        /// A command is executed when item remove is clicked
        /// </summary>
        public ICommand OnClearVMCommand
        {
            get { return (ICommand)GetValue(OnClearVMCommandProperty); }
            set { SetValue(OnClearVMCommandProperty, value); }
        }

        /// <summary>
        /// Identifies the OnClearAllVMCommand bindable property
        /// </summary>
        public static readonly BindableProperty OnClearAllVMCommandProperty = BindableProperty.Create("OnClearAllVMCommand", typeof(ICommand), typeof(SubThumbnailPanel));

        /// <summary>
        /// A command is executed when item remove all is clicked
        /// </summary>
        public ICommand OnClearAllVMCommand
        {
            get { return (ICommand)GetValue(OnClearAllVMCommandProperty); }
            set { SetValue(OnClearAllVMCommandProperty, value); }
        }



        /// <summary>
        /// Identifies the ItemsSource bindable property
        /// </summary>
        public static readonly BindableProperty ItemsSourceProperty = BindableProperty.Create("ItemsSource", typeof(IEnumerable<ShortcutInfo>), typeof(MainPanel));

        /// <summary>
        /// Gets or set ItemSource to display item
        /// </summary>
        public IEnumerable<ShortcutInfo> ItemsSource
        {
            get { return (IEnumerable<ShortcutInfo>)GetValue(ItemsSourceProperty); }
            set { SetValue(ItemsSourceProperty, value); }
        }

        /// <summary>
        /// A Event Handler to notify if itemSource is changed.
        /// </summary>
        public event EventHandler ItemSourceChanged;

        /// <summary>
        /// A Event Handler invoker method.
        /// </summary>
        /// <param name="e">An event argument. But this is always EventArgs.Empty</param>
        protected virtual void OnItemSourceChanged(EventArgs e)
        {
            EventHandler handler = ItemSourceChanged;
            handler?.Invoke(this, e);
        }

        public ShortcutInfo SelectedItem { get; set; }

        //public event EventHandler<ShortcutInfo> ItemSelected;

        /// <summary>
        /// A method to make panel focused.
        /// </summary>
        /// <param name="shouldBeFirstItemFocused">A flag that make the first item focused if true.</param>
        /// <seealso cref="OnPanelHiding"/>
        /// <seealso cref="OnPanelShowing"/>
        /// <seealso cref="OnPanelForcelyHiding"/>
        public abstract void OnPanelFocusing(bool shouldBeFirstItemFocused = true);

        /// <summary>
        /// A method to make panel hide.
        /// </summary>
        /// <seealso cref="OnPanelFocusing"/>
        /// <seealso cref="OnPanelShowing"/>
        /// <seealso cref="OnPanelForcelyHiding"/>
        public abstract void OnPanelHiding();

        /// <summary>
        ///  A method for handling to hide panel without animation
        /// </summary>
        /// <seealso cref="OnPanelFocusing"/>
        /// <seealso cref="OnPanelHiding"/>
        /// <seealso cref="OnPanelShowing"/>
        public abstract void OnPanelForcelyHiding();

        /// <summary>
        /// A method to make panel show which is a state not focused.
        /// </summary>
        /// <seealso cref="OnPanelFocusing"/>
        /// <seealso cref="OnPanelShowing"/>
        /// <seealso cref="OnPanelForcelyHiding"/>
        public abstract void OnPanelShowing();

        public abstract void OnOptionMenuShowing();

        public abstract void OnOptionMenuHiding();

        public abstract void OnMoveStarting();

        public abstract void OnMoveFinishing();

        /// <summary>
        /// Constructor
        /// </summary>
        public Panel()
        {
            PanelState = PanelState.Iconified;
            PreviousPanelState = PanelState.Iconified;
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
                e.PropertyName == "PanelState")
            {
                DebuggingUtils.Dbg("[PanelState] " + PreviousPanelState + " => " + PanelState);

                if (PreviousPanelState == PanelState)
                {
                    DebuggingUtils.Dbg("[PanelState] IGNORE");
                    return;
                }

                switch (PreviousPanelState)
                {
                    case PanelState.ShowingOption:
                        OnOptionMenuHiding();
                        break;
                    case PanelState.Moving:
                        OnMoveFinishing();
                        break;
                }


                switch (PanelState)
                {
                    case PanelState.Show:
                        OnPanelShowing();
                        break;

                    case PanelState.Focused:
                        if (PreviousPanelState == PanelState.ShowingOption ||
                            PreviousPanelState == PanelState.Moving)
                        {
                            OnPanelFocusing(false);
                        }
                        else
                        {
                            OnPanelFocusing();
                        }

                        break;

                    case PanelState.Iconified:
                        OnPanelForcelyHiding();
                        break;

                    case PanelState.ShowingOption:
                        OnOptionMenuShowing();
                        break;

                    case PanelState.Moving:
                        OnMoveStarting();
                        break;

                    case PanelState.Hide:
                        if (PreviousPanelState == PanelState.Show ||
                            PreviousPanelState == PanelState.Focused)
                        {
                            OnPanelHiding();
                        }

                        break;
                }

                PreviousPanelState = PanelState;
            }
        }

        /// <summary>
        /// A method for handling when menu key is pressed
        /// </summary>
        public abstract void MenuKeyPressed();

    }
}
