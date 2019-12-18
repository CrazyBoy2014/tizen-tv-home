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
using ElmSharp;
using LibTVRefCommonPortable.Controls;
using LibTVRefCommonTizen.Renderers;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using Xamarin.Forms;
using Xamarin.Forms.Platform.Tizen;

[assembly: ExportRenderer(typeof(DropdownList), typeof(DropdownListRenderer))]
namespace LibTVRefCommonTizen.Renderers
{
    public class DropdownListRenderer : ViewRenderer<DropdownList, Hoversel>
    {
        class DropdownItem : BindableObject
        {
            public static readonly BindableProperty TextProperty = BindableProperty.Create("Text", typeof(string), typeof(DropdownItem), default(string));

            public string Text
            {
                get { return (string)GetValue(TextProperty); }
                set { SetValue(TextProperty, value); }
            }

            public HoverselItem HoverselItem { get; set; }
            public object Data { get; set; }
        }

        Dictionary<HoverselItem, DropdownItem> _items = new Dictionary<HoverselItem, DropdownItem>();
        Dictionary<object, DropdownItem> _objectMap = new Dictionary<object, DropdownItem>();
        object _selectedItem = null;

        protected override void OnElementChanged(ElementChangedEventArgs<DropdownList> e)
        {
            if (Control == null)
            {
                var dropdownList = new Hoversel((FormsApplication.Current as FormsApplication).MainWindow);
                SetNativeControl(dropdownList);
                Control.ItemSelected += OnHoverselItemSelected;
                Control.Dismissed += OnDismissed;
                Control.Expanded += OnExpanded;
            }
            if (e.OldElement != null)
            {
                e.OldElement.ExpandChangeRequested -= OnExpandChangeRequested;
                e.OldElement.CollectionChanged -= OnCollectionChanged;
                ClearItems();
            }
            if (e.NewElement != null)
            {
                e.NewElement.ExpandChangeRequested += OnExpandChangeRequested;
                e.NewElement.CollectionChanged += OnCollectionChanged;
                Control.HoverParent = (FormsApplication.Current as FormsApplication).MainWindow;

                AddItems(e.NewElement.ItemsSource);
                UpdateIsExpanded();
                UpdateSelectedItem();
            }
            base.OnElementChanged(e);
        }

        void OnHoverselItemSelected(object sender, HoverselItemEventArgs e)
        {
            Element.SelectedItem = GetItem(e.Item)?.Data;
        }

        void OnExpanded(object sender, EventArgs e)
        {
            Element?.SetValue(DropdownList.IsExpandedPropertyKey, true);
        }

        void OnDismissed(object sender, EventArgs e)
        {
            Element?.SetValue(DropdownList.IsExpandedPropertyKey, false);
        }

        protected override void OnElementPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == DropdownList.IsExpandedProperty.PropertyName)
            {
                UpdateIsExpanded();
            }
            else if (e.PropertyName == DropdownList.DisplayMemberPathProperty.PropertyName)
            {
                UpdateDisplayMemberPath();
            }
            else if (e.PropertyName == DropdownList.SelectedItemProperty.PropertyName)
            {
                UpdateSelectedItem();
            }
            else if (e.PropertyName == DropdownList.ItemsSourceProperty.PropertyName)
            {
                UpdateItemSource();
            }
            base.OnElementPropertyChanged(sender, e);
        }

        void UpdateItemSource()
        {
            ClearItems();
            AddItems(Element.ItemsSource);
        }

        void UpdateIsExpanded()
        {
            if (Element.IsExpanded)
            {
                Control.HoverBegin();
            }
            else
            {
                Control.HoverEnd();
            }
        }

        void UpdateSelectedItem()
        {
            _selectedItem = Element.SelectedItem;
            DropdownItem item = GetItem(Element.SelectedItem);
            if (item == null)
            {
                Element.SelectedItem = null;
                Control.Text = string.Empty;
            }
            else
            {
                Control.Text = item.Text;
            }
        }

        void OnExpandChangeRequested(object sender, DropdownList.ExpandRequestArgs e)
        {
            if (e.IsExpand)
            {
                Control.HoverBegin();
            }
            else
            {
                Control.HoverEnd();
            }
        }

        void OnCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems != null)
            {
                AddItems(e.NewItems);
            }
            if (e.OldItems != null)
            {
                RemoveItems(e.OldItems);
            }
            if (e.Action == NotifyCollectionChangedAction.Reset)
            {
                ClearItems();
            }
        }

        void AddItems(IEnumerable items)
        {
            foreach (object item in items)
            {
                DropdownItem dropdownItem = new DropdownItem()
                {
                    Data = item,
                };
                if (!string.IsNullOrEmpty(Element.DisplayMemberPath))
                {
                    dropdownItem.SetBinding(DropdownItem.TextProperty, new Binding(Element.DisplayMemberPath));
                }
                else
                {
                    dropdownItem.Text = item.ToString();
                }
                dropdownItem.BindingContext = item;
                dropdownItem.HoverselItem = Control.AddItem(dropdownItem.Text);
                dropdownItem.PropertyChanged += OnDropdownItemTextChanged;
                _items[dropdownItem.HoverselItem] = dropdownItem;
                _objectMap[item] = dropdownItem;
            }
        }

        void OnDropdownItemTextChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == DropdownItem.TextProperty.PropertyName)
            {
                DropdownItem item = (DropdownItem)sender;
                item.HoverselItem?.SetPartText("default", item.Text);
                if (_selectedItem == item.Data)
                {
                    Control.Text = item.Text;
                }
            }
        }

        void UpdateDisplayMemberPath()
        {
            foreach (var item in _items.Values)
            {
                if (!string.IsNullOrEmpty(Element.DisplayMemberPath))
                {
                    item.SetBinding(DropdownItem.TextProperty, new Binding(Element.DisplayMemberPath));
                }
                else
                {
                    item.Text = item.Data.ToString();
                }
            }
            UpdateSelectedItem();
        }

        void RemoveItems(IEnumerable items)
        {
            foreach (object item in items)
            {
                var dropdownItem = GetItem(item);
                if (Element.SelectedItem == dropdownItem.Data)
                {
                    Element.SelectedItem = null;
                }
                dropdownItem.PropertyChanged -= OnDropdownItemTextChanged;
                _items.Remove(dropdownItem.HoverselItem);
                _objectMap.Remove(item);
                dropdownItem.HoverselItem.Delete();
            }
        }

        void ClearItems()
        {
            Control.Clear();
            _items.Clear();
            _objectMap.Clear();

            Element.SelectedItem = null;
        }

        DropdownItem GetItem(object obj)
        {
            if (obj == null)
                return null;
            DropdownItem item = null;
            _objectMap.TryGetValue(obj, out item);
            return item;
        }

        DropdownItem GetItem(HoverselItem selItem)
        {
            if (selItem == null)
                return null;
            DropdownItem item = null;
            _items.TryGetValue(selItem, out item);
            return item;
        }
    }
}
