using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Weltraum.Core
{
    public static class Configuration
    {
        public const string Issuer = "Weltraum";

        public const string Audience = "Account";

        public static readonly string TestEncryptionKey = "bbosbfsn-fsd6fds-f8sd6fs-d6f87s6f-8sd6f8s6f-8s6f";

        public static readonly string GoogleClientId = "704264411166-0duu4t16pobdj0254d269toc8d6c8atp.apps.googleusercontent.com";

        public static readonly string CorporateEmail = "weltraum.system@gmail.com";

        public static readonly string CorporatePassword = "empl skbb jmmd afmg";

        public static readonly string URL = "http://localhost:44441/";

        public static readonly int confirmationLifeTimeInHours = 3;

        public static readonly int refreshTokenLifeTimeInDays = 30;

        public static readonly int accessTokenLifeTimeInMinutes = 30;

        public static readonly string[] imageTypes = {"png", "jpg", "jpeg", "gif"};

        public static readonly string[] musicTypes = {"mp3", "m4a", "wav"};

        public static readonly string[] videoTypes = {"mp4", "mov", "mpeg-4"};

        public static string ConvertTypeToContentType(string type)
        {
            var contentType = "application/octet-stream";

            if (imageTypes.Contains(type))
                return $"image/{type}";

            if (musicTypes.Contains(type))
                return $"audio/{type}";

            if (videoTypes.Contains(type))
                return $"video/{type}";

            return contentType;
        }

        public enum Months
        {
            January = 1,
            February,
            March,
            April,
            May,
            June,
            July,
            August,
            September,
            October,
            November,
            December
        };

        public enum AccessTypes
        {
            Private,
            InvitedUsers,
            SelectedChatsAndInvitedUsers,
            Public
        };

        public enum CollectionTypes
        {
            Ordinary,
            System,
            Secret
        };

        public enum EntityRoles
        {
            Reader,
            Writer,
            Owner
        };

        public enum GroupRoles
        {
            Owner,
            Member
        };

        public enum AlbumTypes
        {
            Album,
            Playlist
        };

        public static SymmetricSecurityKey GetSecurityKey() => new(Encoding.UTF8.GetBytes(TestEncryptionKey));
    }
}