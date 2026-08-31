using System.Windows;
using System.Windows.Controls;

namespace AGILEBULL_LaserAttachMachine.Common
{
    /// <summary>
    /// 支持圆角的按钮控件。通过 <see cref="Radius"/> 控制边框圆角。
    /// </summary>
    public class RaduisButton : Button
    {


        public CornerRadius Radius
        {
            get { return (CornerRadius)GetValue(RadiusProperty); }
            set { SetValue(RadiusProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Radius.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty RadiusProperty =
            DependencyProperty.Register("Radius", typeof(CornerRadius), typeof(RaduisButton), new PropertyMetadata(new CornerRadius(5)));


    }
}
