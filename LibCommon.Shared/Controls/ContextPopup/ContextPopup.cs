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
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using Xamarin.Forms;

namespace LibTVRefCommonPortable.Controls.ContextPopup
{
    public class ContextPopup : BindableObject
    {
        IContextPopup _contextPopup;

        ObservableCollection<ContextPopupItem> _items;

        static ContextPopupDirectionPriorities _priorities =
            new ContextPopupDirectionPriorities(ContextPopupDirection.Up, ContextPopupDirection.Left, ContextPopupDirection.Right, ContextPopupDirection.Down);

        /// <summary>
        /// BindableProperty. Identifies the IsAutoHidingEnabled bindable property.
        /// </summary>
        public static readonly BindableProperty IsAutoHidingEnabledProperty = BindableProperty.Create(nameof(IsAutoHidingEnabled), typeof(bool), typeof(ContextPopup), defaultValue: true);

        /// <summary>
        /// BindableProperty. Identifies the DirectionPriorities bindable property.
        /// </summary>
        public static readonly BindableProperty DirectionPrioritiesProperty = BindableProperty.Create(nameof(DirectionPriorities), typeof(ContextPopupDirectionPriorities),
            typeof(ContextPopup), defaultValue: _priorities);

        /// <summary>
        /// BindableProperty. Identifies the SelectedIndex bindable property.
        /// </summary>
        public static readonly BindableProperty SelectedIndexProperty = BindableProperty.Create(nameof(SelectedIndex), typeof(int), typeof(ContextPopup), defaultValue: -1,
            propertyChanged: OnSelectedIndexChanged, coerceValue: CoerceSelectedIndex);

        /// <summary>
        /// BindableProperty. Identifies the SelectedItem bindable property.
        /// </summary>
        public static readonly BindableProperty SelectedItemProperty = BindableProperty.Create(nameof(SelectedItem), typeof(object), typeof(ContextPopup), null,
            propertyChanged: OnSelectedItemChanged);

        /// <summary>
        /// The constructor, which creates a new ContextPopup instance.
        /// </summary>
        public ContextPopup()
        {
            _contextPopup = DependencyService.Get<IContextPopup>(DependencyFetchTarget.NewInstance);

            _contextPopup.Dismissed += (s, e) => Dismissed?.Invoke(this, EventArgs.Empty);
            _contextPopup.ItemSelected += (s, e) => ItemSelected?.Invoke(this, EventArgs.Empty);

            _items = new ObservableCollection<ContextPopupItem>();
            _items.CollectionChanged += ItemsCollectionChanged;

            SetBinding(IsAutoHidingEnabledProperty, new Binding(nameof(IsAutoHidingEnabled), mode: BindingMode.TwoWay, source: _contextPopup));
            SetBinding(DirectionPrioritiesProperty, new Binding(nameof(DirectionPriorities), mode: BindingMode.TwoWay, source: _contextPopup));
            SetBinding(SelectedItemProperty, new Binding(nameof(SelectedItem), mode: BindingMode.TwoWay, source: _contextPopup));
        }

        /// <summary>
        /// Occurs when the ContextPopup is dismissed.
        /// </summary>
        public event EventHandler Dismissed;

        /// <summary>
        /// Occurs when the index of the selected ContextPopupItem changes.
        /// </summary>
        public event EventHandler SelectedIndexChanged;

        /// <summary>
        /// Occurs when a ContextPopupItem is selected.
        /// </summary>
        public event EventHandler ItemSelected;

        /// <summary>
        /// Gets or sets whether ContextPopup should be hidden automatically or not when parent of ContextPopup is resized.
        /// </summary>
        /// <remarks>
        /// Setting IsAutoHidingEnabled to false will not be dismissed automatically whenever such as mouse clicked its background area, language i s changed, and its parent geometry is updated(changed).
        /// </remarks>
        public bool IsAutoHidingEnabled
        {
            get { return (bool)GetValue(IsAutoHidingEnabledProperty); }
            set { SetValue(IsAutoHidingEnabledProperty, value); }
        }

        /// <summary>
        /// Gets or sets the direction priorities for the ContextPopup.<br>
        /// The position of the ContextPopup depends on the available space.
        /// Therefore, DirectionPriorities are used to specify desired first, second, third, and fourth priorities for positioning the ContextPopup.
        /// </summary>
        public ContextPopupDirectionPriorities DirectionPriorities
        {
            get { return (ContextPopupDirectionPriorities)GetValue(DirectionPrioritiesProperty); }
            set { SetValue(DirectionPrioritiesProperty, value); }
        }

        /// <summary>
        /// Gets or sets the index of the selected item of the ContextPopup.
        /// It is -1 when no item is selected.
        /// </summary>
        public int SelectedIndex
        {
            get { return (int)GetValue(SelectedIndexProperty); }
            set { SetValue(SelectedIndexProperty, value); }
        }

