using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace LibTVRefCommonPortable.Utils
{
    /// <summary>
    /// A class provides media contents and related functions.
    /// </summary>
    public class MediaContentUtils
    {
        /// <summary>
        /// A instance of IMediaContentAPIs port.
        /// </summary>
        private static IMediaContentAPIs mediaContentAPIs;

        /// <summary>
        /// A instance of MediaContentUtils
        /// </summary>
        private static readonly MediaContentUtils instance = new MediaContentUtils();

        /// <summary>
        /// A property of MediaContentUtils instance.
        /// </summary>
        public static MediaContentUtils Instance
        {
            get
            {
                return instance;
            }
        }

        /// <summary>
        /// A unit testing stub for MediaContentUtils
        /// </summary>
        private class TestStub : IMediaContentAPIs
        {
            public IEnumerable<RecentlyPlayedMedia> GetRecentlyPlayedMedia(int limitation)
            {
                IList<RecentlyPlayedMedia> recentlyPlayed = new List<RecentlyPlayedMedia>();

                recentlyPlayed.Add(new RecentlyPlayedMedia
                {
                    MediaId = "id/recent_media1",
                    ThumbnailPath = "thumbnail/recent_media1",
                    FilePath = "filepath/recent_media1",
                    DisplayName = "recent_media1",
                    PlayedAt = new DateTime(2017, 05, 22),
                });

                recentlyPlayed.Add(new RecentlyPlayedMedia
                {
                    MediaId = "invalid.recent_media2.nofilepath",
                    ThumbnailPath = "invalid.recent_media2.nofilepath",
                    DisplayName = "invalid.recent_media2.nofilepath",
                    PlayedAt = new DateTime(2017, 2, 26),
                });

                recentlyPlayed.Add(new RecentlyPlayedMedia
                {
                    MediaId = "id/recent_media3.nothumbnail",
                    FilePath = "filepath/recent_media3.nothumbnail",
                    DisplayName = "recent_media3.nothumbnail",
                    PlayedAt = new DateTime(2016, 4, 25),
                });

                recentlyPlayed.Add(new RecentlyPlayedMedia
                {
                    MediaId = "id/recent_media4",
                    ThumbnailPath = "thumbnail/recent_media4",
                    FilePath = "filepath/recent_media4",
                    DisplayName = "recent_media4",
                    PlayedAt = new DateTime(2015, 12, 7),
                });

                recentlyPlayed.Add(new RecentlyPlayedMedia
                {
                    MediaId = "id/recent_media5",
                    ThumbnailPath = "thumbnail/recent_media5",
                    FilePath = "filepath/recent_media5",
                    DisplayName = "recent_media5",
                    PlayedAt = new DateTime(2015, 10, 1),
                });

                recentlyPlayed.Add(new RecentlyPlayedMedia
                {
                    MediaId = "id/recent_media6",
                    ThumbnailPath = "thumbnail/recent_media6",
                    FilePath = "filepath/recent_media6",
                    DisplayName = "recent_media6",
                    PlayedAt = new DateTime(2015, 3, 3),
                });

                recentlyPlayed.Add(new RecentlyPlayedMedia
                {
                    MediaId = "id/recent_media7",
                    ThumbnailPath = "thumbnail/recent_media7",
                    FilePath = "filepath/recent_media7",
                    DisplayName = "recent_media8",
                    PlayedAt = new DateTime(2014, 11, 17),
                });

                return recentlyPlayed;
            }
        }

        /// <summary>
        /// A Constructor
        /// </summary>
        private MediaContentUtils()
        {
            mediaContentAPIs = new TestStub();

            try
            {
                if (DependencyService.Get<IMediaContentAPIs>() != null)
                {
                    mediaContentAPIs = DependencyService.Get<IMediaContentAPIs>();
                }
            }
            catch (InvalidOperationException e)
            {
                DebuggingUtils.Err(e.Message);
            }
        }

        /// <summary>
        /// A method provides media playing history.
        /// </summary>
        /// <param name="limitation">A number of getting media playing history</param>
        /// <returns>A list of played medias.</returns>
        public IEnumerable<RecentlyPlayedMedia> GetRecentlyPlayedMedia(int limitation)
        {
            return mediaContentAPIs.GetRecentlyPlayedMedia(limitation);
        }

    }
}
