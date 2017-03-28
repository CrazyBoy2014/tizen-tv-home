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
using System.ComponentModel;
using System.Windows.Input;
using Xamarin.Forms;

namespace TVApps.Controls
{
    public enum IconSize
    {
        Normal = 0,
        Focused,
    };

    /// <summary>
    /// Custom Control for Apps List Item Template
    /// </summary>
    public partial class AppItemCell : ViewCell
    {
        /// <summary>
        /// The command will be excuted if the button is clicked
        /// </summary>
        public ICommand OnClickedCommand { get; set; }

        /// <summary>
        /// The command will be excuted if the button is focused
        /// </summary>
        public ICommand OnFocusedCommand { get; set; }

        /// <summary>
        /// The property for pinned state
        /// </summary>
        public static readonly BindableProperty IsPinnedProperty = BindableProperty.Create("IsPinned", typeof(bool), typeof(AppItemCell), default(bool));
        public bool IsPinned
        {
            get { return (bool)GetValue(IsPinnedProperty); }
            set { SetValue(IsPinnedProperty, value); }
        }

        /// <summary>
        /// The property for checked state
        /// </summary>
        public static readonly BindableProperty IsCheckedProperty = BindableProperty.Create("IsChecked", typeof(bool), typeof(AppItemCell), default(bool));
        public bool IsChecked
        {
            get { return (bool)GetValue(IsCheckedProperty); }
            set { SetValue(IsCheckedProperty, value); }
        }

        /// <summary>
        /// The property for show state of option menu
        /// </summary>
        public static readonly BindableProperty IsShowOptionsProperty = BindableProperty.Create("IsShowOptions", typeof(bool), typeof(AppItemCell), default(bool));
        public bool IsShowOptions
        {
            get { return (bool)GetValue(IsShowOptionsProperty); }
            set { SetValue(IsShowOptionsProperty, value); }
        }

        /// <summary>
        /// The property for dim state
        /// </summary>
        public static readonly BindableProperty IsDimProperty = BindableProperty.Create("IsDim", typeof(bool), typeof(AppItemCell), default(bool));
        public bool IsDim
        {
            get { return (bool)GetValue(IsDimProperty); }
            set { SetValue(IsDimProperty, value); }
        }

        /// <summary>
        /// The property for focused state
        /// </summary>
        public static readonly BindableProperty IsFocusedProperty = BindableProperty.Create("IsFocused", typeof(bool), typeof(AppItemCell), default(bool), BindingMode.TwoWay);
        public bool IsFocused
        {
            get { return (bool)GetValue(IsFocusedProperty); }
            set { SetValue(IsFocusedProperty, value); }
        }

        /// <summary>
        /// Constructor
        /// </summary>
        public AppItemCell()
        {
            InitializeComponent();
            OptionMenuPinToggleButton.Text = IsPinned ? "UNPIN" : "PIN";
            PropertyChanged += AppItemCellPropertyChanged;
            ButtonTitle.PropertyChanged += ButtonTitlePropertyChanged;
        }

