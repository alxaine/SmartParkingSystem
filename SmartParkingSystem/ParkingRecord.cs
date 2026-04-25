using System;

namespace SmartParkingSystem
{
    public class ParkingRecord
    {
        public string PlateNumber { get; set; }
        public string VehicleType { get; set; }
        public int HoursParked { get; set; }
        public string SlotNumber { get; set; }
        public double TotalFee { get; set; }

        public ParkingRecord(string plate, string type, int hours, string slot)
        {
            PlateNumber = plate;
            VehicleType = type;
            HoursParked = hours;
            SlotNumber = slot;
            TotalFee = ComputeFee();
        }

        public double ComputeFee()
        {
            double rate = 0;

            if (VehicleType == "Car") rate = 50;
            else if (VehicleType == "Motorcycle") rate = 30;
            else if (VehicleType == "Van") rate = 70;

            double baseFee = rate * HoursParked;
            double serviceCharge = 20;
            double overtime = HoursParked > 8 ? 30 : 0;

            return baseFee + serviceCharge + overtime;
        }

        public double ApplyDiscount(string type)
        {
            double discount = 0;

            if (type == "Employee") discount = TotalFee * 0.10;
            else if (type == "Senior") discount = TotalFee * 0.20;

            return TotalFee - discount;
        }
    }
}