using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace OrdenServicio
{
    public class Item
    {
        public int Id { get; set; }
        public string Value { get; set; }
        public string Display { get; set; }

        public Item(int _id, string _value)
        {
            this.Id = _id;
            this.Value = _value;
        }

        public Item(string _Value, string _Display)
        {
            this.Value = _Value;
            this.Display = _Display;
        }

        public Item(string _value, string _display, int _valueInt)
        {
            this.Value = _value;
            this.Display = _display;
            this.Id = _valueInt;
        }
        public override string ToString()
        {
            return this.Value;
        }
        public class Capex
        {
            public int CapInvId { get; set; }
            public int CompanyId { get; set; }
            public bool IsMaterial { get; set; }
            public string BudgetNo { get; set; }
            public string TypeReqAbbr { get; set; }
            public int? OriginalBudget { get; set; }
            public string CapInvName { get; set; }
            public string Holder { get; set; }
            public int CostCenter { get; set; }
            public string Company { get; set; }
            public string Purpose { get; set; }
            public bool Rejected { get; set; }
            public string ReasonReject { get; set; }
            public string Impact { get; set; }
            public int CurrencyId { get; set; }
            public decimal ExchangeRate { get; set; }
            public string PayTerm { get; set; }
            public string PayTermDet { get; set; }
            public DateTime ExpDeliveryDate { get; set; }
            public DateTime? ExpPaymentDate { get; set; }
            public string UserId { get; set; }
            public DateTime CreateDate { get; set; }
            public DateTime LastUpdate { get; set; }

            public DataTable Details { get; set; }
            public DataTable Payments { get; set; }

            public string ReviewBy { get; set; }
            public string ApprovedBy { get; set; }
            public string RequestedBy { get; set; }

            public Capex(int _capexId)
            {
                CapInvId = _capexId;
                ExpDeliveryDate = DateTime.Now;
                ExpPaymentDate = DateTime.Now;
                IsMaterial = true;
                ReviewBy = "";

            }
        }
    }
}
