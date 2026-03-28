using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance_Virtual_Override_CodeAcademy_.models
{
    public class Tariff
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int BasePrice { get; set; }

        public Tariff(int id, string name, int basePrice)
        {
            Id = id;
            Name = name;
            BasePrice = basePrice;
        }

        public virtual double CalculateBill()
        {
            return BasePrice;
        }
        public virtual void ShowInfo()
        {
            Console.WriteLine($"ID:{Id},Name:{Name}");
        }
    }

    public class MinuteTariff : Tariff
    {
        public int Minute { get; set; }

        public MinuteTariff(int id, string name, int basePrice, int minute) : base(id, name, basePrice)
        {
            Minute = minute;
        }

        public override double CalculateBill()
        {
            return (Minute * 0.1) + BasePrice;
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Deqiqe:{Minute}");
        }
    }

    public class InternetTariff : Tariff
    {
        public int GBCount { get; set; }

        public InternetTariff(int id, string name, int basePrice, int GBcount) : base(id, name, basePrice)
        {
            GBCount = GBcount;
        }

        public override double CalculateBill()
        {
            return (GBCount*2)+BasePrice;
        }
        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"GB:{GBCount}");
        }
    }
}
