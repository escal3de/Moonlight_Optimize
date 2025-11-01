using System;
using System.Media;
using System.IO;
using Moonlight_Optimize.DialogBoxes;

namespace Moonlight_Optimize.Tools
{
    public class AudioPlayer
    {
        private string filePath { get; set; }

        public AudioPlayer(string filePath)
        {
            this.filePath = filePath;
        }

        public void PlaySound()
        {
            if (!File.Exists(filePath))
            {
                new ErrorDialog($"Трек по пути {filePath} не найден.").ShowDialog();
                return; 
            }
            try
            {
                using (var player = new SoundPlayer(filePath))
                {
                    player.Play();
                }
            }

            catch (Exception ex)
            {
                new ErrorDialog($"Ошибка при воспроизведении: {ex.Message}.").ShowDialog();
            }
        }
    }
}
