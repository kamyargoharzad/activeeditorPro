using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace activeeditorPro
{
    public partial class Form1 : Form
    {
        float contrast = 0;
        Bitmap newbitmap;

        public Form1()
        {
            InitializeComponent();
        }

        private void fToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (pictureBox2.Image == null)
                saveToolStripMenuItem.Enabled = false;
            else
                saveToolStripMenuItem.Enabled = true;

        }

        private void label1_Click(object sender, EventArgs e)
        {
            panel16.Visible = true;
            panel21.Visible = false;


            panel13.BackColor = pictureBox2.BackColor;
        }

        private void panel10_Paint(object sender, PaintEventArgs e)
        {

        }

        private void efacte(object sender, EventArgs e)
        {

        }

        private void efect(object sender, EventArgs e)
        {
            panel21.Visible = true;


        }

        private void panel20_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lite(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            panel19.Visible = false;
            pictureBox1.Image = pictureBox4.Image;

            pictureBox7.Image = pictureBox4.Image;
        }

        private void label2_Click(object sender, EventArgs e)
        {



            panel19.Visible = true;




        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void panel21_Paint(object sender, PaintEventArgs e)
        {

        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {

        }

        private void trackBar2_Scroll(object sender, EventArgs e)
        {

        }

        private void panel40_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void label18_Click(object sender, EventArgs e)
        {
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
        }

        private void label17_Click(object sender, EventArgs e)
        {
            pictureBox2.SizeMode = PictureBoxSizeMode.Normal;
        }

        private void label16_Click(object sender, EventArgs e)
        {
            pictureBox2.SizeMode = PictureBoxSizeMode.AutoSize;
        }

        private void label15_Click(object sender, EventArgs e)
        {
            pictureBox2.SizeMode = PictureBoxSizeMode.CenterImage;
        }

        private void panel43_Paint(object sender, PaintEventArgs e)
        {

        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog orgimage = new OpenFileDialog();
            orgimage.Filter = "Image File(*.jpg | *.jpg";
            if (orgimage.ShowDialog() == DialogResult.OK)
            {
                pictureBox2.Image = new Bitmap(orgimage.FileName);
                pictureBox1.Image = new Bitmap(orgimage.FileName); pictureBox3.Image = new Bitmap(orgimage.FileName);


                pictureBox7.Image = new Bitmap(orgimage.FileName);
                Bitmap copyimage = new Bitmap(pictureBox2.Image);
                bw.bwset(copyimage);
                pictureBox7.Image = copyimage;
                Bitmap copyimage1 = new Bitmap(pictureBox2.Image);
                na.naset(copyimage1);
                pictureBox1.Image = copyimage1;


            }
        }


        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void trackBar1_Scroll_1(object sender, EventArgs e)
        {
            label6.Text = trackBar1.Value.ToString();
            if (pictureBox2.Image == null)
            {
                MessageBox.Show("please select a picture");
            }
            Bitmap copyimage = new Bitmap(pictureBox2.Image);
            r.setr(copyimage, Convert.ToByte(trackBar1.Value));
            pictureBox2.Image = copyimage;
        }

        private void trackBar2_Scroll_1(object sender, EventArgs e)
        {
            label7.Text = trackBar2.Value.ToString();
            if (pictureBox2.Image == null)
            {
                MessageBox.Show("please select a picture");
            }
            Bitmap copyimage = new Bitmap(pictureBox2.Image);
            b.setb(copyimage, Convert.ToByte(trackBar2.Value));
            pictureBox2.Image = copyimage;
        }

        private void trackBar3_Scroll(object sender, EventArgs e)
        {
            label12.Text = trackBar3.Value.ToString();
            if (pictureBox2.Image == null)
            {
                MessageBox.Show("please select a picture");
            }
            Bitmap copyimage = new Bitmap(pictureBox2.Image);
            g.setg(copyimage, Convert.ToByte(trackBar3.Value));
            pictureBox2.Image = copyimage;
        }

        private void label27_Click(object sender, EventArgs e)
        {


            panel19.Visible = false;
            panel16.Visible = false;
        }

        private void panel43_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click_1(object sender, EventArgs e)
        {

        }

        private void label26_Click(object sender, EventArgs e)
        {

        }

        private void label28_Click(object sender, EventArgs e)
        {

        }

        private void panel30_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label21_Click(object sender, EventArgs e)
        {

        }

        private void label26_Click_1(object sender, EventArgs e)
        {

        }

        private void label25_Click(object sender, EventArgs e)
        {

            string x = textBox4.Text;
            int xx = int.Parse(x);
            string y = textBox5.Text;
            int yy = int.Parse(y);



            Graphics mygraf = Graphics.FromImage(pictureBox2.Image);
            Font mfont = new Font("Tahoma", 50, FontStyle.Bold);
            string mstr = textBox1.Text;
            mygraf.DrawString(mstr, mfont, Brushes.Black, xx, yy);
        }

        private void label32_Click(object sender, EventArgs e)
        {

        }

        private void panel21_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void label33_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void panel13_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {
            Bitmap copyimage = new Bitmap(pictureBox2.Image);
            bw.bwset(copyimage);
            pictureBox2.Image = copyimage;
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {

        }

        private void panel50_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label21_Click_1(object sender, EventArgs e)
        {
            string x = textBox4.Text;
            int xx = int.Parse(x);
            string y = textBox5.Text;
            int yy = int.Parse(y);
            Graphics mygraf = Graphics.FromImage(pictureBox2.Image);
            Font mfont = new Font("Tahoma", 50, FontStyle.Bold);
            string mstr = textBox1.Text;
            mygraf.DrawString(mstr, mfont, Brushes.White, xx, yy);

        }

        private void label23_Click(object sender, EventArgs e)
        {
            string x = textBox4.Text;
            int xx = int.Parse(x);
            string y = textBox5.Text;
            int yy = int.Parse(y);
            Graphics mygraf = Graphics.FromImage(pictureBox2.Image);
            Font mfont = new Font("Tahoma", 100, FontStyle.Bold);
            string mstr = textBox1.Text;
            mygraf.DrawString(mstr, mfont, Brushes.Red, xx, yy);
        }

        private void label22_Click(object sender, EventArgs e)
        {
            string x = textBox4.Text;
            int xx = int.Parse(x);
            string y = textBox5.Text;
            int yy = int.Parse(y);
            Graphics mygraf = Graphics.FromImage(pictureBox2.Image);
            Font mfont = new Font("Tahoma", 50, FontStyle.Bold);
            string mstr = textBox1.Text;
            mygraf.DrawString(mstr, mfont, Brushes.Blue, xx, yy);
        }

        private void label33_Click_1(object sender, EventArgs e)
        {
            string x = textBox4.Text;
            int xx = int.Parse(x);
            string y = textBox5.Text;
            int yy = int.Parse(y);
            Graphics mygraf = Graphics.FromImage(pictureBox2.Image);
            Font mfont = new Font("Tahoma", 50, FontStyle.Bold);
            string mstr = textBox1.Text;
            mygraf.DrawString(mstr, mfont, Brushes.Yellow, xx, yy);
        }

        private void label34_Click(object sender, EventArgs e)
        {
            string x = textBox4.Text;
            int xx = int.Parse(x);
            string y = textBox5.Text;
            int yy = int.Parse(y);
            Graphics mygraf = Graphics.FromImage(pictureBox2.Image);
            Font mfont = new Font("Tahoma", 50, FontStyle.Bold);
            string mstr = textBox1.Text;
            mygraf.DrawString(mstr, mfont, Brushes.Goldenrod, xx, yy);
        }

        private void label24_Click(object sender, EventArgs e)
        {
            string x = textBox4.Text;
            int xx = int.Parse(x);
            string y = textBox5.Text;
            int yy = int.Parse(y);
            Graphics mygraf = Graphics.FromImage(pictureBox2.Image);
            Font mfont = new Font("Tahoma", 50, FontStyle.Bold);
            string mstr = textBox1.Text;
            mygraf.DrawString(mstr, mfont, Brushes.Green, xx, yy);
        }

        private void trackBar5_Scroll(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {
            Bitmap copyimage = new Bitmap(pictureBox2.Image);
            na.naset(copyimage);
            pictureBox2.Image = copyimage;
        }

        private void label26_Click_2(object sender, EventArgs e)
        {
            string x = textBox4.Text;
            int xx = int.Parse(x);
            string y = textBox5.Text;
            int yy = int.Parse(y);
            int xx1 = xx;
            int xx2 = xx;
            int yy1 = yy - 5;
            int yy2 = yy - 10;
            Graphics mygraf = Graphics.FromImage(pictureBox2.Image);
            Font mfont = new Font("Tahoma", 50, FontStyle.Bold);
            string mstr = textBox1.Text;
            mygraf.DrawString(mstr, mfont, Brushes.Blue, xx, yy);
            Graphics mygraf1 = Graphics.FromImage(pictureBox2.Image);
            Font mfont1 = new Font("Tahoma", 50, FontStyle.Bold);
            string mstr1 = textBox1.Text;
            mygraf1.DrawString(mstr1, mfont1, Brushes.Red, xx1, yy1);
            Graphics mygraf2 = Graphics.FromImage(pictureBox2.Image);
            Font mfont2 = new Font("Tahoma", 50, FontStyle.Bold);
            string mstr2 = textBox1.Text;
            mygraf2.DrawString(mstr2, mfont2, Brushes.Yellow, xx2, yy2);


        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void panel8_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label28_Click_1(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {
            Bitmap copyimage = new Bitmap(pictureBox2.Image);
            na.naset(copyimage);
            pictureBox2.Image = copyimage;
        }

        private void label15_Click_1(object sender, EventArgs e)
        {

            Bitmap copyimage = new Bitmap(pictureBox2.Image);
            bw.bwset(copyimage);
            pictureBox2.Image = copyimage;
        }

        private void panel61_Paint(object sender, PaintEventArgs e)
        {

        }

        private void trackBar4_Scroll(object sender, EventArgs e)
        {




        }

        private void trackBar5_Scroll_1(object sender, EventArgs e)
        {

        }

        private void panel18_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click_2(object sender, EventArgs e)
        {

        }

        private void groupMembersInformationToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label1_Click_2(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel19_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel36_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label28_Click_2(object sender, EventArgs e)
        {

        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void rGBEditorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            panel19.Visible = true;
            panel5.Visible = false;
            panel7.Visible = false;
        }

        private void textWriterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            panel19.Visible = false;
            panel5.Visible = true;
            panel7.Visible = false;
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel9_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label20_Click(object sender, EventArgs e)
        {

        }

        private void label19_Click_1(object sender, EventArgs e)
        {

        }

        private void label36_Click(object sender, EventArgs e)
        {
            pictureBox2.Image = pictureBox3.Image;
        }

        private void generalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            panel19.Visible = false;
            panel5.Visible = false;
            panel7.Visible = true;
        }

        private void label25_Click_1(object sender, EventArgs e)
        {

        }

        private void trackBar4_Scroll_1(object sender, EventArgs e)
        {
            if (pictureBox2.Image == null)
            {
                MessageBox.Show("please select a picture");
            }
            Bitmap copyimage = new Bitmap(pictureBox2.Image);
            r.setr(copyimage, Convert.ToByte(trackBar4.Value));
            pictureBox2.Image = copyimage;
            if (pictureBox2.Image == null)
            {
                MessageBox.Show("please select a picture");
            }
            g.setg(copyimage, Convert.ToByte(trackBar4.Value));
            pictureBox2.Image = copyimage;
            if (pictureBox2.Image == null)
            {
                MessageBox.Show("please select a picture");
            }

            b.setb(copyimage, Convert.ToByte(trackBar4.Value));
            pictureBox2.Image = copyimage;
            label24.Text = trackBar4.Value.ToString();
        }

        private void jpgToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Title = "انتخاب مسیر ذخیره تصویر";
                saveFileDialog.Filter = "PNG Files|*.png|JPEG Files|*.jpg|BMP Files|*.bmp";
                saveFileDialog.DefaultExt = "png";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    // ذخیره تصویر در مسیر انتخاب شده
                    pictureBox2.Image.Save(saveFileDialog.FileName);
                    MessageBox.Show("تصویر با موفقیت ذخیره شد!", "ذخیره تصویر", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}



