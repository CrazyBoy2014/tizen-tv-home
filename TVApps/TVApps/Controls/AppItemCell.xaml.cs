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

using LibTVRefCommonPortable.DataModels;
using LibTVRefCommonPortable.Utils;
using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Input;
using Xamarin.Forms;

namespace TVApps.Controls
{
    /// <summary>
    /// hahaha
    /// </summary>
    public partial class AppItemCell : ViewCell
    {        
        public ICommand OnClickedCommand { get; set; }

        public ICommand OnFocusedCommand { get; set; }

        public static readonly BindableProperty IsPinnedProperty = BindableProperty.Create("IsPinned", typeof(bool), typeof(AppItemCell), default(bool));
        public bool IsPinned
        {
            get { return (bool)GetValue(IsPinnedProperty); }
            set { SetValue(IsPinnedProperty, value); }
        }

        public static readonly BindableProperty IsCheckedProperty = BindableProperty.Create("IsChecked", typeof(bool), typeof(AppItemCell), default(bool));
        public bool IsChecked
        {
            get { return (bool)GetValue(IsCheckedProperty); }
            set { SetValue(IsCheckedProperty, value); }
        }

        public static readonly BindableProperty IsShowOptionsProperty = BindableProperty.Create("IsShowOptions", typeof(bool), typeof(AppItemCell), default(bool));
        public bool IsShowOptions
        {
            get { return (bool)GetValue(IsShowOptionsProperty); }
            set { SetValue(IsShowOptionsProperty, value); }
        }

        public static readonly BindableProperty IsDimProperty = BindableProperty.Create("IsDim", typeof(bool), typeof(AppItemCell), default(bool));
        public bool IsDim
        {
            get { return (bool)GetValue(IsDimProperty); }
            set { SetValue(IsDimProperty, value); }
        }

        public static readonly BindableProperty IsFocusedProperty = BindableProperty.Create("IsFocused", typeof(bool), typeof(AppItemCell), default(bool), BindingMode.TwoWay);
        public bool IsFocused
        {
            get { return (bool)GetValue(IsFocusedProperty); }
            set { SetValue(IsFocusedProperty, value); }
        }

        public AppItemCell()
        {
            InitializeComponent();
            PropertyChanged += AppItemCell_PropertyChanged;
            ButtonTitle.PropertyChanged += ButtonTitle_PropertyChanged;
        }

        private void AppItemCell_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName.CompareTo("IsPinned") == 0)
            {
                if (IsPinned)
                {
                    PinnedIcon.FadeTo(0.99, 300);
                }
                else
                {
                    PinnedIcon.FadeTo(0.0, 300);
                }

                return;
            }
            else if (e.PropertyName.CompareTo("IsChecked") == 0)
            {
                if (IsChecked)
                {
                    CheckImage.FadeTo(0.99, 300);
                    DimImage.FadeTo(0.99, 300);
                    DimImage.TranslateTo(0.0, 2.0, 300);
                    DimImage.ScaleTo(1.32, 300);
                }
                else
                {
                    // TODO : Change Animation (Add Pin Contents Item : Unselected)
                    CheckImage.FadeTo(0.0, 300);
                    DimImage.FadeTo(0.0, 300);
                    DimImage.TranslateTo(0.0, 0.0, 300);
                    DimImage.ScaleTo(0.0, 300);
                }

                return;
            }
            else if (e.PropertyName.CompareTo("IsShowOptions") == 0)
            {
                ChangeDefaultIconSize();

                if (IsShowOptions)
                {
                    ButtonImage.TranslateTo(0, -90, 100);
                    TextArea.TranslateTo(0, -90, 100);
                    TextArea.FadeTo(0.0, 100);
                    OptionMenuArea.TranslateTo(0, -144, 100);
                }
                else
                {
                    ButtonImage.TranslateTo(0, 0, 100);
                    TextArea.TranslateTo(0, 0, 100);
                    TextArea.FadeTo(0.99, 100);
                    OptionMenuArea.TranslateTo(0, 0, 100);
                }
            }
            else if (e.PropertyName.CompareTo("IsDim") == 0)
            {
                if (IsDim)
                {
                    ItemDim.FadeTo(0.5, 100);
                }
                else
                {
                    ItemDim.FadeTo(0.0, 100);
                }
            }
        }

        public void ChangeDefaultIconSize()
        {
            ButtonImage.ScaleTo(1.0, 50);
            ButtonImage.TranslateTo(0.0, 0.0, 100);
            TextArea.TranslateTo(0.0, 0.0, 50);
        }

        public void ShowOptionMenu()
        {
            ChangeDefaultIconSize();

            ButtonImage.TranslateTo(0, -90, 100);
            TextArea.TranslateTo(0, -90, 100);
            TextArea.FadeTo(0.0, 100);
            OptionMenuArea.TranslateTo(0, -144, 100);
        }

        public void HideOptionMenu()
        {
            ChangeDefaultIconSize();

            ButtonImage.TranslateTo(0, 0, 100);
            TextArea.TranslateTo(0, 0, 100);
            TextArea.FadeTo(0.99, 100);
            OptionMenuArea.TranslateTo(0, 0, 100);
        }

        private void ButtonTitle_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "Width")
            {
                TextArea.ForceLayout();
            }
        }

        private void OnClicked(object sender, EventArgs e)
        {
            OnClickedCommand?.Execute("");
        }

        private void OnFocused(object sender, EventArgs e)
        {
            IsFocused = true;
            OnPropertyChanged("IsFocused");

            OnFocusedCommand?.Execute("");
            ButtonImage.ScaleTo(1.32, 300);
            ButtonImage.TranslateTo(0.0, 2.0, 300);
            TextArea.TranslateTo(0.0, 26.0, 300);

            if (IsChecked)
            {
                DimImage.ScaleTo(1.32, 300);
                DimImage.TranslateTo(0.0, 2.0, 300);
                CheckImage.TranslateTo(0.0, 2.0, 300);
            }
        }

        private void OnUnFocused(object sender, EventArgs e)
        {
            IsFocused = false;
            OnPropertyChanged("IsFocused");

            ButtonImage.ScaleTo(1.0, 300);
            ButtonImage.TranslateTo(0.0, 0.0, 300);
            TextArea.TranslateTo(0.0, 0.0, 300);

            if (IsChecked)
            {
                DimImage.ScaleTo(1.0, 300);
                DimImage.TranslateTo(0.0, 0.0, 300);
                CheckImage.TranslateTo(0.0, 0.0, 300);
            }
        }
    }
}
