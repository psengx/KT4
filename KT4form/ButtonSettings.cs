using System.Text.Json;
namespace KT4form;

public partial class Form1 : Form
{
    public static string jsonText = File.ReadAllText("../tickets.json");
    public void ButtonSettings()
    {
        MainButtonSetting();
        CertainInfoSetting();
    }
    PassengerInfo[]? jsonPassengers = JsonSerializer.Deserialize<PassengerInfo[]>(jsonText);
    public void MainButtonSetting()
    {
        ShowInfo.Click += (s, e) =>
        {
            foreach (PassengerInfo passenger in jsonPassengers)
            {
                ListInfo.Items.Add(passenger.PassengerName);
            }
        };
    }
    public void CertainInfoSetting()
    {
        ShowCertainInfo.Click += (s, e) =>
        {
            PassengerInfo passenger = Array.Find(jsonPassengers, o => o.PassengerName == ListInfo.SelectedItem); 
            CertainInfo.Text = $"Имя: {passenger.PassengerName}\n" +
            $"Рейс: {passenger.FlightNumber}\n" +
            $"Время отправления: {passenger.DepartureTime}\n" +
            $"Класс: {passenger.TicketClass}\n";
        };
    }
}
