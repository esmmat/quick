using System;
using System.Windows;
using System.Windows.Controls;

namespace QzUI
{
    public class ProportionalWorkflowPanel : Panel
    {
        public static readonly DependencyProperty OverlapProperty =
            DependencyProperty.Register("Overlap", typeof(double), typeof(ProportionalWorkflowPanel),
                new FrameworkPropertyMetadata(20.0, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange));

        public double Overlap
        {
            get => (double)GetValue(OverlapProperty);
            set => SetValue(OverlapProperty, value);
        }

        protected override Size MeasureOverride(Size availableSize)
        {
            if (InternalChildren.Count == 0)
                return new Size(0, 0);

            // First pass: measure all children with infinite width to get their natural size
            double totalNaturalWidth = 0;
            double maxHeight = 0;

            for (int i = 0; i < InternalChildren.Count; i++)
            {
                UIElement child = InternalChildren[i];
                if (child != null)
                {
                    child.Measure(new Size(double.PositiveInfinity, availableSize.Height));
                    totalNaturalWidth += child.DesiredSize.Width;
                    maxHeight = Math.Max(maxHeight, child.DesiredSize.Height);
                }
            }

            // Calculate available width accounting for overlaps
            double availableWidthWithOverlaps = availableSize.Width + (Overlap * (InternalChildren.Count - 1));

            // Second pass: measure with proportional sizing
            if (totalNaturalWidth > 0)
            {
                double scale = availableWidthWithOverlaps / totalNaturalWidth;

                for (int i = 0; i < InternalChildren.Count; i++)
                {
                    UIElement child = InternalChildren[i];
                    if (child != null)
                    {
                        double proportionalWidth = child.DesiredSize.Width * scale;
                        child.Measure(new Size(proportionalWidth, availableSize.Height));
                        maxHeight = Math.Max(maxHeight, child.DesiredSize.Height);
                    }
                }
            }

            return new Size(availableSize.Width, maxHeight);
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            if (InternalChildren.Count == 0)
                return finalSize;

            double x = 0;

            for (int i = 0; i < InternalChildren.Count; i++)
            {
                UIElement child = InternalChildren[i];
                if (child != null)
                {
                    double childWidth = child.DesiredSize.Width;
                    child.Arrange(new Rect(x, 0, childWidth, finalSize.Height));

                    // Move x position accounting for overlap
                    x += childWidth - Overlap;
                }
            }

            return finalSize;
        }
    }
}