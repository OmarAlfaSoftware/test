using System.ComponentModel.DataAnnotations;


    public class OdooOptions
    {
        [Required]
        public string Url { get; set; } = string.Empty;
        
        [Required]
        public string Database { get; set; } = string.Empty;
        
        [Required]
        public string Username { get; set; } = string.Empty;
        
        [Required]
        public string Password { get; set; } = string.Empty;
        
        public int? PartnerId { get; set; }
        public int? CompanyId { get; set; }
        public string? DefaultWarehouse { get; set; }
        public string? DefaultPricelist { get; set; }
        public string? DefaultTax { get; set; }
        public string? DefaultPaymentTerm { get; set; }
        public string? DefaultCurrency { get; set; }
        public string? DefaultTeam { get; set; }
        public string? DefaultUser { get; set; }
        public string? DefaultJournal { get; set; }
        public string? DefaultFiscalPosition { get; set; }
        public string? DefaultSaleJournal { get; set; }
        public string? DefaultPurchaseJournal { get; set; }
        public string? DefaultAccountReceivable { get; set; }
        public string? DefaultAccountPayable { get; set; }
        public string? DefaultAccountIncome { get; set; }
        public string? DefaultAccountExpense { get; set; }
        public string? DefaultAccountBank { get; set; }
        public string? DefaultAccountCash { get; set; }
        public string? DefaultAccountCreditCard { get; set; }
        public string? DefaultAccountPrepayment { get; set; }
        public string? DefaultAccountCurrentAssets { get; set; }
        public string? DefaultAccountCurrentLiabilities { get; set; }
        public string? DefaultAccountPayableTax { get; set; }
        public string? DefaultAccountReceivableTax { get; set; }
        public string? DefaultAccountTax { get; set; }
        public string? DefaultAccountStock { get; set; }
        public string? DefaultAccountStockValuation { get; set; }
        public string? DefaultAccountStockInput { get; set; }
        public string? DefaultAccountStockOutput { get; set; }
        public string? DefaultAccountStockAdjustment { get; set; }
        public string? DefaultAccountStockPicking { get; set; }
    }

