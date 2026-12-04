using System;
using System.Collections;

namespace Lab3TheoLActualLab
{
    public class Ramen
    {
        private ArrayList _topings = [];
        private double _brothQuantity;
        private double _price;
        private string _noodleType;


        public Ramen(ArrayList _topings, double _brothQuantity, double _price, string _noodleType)
        {
            this._topings = _topings ;
            this._brothQuantity = _brothQuantity;
            this._price = _price;
            this._noodleType = _noodleType;
        }
        //One single property to combine both getter and setter action !!!!

        public string NoodleType
        {
            get =>_noodleType;
            set => _noodleType = value;
        }
                public double BrothQuantity
        {
            get =>_brothQuantity;
            set => _brothQuantity = value;
        }
            public double Price
        {
            get =>_price;
            set => _price = value;
        }
        public ArrayList Topings
        {
            get => _topings;
            set => _topings = value;
        }
        public void AddToping(string Toping)
        {
            this._topings.Add(Toping);
        }
        public void PrintRamen()
        {
            Console.WriteLine(string.Join(", ",Topings.ToArray())+"\n"+Price+"\n"+BrothQuantity+"\n"+NoodleType+"\n");
        }
    }
    
}