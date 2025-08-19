# 日本消費稅額及台灣營業稅額比較 WEB API 服務

## 功能
 1. 日本消費稅額計算
    服務名稱：日本消費稅額計算
    服務說明：計算日本消費稅金額，數值四捨五入不含小數點
    輸入參數：
        - 消費稅率（%）
        - 銷售金額（元）
    輸出參數：
        - 消費稅金額（元）
        - 不含稅金額（元）
        - 總金額（元）
    範例：
        - 輸入：消費稅率 10%，銷售金額：10000元
        - 輸出：消費稅金額：1000元，不含稅金額：9000元，總金額：10000元
 2. 台灣營業稅額計算
    服務名稱：台灣營業稅額計算
    服務說明：計算台灣營業稅金額，數值四捨五入不含小數點
    輸入參數：
        - 營業稅率（%）
        - 銷售金額（元）
    輸出參數：
        - 營業稅金額（元）
        - 不含稅金額（元）
        - 總金額（元）
    範例：
        - 輸入：營業稅率 5%，銷售金額：1000元
        - 輸出：營業稅金額：50元，不含稅金額：950元，總金額：1000元
 3. 支援不同商品類別的稅率設定
    服務名稱：稅率設定
    服務說明：支援不同商品類別的稅率設定
    輸入參數：
        - 商品類別
        - 稅率（%）
    輸出參數：
        - 設定結果
    範例：
        - 輸入：商品類別：食品，稅率：5%
        - 輸出：設定成功

**計算公式參考 .\calculatevalue.js**

## 架構

### 系統架構說明
本系統採用前後端分離設計，後端提供 RESTful API，前端以 Razor Page 為主，並以 JavaScript 呼叫 API。

### API 路由設計
| API 功能         | 路徑                        | 方法 | 輸入參數                         | 回傳格式           |
|------------------|-----------------------------|------|-----------------------------------|--------------------|
| 日本消費稅計算   | /api/Tax/Japan              | POST | rate, amount, category, type      | 稅金/不含稅/總金額 |
| 台灣營業稅計算   | /api/Tax/Taiwan             | POST | rate, amount, category, type      | 稅金/不含稅/總金額 |
| 稅率設定         | /api/Tax/SetCategoryRate    | POST | category, rate                   | 設定結果           |

#### 範例 Request Body
```
{
    "rate": 10,
    "amount": 10000,
    "category": "general",
    "type": "exclusive" // exclusive=未稅, inclusive=含稅
}
```

#### 範例 Response
```
{
    "tax": 1000,
    "taxExcluded": 9000,
    "total": 10000
}
```

### 前後端互動流程
1. 使用者於前端頁面輸入稅率、金額、商品類別、金額類型。
2. 按下「計算」後，前端以 fetch POST 請求呼叫對應 API。
3. 後端計算後回傳稅金、不含稅金額、總金額。
4. 前端將結果以卡片或表格顯示。

### 主要元件說明
- Controller：TaxController，負責 API 路由與參數驗證。
- Service：TaxService，負責稅額計算邏輯。
- Model：TaxRequest, TaxResult, CategoryRate。
- 前端頁面：Razor Page (Index.cshtml)，含 Bootstrap 與 JS。

        - 使用 AspNetCore Web API 開發 (C#)
        - 使用 .NET 9 開發環境
        - 使用 Swagger UI 測試 API

## 專案路徑
    - .\SalesTaxApi

