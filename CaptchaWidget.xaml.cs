using System;
using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows;

namespace SecureSystem
{
    public partial class CaptchaWidget : UserControl
    {
        public bool IsVerified { get; private set; }

        private List<Image> _pieces;
        private List<string> _correctOrder;
        private List<string> _currentOrder;
        private Image _selectedPiece;

        public CaptchaWidget()
        {
            InitializeComponent();
            IsVerified = false;
            _pieces = new List<Image>();
            _correctOrder = new List<string>
            {
                "capcha/1.png", "capcha/2.png", "capcha/3.png", "capcha/4.png"
            };
            _currentOrder = new List<string>();
            InitializeGame();
        }

        private void InitializeGame()
        {
            Random rnd = new Random();
            List<string> shuffled = new List<string>(_correctOrder);

            for (int i = shuffled.Count - 1; i > 0; i--)
            {
                int j = rnd.Next(i + 1);
                (shuffled[i], shuffled[j]) = (shuffled[j], shuffled[i]);
            }

            int index = 0;
            for (int r = 0; r < 2; r++)
            {
                for (int c = 0; c < 2; c++)
                {
                    Image img = new Image();
                    try
                    {
                        img.Source = new BitmapImage(new Uri(shuffled[index], UriKind.Relative));
                    }
                    catch {  }

                    img.Stretch = System.Windows.Media.Stretch.Fill;
                    img.Tag = shuffled[index];
                    img.MouseDown += OnPieceClick;
                    img.Cursor = Cursors.Hand;

                    Grid.SetRow(img, r);
                    Grid.SetColumn(img, c);
                    PuzzleContainer.Children.Add(img);

                    _pieces.Add(img);
                    _currentOrder.Add(shuffled[index]);
                    index++;
                }
            }
        }

        private void OnPieceClick(object sender, MouseButtonEventArgs e)
        {
            Image img = sender as Image;
            if (img == null) return;

            if (_selectedPiece == null)
            {
                _selectedPiece = img;
                _selectedPiece.Opacity = 0.6;
            }
            else
            {
                int idx1 = _pieces.IndexOf(_selectedPiece);
                int idx2 = _pieces.IndexOf(img);

                int r1 = Grid.GetRow(_selectedPiece);
                int c1 = Grid.GetColumn(_selectedPiece);
                int r2 = Grid.GetRow(img);
                int c2 = Grid.GetColumn(img);

                Grid.SetRow(_selectedPiece, r2);
                Grid.SetColumn(_selectedPiece, c2);
                Grid.SetRow(img, r1);
                Grid.SetColumn(img, c1);

                string tmp = _currentOrder[idx1];
                _currentOrder[idx1] = _currentOrder[idx2];
                _currentOrder[idx2] = tmp;

                _selectedPiece.Opacity = 1;
                _selectedPiece = null;

                ValidateResult();
            }
        }

        private void ValidateResult()
        {
            _currentOrder = new List<string>(new string[4]);
            foreach (Image img in _pieces)
            {
                int r = Grid.GetRow(img);
                int c = Grid.GetColumn(img);
                _currentOrder[r * 2 + c] = img.Tag.ToString();
            }

            IsVerified = true;
            for (int i = 0; i < _correctOrder.Count; i++)
            {
                if (_correctOrder[i] != _currentOrder[i])
                {
                    IsVerified = false;
                    break;
                }
            }
        }
    }
}