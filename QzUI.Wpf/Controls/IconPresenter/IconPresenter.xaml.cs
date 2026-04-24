using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace QzUI
{
    public partial class IconPresenter : UserControl
    {
        /// <summary>
        /// Identifies the <see cref="IconType"/> dependency property.
        /// </summary>
        /// <remarks>
        /// This property controls which icon representation is displayed and determines which of the following properties are active:
        /// <list type="bullet">
        /// <item><description><see cref="IconPresenterType.Glyph"/>: Uses the <see cref="Glyph"/> property with a custom font.</description></item>
        /// <item><description><see cref="IconPresenterType.UnicodeGlyph"/>: Uses the <see cref="Glyph"/> property with a Unicode character.</description></item>
        /// <item><description><see cref="IconPresenterType.Image"/>: Uses the <see cref="Source"/> property to display an image.</description></item>
        /// <item><description><see cref="IconPresenterType.Vector"/>: Uses the <see cref="VectorData"/> property to display a vector path.</description></item>
        /// <item><description><see cref="IconPresenterType.Loading"/>: Displays a loading spinner (no additional data required).</description></item>
        /// </list>
        /// When this property changes, the visibility of the corresponding UI elements is automatically updated.
        /// </remarks>
        public static readonly DependencyProperty IconTypeProperty =
            DependencyProperty.Register(
                nameof(IconType),
                typeof(IconPresenterType),
                typeof(IconPresenter),
                new PropertyMetadata(IconPresenterType.Glyph, OnIconTypeChanged));

        /// <summary>
        /// Identifies the <see cref="Glyph"/> dependency property.
        /// </summary>
        /// <remarks>
        /// This property is used when <see cref="IconType"/> is set to either <see cref="IconPresenterType.Glyph"/> or <see cref="IconPresenterType.UnicodeGlyph"/>.
        /// The glyph character value is ignored when <see cref="IconType"/> is set to other values.
        /// </remarks>
        public static readonly DependencyProperty GlyphProperty =
            DependencyProperty.Register(
                nameof(Glyph),
                typeof(string),
                typeof(IconPresenter),
                new PropertyMetadata(string.Empty));

        /// <summary>
        /// Identifies the <see cref="Source"/> dependency property.
        /// </summary>
        /// <remarks>
        /// This property is used when <see cref="IconType"/> is set to <see cref="IconPresenterType.Image"/>.
        /// The image source is ignored when <see cref="IconType"/> is set to other values.
        /// </remarks>
        public static readonly DependencyProperty SourceProperty =
            DependencyProperty.Register(
                nameof(Source),
                typeof(ImageSource),
                typeof(IconPresenter),
                new PropertyMetadata(null));

        /// <summary>
        /// Identifies the <see cref="VectorData"/> dependency property.
        /// </summary>
        /// <remarks>
        /// This property is used when <see cref="IconType"/> is set to <see cref="IconPresenterType.Vector"/>.
        /// The vector geometry data is ignored when <see cref="IconType"/> is set to other values.
        /// </remarks>
        public static readonly DependencyProperty VectorDataProperty =
            DependencyProperty.Register(
                nameof(VectorData),
                typeof(Geometry),
                typeof(IconPresenter),
                new PropertyMetadata(null));

        /// <summary>
        /// Gets or sets the type of icon to display.
        /// </summary>
        /// <remarks>
        /// This property determines which icon representation is shown. When changed, the appropriate UI elements are shown or hidden based on the selected type.
        /// </remarks>
        public IconPresenterType IconType
        {
            get { return (IconPresenterType)this.GetValue(IconTypeProperty); }
            set { this.SetValue(IconTypeProperty, value); }
        }

        /// <summary>
        /// Gets or sets a glyph character used for <see cref="IconPresenterType.Glyph"/> and <see cref="IconPresenterType.UnicodeGlyph"/>.
        /// </summary>
        /// <remarks>
        /// This property is only relevant when <see cref="IconType"/> is set to <see cref="IconPresenterType.Glyph"/> or <see cref="IconPresenterType.UnicodeGlyph"/>.
        /// Setting this property when other icon types are active has no visual effect.
        /// </remarks>
        public string Glyph
        {
            get { return (string)this.GetValue(GlyphProperty); }
            set { this.SetValue(GlyphProperty, value); }
        }

        /// <summary>
        /// Gets or sets the image source to display.
        /// </summary>
        /// <remarks>
        /// This property is only relevant when <see cref="IconType"/> is set to <see cref="IconPresenterType.Image"/>.
        /// Setting this property when other icon types are active has no visual effect.
        /// </remarks>
        public ImageSource Source
        {
            get { return (ImageSource)this.GetValue(SourceProperty); }
            set { this.SetValue(SourceProperty, value); }
        }

        /// <summary>
        /// Gets or sets the vector geometry data to display.
        /// </summary>
        /// <remarks>
        /// This property is only relevant when <see cref="IconType"/> is set to <see cref="IconPresenterType.Vector"/>.
        /// Setting this property when other icon types are active has no visual effect.
        /// </remarks>
        public Geometry VectorData
        {
            get { return (Geometry)this.GetValue(VectorDataProperty); }
            set { this.SetValue(VectorDataProperty, value); }
        }

        public IconPresenter()
        {
            this.InitializeComponent();
            this.UpdateVisibility(this.IconType);
        }

        private static void OnIconTypeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is IconPresenter icon)
            {
                var iconType = (IconPresenterType)e.NewValue;
                icon.UpdateVisibility(iconType);
            }
        }

        private void UpdateVisibility(IconPresenterType iconType)
        {
            if (this.PART_GlyphTextBlock == null || this.PART_UnicodeGlyphTextBlock == null)
            {
                return;
            }

            this.PART_GlyphTextBlock.Visibility = iconType == IconPresenterType.Glyph
                ? Visibility.Visible
                : Visibility.Collapsed;

            this.PART_UnicodeGlyphTextBlock.Visibility = iconType == IconPresenterType.UnicodeGlyph
                ? Visibility.Visible
                : Visibility.Collapsed;

            this.PART_Image.Visibility = iconType == IconPresenterType.Image
                ? Visibility.Visible
                : Visibility.Collapsed;

            this.PART_VectorPath.Visibility = iconType == IconPresenterType.Vector
                ? Visibility.Visible
                : Visibility.Collapsed;

            this.PART_LoadingSpinner.Visibility = iconType == IconPresenterType.Loading
                ? Visibility.Visible
                : Visibility.Collapsed;
        }
    }
}
