using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Controls;

namespace HuffmanWPF_N
{
    public partial class MainWindow : Window
    {
        double minX = double.MaxValue;
        double maxX = double.MinValue;
        double minY = double.MaxValue;
        double maxY = double.MinValue;



        private HuffmanNode? _root;
        private Dictionary<char, string>? _codes;
        private Dictionary<char, int>? _lastFrequency;
        private string? _compressed;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void CompressionNav_Click(object sender, RoutedEventArgs e)
        {
            ShowPage("Compression");
        }

        private void StatisticsNav_Click(object sender, RoutedEventArgs e)
        {
            ShowPage("Statistics");
            DrawSavingsChart();
            DrawFrequencyChart();
        }

        private void ResultsNav_Click(object sender, RoutedEventArgs e)
        {
            ShowPage("Results");
            RedrawTree();
        }
        void CalculatePositions(HuffmanNode node, double x, double y, double offset)
        {
            if (node == null) return;

            node.X = x;
            node.Y = y;

            minX = Math.Min(minX, x);
            maxX = Math.Max(maxX, x);
            minY = Math.Min(minY, y);
            maxY = Math.Max(maxY, y);

            double nextY = y + 60;

            if (node.Left != null)
                CalculatePositions(node.Left, x - offset, nextY, offset / 1.7);

            if (node.Right != null)
                CalculatePositions(node.Right, x + offset, nextY, offset / 1.7);
        }

        private void ShowPage(string page)
        {
            CompressionPage.Visibility = page == "Compression" ? Visibility.Visible : Visibility.Collapsed;
            StatisticsPage.Visibility = page == "Statistics" ? Visibility.Visible : Visibility.Collapsed;
            ResultsPage.Visibility = page == "Results" ? Visibility.Visible : Visibility.Collapsed;

            CompressionNavButton.Style = (Style)FindResource(page == "Compression" ? "ActiveSidebarButton" : "SidebarButton");
            StatisticsNavButton.Style = (Style)FindResource(page == "Statistics" ? "ActiveSidebarButton" : "SidebarButton");
            ResultsNavButton.Style = (Style)FindResource(page == "Results" ? "ActiveSidebarButton" : "SidebarButton");
        }

