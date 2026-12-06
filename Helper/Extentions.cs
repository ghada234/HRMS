using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Helper
{
    public class Extension
    {
        private enum Photo
        {
            jpg = 1,
            jpeg = 2,
            gif = 3,
            png = 4,
            bmp = 5,
        }

        private enum FileEnum
        {
            doc = 1,
            docx = 2,
            xls = 3,
            xlsx = 4,
            ppt = 5,
            pptx = 6,
            txt = 7,
            pdf = 8,
        }

        private enum Video
        {
            avi = 1,
            mov = 2,
            mp4 = 3,
            m4v = 4,
            m4a = 5,
            flv = 6,
            wmv = 7,
        }

        private enum Audio
        {
            mp3 = 1,
            wav = 2,
            wma = 3,
        }
        public static bool IsAudio(string _Path)
        {
            string _FilePathsExtention = Path.GetExtension(_Path).ToLower().Replace(".", "");
            foreach (string item in Enums.Load<Audio>().Select(a => a.Value))
                if (item.Contains(_FilePathsExtention))
                    return true;
            return false;
        }
        public static bool IsVideo(string _Path)
        {
            string _FilePathsExtention = Path.GetExtension(_Path).ToLower().Replace(".", "");
            if (_FilePathsExtention.Contains("3gp"))
                return true;
            foreach (string item in Enums.Load<Video>().Select(a => a.Value))
                if (item.Contains(_FilePathsExtention))
                    return true;
            return false;
        }
        public static bool IsFiles(string _Path)
        {
            string _FilePathsExtention = Path.GetExtension(_Path).ToLower().Replace(".", "");
            foreach (string item in Enums.Load<FileEnum>().Select(a => a.Value))
                if (item.Contains(_FilePathsExtention))
                    return true;
            return false;
        }
        public static bool IsPhoto(string _Path)
        {
            string _FilePathsExtention = Path.GetExtension(_Path).ToLower().Replace(".", "");
            foreach (string item in Enums.Load<Photo>().Select(a => a.Value))
                if (item.Contains(_FilePathsExtention))
                    return true;
            return false;
        }
    }

}
