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

using System.ComponentModel;
using TVHome.Controls;
using LibTVRefCommonPortable.DataModels;
using Xamarin.Forms;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Collections.Generic;
using LibTVRefCommonPortable.Utils;
using System;
using TVHome.ViewModels;

namespace TVHome.Views
{
    /// <summary>
    /// Sub Panel in Main Page
    /// </summary>
    public partial class SubPanel : Panel
    {
        /// <summary>
        /// A list of PanelButtons.
        /// </summary>
        private List<PanelButton> ButtonList = new List<PanelButton>();

        /// <summary>
        /// A list of Button's Views.
        /// </summary>
        private List<View> ButtonViewList = new List<View>();


        /// <summary>
        /// SubPanel icon's transition height value when it focused.
        /// </summary>
        private int selectTransitionHeight = SizeUtils.GetHeightSize(122);

        /// <summary>
        /// A method for getting Panel Buttons
        /// </summary>
        /// <returns>A list of panel button views</returns>
        public IList<View> SubPanelButtons
        {
            get
            {
                return PanelButtonStack.Children;
            }
        }

        /// <summary>
        /// Constructor
        /// </summary>
        public SubPanel()
        {
            InitializeComponent();

            InitializeSize();
            PropertyChanged += OnPropertyChanged;
        }

        private void InitializeSize()
        {
            PanelButtonStack.Spacing = SizeUtils.GetWidthSize(34);
            PanelButtonStack.Padding = new Thickness(SizeUtils.GetWidthSize(74), 0, SizeUtils.GetWidthSize(74), SizeUtils.GetWidthSize(26));
        }

        /// <summary>
        /// A method for handling when menu key is pressed
        /// </summary>
        public override void MenuKeyPressed()
        {
            DebuggingUtils.Dbg("SubPanel MenuKeyPressed");

            foreach (var item in ButtonList)
            {
                if (item is SubPanelButton)
                {
                    if (item.IsButtonFocused)
                    {
                        item.PanelButtonState = PanelButtonState.ShowingOption;
                        ChangeIsEnabledProperty(item, false);
                    }
                }
            }
        }

        public void PanelButtonStateEventHandler(object sender, PanelButtonState panelButtonStateArg)
        {
            DebuggingUtils.Dbg("PanelButtonStateEventHandler, " + panelButtonStateArg);
            switch (panelButtonStateArg)
            {
                case PanelButtonState.Focused:
                    if (PanelState != PanelState.Moving &&
                        PanelState != PanelState.Iconified)
                    {
                        PanelState = PanelState.Focused;
                    }
                    else
                    {
                        DebuggingUtils.Dbg("PanelButtonStateEventHandler, Focus ignored");
                    }

                    break;

                case PanelButtonState.Move:
                case PanelButtonState.Moving:
                    PanelState = PanelState.Moving;
                    break;

                case PanelButtonState.ShowingOption:
                    PanelState = PanelState.ShowingOption;
                    break;
            }
        }

