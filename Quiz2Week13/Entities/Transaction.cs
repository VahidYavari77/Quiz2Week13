using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quiz2Week13.Entities
{
    public class Transaction
    {
        public int TransactionId { get; set; } 

        public string SourceCardNumber { get; set; } = string.Empty;    
        public string DestinationCardNumber { get; set; } = string.Empty;  
        public float Amount { get; set; }                              
        public DateTime TransactionDate { get; set; } = DateTime.Now;      
        public bool IsSuccessful { get; set; }                            

        
        public int? SourceCardId { get; set; }
        public Card SourceCard { get; set; }

        public int? DestinationCardId { get; set; }
        public Card DestinationCard { get; set; }
    }

}
