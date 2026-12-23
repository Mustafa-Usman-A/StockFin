using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backendapi.Dtos.Comment.Stock
{
    public class CreateStockRequestDto
    {
        public string? Symbol {get; set;} = "";
        public string? CompanyName{get; set;} = "";
        public decimal Purchase{get; set;}
        public decimal LastDiv {get; set;}
        public string? Industry {get; set;} = string.Empty;
        public long MarketCap {get; set;}
    }
}