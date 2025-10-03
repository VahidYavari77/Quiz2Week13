using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quiz2Week13.Entities
{
    public class Card
    {
        public int Id { get; set; }   

        public string CardNumber { get; set; } = string.Empty;  
        public string HolderName { get; set; } = string.Empty;  
        public float Balance { get; set; }                      
        public bool IsActive { get; set; } = true;             
        public string Password { get; set; } = string.Empty;  
        
        public List<Transaction> SourceTransactions { get; set; }
        public List<Transaction> DestinationTransactions { get; set; }
    }

}
