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
using Xamarin.Forms;
namespace LibTVRefCommonPortable.Controls.Toast
{
    /// <summary>
    /// This class is for the internal use by toast.
    /// </summary>
    internal class ToastProxy : IToast
    {
        IToast _toastProxy = null;

        public ToastProxy()
        {
            _toastProxy = DependencyService.Get<IToast>(DependencyFetchTarget.NewInstance);

            if (_toastProxy == null)
                throw new Exception("RealObject is null, Internal instance via DependecyService was not created.");
        }

        public int Duration
        {
            get
            {
                return _toastProxy.Duration;
            }

            set
            {
                _toastProxy.Duration = value;
            }
        }

        public string Text
        {
            get
            {
                return _toastProxy.Text;
            }

            set
            {
                _toastProxy.Text = value;
            }
        }

        public void Dismiss()
        {
            _toastProxy.Dismiss();
        }

        public void Show()
        {
            _toastProxy.Show();
        }
    }
}
