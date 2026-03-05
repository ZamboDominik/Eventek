namespace Eventek
{
    internal class Program
    {
        public class AlarmEventArgs : EventArgs
        {
            public string Zone { get; set; }
            public DateTime Time { get; set; }
        }

        public class AlarmSystem
        {
            public event EventHandler<AlarmEventArgs> AlarmTriggered;

            public void DetectMovement(string zoneName)
            {
                Console.WriteLine($"Mozgás érzékelve itt: {zoneName}!");

                OnAlarmTriggered(zoneName);
            }

            protected virtual void OnAlarmTriggered(string zoneName)
            {
                AlarmTriggered?.Invoke(this, new AlarmEventArgs
                {
                    Zone = zoneName,
                    Time = DateTime.Now
                });
            }
        }

        public class PoliceStation
        {
            public void OnAlarm(object sender, AlarmEventArgs e)
            {
                Console.WriteLine($"RENDŐRSÉG: Egység indítása a(z) {e.Zone} zónához! Idő: {e.Time}");
            }
        }

        public class OwnerPhone
        {
            public void NotifyOwner(object sender, AlarmEventArgs e)
            {
                Console.WriteLine($"MOBIL: Értesítés küldése a tulajdonosnak: Betörés a(z) {e.Zone} zónában!");
            }
        }

        static void Main(string[] args)
        {
            // 1. Példányosítás
            AlarmSystem alarm = new AlarmSystem();
            PoliceStation police = new PoliceStation();
            OwnerPhone phone = new OwnerPhone();

            // 2. FELIRATKOZÁS
            alarm.AlarmTriggered += police.OnAlarm;
            alarm.AlarmTriggered += phone.NotifyOwner;

            // 3. Az esemény bekövetkezik
            alarm.DetectMovement("Nappali");

            // 4. LEIRATKOZÁS (Unsubscribing)
            // Ha már nem kell a rendőrségi értesítés:
            alarm.AlarmTriggered -= police.OnAlarm;
        }
    }
}
