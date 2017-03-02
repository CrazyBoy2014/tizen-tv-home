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

using Xamarin.Forms;

namespace TVApps.Impl
{
    public sealed class SystemMessaging
    {
        private static ISystemMessaging ism;
        private static readonly SystemMessaging instance = new SystemMessaging();
        public static SystemMessaging Instance
        {
            get { return instance; }
        }

        private class DefaultSM : ISystemMessaging
        {
            public void Dbg(string message)
            {
            }

            public void Err(string message)
            {
            }

            public void Toast(string message)
            {
            }
        }

        private SystemMessaging()
        {
            ism = DependencyService.Get<ISystemMessaging>();
        }

        public static void Dbg(string message)
        {
            ism.Dbg(message);
        }

        public static void Err(string message)
        {
            ism.Err(message);
        }

        public static void Toast(string message)
        {
            ism.Toast(message);
        }
    }
}
