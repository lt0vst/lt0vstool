using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation;

namespace lt0vstool.Controls;

public sealed class UniformWrapPanel : Panel
{
    public static readonly DependencyProperty ColumnsProperty = DependencyProperty.Register(
        nameof(Columns), typeof(int), typeof(UniformWrapPanel), new PropertyMetadata(5, OnLayoutChanged));

    public static readonly DependencyProperty SpacingProperty = DependencyProperty.Register(
        nameof(Spacing), typeof(double), typeof(UniformWrapPanel), new PropertyMetadata(8.0, OnLayoutChanged));

    public int Columns
    {
        get => (int)GetValue(ColumnsProperty);
        set => SetValue(ColumnsProperty, value);
    }

    public double Spacing
    {
        get => (double)GetValue(SpacingProperty);
        set => SetValue(SpacingProperty, value);
    }

    private static void OnLayoutChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is UniformWrapPanel panel)
        {
            panel.InvalidateMeasure();
        }
    }

    private double CellWidth(double availableWidth)
    {
        var columns = Math.Max(1, Columns);
        if (double.IsInfinity(availableWidth) || availableWidth <= 0)
        {
            return 184;
        }

        return Math.Max(0, (availableWidth - Spacing * (columns - 1)) / columns);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var columns = Math.Max(1, Columns);
        var cellWidth = CellWidth(availableSize.Width);
        var heights = new double[Children.Count];

        for (var i = 0; i < Children.Count; i++)
        {
            Children[i].Measure(new Size(cellWidth, double.PositiveInfinity));
            heights[i] = Children[i].DesiredSize.Height;
        }

        var total = 0.0;
        for (var rowStart = 0; rowStart < Children.Count; rowStart += columns)
        {
            var rowHeight = 0.0;
            for (var j = rowStart; j < Math.Min(rowStart + columns, Children.Count); j++)
            {
                rowHeight = Math.Max(rowHeight, heights[j]);
            }

            total += rowHeight;
        }

        var rowCount = (int)Math.Ceiling(Children.Count / (double)columns);
        if (rowCount > 1)
        {
            total += Spacing * (rowCount - 1);
        }

        var width = double.IsInfinity(availableSize.Width)
            ? cellWidth * columns + Spacing * (columns - 1)
            : availableSize.Width;
        return new Size(width, total);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var columns = Math.Max(1, Columns);
        var cellWidth = CellWidth(finalSize.Width);
        var y = 0.0;

        for (var rowStart = 0; rowStart < Children.Count; rowStart += columns)
        {
            var rowHeight = 0.0;
            for (var j = rowStart; j < Math.Min(rowStart + columns, Children.Count); j++)
            {
                rowHeight = Math.Max(rowHeight, Children[j].DesiredSize.Height);
            }

            for (var j = rowStart; j < Math.Min(rowStart + columns, Children.Count); j++)
            {
                var col = j - rowStart;
                var x = col * (cellWidth + Spacing);
                Children[j].Arrange(new Rect(x, y, cellWidth, rowHeight));
            }

            y += rowHeight + Spacing;
        }

        return finalSize;
    }
}