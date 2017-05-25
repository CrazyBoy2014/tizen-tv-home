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
        private List<PanelButton> ButtonList;

        /// <summary>
        /// A list of Button's Views.
        /// </summary>
        private List<View> ButtonViewList;

        /// <summary>
        /// A Command will be executed the option menus are showed.
        /// </summary>
        public ICommand OnShowOptionsCommand { get; set; }

        /// <summary>
        /// SubPanel icon's transition height value when it focused.
        /// </summary>
        private int selectTransitionHeight = SizeUtils.GetHeightSize(122);

        /// <summary>
        /// A method for getting Panel Buttons
        /// </summary>
        /// <returns>A list of panel button views</returns>
        public IList<View> GetSubPanelButtons()
        {
            return PanelButtonStack.Children;
        }

        /// <summary>
        /// Constructor
        /// </summary>
        public SubPanel()
        {
            InitializeComponent();
            isFocused = false;
            isMoveMode = false;
            isShowOptions = false;

            ButtonList = new List<PanelButton>();
            ButtonViewList = new List<View>();

            InitializeSize();
            PropertyChanged += OnItemsSourcePropertyChanged;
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
            isShowOptions = true;

            if (isFocused)
            {
                foreach (var item in ButtonList)
                {
                    if (item is SubPanelButton)
                    {
                        if (item.isFocused)
                        {
                            OnShowOptionsCommand?.Execute(isShowOptions);
                            item.ShowContextPopup();
                            item.ChangeShowOptionsMode(isShowOptions);
                            ChangeIsEnabledProperty(item, false);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// An event handler for handling property changed event
        /// </summary>
        /// <param name="sender">A source of event</param>
        /// <param name="e">The event that is occurred when property is changed</param>
        private void OnItemsSourcePropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName != "ItemsSource")
            {
                return;
            }

            PanelButtonStack.Children.Clear();
            ButtonViewList.Clear();
            ButtonList.Clear();
            foreach (ShortcutInfo item in ItemsSource)
            {
                PanelButton button;

                if (item is AppShortcutInfo)
                {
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
                            if (button.rightMoving || button.leftMoving)
                            {
                                return;
                            }

                            int index = ButtonViewList.IndexOf(button);
                            if (direction.Equals("Right"))
                            {
                                button.rightMoving = true;
                                MoveItemToRight(index, button);
                            }
                            else if (direction.Equals("Left"))
                            {
                                button.leftMoving = true;
                                MoveItemToLeft(index, button);
                            }
                        });

                        button.OnMoveFinishedCommand = new Command(() =>
                        {
                            isMoveMode = !isMoveMode;
                            isShowOptions = false;

                            ChangeIsEnabledProperty(button, false);
                            button.ChangeMoveMode(isMoveMode, false);

                            if (!isMoveMode)
                            {
                                OnMoveVMCommand.Execute(ButtonViewList);
                            }
                        });
                    }

                    ButtonList.Add(button);
                }
                else
                {
                    button = new SubPanelSettingButton();
                }

                button.BindingContext = item;
                button.OnFocusedCommand = new Command(() =>
                {
                    ChangeStatusCommand?.Execute(HomeStatus.SubPanelFocused);
                    FocusPanel();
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
                    if (!item.StateDescriptions["default"].Label.Equals("Add pin"))
                    {
                        OnItemClickEventHandler?.Invoke();
                    }
                });
                button.OnUnpinCommand = new Command(() =>
                {
                    AppShortcutInfo shortcut = (AppShortcutInfo)button.BindingContext;
                    OnUnpinVMCommand?.Execute(shortcut.AppID);
                });
                button.OnDefaultModeCommand = new Command(() =>
                {
                    ChangeToDefaultMode();
                });
                button.OnShowOptionsCommand = new Command<bool>((param) =>
                {
                    OnShowOptionsCommand?.Execute(param);
                });

                PanelButtonStack.Children.Add(button);
                ButtonViewList.Add(button);
            }

            OnItemSourceChanged(EventArgs.Empty);

            if (!isFocused)
            {
                ShowPanel();
            }
            else
            {
                isFocused = false;
                FocusPanel();
            }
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
        /// <param name="selectedBtn">A selected button view to move</param>
        /// <param name="isEnabled">TODO : Comment this</param>
        private void ChangeIsEnabledProperty(View selectedBtn, bool isEnabled)
        {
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
        public override void HidePanel()
        {
            isFocused = false;
            foreach (var item in PanelButtonStack.Children)
            {
                item.IsEnabled = false;
            }

            PanelScrollView.ScrollToAsync(0, 0, true);
            AnimationExtensions.AbortAnimation(this, "PanelAnimation");
            var currentTranslationY = TranslationY;
            var diff = selectTransitionHeight - currentTranslationY;
            var currentOpacity = Opacity;
            Animation animation = new Animation();
            Animation translateAnimation = new Animation(v => TranslationY = (currentTranslationY + diff * v));
            Animation fadeAnimation = new Animation(v => Opacity = currentOpacity * (1 - v));
            animation.Add(0, 1, translateAnimation);
            animation.Add(0, 1, fadeAnimation);
            animation.Commit(this, "PanelAnimation", length: 300);
        }

        /// <summary>
        /// A method for showing the panel
        /// </summary>
        public override void ShowPanel()
        {
            isFocused = false;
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
        public override void FocusPanel()
        {
            if (isFocused)
            {
                return;
            }

            isFocused = true;
            var button = PanelButtonStack.Children[1];
            button.FindByName<Button>("ButtonFocusArea").Focus();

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

        /// <summary>
        /// A method is called when back button is pressed in move mode
        /// </summary>
        public void ChangeToDefaultMode()
        {
            if (isMoveMode)
            {
                isMoveMode = !isMoveMode;
                isShowOptions = false;

                foreach (var item in ButtonList)
                {
                    if (item.isMoveMode)
                    {
                        ChangeIsEnabledProperty(item, true);
                        item.ChangeMoveMode(isMoveMode, true);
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
            else if (isShowOptions)
            {
                isShowOptions = !isShowOptions;

                foreach (var item in ButtonList)
                {
                    if (item.isFocused)
                    {
                        item.ChangeShowOptionsMode(isShowOptions);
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

            animation.Commit(this, "MoveRightAnimation", 16, 334, null, (v, c) => btn.rightMoving = false);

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

            animation.Commit(this, "MoveLeftAnimation", 16, 334, null, (v, c) => btn.leftMoving = false);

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
        public override void ForceHidePanel()
        {
            foreach (var item in PanelButtonStack.Children)
            {
                item.FindByName<Image>("ButtonDimmedImage").Opacity = 0.99;
            }

            TranslationY = selectTransitionHeight;
            Opacity = 1;
        }
    }
}