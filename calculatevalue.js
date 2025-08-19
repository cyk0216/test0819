// 日本消費稅計算函數（支援不同商品類別）
// price: 商品價格 (未稅)
// category: 商品類別（例如 'general', 'food', 'books'）
// taxRates: 可選，類別對應稅率的物件
function calculateConsumptionTax(price, category = 'general', taxRates = { general: 0.1, food: 0.08, books: 0.1 }) {
    if (typeof price !== 'number' || price < 0) {
        throw new Error('請輸入正確的商品價格');
    }
    const rate = taxRates[category] !== undefined ? taxRates[category] : taxRates['general'];
    const tax = Math.round(price * rate);
    const taxExcluded = price;
    const total = taxExcluded + tax;
    return {
        tax, // 消費稅金額
        taxExcluded, // 不含稅金額
        total // 總金額
    };
}

// 台灣銷售稅（營業稅）計算函數（支援不同商品類別）
// price: 商品價格 (未稅)
// category: 商品類別（例如 'general', 'food', 'books'）
// taxRates: 可選，類別對應稅率的物件
function calculateTaiwanSalesTax(price, category = 'general', taxRates = { general: 0.05, food: 0.0, books: 0.0 }) {
    if (typeof price !== 'number' || price < 0) {
        throw new Error('請輸入正確的商品價格');
    }
    const rate = taxRates[category] !== undefined ? taxRates[category] : taxRates['general'];
    const tax = Math.round(price * rate);
    const taxExcluded = price;
    const total = taxExcluded + tax;
    return {
        tax, // 營業稅金額
        taxExcluded, // 不含稅金額
        total // 總金額
    };
}

// 範例：計算商品價格為10000日圓的消費稅
const jpPrice = 10000;
const jpResult = calculateConsumptionTax(jpPrice, 'general', { general: 0.1 });
console.log(`日本消費稅計算\n輸入：消費稅率 10%，銷售金額：${jpPrice}元`);
console.log(`輸出：消費稅金額：${jpResult.tax}元，不含稅金額：${jpResult.taxExcluded}元，總金額：${jpResult.total}元`);

// 範例：計算商品價格為1000元的新台幣銷售稅
const twPrice = 1000;
const twResult = calculateTaiwanSalesTax(twPrice, 'general', { general: 0.05 });
console.log(`台灣營業稅計算\n輸入：營業稅率 5%，銷售金額：${twPrice}元`);
console.log(`輸出：營業稅金額：${twResult.tax}元，不含稅金額：${twResult.taxExcluded}元，總金額：${twResult.total}元`);