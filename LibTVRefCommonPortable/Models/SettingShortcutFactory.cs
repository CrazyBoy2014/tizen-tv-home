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

namespace LibTVRefCommonPortable.Models
{
    /// <summary>
    /// A enumeration for Setting Shortcut making.
    /// </summary>
    public enum SettingID
    {
        SETTINGS,
        WiFi,
        BLUETOOTH
    };

    /// <summary>
    /// A factory class to provide Setting Shortcuts.
    /// </summary>
    public static class SettingShortcutFactory
    {
        /// <summary>
        /// A method provides Setting Shortcuts.
        /// </summary>
        /// <param name="id">A Setting ID</param>
        /// <returns>A Setting Shortcut.</returns>
        public static ShortcutInfo Get(SettingID id)
        {
            ShortcutInfo sc;
            switch (id)
            {
                case SettingID.SETTINGS:
                    sc = new AppShortcutInfo()
                    {
                        StateDescriptions =
                        {
                            {
                                "default",
                                new StateDescription
                                {
                                    Label = "Settings",
                                    IconPath = "ic_tizen_home_menu_settings_selected.png",
                                    Action = new AppControlAction()
                                    {
                                        AppID = "org.tizen.settings"
                                    },
                                }
                            },
                        }
                    };
                    sc.UpdateState();
                    return sc;

                case SettingID.WiFi:
                    sc = new WiFiSettingShortcutInfo()
                    {
                        StateDescriptions =
                        {
                            {
                                "default",
                                new StateDescription
                                {
                                    Label = "WiFi ON",
                                    IconPath = "AppIcon.png",
                                    Action = new WiFiOffAction(),
                                }
                            },
                            {
                                "on",
                                new StateDescription
                                {
                                    Label = "WiFi ON",
                                    IconPath = "AppIcon.png",
                                    Action = new WiFiOffAction(),
                                }
                            },
                            {
                                "off",
                                new StateDescription
                                {
                                    Label = "WiFi OFF",
                                    IconPath = "AppIcon.png",
                                    Action = new WiFiOnAction(),
                                }
                            },
                            {
                                "launch",
                                new StateDescription
                                {
                                    Label = "WiFi Launch",
                                    IconPath = "AppIcon.png",
                                    Action = new WiFiLaunchAction(),
                                }
                            },
                        }
                    };
                    sc.UpdateState();
                    return sc;

                case SettingID.BLUETOOTH:
                    sc = new BTSettingShortcutInfo()
                    {
                        StateDescriptions =
                        {
                            {
                                "default",
                                new StateDescription
                                {
                                    Label = "BT ON",
                                    IconPath = "AppIcon.png",
                                    Action = new BTOffAction(),
                                }
                            },
                            {
                                "on",
                                new StateDescription
                                {
                                    Label = "BT ON",
                                    IconPath = "AppIcon.png",
                                    Action = new BTOffAction(),
                                }
                            },
                            {
                                "off",
                                new StateDescription
                                {
                                    Label = "BT OFF",
                                    IconPath = "AppIcon.png",
                                    Action = new BTOnAction(),
                                }
                            },
                            {
                                "launch",
                                new StateDescription
                                {
                                    Label = "BT Launch",
                                    IconPath = "AppIcon.png",
                                    Action = new BTLaunchAction(),
                                }
                            },
                        }
                    };
                    sc.UpdateState();
                    return sc;
            }

            return null;
        }
    }
}
