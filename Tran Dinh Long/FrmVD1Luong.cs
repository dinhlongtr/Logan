using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tran_Dinh_Long
{
    public partial class FrmVD1Luong : Form
    {
        public FrmVD1Luong()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            float luong;
            luong = float.Parse(txthsl.Text) * 1490000;
            txtluong.Text = luong.ToString();
                    }
    }
}
