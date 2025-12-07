using System.Windows.Controls;

namespace Moonlight_Optimize.Pages
{
    public class GameButtonIEqualityComparer : IEqualityComparer<Button>
    {
        public bool Equals(Button x, Button y)
        {
            return x.Tag.ToString() == y.Tag.ToString();
        }

        public int GetHashCode(Button obj)
        {
            return HashCode.Combine(obj.Tag);
        }
    }
}
