using Moonlight_Optimize.DialogBoxes;
using System;
using System.Collections.Generic;
using System.Media;
using System.IO;
using System.Text;

namespace Moonlight_Optimize.Tools
{
    public class PlayButtonSound : IDisposable
    {
        private SoundPlayer player;
        public string Path { get; set; }

        public PlayButtonSound(string path)
        {
            Path = path;
        }

        public void Play()
        {
            if (!File.Exists(Path))
            {
                new ErrorDialog("Не найден файл звука").ShowDialog();
                return;
            }

            player = new SoundPlayer(Path);
            player.Play();
        }

        public void Dispose()
        {
            player.Dispose(); 
        }
    }
}