        /// <summary>
        /// Handles AppItemCell Property Changed event
        /// Runs animation according to property change of AppItemCell
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when property of AppItemCell is changed</param>
        private void AppItemCellPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName.CompareTo("IsPinned") == 0)
            {
                PinnedIcon.FadeTo((IsPinned) ? 0.99 : 0.0, 300);
                OptionMenuPinToggleButton.Text = (IsPinned) ? "UNPIN" : "PIN";

                return;
            }
            else if (e.PropertyName.CompareTo("IsChecked") == 0)
            {
                // TODO : Change Animation (Add Pin Contents Item : Unselected)
                if (IsFocused)
                {
                    View.AbortAnimation("CheckedAnimation");
                    View.Animate("CheckedAnimation", (v) =>
                    {
                        var scale = 1.32 - (0.22) * v;
                        var translationY = 64.93 - (25.51) * v;
                        ButtonImage.Scale = scale;
                        TextArea.TranslationY = translationY;
                    },
                    length: 150,
                    finished: (a, b) =>
                    {
                        ButtonImage.ScaleTo(1.32, 150);
                        TextArea.TranslateTo(0.0, 64.93, 150);
                        CheckImage.FadeTo((IsChecked) ? 0.99 : 0.0, 150);
                        DimImage.FadeTo((IsChecked) ? 0.99 : 0.0, 150);
                        DimImage.TranslateTo(0.0, (IsChecked) ? 4.64 : 0.0, 150);
                        DimImage.ScaleTo((IsChecked) ? 1.32 : 0.0, 300);
                    });
                }
                else
                {
                    CheckImage.FadeTo((IsChecked) ? 0.99 : 0.0, 300);
                    DimImage.FadeTo((IsChecked) ? 0.99 : 0.0, 300);
                    DimImage.TranslateTo(0.0, (IsChecked) ? 4.64 : 0.0, 300);
                    DimImage.ScaleTo((IsChecked) ? 1.32 : 0.0, 300);
                }

                return;
            }
            else if (e.PropertyName.CompareTo("IsShowOptions") == 0)
            {
                ChangeIconSize(IconSize.Normal);
                ShowOptionMenu(IsShowOptions);
            }
            else if (e.PropertyName.CompareTo("IsDim") == 0)
            {
                ItemDim.FadeTo((IsDim) ? 0.5 : 0.0, 100);
            }
        }

        /// <summary>
        /// Changes positon and scale of ButtomImage and TextArea
        /// </summary>
        /// <param name="size">Icon Size for changing</param>
        public void ChangeIconSize(IconSize size)
        {
            ButtonImage.ScaleTo((size == IconSize.Normal) ? 1.0 : 1.32, 50);
            ButtonImage.TranslateTo(0.0, (size == IconSize.Normal) ? 0.0 : 4.64, 100);
            TextArea.TranslateTo(0.0, (size == IconSize.Normal) ? 0.0 : 64.93, 50);
        }

        /// <summary>
        /// Shows option menu
        /// </summary>
        /// <param name="isShow">A flag indicates whether the option menu should be showed or not</param>
        public void ShowOptionMenu(bool isShow)
        {
            ButtonImage.TranslateTo(0, (isShow) ? -208.7 : 0, 100);
            TextArea.TranslateTo(0, (isShow) ? -208.7 : 0, 100);
            TextArea.FadeTo((isShow) ? 0.0 : 0.99, 100);
            OptionMenuArea.TranslateTo(0, (isShow) ? -333.91 : 0, 100);
        }

        /// <summary>
        /// Handles button title Property Changed event
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when property of ButtonTitle is changed</param>
        private void ButtonTitlePropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "Width")
            {
                TextArea.ForceLayout();
            }
        }

        /// <summary>
        /// Handles Button Clicked event
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when button is clicked</param>
        private void OnClicked(object sender, EventArgs e)
        {
            OnClickedCommand?.Execute("");
        }

        /// <summary>
        /// Handles Button Focused event
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when button is focused</param>
        private void OnFocused(object sender, EventArgs e)
        {
            IsFocused = true;
            OnPropertyChanged("IsFocused");

            OnFocusedCommand?.Execute("");

            if (!IsShowOptions)
            {
                ChangeIconSize(IconSize.Focused);
            }

            if (IsChecked)
            {
                DimImage.ScaleTo(1.32, 300);
                DimImage.TranslateTo(0.0, 4.64, 300);
                CheckImage.TranslateTo(0.0, 4.64, 300);
            }
        }

        /// <summary>
        /// Handles Button Unfocused event
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occured when button is unfocused</param>
        private void OnUnFocused(object sender, EventArgs e)
        {
            IsFocused = false;
            OnPropertyChanged("IsFocused");

            if (!IsShowOptions)
            {
                ChangeIconSize(IconSize.Normal);
            }

            if (IsChecked)
            {
                DimImage.ScaleTo(1.0, 300);
                DimImage.TranslateTo(0.0, 0.0, 300);
                CheckImage.TranslateTo(0.0, 0.0, 300);
            }
        }
    }
}
