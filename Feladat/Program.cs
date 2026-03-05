namespace Feladat
{
    internal class Program
    {
        /*
         Van egy központi Szenzorunk (MotionSensor), amely mozgást érzékel. Ha mozgás történik, értesítenie kell a hálózatra kapcsolt eszközöket:

        Lámpa (SmartLight): Kapcsoljon fel.

        Biztonsági Kamera (SecurityCamera): Kezdjen el rögzíteni.

         */
        public class  MotionSensorArgs: EventArgs
        {
            public DateTime now { get; set; }
            public string location { get; set; }
        }
        public class MotionSensor 
        {
            public event EventHandler<MotionSensorArgs> MotionDetected;
            public void DetectMotion(string location) 
            {
                Console.WriteLine($"👀 mozgás érzékelve!");
                OnMotionDetected(location);
            }
            protected virtual void OnMotionDetected(string location) 
            {
                MotionDetected?.Invoke(this, new MotionSensorArgs
                {
                    now = DateTime.Now,
                    location = location
                });
            }
        }
        public class SmartLight 
        {
            public void OnMotionDetected(object sender, MotionSensorArgs e) 
            {
                Console.WriteLine($"Lámpa: Felkapcsolva a(z) {e.location} helyiségben! Idő: {e.now}");
            }
        }

        public class SecurityCamera 
        {
            public void OnMotionDetected(object sender, MotionSensorArgs e) 
            {
                Console.WriteLine($"Biztonsági Kamera: Rögzítés indítása a(z) {e.location} helyiségben! Idő: {e.now}");
            }
        }

        static void Main(string[] args)
        {
           SecurityCamera camera = new SecurityCamera();
           SmartLight light = new SmartLight();
           MotionSensor sensor = new MotionSensor();

           sensor.MotionDetected += camera.OnMotionDetected;
           sensor.MotionDetected += light.OnMotionDetected;

           sensor.DetectMotion("Nappali");

            sensor.MotionDetected -= camera.OnMotionDetected;
            sensor.MotionDetected -= light.OnMotionDetected;
        }
    }
}
