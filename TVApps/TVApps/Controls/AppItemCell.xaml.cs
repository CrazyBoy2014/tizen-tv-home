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
using Xamarin.Forms;
using Xamarin.Forms.PlatformConfiguration.TizenSpecific;
using Tizen.Xamarin.Forms.Extension;

namespace TVApps.Controls
{
    using Tizen = Xamarin.Forms.PlatformConfiguration.Tizen;
    /// <summary>
    /// A enumeration for AppItemCell icon size
    /// </summary>
    public enum IconSize
    {
        Normal = 0,
        Focused,
    };

    /// <summary>
    /// A custom control for AppListView item template
    /// </summary>
    public partial class AppItemCell : ViewCell
    {
        /// <summary>
        /// A command will be executed if the button is clicked
        /// </summary>
        public ICommand OnClickedCommand { get; set; }

        /// <summary>
        /// A command will be executed if the button is focused
        /// </summary>
        public ICommand OnFocusedCommand { get; set; }

        /// <summary>
        /// Identifies the IsPinned bindable property
        /// </summary>
        public static readonly BindableProperty IsPinnedProperty = BindableProperty.Create("IsPinned", typeof(bool), typeof(AppItemCell), default(bool));

        /// <summary>
        /// Gets or sets pin state of AppItemCell
        /// </summary>
        public bool IsPinned
        {
            get { return (bool)GetValue(IsPinnedProperty); }
            set { SetValue(IsPinnedProperty, value); }
        }

        /// <summary>
        /// Identifies the IsChecked bindable property
        /// </summary>
        public static readonly BindableProperty IsCheckedProperty = BindableProperty.Create("IsChecked", typeof(bool), typeof(AppItemCell), default(bool));

        /// <summary>
        /// Gets or sets check state of AppItemCell
        /// </summary>
        public bool IsChecked
        {
            get { return (bool)GetValue(IsCheckedProperty); }
            set { SetValue(IsCheckedProperty, value); }
        }

        /// <summary>
        /// Identifies the IsShowOptions bindable property
        /// </summary>
        public static readonly BindableProperty IsShowOptionsProperty = BindableProperty.Create("IsShowOptions", typeof(bool), typeof(AppItemCell), default(bool));

        /// <summary>
        /// Gets or sets visible state of Option Menu
        /// </summary>
        public bool IsShowOptions
        {
            get { return (bool)GetValue(IsShowOptionsProperty); }
            set { SetValue(IsShowOptionsProperty, value); }
        }

        /// <summary>
        /// Identifies the IsDim bindable property
        /// </summary>
        public static readonly BindableProperty IsDimProperty = BindableProperty.Create("IsDim", typeof(bool), typeof(AppItemCell), default(bool));

        /// <summary>
        /// Gets or sets dim state of AppItemCell
        /// </summary>
        public bool IsDim
        {
            get { return (bool)GetValue(IsDimProperty); }
            set { SetValue(IsDimProperty, value); }
        }

        /// <summary>
        /// Identifies the IsFocused bindable property
        /// </summary>
        public static readonly BindableProperty IsFocusedProperty = BindableProperty.Create("IsFocused", typeof(bool), typeof(AppItemCell), default(bool), BindingMode.TwoWay);

        /// <summary>
        /// Gets or sets focus state of AppItemCell
        /// </summary>
        public bool IsFocused
        {
            get { return (bool)GetValue(IsFocusedProperty); }
            set { SetValue(IsFocusedProperty, value); }
        }

        public static readonly BindableProperty PinCommandProperty = BindableProperty.Create("PinCommand", typeof(ICommand), typeof(AppItemCell));

        public ICommand PinCommand
        {
            get { return (ICommand)GetValue(PinCommandProperty); }
            set { SetValue(PinCommandProperty, value); }
        }

        public static readonly BindableProperty DeleteCommandProperty = BindableProperty.Create("DeleteCommand", typeof(ICommand), typeof(AppItemCell));

