using System;
using System.Windows;
using System.Windows.Controls;

namespace QzUI
{
    public class StretchedWrapPanel : Panel
    {
        public static readonly DependencyProperty StretchProportionallyProperty =
            DependencyProperty.Register("StretchProportionally", typeof(bool), typeof(StretchedWrapPanel),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange));

        public static readonly DependencyProperty SingleLineProperty =
            DependencyProperty.Register("SingleLine", typeof(bool), typeof(StretchedWrapPanel),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange));

        public bool StretchProportionally
        {
            get => (bool)GetValue(StretchProportionallyProperty);
            set => SetValue(StretchProportionallyProperty, value);
        }

        public bool SingleLine
        {
            get => (bool)GetValue(SingleLineProperty);
            set => SetValue(SingleLineProperty, value);
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            Size currentLineSize = default(Size);
            int firstIndexInLine = 0;
            double accumulatedHeight = 0.0;

            for (int currentIndex = 0; currentIndex < InternalChildren.Count; currentIndex++)
            {
                UIElement child = InternalChildren[currentIndex];
                if (child != null)
                {
                    if (!SingleLine && RequiredWidth(firstIndexInLine, currentIndex) > finalSize.Width)
                    {
                        ArrangeLine(accumulatedHeight, currentLineSize.Height, firstIndexInLine, currentIndex, finalSize.Width);
                        accumulatedHeight += currentLineSize.Height;
                        currentLineSize = child.DesiredSize;

                        if (child.DesiredSize.Width > finalSize.Width)
                        {
                            ArrangeLine(accumulatedHeight, child.DesiredSize.Height, currentIndex, ++currentIndex, finalSize.Width);
                            accumulatedHeight += currentLineSize.Height;
                            currentLineSize = default(Size);
                        }
                        firstIndexInLine = currentIndex;
                    }
                    else
                    {
                        currentLineSize.Width += child.DesiredSize.Width;
                        currentLineSize.Height = Math.Max(child.DesiredSize.Height, currentLineSize.Height);
                    }
                }
            }

            if (firstIndexInLine < InternalChildren.Count)
            {
                ArrangeLine(accumulatedHeight, currentLineSize.Height, firstIndexInLine, InternalChildren.Count, finalSize.Width);
            }

            return finalSize;
        }

        protected override Size MeasureOverride(Size availableSize)
        {
            Size currentLineSize = default(Size);
            Size panelSize = default(Size);
            int firstIndexInLine = 0;

            for (int currentIndex = 0; currentIndex < InternalChildren.Count; currentIndex++)
            {
                UIElement child = InternalChildren[currentIndex];
                if (child != null)
                {
                    if (SingleLine)
                    {
                        
                        double childWidth = double.IsInfinity(availableSize.Width)
                            ? availableSize.Width
                            : availableSize.Width / InternalChildren.Count;
                        child.Measure(new Size(childWidth, availableSize.Height));
                        currentLineSize.Width += child.DesiredSize.Width;
                        currentLineSize.Height = Math.Max(child.DesiredSize.Height, currentLineSize.Height);
                    }
                    else
                    {
                        child.Measure(availableSize);

                        if (RequiredWidth(firstIndexInLine, currentIndex) > availableSize.Width)
                        {
                            panelSize.Width = Math.Max(currentLineSize.Width, panelSize.Width);
                            panelSize.Height += currentLineSize.Height;
                            currentLineSize = child.DesiredSize;

                            if (child.DesiredSize.Width > availableSize.Width)
                            {
                                panelSize.Width = Math.Max(child.DesiredSize.Width, panelSize.Width);
                                panelSize.Height += child.DesiredSize.Height;
                                currentLineSize = default(Size);
                            }
                            firstIndexInLine = currentIndex;
                        }
                        else
                        {
                            currentLineSize.Width += child.DesiredSize.Width;
                            currentLineSize.Height = Math.Max(child.DesiredSize.Height, currentLineSize.Height);
                        }
                    }
                }
            }

            panelSize.Width = Math.Max(currentLineSize.Width, panelSize.Width);
            panelSize.Height += currentLineSize.Height;
            return panelSize;
        }

        private void ArrangeLine(double y, double lineHeight, int startIndex, int endIndex, double availableWidth)
        {
            if (StretchProportionally)
            {
                ArrangeLineProportionally(y, lineHeight, startIndex, endIndex, availableWidth);
            }
            else
            {
                ArrangeLineEvenly(y, lineHeight, startIndex, endIndex, availableWidth);
            }
        }

        private void ArrangeLineEvenly(double y, double lineHeight, int startIndex, int endIndex, double availableWidth)
        {
            double itemWidth = availableWidth / Math.Max(1, endIndex - startIndex);
            double x = 0.0;
            UIElementCollection children = InternalChildren;

            for (int i = startIndex; i < endIndex; i++)
            {
                UIElement child = children[i];
                if (child != null)
                {
                    child.Arrange(new Rect(x, y, itemWidth, lineHeight));
                    x += itemWidth;
                }
            }
        }

        private void ArrangeLineProportionally(double y, double lineHeight, int startIndex, int endIndex, double availableWidth)
        {
            double totalWidth = 0.0;
            for (int i = startIndex; i < endIndex; i++)
            {
                totalWidth += InternalChildren[i].DesiredSize.Width;
            }

            if (totalWidth > 0.0)
            {
                double x = 0.0;
                double stretchFactor = availableWidth / totalWidth;

                for (int j = startIndex; j < endIndex; j++)
                {
                    UIElement child = InternalChildren[j];
                    if (child != null)
                    {
                        double stretchedWidth = child.DesiredSize.Width * stretchFactor;
                        child.Arrange(new Rect(x, y, stretchedWidth, lineHeight));
                        x += stretchedWidth;
                    }
                }
            }
        }

        private double RequiredWidth(int startIndex, int endIndex)
        {
            if (!StretchProportionally)
            {
                return RequiredWidthWhenEvenlyDistributed(startIndex, endIndex);
            }
            return RequiredWidthWhenProportionallyStreched(startIndex, endIndex);
        }

        private double RequiredWidthWhenProportionallyStreched(int startIndex, int endIndex)
        {
            double requiredWidth = 0.0;
            for (int i = startIndex; i <= endIndex; i++)
            {
                requiredWidth += InternalChildren[i].DesiredSize.Width;
            }
            return requiredWidth;
        }

        private double RequiredWidthWhenEvenlyDistributed(int startIndex, int endIndex)
        {
            double maxWidth = 0.0;
            for (int i = startIndex; i <= endIndex; i++)
            {
                maxWidth = Math.Max(maxWidth, InternalChildren[i].DesiredSize.Width);
            }
            return maxWidth * (endIndex - startIndex + 1);
        }
    }
}
