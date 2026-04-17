using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public class ComputingDevice
    {
        string name;
        double power;
        uint speed;

        public string Name
        {
            get { return name; }
            set
            {
                MessageBox.Show("Название устройства: ");
                string inputName = Console.ReadLine();
                name = inputName;
            }
        }
        public double Power
        {
            get { return power; }
            set
            {
                MessageBox.Show("Мощность (Вт): ");
                string powerStr = Console.ReadLine();
                power = value;
            }
        }
        public uint Speed
        {
            get { return speed; }
            set
            {

                MessageBox.Show("Скорость (операций/сек): ");
                string speedStr = Console.ReadLine();
                speed = value;
            }
        }
        public void Input()
        {
            MessageBox.Show("Название устройства: ");
            string inputName = Console.ReadLine();
            if (String.IsNullOrWhiteSpace(inputName))
            {
                throw new ArgumentException("Название не может быть пустым.");
            }
            name = inputName;
            MessageBox.Show("Мощность (Вт): ");
            string powerStr = Console.ReadLine();
            if (!Double.TryParse(powerStr, out double p) || p <= 0)
            {
                throw new ArgumentException("Мощность должна быть положительным числом.");
            }
            power = p;
            MessageBox.Show("Скорость (операций/сек): ");
            string speedStr = Console.ReadLine();
            if (!UInt32.TryParse(speedStr, out uint s) || s == 0)
            {
                throw new ArgumentException("Скорость должна быть целым положительным числом.");
            }
            speed = s;
        }

        public void Output()
        {
            MessageBox.Show($"\nУстройство: {name}");
            MessageBox.Show($"\nМощность: {power} Вт");
            MessageBox.Show($"\nСкорость: {speed} операций/сек");
            double efficiency = CalculateEfficiency();
            MessageBox.Show($"\nЭнергоэффективность: {efficiency} операций/Вт");
        }

        public double CalculateEfficiency()
        {
            if (power <= 0)
                throw new ArgumentException("Невозможно рассчитать эффективность: мощность недопустима.");
            return speed / power;
        }
    }
}
