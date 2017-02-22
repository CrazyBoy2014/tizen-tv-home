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
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;

namespace TVHome.Utils
{
    public sealed class AppControlUtils
    {
        private static IAppControl iam;
        private static readonly AppControlUtils instance = new AppControlUtils();

        public static AppControlUtils Instance
        {
            get { return instance; }
        }

        private class DefaultAM : IAppControl
        {
            public void SendLaunchRequest(string PkgID)
            {
            }
        }

        private AppControlUtils()
        {
            if (DependencyService.Get<IAppControl>() != null)
            {
                iam = DependencyService.Get<IAppControl>();
            }
            else
            {
                iam = new DefaultAM();
            }
        }

        public static void SendLaunchRequest(string PkgID)
        {
            iam.SendLaunchRequest(PkgID);
        }
    }
}
