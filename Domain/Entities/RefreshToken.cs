using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class RefreshToken
    {
        public int Id {  get; set; }
        public int Userid {  get; set; }
        public string Token {  get; set; }
        public DateTime ExpiryDate { get; set; }
        public bool IsRevoked {  get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
