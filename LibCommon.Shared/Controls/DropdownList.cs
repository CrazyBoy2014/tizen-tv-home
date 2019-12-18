/*
 * Copyright (c) 2018 Samsung Electronics Co., Ltd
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
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using Xamarin.Forms;

namespace LibTVRefCommonPortable.Controls
{
    public class DropdownList : View
    {
        /// <summary>
        /// BindableProperty. Identifies the SelectedItem bindable property.
        /// </summary>
        public static readonly BindableProperty SelectedItemProperty = BindableProperty.Create("SelectedItem", typeof(object), typeof(DropdownList), default(object), BindingMode.TwoWay, propertyChanged: OnSelectedItemChanged);

        [Obsolete("IsHorizontalProperty is obsolete as of version 2.3.5-r256. The orientation is always vertical.")]
        public static readonly BindableProperty IsHorizontalProperty = BindableProperty.Create("IsHorizontal", typeof(bool), typeof(DropdownList), default(bool));

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static readonly BindablePropertyKey IsExpandedPropertyKey = BindableProperty.CreateReadOnly("IsExpanded", typeof(bool), typeof(DropdownList), default(bool), propertyChanged: OnIsExpandedPropertyChanged);

        /// <summary>
        /// BindableProperty. Identifies the IsExpanded bindable property.
        /// </summary>
        public static readonly BindableProperty IsExpandedProperty = IsExpandedPropertyKey.BindableProperty;

        /// <summary>
        /// BindableProperty. Identifies the ItemsSource bindable property.
        /// </summary>
        public static readonly BindableProperty ItemsSourceProperty = BindableProperty.Create("ItemsSource", typeof(IEnumerable), typeof(DropdownList), default(IEnumerable), propertyChanged: OnItemsSourceChanged);

        /// <summary>
        /// BindableProperty. Identifies the DisplayMemberPath bindable property.
        /// </summary>
        public static readonly BindableProperty DisplayMemberPathProperty = BindableProperty.Create("DisplayMemberPath", typeof(string), typeof(DropdownList), default(string));

        /// <summary>
        /// Occurs when an item in the DropdownList is selected.
        /// SelectedItemChangedEventArgs will also have the selected item.
        /// </summary>
        public event EventHandler<SelectedItemChangedEventArgs> ItemSelected;

        /// <summary>
        /// Occurs when the DropdownList is expanded.
        /// </summary>
        public event EventHandler Expanded;

        /// <summary>
        /// Occurs when the DropdownList is collapsed.
        /// </summary>
        public event EventHandler Collapsed;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public event EventHandler<ExpandRequestArgs> ExpandChangeRequested;

        /// <summary>
        /// Raised when one or more items of ItemsSource is changed.
        /// </summary>
        public event NotifyCollectionChangedEventHandler CollectionChanged;

        /// <summary>
        /// Gets or sets the currently selected item from the DropdownList.ItemsSource.
        /// </summary>
        public object SelectedItem
        {
            get { return (object)GetValue(SelectedItemProperty); }
            set { SetValue(SelectedItemProperty, value); }
        }

        [Obsolete("IsHorizontal is obsolete as of version 2.3.5-r256. The orientation is always vertical.")]
        public bool IsHorizontal
        {
            get { return (bool)GetValue(IsHorizontalProperty); }
            set { SetValue(IsHorizontalProperty, value); }
        }

        /// <summary>
        /// Gets the flag of whether the dropdownlist is expanded.
        /// </summary>
        public bool IsExpanded
        {
            get { return (bool)GetValue(IsExpandedProperty); }
        }

        /// <summary>
        /// Gets or sets the source of items to template and display.
        /// </summary>
        public IEnumerable ItemsSource
        {
            get { return (IEnumerable)GetValue(ItemsSourceProperty); }
            set { SetValue(ItemsSourceProperty, value); }
        }

        /// <summary>
        /// Gets or sets a member path to a value on the ItemsSource.
        /// </summary>
        public string DisplayMemberPath
        {
            get { return (string)GetValue(DisplayMemberPathProperty); }
            set { SetValue(DisplayMemberPathProperty, value); }
        }

        /// <summary>
        /// Expands the DropdownList popup from code.
        /// </summary>
        public void Expand()
        {
            if (!IsExpanded)
            {
                var arg = new ExpandRequestArgs { IsExpand = true };
                ExpandChangeRequested?.Invoke(this, arg);
            }
        }

        /// <summary>
        /// Collapses the DropdownList popup from code.
        /// </summary>
        public void Collapse()
        {
            if (IsExpanded)
            {
                var arg = new ExpandRequestArgs();
                ExpandChangeRequested?.Invoke(this, arg);
            }
        }

        static void OnItemsSourceChanged(BindableObject bindable, object oldValue, object newValue)
        {
            (bindable as DropdownList).OnItemsSourceChanged(oldValue as INotifyCollectionChanged, newValue as INotifyCollectionChanged);
        }

        void OnItemsSourceChanged(INotifyCollectionChanged oldValue, INotifyCollectionChanged newValue)
        {
            if (oldValue != null)
            {
                oldValue.CollectionChanged -= OnNotifyCollectionChanged;
            }
            if (newValue != null)
            {
                newValue.CollectionChanged += OnNotifyCollectionChanged;
            }
        }

        void OnNotifyCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            CollectionChanged?.Invoke(this, e);
        }

        static void OnSelectedItemChanged(BindableObject bindable, object oldValue, object newValue)
        {
            var dropdownList = (DropdownList)bindable;
            dropdownList.ItemSelected?.Invoke(bindable, new SelectedItemChangedEventArgs(newValue));
        }

        static void OnIsExpandedPropertyChanged(BindableObject bindable, object oldvalue, object newvalue)
        {
            var element = bindable as DropdownList;
            if (element != null)
            {
                var isExpanded = (bool)newvalue;
                if (isExpanded)
                {
                    element.Expanded?.Invoke(element, EventArgs.Empty);
                }
                else
                {
                    element.Collapsed?.Invoke(element, EventArgs.Empty);
                }
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public class ExpandRequestArgs : EventArgs
        {
            public bool IsExpand { get; set; }
        }
    }
}
