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
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Xamarin.Forms;

namespace LibTVRefCommonPortable.Controls.ContextPopup
{
    public class ContextPopupItem : INotifyPropertyChanged
    {
        string _label;
        FileImageSource _icon;

        /// <summary>
        /// Creates a ContextPopupItem with only a label.
        /// </summary>
        /// <param name="label">The label of the ContextPopupItem.</param>
        public ContextPopupItem(string label)
        {
            _label = label;
        }

        /// <summary>
        /// Creates a ContextPopupItem with a label and an icon. The icon may be an image or a standard icon.<br>
        /// To create a ContextPopupItem with only an icon, set the label to an empty string.<br>
        /// The available standard icons that can be used are specified in the StandardIconResource class.
        /// The name property of the StandardIconResource class can be used to specify a standard icon.
        /// </summary>
        /// <param name="label">The label of the ContextPopupItem.</param>
        /// <param name="icon">The icon of the ContextPopupItem.</param>
        /// <code>
        /// new ContextPopupItem("Text only item");
        /// new ContextPopupItem("Home icon", "home");
        /// new ContextPopupItem("Car", "car.png");
        /// new ContextPopupItem("Chat", StandardIconResource.MenuChat.Name);
        /// </code>
        public ContextPopupItem(string label, FileImageSource icon)
        {
            if (label == null)
                label = "";
            _label = label;
            _icon = icon;
        }

        /// <summary>
        /// Occurs when the label or an icon of a ContextPopupItem is changed.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Gets or sets the label of a ContextPopupItem.
        /// </summary>
        public string Label
        {
            get
            {
                return _label;
            }
            set
            {
                if (value != _label)
                {
                    _label = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// Gets or sets the icon of a ContextPopupItem. The icon may be an image or a standard icon.<br>
        /// The available standard icons that can be used are specified in the StandardIconResource class.
        /// The name property of the StandardIconResource class can be used to specify a standard icon.
        /// </summary>
        /// <remarks>
        /// Icon is only supported on the mobile profile.
        /// Icon does not always work as expected on the TV profile.
        /// </remarks>
        public FileImageSource Icon
        {
            get
            {
                return _icon;
            }
            set
            {
                if (value != _icon)
                {
                    _icon = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// Called when a bindable property has changed.
        /// </summary>
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
