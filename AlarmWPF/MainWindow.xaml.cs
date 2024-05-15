using System;
using System.Media;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace AlarmWPF
{
    /// <summary>
    
    /// </summary>
    public partial class MainWindow : Window
    {
        DispatcherTimer timer;
        

        
        //A circle
        private Ellipse ellipse;
        //3 hands
        private Line minutes;
        private Line hours;
        private Line seconds;

        // Initialization of AlarmSound
        private SoundPlayer AlarmSound = new SoundPlayer("Z:\\tpihm5\\song\\alarm.wav");

        //Verify if the alarme is stopped with a value 1 turn off value 0 turn on
        int stop = 0;

        public MainWindow()
        {
            InitializeComponent();
             

            
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            
            timer = new DispatcherTimer();
            //Defines the number of seconds between each triggering of the Tick event 
            timer.Interval = TimeSpan.FromSeconds(1);
            //Associates an event procedure with the timer's Tick event, you'll need to write this event procedure.
            timer.Tick += Timer_Tick;
            //Launches the timer, otherwise nothing happens
            timer.Start();



            // Create the dial
            ellipse = new Ellipse();
            CNVClock.Children.Add(ellipse);
            ellipse.Width = 300;
            ellipse.Height = 300;
            ellipse.Stroke = Brushes.Gray;
            ellipse.StrokeThickness = 1;


            
           
            // Create seconds line
            seconds = new Line();
            CNVClock.Children.Add(seconds);
            seconds.Stroke = Brushes.Red;
            seconds.StrokeThickness = 2;
            //The point of origin is at the center of the circle
            seconds.X1 = ellipse.Width / 2;
            seconds.Y1 = ellipse.Height / 2;
            //I define the length of the hand, I could set another value
            double lengthSecondsHand = ellipse.Width / 2;
            seconds.X2 = ellipse.Width / 2 + Math.Cos(15 * Math.PI / 30 - DateTime.Now.Second * Math.PI / 30) * lengthSecondsHand;
            seconds.Y2 = ellipse.Height / 2 + Math.Sin(-15 * Math.PI / 30 + DateTime.Now.Second * Math.PI / 30) * lengthSecondsHand;



            // Create minutes Line
            minutes = new Line();
            CNVClock.Children.Add(minutes);
            minutes.Stroke = Brushes.Blue;
            minutes.StrokeThickness = 2;
            //The point of origin is at the center of the circle
            minutes.X1 = ellipse.Width / 2;
            minutes.Y1 = ellipse.Height / 2;

            double lengthMinutesHand = ellipse.Width / 3;
            minutes.X2 = ellipse.Width / 2 + Math.Cos(15 * Math.PI / 30 - DateTime.Now.Minute * Math.PI / 30) * lengthMinutesHand;
            minutes.Y2 = ellipse.Height / 2 + Math.Sin(-15 * Math.PI / 30 + DateTime.Now.Minute * Math.PI / 30) * lengthMinutesHand;


            // Create hour Line
            hours = new Line();
            CNVClock.Children.Add(hours);
            hours.Stroke = Brushes.Black;
            hours.StrokeThickness = 2;
            //The point of origin is at the center of the circle
            hours.X1 = ellipse.Width / 2;
            hours.Y1 = ellipse.Height / 2;

            double lengthHoursHand = ellipse.Width / 4;
            hours.X2 = ellipse.Width / 2 + Math.Cos(15 * Math.PI / 30 - DateTime.Now.Hour * Math.PI / 30) * lengthHoursHand;
            hours.Y2 = ellipse.Height / 2 + Math.Sin(-15 * Math.PI / 30 + DateTime.Now.Hour * Math.PI / 30) * lengthHoursHand;

           
        }

        // Timer_Tick change the values of position of line each seconde and verify the music
        void Timer_Tick(object sender, EventArgs e)
        {
            DateTime time = DateTime.Now;
            LBLClock.Content = time.ToString();

            double lengthSecondsHand = ellipse.Width / 2;
            seconds.X2 = ellipse.Width / 2 + Math.Cos(15 * Math.PI / 30 - DateTime.Now.Second * Math.PI / 30) * lengthSecondsHand;
            seconds.Y2 = ellipse.Height / 2 + Math.Sin(-15 * Math.PI / 30 + DateTime.Now.Second * Math.PI / 30) * lengthSecondsHand;

            double lengthMinutesHand = ellipse.Width / 3;
            minutes.X2 = ellipse.Width / 2 + Math.Cos(15 * Math.PI / 30 - DateTime.Now.Minute * Math.PI / 30) * lengthMinutesHand;
            minutes.Y2 = ellipse.Height / 2 + Math.Sin(-15 * Math.PI / 30 + DateTime.Now.Minute * Math.PI / 30) * lengthMinutesHand;

            double lengthHoursHand = ellipse.Width / 4;
            hours.X2 = ellipse.Width / 2 + Math.Cos(15 * Math.PI / 30 - DateTime.Now.Hour * Math.PI / 30) * lengthHoursHand;
            hours.Y2 = ellipse.Height / 2 + Math.Sin(-15 * Math.PI / 30 + DateTime.Now.Hour * Math.PI / 30) * lengthHoursHand;



            // Creation of the Time
            string timeNow = DateTime.Now.Day.ToString() + "/" + DateTime.Now.Month.ToString() + "/" + DateTime.Now.Year.ToString() +" "+ DateTime.Now.Hour.ToString() + ":" + DateTime.Now.Minute.ToString();
            
          
            // check each element in the list to see if it is equal to the actual time
            for (int i = 0; i < LBX_alarme.Items.Count; i++) {
                if (timeNow == LBX_alarme.Items[i].ToString() & stop != 1)
                {
                    
                    //Changer la couleur
                    Window.Background = Brushes.Green;
                    AlarmSound.Play();
                    stop = 1;
                    break;



                }
               
            }
            
           
           

        }
        // Button Add
        private void BT_add_Click(object sender, RoutedEventArgs e)
        {
            stop = 0;
            if (!(string.IsNullOrEmpty(TBX_addHour.Text)) & !(string.IsNullOrEmpty(TBX_addMinute.Text)) & TBX_addHour.Text.Length == 2 & TBX_addMinute.Text.Length == 2  )
               { string contenueTemps;
                string dateOfAlarm = DateTime.Now.Day.ToString()+"/"+DateTime.Now.Month.ToString()+"/"+DateTime.Now.Year;
                contenueTemps = dateOfAlarm +" "+ TBX_addHour.Text +":"+ TBX_addMinute.Text;
                LBX_alarme.Items.Add(contenueTemps);
                TBX_addHour.Clear(); TBX_addMinute.Clear();
               }
                
            
        }
        //Buton delete
        private void BT_del_Click(object sender, RoutedEventArgs e)
        {
            LBX_alarme.Items.Remove(LBX_alarme.SelectedItem);
            
                Window.Background = Brushes.Transparent;
          
        }

       

        
        //Button Stop
        private void BT_Stop_Click(object sender, RoutedEventArgs e)
        {
            stop = 1;
            Window.Background = Brushes.Transparent;
            AlarmSound.Stop();
        }
    }
}