        /// <summary>
        /// An event handler for handling property changed event
        /// </summary>
        /// <param name="sender">A source of event</param>
        /// <param name="e">The event that is occurred when property is changed</param>
        private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "ItemsSource")
            {

                PanelButtonStack.Children.Clear();
                ButtonViewList.Clear();
                ButtonList.Clear();

                foreach (ShortcutInfo item in ItemsSource)
                {
                    PanelButton button;
                    button = MakeSubPanelButton(item);

                    button.BindingContext = item;
                    button.OnPanelButtonStateChanged += PanelButtonStateEventHandler;
                    button.OnFocusedCommand = new Command(() =>
                    {
                        PanelState = PanelState.Focused;

                        SelectedItem = item;

                        if (SizeUtils.GetWidthSize((int)button.X) - SizeUtils.GetWidthSize((int)PanelScrollView.ScrollX) < 0)
                        {
                            ScrollToLeft();
                        }
                        else if (SizeUtils.GetWidthSize((int)button.X) + SizeUtils.GetWidthSize(216) > SizeUtils.GetWidthSize(1920))
                        {
                            ScrollToRight();
                        }
                    });
                    button.OnClickedCommand = new Command(() =>
                    {
                        item.DoAction();
                        if (!item.StateDescriptions["default"].Label.Equals("Add pin") && IsNotSettingItem(item))
                        {
                            MainPageViewModel.Publisher.CurrentState = AppState.HomeIconified;
                        }
                    });
                    button.OnUnpinCommand = new Command(() =>
                    {
                        AppShortcutInfo shortcut = (AppShortcutInfo)button.BindingContext;
                        OnUnpinVMCommand?.Execute(shortcut.AppID);
                    });
                    // TODO : remove
                    button.OnDefaultModeCommand = new Command(() =>
                    {
                        ChangeToDefaultMode();
                    });

                    PanelButtonStack.Children.Add(button);
                    ButtonViewList.Add(button);
                }

                OnItemSourceChanged(EventArgs.Empty);

                if (PanelState == PanelState.Hide ||
                    PanelState == PanelState.Iconified)
                {
                    OnPanelHiding();
                }
                else
                {
                    OnPanelFocusing();
                }
            }
        }

        private bool IsNotSettingItem(ShortcutInfo item)
        {
            List<string> list = new List<string>() { "All Settings", "Brightness", "Contrast", "Color", "Tint" };
            return !list.Contains(item.StateDescriptions["default"].Label);
        }

        private PanelButton MakeSubPanelButton(ShortcutInfo item)
        {
            PanelButton button;

            if (!(item is AppShortcutInfo))
            {
                return new SubPanelSettingButton();
            }

            if (item.StateDescriptions["default"].Label.Equals("All apps")
                || item.StateDescriptions["default"].Label.Equals("Add pin")
                || item.StateDescriptions["default"].Label.Equals("Media Hub"))
            {
                button = new SubPanelAllAppsButton();
                ButtonList.Add(button);
            }
            else
            {
                button = new SubPanelButton();
                button.OnMoveCommand = new Command<string>((direction) =>
                {
                    DebuggingUtils.Dbg("OnMoveCommand, " + direction);

                    if (button.PanelButtonState != PanelButtonState.Move)
                    {
                        DebuggingUtils.Dbg("OnMoveCommand - ignore");
                        return;
                    }

                    int index = ButtonViewList.IndexOf(button);
                    if (direction.Equals("Right"))
                    {
                        button.PanelButtonState = PanelButtonState.Moving;
                        MoveItemToRight(index, button);
                    }
                    else if (direction.Equals("Left"))
                    {
                        button.PanelButtonState = PanelButtonState.Moving;
                        MoveItemToLeft(index, button);
                    }
                });

                button.OnMoveToggleCommand = new Command(() =>
                {
                    DebuggingUtils.Dbg("OnMoveCommand , " + button.IsButtonMoving);

                    ChangeIsEnabledProperty(button, false);
                    if (button.PanelButtonState == PanelButtonState.Move)
                    {
                        // TODO : unregiste messaging center
                        button.PanelButtonState = PanelButtonState.Show;
                        OnMoveVMCommand.Execute(ButtonViewList);
                    }
                    else
                    {
                        // TODO : subscribe messaging sender
                        button.PanelButtonState = PanelButtonState.Move;
                    }
                });
            }

            ButtonList.Add(button);

            return button;
        }

        /// <summary>
        /// A method for scrolling to right
        /// </summary>
        private async void ScrollToRight()
        {
            double distance = SizeUtils.GetWidthSize((int)PanelScrollView.ScrollX) + SizeUtils.GetWidthSize(216);
            await Task.Delay(1);
            await PanelScrollView.ScrollToAsync(distance, 0, true);
        }

        /// <summary>
        /// A method for scrolling to left
        /// </summary>
        private async void ScrollToLeft()
        {
            double distance = SizeUtils.GetWidthSize((int)PanelScrollView.ScrollX) - SizeUtils.GetWidthSize(216);
            await Task.Delay(1);
            await PanelScrollView.ScrollToAsync(distance, 0, true);
        }

        /// <summary>
        /// A method is called when apps subpanel is changed to move mode and change item's IsEnabled property.
        /// </summary>
        /// <param name="selectedBtn">A selected button view to move.</param>
        /// <param name="isEnabled">A button's status to be changed.</param>
        private void ChangeIsEnabledProperty(View selectedBtn, bool isEnabled)
        {
            DebuggingUtils.Dbg("SubPanel ChangeIsEnabledProperty");
            foreach (var item in PanelButtonStack.Children)
            {
                if (item != selectedBtn)
                {
                    item.IsEnabled = isEnabled;
                }
            }
        }

        /// <summary>
        /// A method for hiding the panel
        /// </summary>
        public override void OnPanelHiding()
        {
            DebuggingUtils.Dbg("SubPanel HidePanel");

            AnimationExtensions.AbortAnimation(this, "PanelAnimation");
            var currentTranslationY = TranslationY;
            var diff = selectTransitionHeight - currentTranslationY;
            var currentOpacity = Opacity;
            Animation animation = new Animation();
            Animation translateAnimation = new Animation(v => TranslationY = (currentTranslationY + diff * v));
            Animation fadeAnimation = new Animation(v => Opacity = currentOpacity * (1 - v));
            animation.Add(0, 1, translateAnimation);
            animation.Add(0, 1, fadeAnimation);
            animation.Commit(this, "PanelAnimation", length: 300, finished: (percentage, cancel) =>
              {
                  PanelScrollView.ScrollToAsync(0, 0, true);
                  foreach (var item in PanelButtonStack.Children)
                  {
                      item.IsEnabled = false;
                  }
              });

        }

        /// <summary>
        /// A method for showing the panel
        /// </summary>
        public override void OnPanelShowing()
        {
            DebuggingUtils.Dbg("SubPanel ShowPanel");
            foreach (var item in PanelButtonStack.Children)
            {
                item.IsEnabled = true;
                item.FindByName<Image>("ButtonDimmedImage").Opacity = 0.99;
                //item.FindByName<Image>("ButtonDimmedImage").ScaleTo(1.0, 300);
            }

            AnimationExtensions.AbortAnimation(this, "PanelAnimation");
            var currentTranslationY = TranslationY;
            var currentOpacity = Opacity;
            var diff = 1 - currentOpacity;
            Animation animation = new Animation();
            Animation translateAnimation = new Animation(v => TranslationY = (currentTranslationY * (1 - v)));
            Animation fadeAnimation = new Animation(v => Opacity = currentOpacity + diff * v);
            animation.Add(0, 1, translateAnimation);
            animation.Add(0, 1, fadeAnimation);
            animation.Commit(this, "PanelAnimation", length: 300);
        }

        /// <summary>
        /// A method for handling panel focused event
        /// </summary>
        /// <param name="shouldBeFirstItemFocused">If this flag is true, the first item should be focused.</param>
        public override void OnPanelFocusing(bool shouldBeFirstItemFocused = true)
        {
            DebuggingUtils.Dbg("SubPanel FocusPanel, " + TranslationY);

            if (shouldBeFirstItemFocused)
            {
                var button = PanelButtonStack.Children[1];
                button.FindByName<Button>("ButtonFocusArea").Focus();
            }

            foreach (var item in PanelButtonStack.Children)
            {
                item.FindByName<Image>("ButtonDimmedImage").Scale = 1.0;
                item.FindByName<Image>("ButtonDimmedImage").Opacity = 0;
            }

            AnimationExtensions.AbortAnimation(this, "PanelAnimation");
            var currentTranslationY = TranslationY;
            var diff = -selectTransitionHeight - currentTranslationY;
            DebuggingUtils.Dbg("" + currentTranslationY);
            DebuggingUtils.Dbg("" + (currentTranslationY + diff));
            Animation animation = new Animation();
            Animation translateAnimation = new Animation(v => TranslationY = (currentTranslationY + diff * v));
            animation.Add(0.5, 1, translateAnimation);
            animation.Commit(this, "PanelAnimation", length: 600);
        }

        public override void OnOptionMenuShowing()
        {
            DebuggingUtils.Dbg("OnShowingOptiongMenu - SubPanel");
            var bounds = Bounds;
            bounds.Height += 300;
            bounds.Y -= 300;
            this.LayoutTo(bounds, 0);
        }

        public override void OnOptionMenuHiding()
        {
            DebuggingUtils.Dbg("OnHidingOptiongMenu - SubPanel");
            var bounds = Bounds;
            bounds.Height -= 300;
            bounds.Y += 300;
            this.LayoutTo(bounds, 0);
        }

        public override void OnMoveStarting()
        {
            DebuggingUtils.Dbg("OnShowingMoving - SubPanel");
            var bounds = Bounds;
            bounds.Height += 300;
            bounds.Y -= 300;
            this.LayoutTo(bounds, 0);
        }

        public override void OnMoveFinishing()
        {
            DebuggingUtils.Dbg("OnHidingMoving - SubPanel");
            var bounds = Bounds;
            bounds.Height -= 300;
            bounds.Y += 300;
            this.LayoutTo(bounds, 0);
        }


        /// <summary>
        /// A method is called when back button is pressed in move mode
        /// </summary>
        public void ChangeToDefaultMode()
        {
            DebuggingUtils.Dbg("SubPanel ChangeToDefaultMode");
            if (PanelState == PanelState.Moving)
            {
                foreach (var item in ButtonList)
                {
                    if (item.IsButtonMoving)
                    {
                        ChangeIsEnabledProperty(item, true);
                        item.PanelButtonState = PanelButtonState.MoveCanceled;
                    }
                    else
                    {
                        item.TranslateTo(0, 0, 0);
                    }
                }

                ButtonViewList.Clear();
                foreach (var stackItem in PanelButtonStack.Children)
                {
                    ButtonViewList.Add(stackItem);
                }
            }
            else if (PanelState == PanelState.ShowingOption)
            {
                //PanelState = PanelState.Show;

                foreach (var item in ButtonList)
                {
                    if (item.IsOptionsShowing)
                    {
                        item.ChangeShowOptionsMode(false);
                        ChangeIsEnabledProperty(item, true);
                    }
                }
            }
        }

        /// <summary>
        /// A method for moving the selected item to right
        /// </summary>
        /// <param name="index">An index of item to be moved</param>
        /// <param name="button">TODO : Comment this</param>
        private void MoveItemToRight(int index, PanelButton button)
        {
            var btn = button as SubPanelButton;
            View originItemView = ButtonViewList[index];
            int nextIndex = index + 1;
            if (nextIndex >= PanelButtonStack.Children.Count - 1)
            {
                btn.PanelButtonState = PanelButtonState.Move;
                return;
            }

            View nextItemView = ButtonViewList[nextIndex];

            int translateX = SizeUtils.GetWidthSize((int)originItemView.TranslationX + 216);
            int nextTranslateX = SizeUtils.GetWidthSize((int)nextItemView.TranslationX - 216);

            var animation = new Animation();

            var originScaleDown = new Animation(v => originItemView.Scale = v, 1, 0.92);
            var originScaleUp = new Animation(v => originItemView.Scale = v, 0.92, 1);
            var originTranslate = new Animation(v => originItemView.TranslationX = v, SizeUtils.GetWidthSize((int)originItemView.TranslationX), translateX);
            var nextScaleDown = new Animation(v => nextItemView.Scale = v, 1, 0.81);
            var nextScaleUp = new Animation(v => nextItemView.Scale = v, 0.81, 1);
            var nextTranslate = new Animation(v => nextItemView.TranslationX = v, SizeUtils.GetWidthSize((int)nextItemView.TranslationX), nextTranslateX);

            animation.Add(0, 0.5, originScaleDown);
            animation.Add(0.5, 1, originScaleUp);
            animation.Add(0, 1, originTranslate);
            animation.Add(0, 0.5, nextScaleDown);
            animation.Add(0.5, 1, nextScaleUp);
            animation.Add(0, 1, nextTranslate);

            animation.Commit(this, "MoveRightAnimation", 16, 334, null, (v, c) => btn.PanelButtonState = PanelButtonState.Move);

            if (SizeUtils.GetWidthSize((int)(originItemView.X + translateX + 216)) - SizeUtils.GetWidthSize((int)PanelScrollView.ScrollX) > SizeUtils.GetWidthSize(1920))
            {
                ScrollToRight();
            }

            ButtonViewList[index] = nextItemView;
            ButtonViewList[nextIndex] = originItemView;
        }

        /// <summary>
        /// A method for moving the selected item to left
        /// </summary>
        /// <param name="index">An index of item to be moved</param>
        /// <param name="button">TODO : Comment this</param>
        private void MoveItemToLeft(int index, PanelButton button)
        {
            var btn = button as SubPanelButton;
            View originItemView = ButtonViewList[index];
            int prevIndex = index - 1;

            if (prevIndex < 2)
            {
                btn.PanelButtonState = PanelButtonState.Move;
                return;
            }

            View prevItemView = ButtonViewList[prevIndex];

            int translateX = SizeUtils.GetWidthSize((int)originItemView.TranslationX - 216);
            int prevTranslateX = SizeUtils.GetWidthSize((int)prevItemView.TranslationX + 216);

            var animation = new Animation();

            var originScaleDown = new Animation(v => originItemView.Scale = v, 1, 0.92);
            var originScaleUp = new Animation(v => originItemView.Scale = v, 0.92, 1);
            var originTranslate = new Animation(v => originItemView.TranslationX = v, SizeUtils.GetWidthSize((int)originItemView.TranslationX), translateX);
            var prevScaleDown = new Animation(v => prevItemView.Scale = v, 1, 0.81);
            var prevScaleUp = new Animation(v => prevItemView.Scale = v, 0.81, 1);
            var prevTranslate = new Animation(v => prevItemView.TranslationX = v, SizeUtils.GetWidthSize((int)prevItemView.TranslationX), prevTranslateX);

            animation.Add(0, 0.5, originScaleDown);
            animation.Add(0.5, 1, originScaleUp);
            animation.Add(0, 1, originTranslate);
            animation.Add(0, 0.5, prevScaleDown);
            animation.Add(0.5, 1, prevScaleUp);
            animation.Add(0, 1, prevTranslate);

            animation.Commit(this, "MoveLeftAnimation", 16, 334, null, (v, c) => btn.PanelButtonState = PanelButtonState.Move);

            if (SizeUtils.GetWidthSize((int)(originItemView.X + translateX)) - SizeUtils.GetWidthSize((int)PanelScrollView.ScrollX) < 0)
            {
                ScrollToLeft();
            }

            ButtonViewList[index] = prevItemView;
            ButtonViewList[prevIndex] = originItemView;
        }

        /// <summary>
        ///  A method for handling to hide panel without animation
        /// </summary>
        public override void OnPanelForcelyHiding()
        {
            DebuggingUtils.Dbg("ForceHidePanel");
            /*
            foreach (var item in PanelButtonStack.Children)
            {
                item.FindByName<Image>("ButtonDimmedImage").Opacity = 0.99;
            }
            Opacity = 0;
            */
            OnPanelHiding();
        }
    }


}