        public ICommand DeleteCommand
        {
            get { return (ICommand)GetValue(DeleteCommandProperty); }
            set { SetValue(DeleteCommandProperty, value); }
        }

        public static readonly BindableProperty ToDefaultCommandProperty = BindableProperty.Create("ToDefaultCommand", typeof(ICommand), typeof(AppItemCell));

        public ICommand ToDefaultCommand
        {
            get { return (ICommand)GetValue(ToDefaultCommandProperty); }
            set { SetValue(ToDefaultCommandProperty, value); }
        }

        /// <summary>
        /// 2 px height size
        /// </summary>
        private int height2 = SizeUtils.GetHeightSize(2);

        /// <summary>
        /// 19 px height size
        /// </summary>
        private int height19 = SizeUtils.GetHeightSize(19);

        /// <summary>
        /// 28 px height size
        /// </summary>
        private int height28 = SizeUtils.GetHeightSize(28);

        /// <summary>
        /// 90 px height size
        /// </summary>
        private int height90 = SizeUtils.GetHeightSize(90);

        /// <summary>
        /// 144 px height size
        /// </summary>
        private int height144 = SizeUtils.GetHeightSize(144);

        private bool isPopupShowing = false;

        /// <summary>
        /// A constructor
        /// Adds PropertyChanged event handler
        /// </summary>
        public AppItemCell()
        {
            InitializeComponent();

            // TODO : set proper size
            IconLayout.WidthRequest = SizeUtils.GetWidthSize(240);
            // TODO : set proper size
            IconLayout.HeightRequest = SizeUtils.GetHeightSize(342);
            ButtonTitle.FontSize = SizeUtils.GetFontSize(25);

            ButtonTitle.PropertyChanged += ButtonTitlePropertyChanged;
            PropertyChanged += AppItemCellPropertyChanged;
        }

