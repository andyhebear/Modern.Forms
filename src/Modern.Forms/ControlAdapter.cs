using System.Drawing;
using SkiaSharp;

namespace Modern.Forms
{
    internal sealed class ControlAdapter : ScrollableControl
    {
        private Control? selected_control;

        public ControlAdapter (WindowBase parent)
        {
            ParentForm = parent;
            SetControlBehavior (ControlBehaviors.Selectable, false);
        }

        public override Rectangle ClientRectangle {
            get {
                var x = CurrentStyle.Border.Left.GetWidth ();
                var y = CurrentStyle.Border.Top.GetWidth ();
                var w = Width - CurrentStyle.Border.Right.GetWidth () - x;
                var h = Height - CurrentStyle.Border.Bottom.GetWidth () - y;
                return new Rectangle (x, y, w, h);
            }
        }

        public override Rectangle DisplayRectangle {
            get {
                var rect = base.DisplayRectangle;

                if (ParentForm is Form { TitleBar.Visible: true } f)
                    rect = new Rectangle (rect.X, rect.Y + f.TitleBar.Height, rect.Width, rect.Height - f.TitleBar.Height);

                return rect;
            }
        }

        public WindowBase ParentForm { get; }

        protected override void OnPaint (PaintEventArgs e)
        {
            var form_border = ParentForm.CurrentStyle.Border;

            var form_x = form_border.Left.GetWidth ();
            var form_y = form_border.Top.GetWidth ();

            var children = Controls.GetAllControls ();
            for (var ci = 0; ci < children.Count; ci++) {
                var control = children[ci];
                if (!control.Visible || control.Width <= 0 || control.Height <= 0)
                    continue;

                var info = new SKImageInfo (control.Width, control.Height, SKImageInfo.PlatformColorType, SKAlphaType.Premul);
                var buffer = control.GetBackBuffer ();

                if (control.NeedsPaint) {
                    using (var canvas = new SKCanvas (buffer)) {
                        var args = new PaintEventArgs (info, canvas, Scaling);

                        control.RaisePaintBackground (args);
                        control.RaisePaint (args);

                        canvas.Flush ();
                    }
                }

                e.Canvas.DrawBitmap (buffer, form_x + control.ScaledLeft, form_y + control.ScaledTop);
            }
        }

        public override bool Visible {
            get => ParentForm != null;
            set { }
        }

        internal bool IsVisibleToUser => ParentForm != null;

        internal Control? SelectedControl {
            get => selected_control;
            set {
                if (selected_control == value)
                    return;

                selected_control?.Deselect ();

                if (value is ControlAdapter)
                    return;

                selected_control = value;
                selected_control?.Select ();
            }
        }

        internal void RaiseParentVisibleChanged (EventArgs e)
        {
            OnParentVisibleChanged (e);
        }
    }
}
