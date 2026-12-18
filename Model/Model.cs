using Microsoft.AspNetCore.DataProtection;

namespace XeroAPI.Model
{
    

    public class HistoryRecord
    {
        public string Details { get; set; }
    }

    public class NotesRequest
    {
        public List<HistoryRecord> HistoryRecords { get; set; }
    }


    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class Address
    {
        public string AddressType { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
    }

    public class Contact
    {
        public string ContactID { get; set; }
        public string ContactStatus { get; set; }
        public string Name { get; set; }
        public List<Address> Addresses { get; set; }
        public List<Phone> Phones { get; set; }
        public DateTime UpdatedDateUTC { get; set; }
        public string IsSupplier { get; set; }
        public string IsCustomer { get; set; }
    }

    public class Invoice
    {
        public string Type { get; set; }
        public Contact Contact { get; set; }
        public DateTime Date { get; set; }
        public DateTime DateString { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime DueDateString { get; set; }
        public string Status { get; set; }
        public string LineAmountTypes { get; set; }
        public List<LineItem> LineItems { get; set; }
        public string SubTotal { get; set; }
        public string TotalTax { get; set; }
        public string Total { get; set; }
        public DateTime UpdatedDateUTC { get; set; }
        public DateTime UpdatedDateUTCString { get; set; }
        public string CurrencyCode { get; set; }
        public string InvoiceID { get; set; }
        public string InvoiceNumber { get; set; }
        public List<Payment> Payments { get; set; }
        public string AmountDue { get; set; }
        public string AmountPaid { get; set; }
        public string AmountCredited { get; set; }
        public string Reference { get; set; }
        public DateTime ExpectedPaymentDate { get; set; }
        public string BrandingThemeID { get; set; }
        public string Url { get; set; }
    }

    public class Item
    {
        public string ItemID { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
    }

    public class LineItem
    {
        public string ItemCode { get; set; }
        public string Description { get; set; }
        public string Quantity { get; set; }
        public string UnitAmount { get; set; }
        public string TaxType { get; set; }
        public string TaxAmount { get; set; }
        public string LineAmount { get; set; }
        public string AccountCode { get; set; }
        public string AccountId { get; set; }
        public Item Item { get; set; }
        public List<Tracking> Tracking { get; set; }
        public string LineItemID { get; set; }
        public string DiscountRate { get; set; }
    }

    public class Payment
    {
        public DateTime Date { get; set; }
        public string Amount { get; set; }
        public string PaymentID { get; set; }
    }

    public class Phone
    {
        public string PhoneType { get; set; }
    }

    public class InvoiceResponse
    {
        public List<Invoice> Invoices { get; set; }
    }

    public class Tracking
    {
        public string TrackingCategoryID { get; set; }
        public string Name { get; set; }
        public string Option { get; set; }
    }

    public class OnlineInvoice
    {
        public string OnlineInvoiceUrl { get; set; }
    }

    public class OnlineInvoiceResponse
    {
        public List<OnlineInvoice> OnlineInvoices { get; set; }
    }


    public class PostInvoiceRequest
    {
        public string Type { get; set; }
        public string CurrencyCode { get; set; }
        public Contact Contact { get; set; }
        public DateTime Date { get; set; }
        public DateTime DateString { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime DueDateString { get; set; }
        public string LineAmountTypes { get; set; }
        public List<LineItem> LineItems { get; set; }
        public string Status { get; set; }
    }

    public class StatusInvoiceRequest
    {
        public string InvoiceNumber { get; set; }
        public string Status { get; set; }
    }

    public class UpdateInvoiceAsSentRequest
    {
        public string InvoiceID { get; set; }
        public string SentToContact { get; set; }
    }

    

    
    public class PostInvoicesRequest
    {
        public List<Invoice> Invoices { get; set; }
    }

    public class InvoiceResult
    {
        public List<ValidationError> ValidationErrors { get; set; }
    }

    public class InvoicesResponse
    {
        public List<InvoiceResult> Invoices { get; set; }
    }

    public class ValidationError
    {
        public string Message { get; set; }
    }

    public class Account
    {
        public string AccountID { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string CurrencyCode { get; set; }
    }

    public class BatchPayment
    {
        public Account Account { get; set; }
        public string BatchPaymentID { get; set; }
        public DateTime Date { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }
        public string TotalAmount { get; set; }
        public DateTime UpdatedDateUTC { get; set; }
        public string IsReconciled { get; set; }
        public DateTime DateString { get; set; }
    }

    public class PaymentContact
    {
        public string ContactID { get; set; }
        public string Name { get; set; }
        public List<object> ContactPersons { get; set; }
        public bool HasValidationErrors { get; set; }
        public List<object> Addresses { get; set; }
        public List<object> Phones { get; set; }
        public List<object> ContactGroups { get; set; }
    }

    public class PaymentInvoice
    {
        public string Type { get; set; }
        public string InvoiceID { get; set; }
        public string InvoiceNumber { get; set; }
        public string Reference { get; set; }
        public List<object> Payments { get; set; }
        public List<object> CreditNotes { get; set; }
        public List<object> Prepayments { get; set; }
        public List<object> Overpayments { get; set; }
        public double AmountDue { get; set; }
        public double AmountPaid { get; set; }
        public double AmountCredited { get; set; }
        public bool SentToContact { get; set; }
        public double CurrencyRate { get; set; }
        public bool IsDiscounted { get; set; }
        public bool HasErrors { get; set; }
        public PaymentContact Contact { get; set; }
        public DateTime DateString { get; set; }
        public DateTime Date { get; set; }
        public DateTime DueDateString { get; set; }
        public DateTime DueDate { get; set; }
        public string BrandingThemeID { get; set; }
        public string Status { get; set; }
        public string LineAmountTypes { get; set; }
        public List<object> LineItems { get; set; }
        public double SubTotal { get; set; }
        public double TotalTax { get; set; }
        public double Total { get; set; }
        public DateTime UpdatedDateUTC { get; set; }
        public DateTime UpdatedDateUTCString { get; set; }
        public string CurrencyCode { get; set; }
        public List<object> InvoiceAddresses { get; set; }
    }

    public class PaymentInfo
    {
        public string PaymentID { get; set; }
        public string BatchPaymentID { get; set; }
        public BatchPayment BatchPayment { get; set; }
        public DateTime Date { get; set; }
        public double BankAmount { get; set; }
        public double Amount { get; set; }
        public string Reference { get; set; }
        public double CurrencyRate { get; set; }
        public string PaymentType { get; set; }
        public string Status { get; set; }
        public DateTime UpdatedDateUTC { get; set; }
        public DateTime UpdatedDateUTCString { get; set; }
        public bool HasAccount { get; set; }
        public bool IsReconciled { get; set; }
        public Account Account { get; set; }
        public PaymentInvoice Invoice { get; set; }
        public bool HasValidationErrors { get; set; }
    }

    public class PaymentResponse
    {
        public List<PaymentInfo> Payments { get; set; }
    }

    public class PaymentsResponse
    {
        public List<PaymentInfo> Payments { get; set; }
    }

    public class PaymentAccountCode
    {
        public string Code { get; set; }
    }

    public class PaymentInvoiceID
    {
        public string InvoiceID { get; set; }
    }

    public class SinglePayment
    {
        public PaymentInvoiceID Invoice { get; set; }
        public PaymentAccountCode Account { get; set; }
        public string Date { get; set; }
        public double Amount { get; set; }
        public double EnteredTotal { get; set; }
        public double RoundingAmount { get; set; }

        
    }

    public class PaymentAccountID
    {
        public string AccountID { get; set; }
    }

    

    public class MultiPayment
    {
        public PaymentInvoiceID Invoice { get; set; }
        public PaymentAccountID Account { get; set; }
        public string Date { get; set; }
        public double Amount { get; set; }
    }

    public class MultiPayments
    {
        public List<MultiPayment> Payments { get; set; }
    }

    public class PaymentAccountIDCode
    {
        public string AccountID { get; set; }
        public string Code { get; set; }
    }

    public class CreditNote
    {
        public string CreditNoteID { get; set; }
    }
    public class Overpayment
    {
        public string OverpaymentID { get; set; }
    }
    public class PaymentInformation
    {
        public PaymentInvoiceID Invoice { get; set; }
        public PaymentAccountIDCode Account { get; set; }
        public string Date { get; set; }
        public double Amount { get; set; }
        public CreditNote CreditNote { get; set; }
        public string Reference { get; set; }
        public Prepayment Prepayment { get; set; }
        public Overpayment Overpayment { get; set; }
    }

    public class Prepayment
    {
        public string PrepaymentID { get; set; }
    }

    public class PaymentsOrRefundForDifferentType
    {
        public List<PaymentInformation> Payments { get; set; }
    }

   

    public class PaymentInvoiceNumber
    {
        public string InvoiceNumber { get; set; }
    }

    public class ReconciledPayment
    {
        public PaymentInvoiceNumber Invoice { get; set; }
        public PaymentAccountCode Account { get; set; }
        public string Date { get; set; }
        public double Amount { get; set; }
        public bool IsReconciled { get; set; }
    }

    
    public class MultiCurrencyPayment
    {
        public PaymentInvoiceNumber Invoice { get; set; }
        public PaymentAccountCode Account { get; set; }
        public string Date { get; set; }
        public double Amount { get; set; }
        public double BankAmount { get; set; }
    }

    public class PaymentStatus
    {
        public string Status { get; set; }
    }

    public class PaymentHistoryRecord
    {
        public string Changes { get; set; }
        public DateTime DateUTCString { get; set; }
        public DateTime DateUTC { get; set; }
        public string User { get; set; }
        public string Details { get; set; }
    }

    public class PaymentHistory
    {
        public List<PaymentHistoryRecord> HistoryRecords { get; set; }
    }

    public class Allocation
    {
        public string AllocationID { get; set; }
        public double Amount { get; set; }
        public DateTime Date { get; set; }
        public CreditNoteInvoice Invoice { get; set; }
    }

    public class CreditNoteContact
    {
        public string ContactID { get; set; }
        public string Name { get; set; }
    }

    public class CreditNoteInfo
    {
        public CreditNoteContact Contact { get; set; }
        public DateTime DateString { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; }
        public string LineAmountTypes { get; set; }
        public double SubTotal { get; set; }
        public double TotalTax { get; set; }
        public double Total { get; set; }
        public DateTime UpdatedDateUTC { get; set; }
        public DateTime UpdatedDateUTCString { get; set; }
        public string CurrencyCode { get; set; }
        public DateTime FullyPaidOnDate { get; set; }
        public string Type { get; set; }
        public string CreditNoteID { get; set; }
        public string CreditNoteNumber { get; set; }
        public double CurrencyRate { get; set; }
        public double RemainingCredit { get; set; }
        public List<Allocation> Allocations { get; set; }
    }

    public class CreditNoteInvoice
    {
        public string InvoiceID { get; set; }
        public string InvoiceNumber { get; set; }
    }

    public class CreditNotesResponse
    {
        public List<CreditNoteInfo> CreditNotes { get; set; }
    }

    

    public class CreditNoteContactInfo
    {
        public string ContactID { get; set; }
        public string ContactStatus { get; set; }
        public string Name { get; set; }
    }

    public class CreditNoteInformation
    {
        public CreditNoteContactInfo Contact { get; set; }
        public DateTime DateString { get; set; }
        public DateTime Date { get; set; }
        public DateTime DueDate { get; set; }
        public string Status { get; set; }
        public string LineAmountTypes { get; set; }
        public List<CreditNoteLineItem> LineItems { get; set; }
        public double SubTotal { get; set; }
        public double TotalTax { get; set; }
        public double Total { get; set; }
        public DateTime UpdatedDateUTC { get; set; }
        public DateTime UpdatedDateUTCString { get; set; }
        public string CurrencyCode { get; set; }
        public DateTime FullyPaidOnDate { get; set; }
        public string Type { get; set; }
        public double RemainingCredit { get; set; }
        public List<Allocation> Allocations { get; set; }
        public bool HasAttachments { get; set; }
        public string CreditNoteID { get; set; }
        public string CreditNoteNumber { get; set; }
    }

    public class CreditNoteInvoiceID
    {
        public string InvoiceID { get; set; }
    }

    public class CreditNoteLineItem
    {
        public string Description { get; set; }
        public double UnitAmount { get; set; }
        public string TaxType { get; set; }
        public double TaxAmount { get; set; }
        public double LineAmount { get; set; }
        public string AccountCode { get; set; }
        public string AccountId { get; set; }
        public List<CreditNoteTracking> Tracking { get; set; }
        public double Quantity { get; set; }
    }

    public class CreditNoteResponse
    {
        public List<CreditNoteInformation> CreditNotes { get; set; }
    }

    public class CreditNoteTracking
    {
        public string Name { get; set; }
        public string Option { get; set; }
        public string TrackingCategoryID { get; set; }
        public string TrackingOptionID { get; set; }
    }
    

    public class PostCreditNote
    {
        public string Type { get; set; }
        public CreditNoteContact Contact { get; set; }
    }

    public class PostDraftCreditNote
    {
        public string Type { get; set; }

        public CreditNoteContact Contact { get; set; }

        public string Date { get; set; }

        public string LineAmountTypes { get; set; }

        public List<LineItems> LineItems { get; set; }
    }

    public class LineItems
    {
        public string Description { get; set; }

        public double Quantity { get; set; }

        public double UnitAmount { get; set; }

        public string AccountCode { get; set; }
    }

    public class PostApprovedCreditNote
    {
        public string Type { get; set; }
        public string Status { get; set; }
        public CreditNoteContact Contact { get; set; }
        public string Date { get; set; }
        public string LineAmountTypes { get; set; }
        public List<LineItems> LineItems { get; set; }
    }

    

    public class PutAllocateCreditNote
    {
        public double Amount { get; set; }
        public CreditNoteInvoiceID Invoice { get; set; }
    }

    public class CreditNoteHistoryRecord
    {
        public string Changes { get; set; }
        public DateTime DateUTCString { get; set; }
        public DateTime DateUTC { get; set; }
        public string User { get; set; }
        public string Details { get; set; }
    }

    public class CreditNoteHistory
    {
        public List<CreditNoteHistoryRecord> HistoryRecords { get; set; }
    }



    public class DeleteCreditNoteAllocationsResponse
    {
        public string AllocationID { get; set; }
        public DateTime Date { get; set; }
        public CreditNoteInvoiceID Invoice { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class WebhookData
    {
        public List<object> events { get; set; }
        public int lastEventSequence { get; set; }
        public int firstEventSequence { get; set; }
        public string entropy { get; set; }
    }


    public class OAuth2RedirectUri
    {
        public string state { get; set; }

        public string error { get; set; }

        public string code { get; set; }
    }

    public class AccessTokenResponse
    {
        public string access_token { get; set; }

        public string expires_in { get; set; }
        public string id_token { get; set; }

        public string token_type { get; set; }

        public string refresh_token { get; set; }
    }

    public class XeroConnections
    {
        public string id { get; set; }
        public string authEventId { get; set; }
        public string tenantId { get; set; }
        public string tenantType { get; set; }
        public string tenantName { get; set; }
        public DateTime createdDateUtc { get; set; }
        public DateTime updatedDateUtc { get; set; }
    }

    public class RevokeXeroToken
    { 
        public string token { set; get; }
    }

    
    public class TokenEncryptionService
    {
        private readonly IDataProtector _protector;

        public TokenEncryptionService(IDataProtectionProvider provider)
        {
            // Create a purpose-specific protector
            _protector = provider.CreateProtector("Xero.Token.Protector.v1");
        }

        public string ProtectData(string plaintext) => _protector.Protect(plaintext);

        public string UnprotectData(string ciphertext) => _protector.Unprotect(ciphertext);
    }

    public interface ISharedStateService
    {
        string SavedValue { get; set; }
    }

    public class SharedStateService : ISharedStateService
    {
        public string SavedValue { get; set; }
    }


}
