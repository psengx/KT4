namespace KT4form
{
    public partial class Form1 : Form
    {
        public Label Title = new Label
        {
            AutoSize = true,
            Location = new Point(20, 70),
            BackColor = Color.Bisque,
            Text = "Выберите пассажира"  
        };
        public ListBox ListInfo = new ListBox
        {
            Location = new Point(20, 90),
            Size = new Size(300, 300),
            SelectionMode = SelectionMode.One  
        };
        public Button ShowInfo = new Button
        {
            Size = new Size(300, 50),
            Location = new Point(20, 10),
            BackColor = Color.SkyBlue,
            Text = "Показать пассажиров",
        };
        public Button ShowCertainInfo = new Button
        {
            Size = new Size(300, 50),
            Location = new Point(400, 10),
            BackColor = Color.SeaGreen,
            Text = "Показать информацию об этом пассажире"  
        };
        public Label CertainInfo = new Label
        {
            AutoSize = true,
            Location = new Point(400, 70)  
        };
        public void SetControls()
        {
            Controls.AddRange([Title, ShowInfo, ListInfo, CertainInfo, ShowCertainInfo]);
        }
    }
}