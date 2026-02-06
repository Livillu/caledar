using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace caledar
{
    public partial class UserControl1 : UserControl
    {
        public UserControl1()
        {
            InitializeComponent();
        }

        bool isDragging = false;
        public class OrderMsg
        {
            public string? Name { get; set; }
            public string? Tel { get; set; }
            public string? Room { get; set; }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Finsertroom finsertroom = new Finsertroom();
            finsertroom.ShowDialog();
        }

        private void UserControl1_Load(object sender, EventArgs e)
        {

        }

        //click 顯示詳細內容
        private void Oder_Click(object? sender, EventArgs e)
        {
            ;
            OrderMsg item = ((Label)sender).Tag as OrderMsg;
            Finsertroom finsertroom = new Finsertroom();
            if (item != null)
            {
                finsertroom.D1 = item.Name;
                finsertroom.D2 = item.Tel;
                finsertroom.D3 = item.Room;
            }
            finsertroom.ShowDialog();
        }

        //設定顯示TITLE
        public void SetTitle(List<OrderMsg> orderMsgs)
        {
            int index = 0;
            foreach (OrderMsg item in orderMsgs)
            {
                Label lb = new Label();
                lb.Click += Oder_Click;
                lb.Tag = item;
                lb.Text = item.Name;
                lb.Location = new Point(10, index * 22);
                panel1.Controls.Add(lb);
                index++;
            }
        }

        private void panel1_MouseClick(object sender, MouseEventArgs e)
        {
            if (panel1.BackColor == Color.Orange)
            {
                panel1.BackColor = Control.DefaultBackColor;
            }
            else
            {
                panel1.BackColor = Color.Orange;
            }

        }

        private void pictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            if (panel1.BackColor == Color.Orange)
            {
                panel1.BackColor = Control.DefaultBackColor;
            }
            else
            {
                panel1.BackColor = Color.Orange;
            }
        }
    }
}
