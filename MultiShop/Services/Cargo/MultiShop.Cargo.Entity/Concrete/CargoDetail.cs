using MultiShop.Cargo.Entity.Abstract;
using System;
using System.Collections.Generic;
using System.Text;

namespace MultiShop.Cargo.Entity.Concrete
{
    public class CargoDetail : BaseEntity
    {
        public string SenderCustomer { get; set; }
        public string ReceiverCustomer { get; set; }
        public int Barcode { get; set; }
        public int CargoCompanyId { get; set; }
        public CargoCompany CargoCompany { get; set; }
    }
}
