using Microsoft.AspNetCore.Mvc;

namespace SalesTaxApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaxController : ControllerBase
    {
        // 日本消費稅計算
        [HttpPost("Japan")]
        public IActionResult CalculateJapan([FromBody] TaxRequest req)
        {
            var result = TaxService.Calculate(req, isJapan: true);
            return Ok(result);
        }

        // 台灣營業稅計算
        [HttpPost("Taiwan")]
        public IActionResult CalculateTaiwan([FromBody] TaxRequest req)
        {
            var result = TaxService.Calculate(req, isJapan: false);
            return Ok(result);
        }

        // 設定商品類別稅率
        [HttpPost("SetCategoryRate")]
        public IActionResult SetCategoryRate([FromBody] CategoryRate req)
        {
            TaxService.SetCategoryRate(req);
            return Ok(new { result = "設定成功" });
        }
    }

    // 輸入參數 Model
    public class TaxRequest
    {
        public decimal Rate { get; set; }
        public decimal Amount { get; set; }
        public string Category { get; set; }
        public string Type { get; set; } // "exclusive" or "inclusive"
    }

    // 設定稅率 Model
    public class CategoryRate
    {
        public string Category { get; set; }
        public decimal Rate { get; set; }
    }

    // 回傳結果 Model
    public class TaxResult
    {
        public decimal Tax { get; set; }
        public decimal TaxExcluded { get; set; }
        public decimal Total { get; set; }
    }

    // 稅額計算服務
    public static class TaxService
    {
        // 可依需求改為資料庫或快取
        private static Dictionary<string, decimal> JapanRates = new() { { "general", 0.1m }, { "food", 0.08m }, { "books", 0.1m } };
        private static Dictionary<string, decimal> TaiwanRates = new() { { "general", 0.05m }, { "food", 0.0m }, { "books", 0.0m } };

        public static TaxResult Calculate(TaxRequest req, bool isJapan)
        {
            var rates = isJapan ? JapanRates : TaiwanRates;
            decimal rate = req.Rate > 0 ? req.Rate / 100 : (rates.ContainsKey(req.Category) ? rates[req.Category] : rates["general"]);
            decimal tax = 0, taxExcluded = 0, total = 0;
            if (req.Type == "exclusive")
            {
                tax = Math.Round(req.Amount * rate, 0, MidpointRounding.AwayFromZero);
                taxExcluded = req.Amount;
                total = taxExcluded + tax;
            }
            else // inclusive
            {
                taxExcluded = Math.Round(req.Amount / (1 + rate), 0, MidpointRounding.AwayFromZero);
                tax = req.Amount - taxExcluded;
                total = req.Amount;
            }
            return new TaxResult { Tax = tax, TaxExcluded = taxExcluded, Total = total };
        }

        public static void SetCategoryRate(CategoryRate req)
        {
            // 這裡僅記憶體暫存，實務可改為資料庫
            JapanRates[req.Category] = req.Rate / 100;
            TaiwanRates[req.Category] = req.Rate / 100;
        }
    }
}
