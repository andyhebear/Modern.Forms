using System.Drawing;
using SkiaSharp;

namespace Modern.Forms
{
    public interface IButtonEffect : IDisposable
    {
        bool IsPlaying { get; }
        void OnMouseDown (ImageButton button, MouseEventArgs e);
        void OnMouseUp (ImageButton button, MouseEventArgs e);
        void OnMouseEnter (ImageButton button);
        void OnMouseLeave (ImageButton button);
        void Render (ImageButton button, SKCanvas canvas, Rectangle bounds);
        void Reset ();
    }
}
