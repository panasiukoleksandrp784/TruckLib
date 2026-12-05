using TruckLib;

namespace TruckApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            TruckFactory factory;

            switch (cmbCargo.Text)
            {
                case "Продукти": factory = new FoodCargoFactory(); break;
                case "Сипучі": factory = new BulkCargoFactory(); break;
                default: factory = new ContainerCargoFactory(); break;
            }

            Truck truck = factory.CreateTruck();

            picTruck.Image?.Dispose();
            picTruck.Image = null;

            string path = Path.Combine(AppContext.BaseDirectory, "Images",
                                       truck.GetType().Name + ".png");
            if (!File.Exists(path)) return;

            using (Bitmap tmp = new Bitmap(path))
            {
                picTruck.Image = new Bitmap(tmp);
            }
        }
    }
}
