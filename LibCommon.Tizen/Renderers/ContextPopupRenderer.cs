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
using LibTVRefCommonPortable.Controls.ContextPopup;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Xamarin.Forms.Platform.Tizen;
using EContextPopup = ElmSharp.ContextPopup;
using EContextPopupDirection = ElmSharp.ContextPopupDirection;
using EContextPopupItem = ElmSharp.ContextPopupItem;
using EIcon = ElmSharp.Icon;
using XForms = Xamarin.Forms;
using XFPlatformTizen = Xamarin.Forms.Platform.Tizen;

[assembly: XForms.Dependency(typeof(LibTVRefCommonTizen.Renderers.ContextPopupRenderer))]
namespace LibTVRefCommonTizen.Renderers
{
    public class ContextPopupRenderer : IContextPopup, INotifyPropertyChanged, IDisposable
    {
        EContextPopup _popup;
        IDictionary<ContextPopupItem, EContextPopupItem> _items;
        bool _isAutoHidingEnabled = true;

        ContextPopupDirectionPriorities _priorities =
            new ContextPopupDirectionPriorities(ContextPopupDirection.Up, ContextPopupDirection.Left, ContextPopupDirection.Right, ContextPopupDirection.Down);

        ContextPopupItem _selectedItem = null;

        bool _isDisposed;

        public ContextPopupRenderer()
        {
            _popup = new EContextPopup((FormsApplication.Current as FormsApplication).MainWindow);

            _popup.BackButtonPressed += (s, e) =>
            {
                _popup.Dismiss();
            };

            _popup.Dismissed += (s, e) =>
            {
                Dismissed?.Invoke(this, EventArgs.Empty);
            };

            _items = new Dictionary<ContextPopupItem, EContextPopupItem>();
        }

        ~ContextPopupRenderer()
        {
            Dispose(false);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public event EventHandler ItemSelected;

        public event EventHandler Dismissed;

        public bool IsAutoHidingEnabled
        {
            get
            {
                return _isAutoHidingEnabled;
            }

            set
            {
                _isAutoHidingEnabled = value;
                UpdateIsAutoHidingEnabled();
                OnPropertyChanged();
            }
        }

        public ContextPopupDirectionPriorities DirectionPriorities
        {
            get
            {
                return _priorities;
            }

            set
            {
                _priorities = value;
                UpdateDirectionPriorities();
                OnPropertyChanged();
            }
        }

        public ContextPopupItem SelectedItem
        {
            get
            {
                return _selectedItem;
            }

            set
            {
                _selectedItem = value;
                OnPropertyChanged();
            }
        }

        public void Dismiss()
        {
            _popup.Dismiss();
        }

        public void AddItems(IEnumerable<ContextPopupItem> items)
        {
            foreach (var item in items)
            {
                item.PropertyChanged += ContextPopupItemPropertyChanged;
                AddItem(item);
            }
        }

        public void RemoveItems(IEnumerable<ContextPopupItem> items)
        {
            foreach (var item in items)
            {
                item.PropertyChanged -= ContextPopupItemPropertyChanged;
                if (_items.ContainsKey(item))
                {
                    var nativeItem = _items[item];
                    nativeItem.Delete();
                    _items.Remove(item);
                }
            }
        }

        public void ClearItems()
        {
            foreach (var item in _items.Keys)
                item.PropertyChanged -= ContextPopupItemPropertyChanged;

            _items.Clear();
            _popup.Clear();
        }

        public void Show(XForms.View anchor, int xAnchorOffset, int yAnchorOffset)
        {
            var geometry = XFPlatformTizen.Platform.GetRenderer(anchor).NativeView.Geometry;
            _popup.Move(geometry.X + xAnchorOffset, geometry.Y + yAnchorOffset);
            _popup.Show();
        }

        public bool TryGetContextPopupDirection(out ContextPopupDirection direction)
        {
            var nativeDirection = _popup.Direction;
            if (nativeDirection != EContextPopupDirection.Unknown)
            {
                direction = (ContextPopupDirection)nativeDirection;
                return true;
            }
            else
            {
                direction = default(ContextPopupDirection);
                return false;
            }
        }

        public void UpdateContextPopupItemLabel(ContextPopupItem item)
        {
            EContextPopupItem nativeItem = _items[item];
            nativeItem.SetPartText("default", item.Label);
        }

        public void UpdateContextPopupItemIcon(ContextPopupItem item)
        {
            if (string.IsNullOrEmpty(item.Icon))
                _items[item]?.SetPartContent("icon", null);
            else
                AppendOrModifyItemWithIcon(item);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool isDisposing)
        {
            if (_isDisposed)
                return;

            if (isDisposing)
            {
                if (_popup != null)
                {
                    _popup.Unrealize();
                    _popup = null;
                }
            }

            _isDisposed = true;
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        void ContextPopupItemPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            var item = sender as ContextPopupItem;

            if (e.PropertyName == nameof(ContextPopupItem.Label))
            {
                // If the native item already has a label
                UpdateContextPopupItemLabel(item);
            }
            else if (e.PropertyName == nameof(ContextPopupItem.Icon))
            {
                // If the native item already has an icon
                UpdateContextPopupItemIcon(item);
            }
        }

        void UpdateDirectionPriorities()
        {
            _popup.SetDirectionPriorty(
                (EContextPopupDirection)_priorities.First,
                (EContextPopupDirection)_priorities.Second,
                (EContextPopupDirection)_priorities.Third,
                (EContextPopupDirection)_priorities.Fourth);
        }

        void UpdateIsAutoHidingEnabled()
        {
            _popup.AutoHide = IsAutoHidingEnabled;
        }

        void AddItem(ContextPopupItem item)
        {
            if (_items.ContainsKey(item))
                return;

            EContextPopupItem nativeItem;
            if (string.IsNullOrEmpty(item.Icon))
            {
                nativeItem = _popup.Append(item.Label);
            }
            else
            {
                nativeItem = AppendOrModifyItemWithIcon(item);
            }

            _items.Add(item, nativeItem);

            nativeItem.Selected += (s, e) =>
            {
                SelectedItem = item; // This will invoke SelectedIndexChanged if the index has changed
                ItemSelected?.Invoke(this, EventArgs.Empty);
            };
        }

        EContextPopupItem AppendOrModifyItemWithIcon(ContextPopupItem item)
        {
            EContextPopupItem nativeItem = null;
            EIcon icon = new EIcon(_popup);
            icon.StandardIconName = item.Icon;
            if (!string.IsNullOrEmpty(icon.StandardIconName))
            {
                if (!_items.ContainsKey(item))
                    nativeItem = _popup.Append(item.Label, icon);
                else
                    _items[item].SetPartContent("icon", icon);
            }
            else
            {
                //Not a standard icon
                XFPlatformTizen.Native.Image iconImage = new XFPlatformTizen.Native.Image(_popup);
                var task = iconImage.LoadFromImageSourceAsync(item.Icon);
                if (!_items.ContainsKey(item))
                    nativeItem = _popup.Append(item.Label, iconImage);
                else
                    _items[item].SetPartContent("icon", iconImage);
            }

            return nativeItem;
        }
    }
}