        /// <summary>
        /// Gets or sets the selected item of the ContextPopup.
        /// </summary>
        public ContextPopupItem SelectedItem
        {
            get { return (ContextPopupItem)GetValue(SelectedItemProperty); }
            set { SetValue(SelectedItemProperty, value); }
        }

        /// <summary>
        /// Gets the list of items in the ContextPopup.
        /// </summary>
        public IList<ContextPopupItem> Items
        {
            get
            {
                return _items;
            }
        }

        /// <summary>
        /// Shows the ContextPopup. The ContextPopup is positioned at the horizontal and the vertical position of a specific anchor.
        /// </summary>
        /// <param name="anchor">The view to which the popup should be anchored.</param>
        public void Show(View anchor)
        {
            Show(anchor, 0, 0);
        }

        /// <summary>
        /// Shows the ContextPopup. The ContextPopup is positioned at the horizontal and the vertical position of a specific anchor with offsets.
        /// </summary>
        /// <param name="anchor">The view to which the popup should be anchored.</param>
        /// <param name="xOffset">The horizontal offset from the anchor.</param>
        /// <param name="yOffset">The vertical offset from the anchor.</param>
        public void Show(View anchor, int xOffset, int yOffset)
        {
            _contextPopup.Show(anchor, xOffset, yOffset);
        }

        /// <summary>
        /// Shows the ContextPopup. The ContextPopup is positioned at the horizontal and the vertical position of a specific anchor with offsets.
        /// </summary>
        /// <param name="anchor">The view to which the popup should be anchored.</param>
        /// <param name="xOffset">The horizontal offset from the anchor.</param>
        /// <param name="yOffset">The vertical offset from the anchor.</param>
        public void Show(View anchor, double xOffset, double yOffset)
        {
            Show(anchor, (int)xOffset, (int)yOffset);
        }

        /// <summary>
        /// Dismisses the ContextPopup.
        /// </summary>
        public void Dismiss()
        {
            _contextPopup.Dismiss();
        }

        /// <summary>
        /// Gets the direction of the ContextPopup if it is shown.
        /// This method returns false if it is not shown and the output argument is a default value.
        /// </summary>
        /// <param name="direction">The direction of the ContextPopup.</param>
        /// <returns>true if the ContextPopup is shown, false otherwise.</returns>
        public bool TryGetContextPopupDirection(out ContextPopupDirection direction)
        {
            direction = default(ContextPopupDirection);
            return _contextPopup.TryGetContextPopupDirection(out direction);
        }

        void ItemsCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    AddItems(e);
                    break;

                case NotifyCollectionChangedAction.Remove:
                    RemoveItems(e);
                    break;

                default: // Move, replace, reset
                    ResetItems();
                    break;
            }

            SelectedIndex = SelectedIndex.Clamp(-1, Items.Count - 1);
            UpdateSelectedItem();
        }

        void ResetItems()
        {
            _contextPopup.ClearItems();
        }

        void RemoveItems(NotifyCollectionChangedEventArgs e)
        {
            _contextPopup.RemoveItems(e.OldItems.OfType<ContextPopupItem>());
        }

        void AddItems(NotifyCollectionChangedEventArgs e)
        {
            _contextPopup.AddItems(e.NewItems.OfType<ContextPopupItem>());
        }

        static void OnSelectedIndexChanged(BindableObject bindable, object oldValue, object newValue)
        {
            var contextPopup = (ContextPopup)bindable;
            contextPopup.UpdateSelectedItem();
            contextPopup.SelectedIndexChanged?.Invoke(contextPopup, EventArgs.Empty);
        }

        static object CoerceSelectedIndex(BindableObject bindable, object value)
        {
            var contextPopup = (ContextPopup)bindable;
            return contextPopup.Items == null ? -1 : ((int)value).Clamp(-1, contextPopup.Items.Count - 1);
        }

        void UpdateSelectedItem()
        {
            if (SelectedIndex == -1)
            {
                SelectedItem = null;
                return;
            }

            SelectedItem = Items[SelectedIndex];
        }

        static void OnSelectedItemChanged(BindableObject bindable, object oldValue, object newValue)
        {
            if(bindable is ContextPopup _contextPopup && newValue is ContextPopupItem _newValue)
            {
                _contextPopup.UpdateSelectedIndex(_newValue);
            }
        }

        void UpdateSelectedIndex(ContextPopupItem selectedItem)
        {
            SelectedIndex = Items.IndexOf(selectedItem);
        }
    }

    internal static class NumericExtensions
    {
        public static int Clamp(this int self, int min, int max)
        {
            return Math.Min(max, Math.Max(self, min));
        }
    }
}
