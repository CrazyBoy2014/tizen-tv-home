
using System.Collections.Generic;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace LibTVRefCommonPortable.Utils
{
    public sealed class ApplicationManagerUtils
    {
        /// <summary>
        /// A constructor
        /// </summary>
        public ApplicationManagerUtils()
        {
        }

        /// <summary>
        /// Gets the information of the recent applications
        /// </summary>
        /// <returns>The list of the recent applications</returns>
        public static IEnumerable<RecentApp> GetRecentApplications()
        {
            if (DependencyService.Get<IApplicationManagerAPIs>() == null)
            {
                return null;
            }

            return DependencyService.Get<IApplicationManagerAPIs>().GetRecentApplications();
        }

        /// <summary>
        /// Gets the information of the specified application with the app ID
        /// </summary>
        /// <param name="appID">The app Id to get</param>
        /// <returns>The information of the installed application</returns>
        public static Dictionary<string, string> GetInstalledApplication(string appID)
        {
            if (DependencyService.Get<IApplicationManagerAPIs>() == null)
            {
                return null;
            }

            return DependencyService.Get<IApplicationManagerAPIs>().GetInstalledApplication(appID);
        }

        /// <summary>
        /// Gets the information of the installed applications asynchronously
        /// </summary>
        /// <returns>The list of the installed applications</returns>
        public static Task<Dictionary<string, string[]>> GetAllInstalledApplication()
        {
            if (DependencyService.Get<IApplicationManagerAPIs>() == null)
            {
                return null;
            }

            return DependencyService.Get<IApplicationManagerAPIs>().GetAllInstalledApplication();
        }

        /// <summary>
        /// Checks whether application is removable
        /// </summary>
        /// <param name="appID">The app ID to get</param>
        /// <returns>If the application is removable, true; otherwise, false</returns>
        public static bool GetAppInfoRemovable(string appID)
        {
            if (DependencyService.Get<IApplicationManagerAPIs>() == null)
            {
                return false;
            }

            return DependencyService.Get<IApplicationManagerAPIs>().GetAppInfoRemovable(appID);
        }

        /// <summary>
        /// Gets the app ID by the app label
        /// </summary>
        /// <param name="appLabel">the app label to get</param>
        /// <returns>the app ID of the app label</returns>
        public static Task<string> GetAppIDbyAppLabel(string appLabel)
        {
            if (DependencyService.Get<IApplicationManagerAPIs>() == null)
            {
                return null;
            }

            return DependencyService.Get<IApplicationManagerAPIs>().GetAppIDbyAppLabel(appLabel);
        }
    }
}
