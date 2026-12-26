using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace backendapi.Dtos.Stock
{
    public class UpdateStockRequestDto
    {
        [Required]
        [MaxLength(10, ErrorMessage = "Symbol can not have over 10 characters")]
        public string? Symbol {get; set;} = "";
        [Required]
        [MaxLength(10, ErrorMessage = "Company can not have over 10 characters")]
        public string? CompanyName{get; set;} = "";
        [Required]
        [Range(1, 1000000000000)]
        public decimal Purchase{get; set;}
        [Required]
        [Range(0.001, 1000)]
        public decimal LastDiv {get; set;}
        [Required]
        [MaxLength(10, ErrorMessage = "Industry can not be more than 10 characters")]
        public string Industry {get; set;} = string.Empty;
        [Required]
        [Range(1, 1000)]
        public long MarketCap {get; set;}
    }
}