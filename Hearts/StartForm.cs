using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Hearts
{
    public partial class StartForm : Form
    {
        /// <summary>
        /// Image Folder
        /// </summary>
        private string _path = AppDomain.CurrentDomain.BaseDirectory + "Images\\";
            //"d:\\Dropbox\\Hearts\\Images\\";
        /// <summary>
        /// Name of File of Card on hand
        /// <para>0 - Suit, 1 - number of order, 2 - on/off</para>
        /// </summary>
        private string _cardImage = "c{0}_{1}{2}.png";

        private int _currentX = 30;
        private int _startX = 30;
        private int _startY = 10;
        private int _currentY ;
        private int _sizeW=39;
        private int _sizeH=69;
        private int _stepW = 10;
        private int _stepH = 10;
        private List<string> _propertyIndex=new List<string>();
        private List<PictureProperties> _propertyList=new List<PictureProperties>();
        private ContextMenuStrip _menu;
        private int _thisSizeH;
        private int _thisSizeW;
        private decimal _coefResizeH;
        private decimal _coefResizeW;

        public StartForm()
        {
            InitializeComponent();
            this.Load+=new EventHandler(StartForm_Load);
            
        }

        
       

        void StartForm_Load(object sender, EventArgs e)
        {
            this.TopMost = true;
            this.ShowIcon = true;
            

            checkBoxOnTop.Checked = true;
            checkBox1.Checked = true;
            checkBox2.Checked = true;
            checkBox3.Checked = true;
            checkBox4.Checked = true;
            checkBox1.Text = Convert.ToChar(9827) + " "+checkBox1.Text;
            checkBox2.Text = Convert.ToChar(9830) + " " + checkBox2.Text;
            checkBox3.Text = Convert.ToChar(9829) + " " + checkBox3.Text;
            checkBox4.Text = Convert.ToChar(9824) + " " + checkBox4.Text;

            _menu = new ContextMenuStrip();
            _menu.ShowCheckMargin = true;
            _menu.ShowImageMargin = true;

            ToolStripMenuItem menuItem;
            menuItem = new ToolStripMenuItem("Reset");
            menuItem.Click += new EventHandler(Reset);
            _menu.Items.AddRange(new ToolStripItem[] { menuItem });

            ContextMenuStrip = _menu;

            this.Load += new EventHandler(StartForm_Load);
            this.ResizeBegin += new EventHandler(StartForm_ResizeBegin);
            this.ResizeEnd += new EventHandler(StartForm_ResizeEnd);
            this.checkBoxOnTop.CheckedChanged += new EventHandler(checkBoxOnTop_CheckedChanged);
            checkBox1.CheckedChanged += new EventHandler(checkBox1_CheckedChanged);
            checkBox2.CheckedChanged += new EventHandler(checkBox2_CheckedChanged);
            checkBox3.CheckedChanged += new EventHandler(checkBox3_CheckedChanged);
            checkBox4.CheckedChanged += new EventHandler(checkBox4_CheckedChanged);
            StretchImage.Checked = false;

            DrawDeck();

            foreach (Control cntrl in this.Controls)
            {
                if(!(cntrl is PictureBox)) continue;
                cntrl.MouseClick += new MouseEventHandler(cntrl_MouseClick);
            }
        }

        void cntrl_MouseClick(object sender, MouseEventArgs e)
        {
            PictureBox pictureBox = (PictureBox) sender;


            ChangePicture(pictureBox);
        }

        private void ChangePicture(PictureBox pictureBox)
        {
            int i = _propertyIndex.IndexOf(pictureBox.Name);

            
            if (_propertyList[i].IsOn)
            {
                pictureBox.BackgroundImage = new Bitmap(_propertyList[i].FileOff);
            }
            else
            {
                pictureBox.BackgroundImage = new Bitmap(_propertyList[i].FileOn);
            }
            _propertyList[i].IsOn = !_propertyList[i].IsOn;
            if (StretchImage.Checked)
                pictureBox.BackgroundImageLayout = ImageLayout.Stretch;
            else
            {
                pictureBox.BackgroundImageLayout = ImageLayout.Tile;
            }
        }

        /// <summary>
        /// Рисовать колоду
        /// </summary>
        void DrawDeck()
        {
            for (int s = 1; s < 5; s++)
            {
                
                _currentY = _startY;
                for (int c = 1; c < 14; c++)
                {
                    
                    DrawCard(s,c);
                    _currentY += _stepW + _sizeW;
                }
                _currentX += _stepH + _sizeH;
                if (this.Height < _currentX + _sizeH)
                {
                    this.Height = _currentX + _sizeH;
                }
                if (this.Width < _currentY + _sizeW)
                {
                    this.Width = _currentY + _sizeW;
                }
               
            }
            
        }

        /// <summary>
        /// рисовать карту
        /// </summary>
        /// <param name="numberOfOrderSuite"></param>
        /// <param name="numberofOrderCard"></param>
        private void DrawCard(int numberOfOrderSuite, int numberofOrderCard)
        {

            PictureBox pictureBox1 = new PictureBox();

            PictureProperties properties = new PictureProperties();
            properties.Suit = numberOfOrderSuite;
            properties.Card = numberofOrderCard;
            properties.IsOn = true;
            pictureBox1.Tag = properties;
            
            if(!GetFileName(numberOfOrderSuite, numberofOrderCard, properties)) return;
            
            Bitmap image = new Bitmap(properties.FileOn);
            pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(pictureBox1)).BeginInit();
            this.SuspendLayout();
            //pictureBox1.Image = image;
            pictureBox1.BackgroundImage = image;
            if (StretchImage.Checked)
                pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            else
            {
                pictureBox1.BackgroundImageLayout = ImageLayout.Tile;
            }
            pictureBox1.Location = new System.Drawing.Point(_currentY, _currentX);
            pictureBox1.Name = "pictureBox" + numberOfOrderSuite.ToString() + numberofOrderCard.ToString();
            pictureBox1.Size = new System.Drawing.Size(_sizeW, _sizeH);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            this.Controls.Add(pictureBox1);
            ((System.ComponentModel.ISupportInitialize)(pictureBox1)).EndInit();

            _propertyIndex.Add(pictureBox1.Name);
            _propertyList.Add(properties);

            
        }

        /// <summary>
        /// определить имя файла
        /// </summary>
        /// <param name="numberOfOrderSuite"></param>
        /// <param name="numberofOrderCard"></param>
        /// <returns></returns>
        private bool GetFileName(int numberOfOrderSuite, int numberofOrderCard, PictureProperties properties)
        {

            string fileName = _path+string.Format(_cardImage, numberOfOrderSuite, numberofOrderCard, "on");
            properties.FileOn = fileName;
            properties.FileOff = _path + string.Format(_cardImage, numberOfOrderSuite, numberofOrderCard, "off");
            if (File.Exists(fileName)) return true;

            fileName = _path + "NotFound.png";
            if(!File.Exists(fileName))
            {
                label1.ForeColor = Color.Red;
                label1.Visible = true;
                label1.Text = "File Is Not Exists: "+fileName;
                return false;
            }
            properties.FileOn = properties.FileOff = fileName;
            return true;
        }

        internal class PictureProperties
        {
            public int Suit { get; set; }
            public int Card { get; set; }
            public bool IsOn { get; set; }
            public string FileOn { get; set; }
            public string FileOff { get; set; }
            
        }

        private void Reset(object sender, EventArgs e)
        {
            foreach (Control cntrl in this.Controls)
            {
                if (!(cntrl is PictureBox)) continue;

                int i = _propertyIndex.IndexOf(cntrl.Name);
                _propertyList[i].IsOn = false;
                ChangePicture((PictureBox)cntrl);
            }
            checkBox1.Checked = true;
            checkBox2.Checked = true;
            checkBox3.Checked = true;
            checkBox4.Checked = true;
        }

        void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            SuitShowHide(1, checkBox1.Checked);
        }
        void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            SuitShowHide(2, checkBox2.Checked);
        }
        void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            SuitShowHide(3, checkBox3.Checked);
        }
        void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            SuitShowHide(4, checkBox4.Checked);
        }


        private void SuitShowHide(int suit, bool isVisible)
        {
            foreach (Control cntrl in this.Controls)
            {
                if (!(cntrl is PictureBox)) continue;

                int i = _propertyIndex.IndexOf(cntrl.Name);
                if(_propertyList[i].Suit != suit) continue;
                cntrl.Visible = isVisible;
                
            }
        }

        void checkBoxOnTop_CheckedChanged(object sender, EventArgs e)
        {
            this.TopMost = checkBoxOnTop.Checked;
        }



        void StartForm_ResizeBegin(object sender, EventArgs e)
        {
            _thisSizeH = this.Height;
            _thisSizeW = this.Width;
        }

        void StartForm_ResizeEnd(object sender, EventArgs e)
        {

            _coefResizeH = (decimal)Height / (decimal)_thisSizeH;

            _coefResizeW = (decimal)this.Width / (decimal)_thisSizeW;


            foreach (Control cntrl in this.Controls)
            {
                if (!(cntrl is PictureBox)) continue;
                Point old = cntrl.Location;
                if (_coefResizeH != 1)
                {
                    cntrl.Height = (int)Math.Round(cntrl.Height * _coefResizeH, 0);
                }
                if (_coefResizeW != 1)
                {
                    cntrl.Width = (int)Math.Round(cntrl.Width * _coefResizeW, 0);
                }
                int i = _propertyIndex.IndexOf(cntrl.Name);
                int x = (int)(cntrl.Location.Y * _coefResizeH); // +_startX;
                //if (_propertyList[i].Suit == 1)
                //    x = _startX;

                cntrl.Location = new Point(
                    (int)(cntrl.Location.X * _coefResizeW)
                    , x);
            }
        }        
    }

}
