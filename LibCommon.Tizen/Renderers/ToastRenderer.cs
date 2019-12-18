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
using LibTVRefCommonPortable.Controls.Toast;
using LibTVRefCommonTizen.Renderers;
using System;
using Xamarin.Forms;
using Xamarin.Forms.Platform.Tizen;
using EPopup = ElmSharp.Popup;

[assembly: Dependency(typeof(ToastRenderer))]

namespace LibTVRefCommonTizen.Renderers
{
    public class ToastRenderer : IToast, IDisposable
    {
        static readonly string DefaultStyle = "toast";
        static readonly string DefaultPart = "default";

        int _duration = 3000;
        string _text = string.Empty;
        EPopup _control = null;
        bool _isDisposed = false;

        public int Duration
        {
            get
            {
                return _duration;
            }
            set
            {
                _duration = value;
                UpdateDuration();
            }
        }

        public string Text
        {
            get
            {
                return _text;
            }
            set
            {
                _text = value;
                UpdateText();
            }
        }

        public ToastRenderer()
        {
            _control = new EPopup((FormsApplication.Current as FormsApplication).MainWindow)
            {
                Style = DefaultStyle,
                AllowEvents = true,
            };

            UpdateText();
            UpdateDuration();
        }

        ~ToastRenderer()
        {
            Dispose(false);
        }

        public void Show()
        {
            _control.Show();
        }

        public void Dismiss()
        {
            _control.Dismiss();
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
                if (_control != null)
                {
                    _control.Unrealize();
                    _control = null;
                }
            }

            _isDisposed = true;
        }

        void UpdateDuration()
        {
            _control.Timeout = Duration / 1000.0;
        }

        void UpdateText()
        {
            _control.SetPartText(DefaultPart, Text);
        }
    }
}
