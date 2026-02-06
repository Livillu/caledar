using System.Windows.Forms;

namespace caledar
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            int rows = 0;
            for (int i = 0; i < 5; i++) {
                for (int j = 0; j < 7; j++)
                {
                    rows++;
                    UserControl1 userControl1 = new UserControl1();
                    userControl1.Location=new Point(j*100,i*100+30);
                    userControl1.label1.Text = rows.ToString();
                    List<UserControl1.OrderMsg> orders=new List<UserControl1.OrderMsg>();
                    UserControl1.OrderMsg order=new UserControl1.OrderMsg();
                    order.Name = "N1";
                    order.Tel = "01";
                    order.Room = "A01";
                    orders.Add(order);
                    order = new UserControl1.OrderMsg();
                    order.Name = "N2";
                    order.Tel = "02";
                    order.Room = "A02";
                    orders.Add(order);
                    order = new UserControl1.OrderMsg();
                    order.Name = "N3";
                    order.Tel = "03";
                    order.Room = "A03";
                    orders.Add(order);
                    userControl1.SetTitle(orders);
                    this.Controls.Add(userControl1);
                }
            }

        }
    }
}
