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

namespace TVHome.Views
{
    /// <summary>
    /// The Panel is a view for MainPanel and SubPanel of TV Home
    /// </summary>
    public abstract class Panel : ContentView
    {
        /// <summary>
        /// Identifies the OnFocusedCommand bindable property
        /// </summary>
        public static readonly BindableProperty OnFocusedCommandProperty = BindableProperty.Create("OnFocusedCommand", typeof(ICommand), typeof(MainPanel));

        /// <summary>
        /// A command is executed when panel is focused
        /// </summary>
        public ICommand OnFocusedCommand
        {
            get { return (ICommand)GetValue(OnFocusedCommandProperty); }
            set { SetValue(OnFocusedCommandProperty, value); }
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

        /// <summary>
        /// Identifies the ItemTemplate bindable property
        /// </summary>
        public static readonly BindableProperty ItemTemplateProperty = BindableProperty.Create("ItemTemplate", typeof(DataTemplate), typeof(SubPanel));

        /// <summary>
        /// Gets or set DataTemplate to display item
        /// </summary>
        public DataTemplate ItemTemplate
        {
            get { return (DataTemplate)GetValue(ItemTemplateProperty); }
            set { SetValue(ItemTemplateProperty, value); }
        }

        /// <summary>
        /// A flag indicates whether the panel is focused or not
        /// </summary>
        public bool isFocused;

        /// <summary>
        /// A flag indicates whether the panel is move mode or not
        /// </summary>
        public bool isMoveMode;

        /// <summary>
        /// A flag indicates wheter the ContextPopup Menu is shown or not
        /// </summary>
        public bool isShowOptions;

        /// <summary>
        /// A method for handling panel focused event
        /// </summary>
        public abstract void FocusPanel();

        /// <summary>
        /// A method for handling to hide panel
        /// </summary>
        public abstract void HidePanel();

        /// <summary>
        ///  A method for handling to hide panel without animation
        /// </summary>
        public abstract void ForceHidePanel();

        /// <summary>
        /// A method for handling to show panel
        /// </summary>
        public abstract void ShowPanel();

        public delegate void ItemClickEventHandler();

        /// <summary>
        /// A EventHandler for handling Item is clicked
        /// </summary>
        public ItemClickEventHandler OnItemClickEventHandler;

        /// <summary>
        /// A method for handling when menu key is pressed
        /// </summary>
        public abstract void MenuKeyPressed();
    }
}