        /// <summary>
        /// This method is called when the properties of AppItemCell is changed
        /// Runs animation according to property change of AppItemCell
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when property of AppItemCell is changed</param>
        private void AppItemCellPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName.CompareTo("IsPinned") == 0)
            {
                PinnedIcon.FadeTo((IsPinned) ? 0.99 : 0.0, 300);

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
                        var translationY = 28 - (11) * v;
                        ButtonImage.Scale = scale;
                        TextArea.TranslationY = translationY;
                    },
                    length: 150,
                    finished: (a, b) =>
                    {
                        ButtonImage.ScaleTo(1.32, 150);
                        TextArea.TranslateTo(0.0, height28, 150);
                        StrokeImage.FadeTo((IsChecked) ? 0.99 : 0.0, 150);
                        DimImage.FadeTo((IsChecked) ? 0.99 : 0.0, 150);
                        DimImage.TranslateTo(0.0, (IsChecked) ? height2 : 0.0, 150);
                        StrokeImage.ScaleTo((IsChecked) ? 1.34 : 0.0, 300);
                        DimImage.ScaleTo((IsChecked) ? 1.34 : 0.0, 300);
                    });
                }
                else
                {
                    StrokeImage.FadeTo((IsChecked) ? 0.99 : 0.0, 300);
                    DimImage.FadeTo((IsChecked) ? 0.99 : 0.0, 300);
                    DimImage.TranslateTo(0.0, (IsChecked) ? height2 : 0.0, 300);
                    DimImage.ScaleTo((IsChecked) ? 1.34 : 0.0, 300);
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
        /// A method changes position and scale of ButtomImage and TextArea
        /// </summary>
        /// <param name="size">IconSize for change scale and position</param>
        public void ChangeIconSize(IconSize size)
        {
            ButtonImage.ScaleTo((size == IconSize.Normal) ? 1.0 : 1.32, 167);
            ButtonImage.TranslateTo(0.0, (size == IconSize.Normal) ? 0.0 : height2, 167);
            TextArea.TranslateTo(0.0, (size == IconSize.Normal) ? 0.0 : height19, 167);
        }

        /// <summary>
        /// A method shows or hides option menu according to parameter
        /// </summary>
        /// <param name="isShow">A flag indicates whether the option menu should be showed or not</param>
        public void ShowOptionMenu(bool isShow)
        {
            ButtonImage.ScaleTo((isShow) ? 1 : 1.32, 167);
            ButtonImage.TranslateTo(0, (isShow) ? -height90 : 0, 334);
            TextArea.TranslateTo(0, (isShow) ? -height19 : height19, 167);
            TextArea.FadeTo((isShow) ? 0.0 : 0.99, 100);

            if (isShow)
            {
                ShowContextPopup();
            }
        }

        private void ShowContextPopup()
        {
            if (isPopupShowing)
            {
                return;
            }

            ContextPopup popup = new ContextPopup
            {
                IsAutoHidingEnabled = true,
                Orientation = ContextPopupOrientation.Vertical,
                DirectionPriorities = new ContextPopupDirectionPriorities(ContextPopupDirection.Down, ContextPopupDirection.Right, ContextPopupDirection.Left, ContextPopupDirection.Up),
            };

            if (IsPinned)
            {
                popup.Items.Add(new ContextPopupItem("UNPIN"));
            }
            else
            {
                popup.Items.Add(new ContextPopupItem("PIN"));
            }

            popup.Items.Add(new ContextPopupItem("DELETE"));

            //TODO: need to change the event callback
            popup.SelectedIndexChanged += (s, args) =>
            {
                var ctxPopup = s as ContextPopup;

                DebuggingUtils.Dbg("selected item : " + (ctxPopup.SelectedItem as ContextPopupItem).Label + " (" + ctxPopup.SelectedIndex + ")");
                switch (ctxPopup.SelectedIndex)
                {
                    case 0:
                        //PIN
                        PinCommand?.Execute("");
                        break;
                    case 1:
                        //DELETE
                        DeleteCommand?.Execute("");
                        break;
                    default:
                        break;
                }

                popup.Dismiss();
            };

            popup.Dismissed += (s, args) =>
            {
                var ctxPopup = s as ContextPopup;

                if (ctxPopup.SelectedIndex != 0 || ctxPopup.SelectedIndex != 1)
                {
                    ToDefaultCommand?.Execute("");
                }

                isPopupShowing = false;
                ShowOptionMenu(false);
                View.Focus();
            };

            popup.Show(this.View, this.View.Width / 2, this.View.Height - height144);
            isPopupShowing = true;
        }

        /// <summary>
        /// This method is called when the properties of TextArea is changed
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
        /// This method is called when the AppItemCell is clicked
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when button is clicked</param>
        private void OnClicked(object sender, EventArgs e)
        {
            OnClickedCommand?.Execute("");
        }

        /// <summary>
        /// This method is called when the AppItemCell receives focus
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when button is focused</param>
        private void OnFocused(object sender, EventArgs e)
        {
            IsFocused = true;
            OnPropertyChanged("IsFocused");

            OnFocusedCommand?.Execute("");
            ButtonTitle.On<Tizen>().SetFontWeight(FontWeight.Medium);

            if (IsChecked)
            {
                DimImage.ScaleTo(1.34, 167);
                StrokeImage.ScaleTo(1.34, 167);
                DimImage.TranslateTo(0.0, height2, 167);
            }

            if (!IsShowOptions)
            {
                ChangeIconSize(IconSize.Focused);
            }
        }

        /// <summary>
        /// This method is called when the AppItemCell loses focus
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when button is unfocused</param>
        private void OnUnFocused(object sender, EventArgs e)
        {
            IsFocused = false;
            OnPropertyChanged("IsFocused");
            ButtonTitle.On<Tizen>().SetFontWeight(FontWeight.Normal);

            if (!IsShowOptions)
            {
                ChangeIconSize(IconSize.Normal);
            }

            if (IsChecked)
            {
                DimImage.ScaleTo(1.1, 167);
                DimImage.TranslateTo(0.0, 0.0, 167);
                StrokeImage.ScaleTo(1.1, 167);
            }
        }
    }
}