        private void CompressButton_Click(object sender, RoutedEventArgs e)
        {
            string text = InputTextBox.Text;

            if (string.IsNullOrWhiteSpace(text))
            {
                MessageBox.Show("Please enter text to compress.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var sw = Stopwatch.StartNew();

            var freq = new Dictionary<char, int>();

            foreach (char c in text)
            {
                if (!freq.ContainsKey(c))
                    freq[c] = 0;

                freq[c]++;
            }

            _lastFrequency = freq;
            _root = HuffmanHelper.BuildHuffmanTree(freq);

            _codes = new Dictionary<char, string>();
            HuffmanHelper.GenerateCodes(_root, "", _codes);

            _compressed = HuffmanHelper.Compress(text, _codes);

            sw.Stop();

            CompressedTextBox.Text = _compressed;
            DecompressedTextBox.Text = "";

            int originalBits = text.Length * 8;
            int compressedBits = _compressed.Length;

            OriginalSizeLabel.Text = $"{originalBits} bits";
            CompressedSizeLabel.Text = $"{compressedBits} bits";
            StatsOriginalSizeLabel.Text = $"{originalBits} bits";
            StatsCompressedSizeLabel.Text = $"{compressedBits} bits";

            int saved = originalBits - compressedBits;
            SpaceSavedLabel.Text = $"{saved} bits";

            double entropy = HuffmanHelper.CalculateEntropy(freq, text.Length);
            EntropyLabel.Text = $"{entropy:F3}";

            double percent = originalBits == 0 ? 0 : (1 - (double)compressedBits / originalBits) * 100;
            CompressionBar.Value = Math.Max(0, Math.Min(100, percent));
            CompressionRateLabel.Text = $"Compression Rate: {percent:F2}%";

            double avgLength = 0;

            foreach (var pair in freq)
            {
                double prob = (double)pair.Value / text.Length;
                int codeLen = _codes[pair.Key].Length;
                avgLength += prob * codeLen;
            }

            AvgCodeLengthLabel.Text = $"{avgLength:F3} bits";

            double efficiency = avgLength == 0 ? 0 : entropy / avgLength;
            EfficiencyLabel.Text = $"{efficiency * 100:F2}%";

            double redundancy = 1 - efficiency;
            RedundancyLabel.Text = $"{redundancy * 100:F2}%";

            ProcessingTimeLabel.Text = $"{sw.ElapsedMilliseconds} ms";

            double ratio = compressedBits == 0 ? 0 : (double)originalBits / compressedBits;
            SummaryRatioLabel.Text = $"{ratio:F2} : 1";

            TreeDepthLabel.Text = $"{GetTreeDepth(_root)} levels";

            CodesTextBox.Text = string.Join(Environment.NewLine,
                _codes.Select(x => $"{FormatCharacter(x.Key)} : {x.Value}"));

            DrawSavingsChart();
            DrawFrequencyChart();
            RedrawTree();
        }

        private void DecompressButton_Click(object sender, RoutedEventArgs e)
        {
            if (_root == null || string.IsNullOrEmpty(_compressed))
            {
                MessageBox.Show("Nothing to decompress.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DecompressedTextBox.Text = HuffmanHelper.Decompress(_compressed, _root);
            ShowPage("Results");
            RedrawTree();
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            InputTextBox.Text = "";
            CompressedTextBox.Text = "";
            DecompressedTextBox.Text = "";
            CodesTextBox.Text = "";

            OriginalSizeLabel.Text = "-";
            CompressedSizeLabel.Text = "-";
            StatsOriginalSizeLabel.Text = "-";
            StatsCompressedSizeLabel.Text = "-";
            SpaceSavedLabel.Text = "-";
            EntropyLabel.Text = "-";
            CompressionRateLabel.Text = "Compression Rate: 0%";
            AvgCodeLengthLabel.Text = "-";
            EfficiencyLabel.Text = "-";
            RedundancyLabel.Text = "-";
            ProcessingTimeLabel.Text = "-";
            SummaryRatioLabel.Text = "-";
            TreeDepthLabel.Text = "-";

            CompressionBar.Value = 0;
            SavingsChartCanvas.Children.Clear();
            FrequencyChartCanvas.Children.Clear();
            TreeCanvas.Children.Clear();

            _root = null;
            _codes = null;
            _lastFrequency = null;
            _compressed = null;

            ShowPage("Compression");
        }

        private void AddFolder_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                OpenFolderDialog dialog = new OpenFolderDialog();

                if (dialog.ShowDialog() == true)
                {
                    string[] files = Directory.GetFiles(dialog.FolderName, "*.txt");

                    if (files.Length == 0)
                    {
                        MessageBox.Show("No .txt files found in this folder.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    string combinedText = "";

                    foreach (string file in files)
                    {
                        combinedText += File.ReadAllText(file);
                        combinedText += Environment.NewLine;
                    }

                    InputTextBox.Text = combinedText;
                    ShowPage("Compression");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load folder:\n" + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ImportFile_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                OpenFileDialog dialog = new OpenFileDialog
                {
                    Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*"
                };

                if (dialog.ShowDialog() == true)
                {
                    string fileContent = File.ReadAllText(dialog.FileName);

                    if (string.IsNullOrWhiteSpace(fileContent))
                    {
                        MessageBox.Show("File is empty.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    InputTextBox.Text = fileContent;
                    ShowPage("Compression");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load file:\n" + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveCompressed_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(_compressed) || _codes == null)
                {
                    MessageBox.Show("Please compress text first.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                SaveFileDialog dialog = new SaveFileDialog
                {
                    Filter = "Huffman Files (*.huff)|*.huff",
                    FileName = "compressed.huff"
                };

                if (dialog.ShowDialog() == true)
                {
                    using (BinaryWriter writer = new BinaryWriter(File.Open(dialog.FileName, FileMode.Create)))
                    {
                        writer.Write(_codes.Count);

                        foreach (var pair in _codes)
                        {
                            writer.Write(pair.Key);
                            writer.Write(pair.Value);
                        }

                        byte[] data = HuffmanHelper.BitStringToBytes(_compressed);

                        writer.Write(_compressed.Length);
                        writer.Write(data.Length);
                        writer.Write(data);
                    }

                    MessageBox.Show("Compressed file saved (.huff).", "Saved", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving file:\n" + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadCompressed_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                OpenFileDialog dialog = new OpenFileDialog
                {
                    Filter = "Huffman Files (*.huff)|*.huff"
                };

                if (dialog.ShowDialog() == true)
                {
                    using (BinaryReader reader = new BinaryReader(File.Open(dialog.FileName, FileMode.Open)))
                    {
                        int codeCount = reader.ReadInt32();

                        _codes = new Dictionary<char, string>();

                        for (int i = 0; i < codeCount; i++)
                        {
                            char character = reader.ReadChar();
                            string code = reader.ReadString();

                            _codes[character] = code;
                        }

                        int bitLength = reader.ReadInt32();
                        int byteLength = reader.ReadInt32();
                        byte[] data = reader.ReadBytes(byteLength);

                        _compressed = HuffmanHelper.BytesToBitString(data, bitLength);
                    }

                    _root = HuffmanHelper.BuildTreeFromCodes(_codes);

                    string decompressed = HuffmanHelper.Decompress(_compressed, _root);

                    InputTextBox.Text = decompressed;
                    CompressedTextBox.Text = _compressed;
                    DecompressedTextBox.Text = decompressed;

                    CodesTextBox.Text = string.Join(Environment.NewLine,
                        _codes.Select(x => $"{FormatCharacter(x.Key)} : {x.Value}"));

                    UpdateStatisticsAfterLoad(decompressed);

                    DrawSavingsChart();
                    DrawFrequencyChart();
                    RedrawTree();

                    ShowPage("Results");

                    MessageBox.Show("Compressed file loaded successfully.", "Loaded", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load compressed file:\n" + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveText_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(DecompressedTextBox.Text))
                {
                    MessageBox.Show("There is no decompressed text to save.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                SaveFileDialog dialog = new SaveFileDialog
                {
                    Filter = "Text Files (*.txt)|*.txt",
                    FileName = "decompressed.txt"
                };

                if (dialog.ShowDialog() == true)
                {
                    File.WriteAllText(dialog.FileName, DecompressedTextBox.Text);
                    MessageBox.Show("Text saved successfully.", "Saved", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save text:\n" + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExportReport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SaveFileDialog dialog = new SaveFileDialog
                {
                    Filter = "Text Files (*.txt)|*.txt",
                    FileName = "bitwise-report.txt"
                };

                if (dialog.ShowDialog() == true)
                {
                    string report =
                        "BitWise Huffman Compression Report" + Environment.NewLine +
                        "---------------------------------" + Environment.NewLine +
                        $"Original Size: {OriginalSizeLabel.Text}" + Environment.NewLine +
                        $"Compressed Size: {CompressedSizeLabel.Text}" + Environment.NewLine +
                        $"Space Saved: {SpaceSavedLabel.Text}" + Environment.NewLine +
                        $"Entropy: {EntropyLabel.Text}" + Environment.NewLine +
                        $"Avg Code Length: {AvgCodeLengthLabel.Text}" + Environment.NewLine +
                        $"Efficiency: {EfficiencyLabel.Text}" + Environment.NewLine +
                        $"Redundancy: {RedundancyLabel.Text}" + Environment.NewLine +
                        $"Processing Time: {ProcessingTimeLabel.Text}" + Environment.NewLine +
                        $"Tree Depth: {TreeDepthLabel.Text}" + Environment.NewLine +
                        Environment.NewLine +
                        "Compressed Result:" + Environment.NewLine +
                        CompressedTextBox.Text + Environment.NewLine +
                        Environment.NewLine +
                        "Huffman Codes:" + Environment.NewLine +
                        CodesTextBox.Text + Environment.NewLine +
                        Environment.NewLine +
                        "Decompressed Result:" + Environment.NewLine +
                        DecompressedTextBox.Text;

                    File.WriteAllText(dialog.FileName, report);
                    MessageBox.Show("Report exported successfully.", "Exported", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to export report:\n" + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AboutBitWise_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "BitWise is a WPF desktop app for Huffman compression, decompression, statistics, and visualization.",
                "About BitWise",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void UpdateStatisticsAfterLoad(string decompressed)
        {
            if (string.IsNullOrEmpty(decompressed) || string.IsNullOrEmpty(_compressed))
                return;

            var freq = new Dictionary<char, int>();

            foreach (char c in decompressed)
            {
                if (!freq.ContainsKey(c))
                    freq[c] = 0;

                freq[c]++;
            }

            _lastFrequency = freq;

            int originalBits = decompressed.Length * 8;
            int compressedBits = _compressed.Length;

            OriginalSizeLabel.Text = $"{originalBits} bits";
            CompressedSizeLabel.Text = $"{compressedBits} bits";
            StatsOriginalSizeLabel.Text = $"{originalBits} bits";
            StatsCompressedSizeLabel.Text = $"{compressedBits} bits";

            int saved = originalBits - compressedBits;
            SpaceSavedLabel.Text = $"{saved} bits";

            double entropy = HuffmanHelper.CalculateEntropy(freq, decompressed.Length);
            EntropyLabel.Text = $"{entropy:F3}";

            double percent = originalBits == 0 ? 0 : (1 - (double)compressedBits / originalBits) * 100;
            CompressionBar.Value = Math.Max(0, Math.Min(100, percent));
            CompressionRateLabel.Text = $"Compression Rate: {percent:F2}%";

            double avgLength = 0;

            if (_codes != null)
            {
                foreach (var pair in freq)
                {
                    double prob = (double)pair.Value / decompressed.Length;
                    int codeLen = _codes[pair.Key].Length;
                    avgLength += prob * codeLen;
                }
            }

            AvgCodeLengthLabel.Text = $"{avgLength:F3} bits";

            double efficiency = avgLength == 0 ? 0 : entropy / avgLength;
            EfficiencyLabel.Text = $"{efficiency * 100:F2}%";

            double redundancy = 1 - efficiency;
            RedundancyLabel.Text = $"{redundancy * 100:F2}%";

            ProcessingTimeLabel.Text = "-";

            double ratio = compressedBits == 0 ? 0 : (double)originalBits / compressedBits;
            SummaryRatioLabel.Text = $"{ratio:F2} : 1";
            TreeDepthLabel.Text = $"{GetTreeDepth(_root)} levels";
        }

        private void DrawSavingsChart()
        {
            SavingsChartCanvas.Children.Clear();

            if (StatsOriginalSizeLabel.Text == "-" || StatsCompressedSizeLabel.Text == "-")
                return;

            double width = SavingsChartCanvas.Width;
            double height = SavingsChartCanvas.Height;

            double cx = width / 2;
            double cy = height / 2;
            double r = 44;
            double innerR = 25;

            int original = ExtractNumber(StatsOriginalSizeLabel.Text);
            int compressed = ExtractNumber(StatsCompressedSizeLabel.Text);

            if (original == 0)
                return;

            double saved = original - compressed;
            if (saved < 0)
                saved = 0;

            double savedAngle = saved / original * 360;
            double compressedAngle = 360 - savedAngle;

            DrawDonutSlice(cx, cy, r, innerR, -90, savedAngle,
                new LinearGradientBrush(
                    Color.FromRgb(109, 93, 246),
                    Color.FromRgb(236, 72, 153),
                    45));

            DrawDonutSlice(cx, cy, r, innerR, -90 + savedAngle, compressedAngle,
                new SolidColorBrush(Color.FromRgb(31, 41, 55)));

            double percent = saved / original * 100;

            TextBlock percentText = new TextBlock
            {
                Text = $"{percent:F0}%",
                Foreground = Brushes.White,
                FontSize = 13,
                FontWeight = FontWeights.Bold
            };

            percentText.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            Canvas.SetLeft(percentText, cx - percentText.DesiredSize.Width / 2);
            Canvas.SetTop(percentText, cy - 10);
            SavingsChartCanvas.Children.Add(percentText);

            TextBlock savedLabel = new TextBlock
            {
                Text = "saved",
                Foreground = new SolidColorBrush(Color.FromRgb(209, 213, 219)),
                FontSize = 9
            };

            savedLabel.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            Canvas.SetLeft(savedLabel, cx - savedLabel.DesiredSize.Width / 2);
            Canvas.SetTop(savedLabel, cy + 8);
            SavingsChartCanvas.Children.Add(savedLabel);
        }

        private void DrawDonutSlice(double cx, double cy, double outerR, double innerR, double startAngle, double angle, Brush fill)
        {
            if (angle <= 0)
                return;

            if (angle >= 360)
                angle = 359.99;

            double startRad = startAngle * Math.PI / 180;
            double endRad = (startAngle + angle) * Math.PI / 180;

            Point outerStart = new Point(cx + outerR * Math.Cos(startRad), cy + outerR * Math.Sin(startRad));
            Point outerEnd = new Point(cx + outerR * Math.Cos(endRad), cy + outerR * Math.Sin(endRad));

            Point innerStart = new Point(cx + innerR * Math.Cos(endRad), cy + innerR * Math.Sin(endRad));
            Point innerEnd = new Point(cx + innerR * Math.Cos(startRad), cy + innerR * Math.Sin(startRad));

            bool isLargeArc = angle > 180;

            PathFigure figure = new PathFigure
            {
                StartPoint = outerStart,
                IsClosed = true
            };

            figure.Segments.Add(new ArcSegment(outerEnd, new Size(outerR, outerR), 0, isLargeArc, SweepDirection.Clockwise, true));
            figure.Segments.Add(new LineSegment(innerStart, true));
            figure.Segments.Add(new ArcSegment(innerEnd, new Size(innerR, innerR), 0, isLargeArc, SweepDirection.Counterclockwise, true));

            PathGeometry geometry = new PathGeometry();
            geometry.Figures.Add(figure);

            System.Windows.Shapes.Path path = new System.Windows.Shapes.Path
            {
                Fill = fill,
                Data = geometry
            };

            SavingsChartCanvas.Children.Add(path);
        }

        private void DrawTreeScaled(HuffmanNode? node, double x, double y, double offset, double verticalSpacing)
        {
            if (node == null)
                return;

            if (node.Left != null)
            {
                DrawLine(x, y, x - offset, y + verticalSpacing);
                DrawTreeScaled(node.Left, x - offset, y + verticalSpacing, offset / 1.6, verticalSpacing);
            }

            if (node.Right != null)
            {
                DrawLine(x, y, x + offset, y + verticalSpacing);
                DrawTreeScaled(node.Right, x + offset, y + verticalSpacing, offset / 1.6, verticalSpacing);
            }

            Ellipse circle = new Ellipse
            {
                Width = 18,
                Height = 18,
                Stroke = node.IsLeaf()
                    ? new SolidColorBrush(Color.FromRgb(34, 197, 94))
                    : new SolidColorBrush(Color.FromRgb(236, 72, 153)),
                StrokeThickness = 2,
                Fill = new SolidColorBrush(Color.FromRgb(31, 41, 55))
            };

            Canvas.SetLeft(circle, x - 9);
            Canvas.SetTop(circle, y - 9);
            TreeCanvas.Children.Add(circle);

            TextBlock text = new TextBlock
            {
                Text = node.IsLeaf() ? FormatCharacterShort(node.Character) : node.Frequency.ToString(),
                Foreground = Brushes.White,
                FontSize = 7
            };

            text.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            Canvas.SetLeft(text, x - text.DesiredSize.Width / 2);
            Canvas.SetTop(text, y - text.DesiredSize.Height / 2);
            TreeCanvas.Children.Add(text);
        }

        private int ExtractNumber(string text)
        {
            string number = new string(text.Where(char.IsDigit).ToArray());

            if (string.IsNullOrEmpty(number))
                return 0;

            return int.Parse(number);
        }

        private void DrawFrequencyChart()
        {
            FrequencyChartCanvas.Children.Clear();

            if (_lastFrequency == null || _lastFrequency.Count == 0)
                return;

            var data = _lastFrequency
                .OrderByDescending(x => x.Value)
                .Take(8)
                .ToList();

            double height = FrequencyChartCanvas.Height;
            if (height <= 0)
                height = 125;

            int max = data.Max(x => x.Value);
            double barWidth = 20;
            double gap = 9;

            
            double totalWidth = data.Count * barWidth + (data.Count - 1) * gap;

            
            double canvasWidth = FrequencyChartCanvas.ActualWidth;
            if (canvasWidth == 0)
                canvasWidth = FrequencyChartCanvas.Width;

            double startX = (canvasWidth - totalWidth) / 2;

            double maxBarHeight = height - 42;

            for (int i = 0; i < data.Count; i++)
            {
                double barHeight = ((double)data[i].Value / max) * maxBarHeight;
                double x = startX + i * (barWidth + gap);
                double y = height - barHeight - 24;

                Rectangle bar = new Rectangle
                {
                    Width = barWidth,
                    Height = barHeight,
                    RadiusX = 4,
                    RadiusY = 4,
                    Fill = new LinearGradientBrush(
                        Color.FromRgb(109, 93, 246),
                        Color.FromRgb(236, 72, 153),
                        90)
                };

                Canvas.SetLeft(bar, x);
                Canvas.SetTop(bar, y);
                FrequencyChartCanvas.Children.Add(bar);

                TextBlock label = new TextBlock
                {
                    Text = FormatCharacterShort(data[i].Key),
                    FontSize = 9,
                    Foreground = Brushes.White
                };

                Canvas.SetLeft(label, x + 6);
                Canvas.SetTop(label, height - 18);
                FrequencyChartCanvas.Children.Add(label);
            }
        }

       
        private void RedrawTree()
        {
            TreeCanvas.Children.Clear();

            if (_root == null)
                return;

            double baseWidth = 900;
            double baseHeight = 520;

            Canvas drawingCanvas = new Canvas
            {
                Width = baseWidth,
                Height = baseHeight
            };

            TreeCanvas.Children.Add(drawingCanvas);


            DrawTreeAuto(_root, drawingCanvas, baseWidth / 2, 30, baseWidth / 4, 48);

            double scaleX = TreeCanvas.Width / baseWidth;
            double scaleY = TreeCanvas.Height / baseHeight;
            double scale = Math.Min(scaleX, scaleY);

            drawingCanvas.RenderTransform = new ScaleTransform(scale, scale);
        }

        private void DrawTreeFitted(HuffmanNode node, double scale, double offsetX, double offsetY)
        {
            if (node == null)
                return;

            double x = (node.X - minX) * scale + offsetX;
            double y = (node.Y - minY) * scale + offsetY;

            if (node.Left != null)
            {
                double childX = (node.Left.X - minX) * scale + offsetX;
                double childY = (node.Left.Y - minY) * scale + offsetY;

                DrawLine(x, y, childX, childY);
                DrawTreeFitted(node.Left, scale, offsetX, offsetY);
            }

            if (node.Right != null)
            {
                double childX = (node.Right.X - minX) * scale + offsetX;
                double childY = (node.Right.Y - minY) * scale + offsetY;

                DrawLine(x, y, childX, childY);
                DrawTreeFitted(node.Right, scale, offsetX, offsetY);
            }

            Ellipse circle = new Ellipse
            {
                Width = 20,
                Height = 20,
                Stroke = node.IsLeaf()
                    ? new SolidColorBrush(Color.FromRgb(34, 197, 94))
                    : new SolidColorBrush(Color.FromRgb(236, 72, 153)),
                StrokeThickness = 2,
                Fill = new SolidColorBrush(Color.FromRgb(31, 41, 55))
            };

            Canvas.SetLeft(circle, x - 10);
            Canvas.SetTop(circle, y - 10);
            TreeCanvas.Children.Add(circle);

            TextBlock text = new TextBlock
            {
                Text = node.IsLeaf() ? FormatCharacterShort(node.Character) : node.Frequency.ToString(),
                Foreground = Brushes.White,
                FontSize = 8,
                FontWeight = FontWeights.SemiBold
            };

            text.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            Canvas.SetLeft(text, x - text.DesiredSize.Width / 2);
            Canvas.SetTop(text, y - text.DesiredSize.Height / 2);
            TreeCanvas.Children.Add(text);
        }

        private void DrawTreeAuto(HuffmanNode? node, Canvas canvas, double x, double y, double offset, double levelGap)
        {
            if (node == null)
                return;

            if (node.Left != null)
            {
                DrawLineOnCanvas(canvas, x, y, x - offset, y + levelGap);
                DrawTreeAuto(node.Left, canvas, x - offset, y + levelGap, offset / 1.7, levelGap);
            }

            if (node.Right != null)
            {
                DrawLineOnCanvas(canvas, x, y, x + offset, y + levelGap);
                DrawTreeAuto(node.Right, canvas, x + offset, y + levelGap, offset / 1.7, levelGap);
            }

            Ellipse circle = new Ellipse
            {
                Width = 20,
                Height = 20,
                Stroke = node.IsLeaf()
                    ? new SolidColorBrush(Color.FromRgb(34, 197, 94))
                    : new SolidColorBrush(Color.FromRgb(236, 72, 153)),
                StrokeThickness = 2,
                Fill = new SolidColorBrush(Color.FromRgb(31, 41, 55))
            };

            Canvas.SetLeft(circle, x - 10);
            Canvas.SetTop(circle, y - 10);
            canvas.Children.Add(circle);

            TextBlock text = new TextBlock
            {
                Text = node.IsLeaf() ? FormatCharacterShort(node.Character) : node.Frequency.ToString(),
                Foreground = Brushes.White,
                FontSize = 8,
                FontWeight = FontWeights.SemiBold
            };

            text.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            Canvas.SetLeft(text, x - text.DesiredSize.Width / 2);
            Canvas.SetTop(text, y - text.DesiredSize.Height / 2);
            canvas.Children.Add(text);
        }
        private void DrawLineOnCanvas(Canvas canvas, double x1, double y1, double x2, double y2)
        {
            Line line = new Line
            {
                X1 = x1,
                Y1 = y1,
                X2 = x2,
                Y2 = y2,
                Stroke = new SolidColorBrush(Color.FromRgb(75, 85, 99)),
                StrokeThickness = 1
            };

            canvas.Children.Add(line);
        }
        private void DrawTree(HuffmanNode? node, double x, double y, double offset)
        {
            if (node == null)
                return;

            if (node.Left != null)
            {

                DrawLine(x, y, x - offset, y + 55);
                DrawTree(node.Left, x - offset, y + 55, offset / 1.55);
            }

            if (node.Right != null)
            {

                DrawLine(x, y, x + offset, y + 55);
                DrawTree(node.Right, x + offset, y + 55, offset / 1.55);
            }

            Ellipse circle = new Ellipse
            {
                Width = 24,
                Height = 24,
                Stroke = node.IsLeaf()
                    ? new SolidColorBrush(Color.FromRgb(34, 197, 94))
                    : new SolidColorBrush(Color.FromRgb(236, 72, 153)),
                StrokeThickness = 2,
                Fill = new SolidColorBrush(Color.FromRgb(31, 41, 55))
            };

            Canvas.SetLeft(circle, x - 12);
            Canvas.SetTop(circle, y - 12);
            TreeCanvas.Children.Add(circle);

            TextBlock text = new TextBlock
            {
                Text = node.IsLeaf() ? FormatCharacterShort(node.Character) : node.Frequency.ToString(),
                Foreground = Brushes.White,
                FontSize = 8,
                FontWeight = FontWeights.SemiBold
            };

            text.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            Canvas.SetLeft(text, x - text.DesiredSize.Width / 2);
            Canvas.SetTop(text, y - text.DesiredSize.Height / 2);
            TreeCanvas.Children.Add(text);
        }

        private void DrawLine(double x1, double y1, double x2, double y2)
        {
            Line line = new Line
            {
                X1 = x1,
                Y1 = y1,
                X2 = x2,
                Y2 = y2,
                Stroke = new SolidColorBrush(Color.FromRgb(75, 85, 99)),
                StrokeThickness = 1
            };

            TreeCanvas.Children.Add(line);
        }

        private int GetTreeDepth(HuffmanNode? node)
        {
            if (node == null)
                return 0;

            int leftDepth = GetTreeDepth(node.Left);
            int rightDepth = GetTreeDepth(node.Right);

            return Math.Max(leftDepth, rightDepth) + 1;
        }

        private string FormatCharacter(char c)
        {
            return c switch
            {
                ' ' => "[space]",
                '\n' => "[newline]",
                '\r' => "[return]",
                '\t' => "[tab]",
                _ => c.ToString()
            };
        }

        private string FormatCharacterShort(char c)
        {
            return c switch
            {
                ' ' => "sp",
                '\n' => "\\n",
                '\r' => "\\r",
                '\t' => "\\t",
                _ => c.ToString()
            };
        }
    }
}