/*
 * Firefly III API
 *
 * This is the documentation of the Firefly III API. You can find accompanying documentation on the website of Firefly III itself (see below). Please report any bugs or issues.
 *
 * The pinned API version is recorded in FireflyIIINet.csproj and README.md.
 * Contact: james@firefly-iii.org
 */


using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;
using OpenAPIDateConverter = FireflyIIINet.Client.OpenAPIDateConverter;

namespace FireflyIIINet.Model
{
    /// <summary>
    /// TransactionSplit
    /// </summary>
    [DataContract(Name = "TransactionSplit")]
    public partial class TransactionSplit : IEquatable<TransactionSplit>, IValidatableObject
    {

        /// <summary>
        /// Gets or Sets Type
        /// </summary>
        [DataMember(Name = "type", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("type")]
        public TransactionTypeProperty Type { get; set; }

        /// <summary>
        /// Gets or Sets SourceType
        /// </summary>
        [DataMember(Name = "source_type", EmitDefaultValue = true)]
        [JsonPropertyName("source_type")]
        public AccountTypeProperty? SourceType { get; set; }

        /// <summary>
        /// Gets or Sets DestinationType
        /// </summary>
        [DataMember(Name = "destination_type", EmitDefaultValue = true)]
        [JsonPropertyName("destination_type")]
        public AccountTypeProperty? DestinationType { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="TransactionSplit" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected TransactionSplit() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="TransactionSplit" /> class.
        /// </summary>
        /// <param name="type">type (required).</param>
        /// <param name="date">Date of the transaction (required).</param>
        /// <param name="order">Order of this entry in the list of transactions..</param>
        /// <param name="currencyId">CurrencyProperties ID. Default is the source account&#39;s currency, or the user&#39;s default currency. Can be used instead of currency_code..</param>
        /// <param name="currencyCode">CurrencyProperties code. Default is the source account&#39;s currency, or the user&#39;s default currency. Can be used instead of currency_id..</param>
        /// <param name="foreignCurrencyId">CurrencyProperties ID of the foreign currency. Default is null. Is required when you submit a foreign amount..</param>
        /// <param name="foreignCurrencyCode">CurrencyProperties code of the foreign currency. Default is NULL. Can be used instead of the foreign_currency_id, but this or the ID is required when submitting a foreign amount..</param>
        /// <param name="amount">Amount of the transaction. (required).</param>
        /// <param name="foreignAmount">The amount in a foreign currency..</param>
        /// <param name="description">Description of the transaction. (required).</param>
        /// <param name="sourceId">ID of the source account. For a withdrawal or a transfer, this must always be an asset account. For deposits, this must be a revenue account. (required).</param>
        /// <param name="sourceName">Name of the source account. For a withdrawal or a transfer, this must always be an asset account. For deposits, this must be a revenue account. Can be used instead of the source_id. If the transaction is a deposit, the source_name can be filled in freely: the account will be created based on the name..</param>
        /// <param name="sourceType">sourceType.</param>
        /// <param name="destinationId">ID of the destination account. For a deposit or a transfer, this must always be an asset account. For withdrawals this must be an expense account. (required).</param>
        /// <param name="destinationName">Name of the destination account. You can submit the name instead of the ID. For everything except transfers, the account will be auto-generated if unknown, so submitting a name is enough..</param>
        /// <param name="destinationType">destinationType.</param>
        /// <param name="budgetId">The budget ID for this transaction..</param>
        /// <param name="categoryId">The category ID for this transaction..</param>
        /// <param name="categoryName">The name of the category to be used. If the category is unknown, it will be created. If the ID and the name point to different categories, the ID overrules the name..</param>
        /// <param name="billId">Optional. Use either this or the bill_name.</param>
        /// <param name="billName">Optional. Use either this or the bill_id.</param>
        /// <param name="reconciled">If the transaction has been reconciled already. When you set this, the amount can no longer be edited by the user..</param>
        /// <param name="notes">notes.</param>
        /// <param name="tags">Array of tags..</param>
        /// <param name="internalReference">Reference to internal reference of other systems..</param>
        /// <param name="externalId">Reference to external ID in other systems..</param>
        /// <param name="externalUrl">External, custom URL for this transaction..</param>
        /// <param name="sepaCc">SEPA Clearing Code.</param>
        /// <param name="sepaCtOp">SEPA Opposing AccountProperties Identifier.</param>
        /// <param name="sepaCtId">SEPA end-to-end Identifier.</param>
        /// <param name="sepaDb">SEPA mandate identifier.</param>
        /// <param name="sepaCountry">SEPA Country.</param>
        /// <param name="sepaEp">SEPA External Purpose indicator.</param>
        /// <param name="sepaCi">SEPA Creditor Identifier.</param>
        /// <param name="sepaBatchId">SEPA Batch ID.</param>
        /// <param name="interestDate">interestDate.</param>
        /// <param name="bookDate">bookDate.</param>
        /// <param name="processDate">processDate.</param>
        /// <param name="dueDate">dueDate.</param>
        /// <param name="paymentDate">paymentDate.</param>
        /// <param name="invoiceDate">invoiceDate.</param>
        /// <param name="latitude">Latitude of the transaction&#39;s location, if applicable. Can be used to draw a map..</param>
        /// <param name="longitude">Latitude of the transaction&#39;s location, if applicable. Can be used to draw a map..</param>
        /// <param name="zoomLevel">Zoom level for the map, if drawn. This to set the box right. Unfortunately this is a proprietary value because each map provider has different zoom levels..</param>
        /// <param name="hasAttachments">If the transaction has attachments..</param>
        /// <param name="currencyName">Currency name for the currency of this transaction..</param>
        /// <param name="currencyDecimalPlaces">Number of decimals used in this currency..</param>
        /// <param name="primaryCurrencyCode">Returns the primary currency code of the administration. This currency is used as the currency for all &#96;pc_*&#96; amount and balance fields of this account..</param>
        /// <param name="pcAmount">Amount of the transaction in the primary currency of this administration. The &#96;primary_currency_*&#96; fields reflect the currency used. This field is NULL if the user does have &#39;convert to primary&#39; set to true in their settings..</param>
        /// <param name="pcForeignAmount">Foreign amount of the transaction in the primary currency of this administration. The &#96;primary_currency_*&#96; fields reflect the currency used. This field is NULL if the user does have &#39;convert to primary&#39; set to true in their settings..</param>
        /// <param name="sourceBalanceAfter">The balance of the source account. This is the balance in the account&#39;s currency which may be different from this transaction, and is not provided in this model..</param>
        /// <param name="pcSourceBalanceAfter">The balance of the source account in the primary currency of this administration. The &#96;primary_currency_*&#96; fields reflect the currency used. This field is NULL if the user does have &#39;convert to primary&#39; set to true in their settings..</param>
        /// <param name="destinationBalanceAfter">The balance of the destination account. This is the balance in the account&#39;s currency which may be different from this transaction, and is not provided in this model..</param>
        /// <param name="pcDestinationBalanceAfter">The balance of the destination account in the primary currency of this administration. The &#96;primary_currency_*&#96; fields reflect the currency used. This field is NULL if the user does have &#39;convert to primary&#39; set to true in their settings..</param>
        /// <param name="subscriptionId">The associated subscription ID for this transaction..</param>
        /// <param name="subscriptionName">The associated subscription name for this transaction..</param>
        public TransactionSplit(TransactionTypeProperty type = default(TransactionTypeProperty), DateTime? date = default(DateTime?), int? order = default(int?), string? currencyId = default(string), string? currencyCode = default(string), string? foreignCurrencyId = default(string), string? foreignCurrencyCode = default(string), string amount = default(string), string? foreignAmount = default(string), string description = default(string), string? sourceId = default(string), string? sourceName = default(string), AccountTypeProperty? sourceType = default(AccountTypeProperty?), string? destinationId = default(string), string? destinationName = default(string), AccountTypeProperty? destinationType = default(AccountTypeProperty?), string? budgetId = default(string), string? categoryId = default(string), string? categoryName = default(string), string? billId = default(string), string? billName = default(string), bool reconciled = default(bool), string? notes = default(string), List<string>? tags = default(List<string>), string? internalReference = default(string), string? externalId = default(string), string? externalUrl = default(string), string? sepaCc = default(string), string? sepaCtOp = default(string), string? sepaCtId = default(string), string? sepaDb = default(string), string? sepaCountry = default(string), string? sepaEp = default(string), string? sepaCi = default(string), string? sepaBatchId = default(string), DateTime? interestDate = default(DateTime?), DateTime? bookDate = default(DateTime?), DateTime? processDate = default(DateTime?), DateTime? dueDate = default(DateTime?), DateTime? paymentDate = default(DateTime?), DateTime? invoiceDate = default(DateTime?), double? latitude = default(double?), double? longitude = default(double?), int? zoomLevel = default(int?), bool hasAttachments = default(bool), string? currencyName = default(string), int currencyDecimalPlaces = default(int), string? primaryCurrencyCode = default(string), string? pcAmount = default(string), string? pcForeignAmount = default(string), string? sourceBalanceAfter = default(string), string? pcSourceBalanceAfter = default(string), string? destinationBalanceAfter = default(string), string? pcDestinationBalanceAfter = default(string), string? subscriptionId = default(string), string? subscriptionName = default(string))
        {
            Type = type;
            Date = date ?? default(DateTime);
            // to ensure "amount" is required (not null)
            if (amount == null)
            {
                throw new ArgumentNullException("amount is a required property for TransactionSplit and cannot be null");
            }
            Amount = amount;
            // to ensure "description" is required (not null)
            if (description == null)
            {
                throw new ArgumentNullException("description is a required property for TransactionSplit and cannot be null");
            }
            Description = description;
            SourceId = sourceId;
            DestinationId = destinationId;
            Order = order;
            CurrencyId = currencyId;
            CurrencyCode = currencyCode;
            ForeignCurrencyId = foreignCurrencyId;
            ForeignCurrencyCode = foreignCurrencyCode;
            ForeignAmount = foreignAmount;
            SourceName = sourceName;
            SourceType = sourceType;
            DestinationName = destinationName;
            DestinationType = destinationType;
            BudgetId = budgetId;
            CategoryId = categoryId;
            CategoryName = categoryName;
            BillId = billId;
            BillName = billName;
            Reconciled = reconciled;
            Notes = notes;
            Tags = tags;
            InternalReference = internalReference;
            ExternalId = externalId;
            ExternalUrl = externalUrl;
            SepaCc = sepaCc;
            SepaCtOp = sepaCtOp;
            SepaCtId = sepaCtId;
            SepaDb = sepaDb;
            SepaCountry = sepaCountry;
            SepaEp = sepaEp;
            SepaCi = sepaCi;
            SepaBatchId = sepaBatchId;
            InterestDate = interestDate;
            BookDate = bookDate;
            ProcessDate = processDate;
            DueDate = dueDate;
            PaymentDate = paymentDate;
            InvoiceDate = invoiceDate;
            Latitude = latitude;
            Longitude = longitude;
            ZoomLevel = zoomLevel;
            HasAttachments = hasAttachments;
            CurrencyName = currencyName;
            CurrencyDecimalPlaces = currencyDecimalPlaces;
            PrimaryCurrencyCode = primaryCurrencyCode;
            PcAmount = pcAmount;
            PcForeignAmount = pcForeignAmount;
            SourceBalanceAfter = sourceBalanceAfter;
            PcSourceBalanceAfter = pcSourceBalanceAfter;
            DestinationBalanceAfter = destinationBalanceAfter;
            PcDestinationBalanceAfter = pcDestinationBalanceAfter;
            SubscriptionId = subscriptionId;
            SubscriptionName = subscriptionName;
        }

        /// <summary>
        /// User ID
        /// </summary>
        /// <value>User ID</value>
        /// <example>3</example>
        [DataMember(Name = "user", EmitDefaultValue = true)]
        [JsonPropertyName("user")]
        [JsonInclude]
        public string User { get; private set; }

        /// <summary>
        /// Returns false as User should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeUser()
        {
            return false;
        }
        /// <summary>
        /// ID of the underlying transaction journal. Each transaction consists of a transaction group (see the top ID) and one or more journals making up the splits of the transaction. 
        /// </summary>
        /// <value>ID of the underlying transaction journal. Each transaction consists of a transaction group (see the top ID) and one or more journals making up the splits of the transaction. </value>
        /// <example>10421</example>
        [DataMember(Name = "transaction_journal_id", EmitDefaultValue = true)]
        [JsonPropertyName("transaction_journal_id")]
        [JsonInclude]
        public string TransactionJournalId { get; private set; }

        /// <summary>
        /// Returns false as TransactionJournalId should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeTransactionJournalId()
        {
            return false;
        }
        /// <summary>
        /// Date of the transaction
        /// </summary>
        /// <value>Date of the transaction</value>
        /// <example>2018-09-17T12:46:47+01:00</example>
        [DataMember(Name = "date", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("date")]
        public DateTime Date { get; set; }

        /// <summary>
        /// Order of this entry in the list of transactions.
        /// </summary>
        /// <value>Order of this entry in the list of transactions.</value>
        /// <example>0</example>
        [DataMember(Name = "order", EmitDefaultValue = false)]
        [JsonPropertyName("order")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public int? Order { get; set; }

        /// <summary>
        /// Indicates whether the transaction has a currency setting. For transactions this is always true.
        /// </summary>
        /// <value>Indicates whether the transaction has a currency setting. For transactions this is always true.</value>
        /// <example>true</example>
        [DataMember(Name = "object_has_currency_setting", EmitDefaultValue = true)]
        [JsonPropertyName("object_has_currency_setting")]
        [JsonInclude]
        public bool ObjectHasCurrencySetting { get; private set; }

        /// <summary>
        /// Returns false as ObjectHasCurrencySetting should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeObjectHasCurrencySetting()
        {
            return false;
        }
        /// <summary>
        /// Currency ID for the currency of this transaction.
        /// </summary>
        /// <value>Currency ID for the currency of this transaction.</value>
        /// <example>12</example>
        [DataMember(Name = "currency_id", EmitDefaultValue = true)]
        [JsonPropertyName("currency_id")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string CurrencyId { get; set; }

        /// <summary>
        /// Currency code for the currency of this transaction.
        /// </summary>
        /// <value>Currency code for the currency of this transaction.</value>
        /// <example>EUR</example>
        [DataMember(Name = "currency_code", EmitDefaultValue = true)]
        [JsonPropertyName("currency_code")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string CurrencyCode { get; set; }

        /// <summary>
        /// Gets or Sets CurrencySymbol
        /// </summary>
        /// <example>$</example>
        [DataMember(Name = "currency_symbol", EmitDefaultValue = true)]
        [JsonPropertyName("currency_symbol")]
        [JsonInclude]
        public string CurrencySymbol { get; private set; }

        /// <summary>
        /// Returns false as CurrencySymbol should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeCurrencySymbol()
        {
            return false;
        }
        /// <summary>
        /// Currency name for the currency of this transaction.
        /// </summary>
        /// <value>Currency name for the currency of this transaction.</value>
        /// <example>Euro</example>
        [DataMember(Name = "currency_name", EmitDefaultValue = true)]
        [JsonPropertyName("currency_name")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string CurrencyName { get; set; }

        /// <summary>
        /// Number of decimals used in this currency.
        /// </summary>
        /// <value>Number of decimals used in this currency.</value>
        /// <example>2</example>
        [DataMember(Name = "currency_decimal_places", EmitDefaultValue = true)]
        [JsonPropertyName("currency_decimal_places")]
        public int CurrencyDecimalPlaces { get; set; }

        /// <summary>
        /// CurrencyProperties ID of the foreign currency. Default is null. Is required when you submit a foreign amount.
        /// </summary>
        /// <value>CurrencyProperties ID of the foreign currency. Default is null. Is required when you submit a foreign amount.</value>
        /// <example>17</example>
        [DataMember(Name = "foreign_currency_id", EmitDefaultValue = false)]
        [JsonPropertyName("foreign_currency_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string ForeignCurrencyId { get; set; }

        /// <summary>
        /// CurrencyProperties code of the foreign currency. Default is NULL. Can be used instead of the foreign_currency_id, but this or the ID is required when submitting a foreign amount.
        /// </summary>
        /// <value>CurrencyProperties code of the foreign currency. Default is NULL. Can be used instead of the foreign_currency_id, but this or the ID is required when submitting a foreign amount.</value>
        /// <example>USD</example>
        [DataMember(Name = "foreign_currency_code", EmitDefaultValue = false)]
        [JsonPropertyName("foreign_currency_code")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string ForeignCurrencyCode { get; set; }

        /// <summary>
        /// Gets or Sets ForeignCurrencySymbol
        /// </summary>
        /// <example>$</example>
        [DataMember(Name = "foreign_currency_symbol", EmitDefaultValue = false)]
        [JsonPropertyName("foreign_currency_symbol")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [JsonInclude]
        public string ForeignCurrencySymbol { get; private set; }

        /// <summary>
        /// Returns false as ForeignCurrencySymbol should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeForeignCurrencySymbol()
        {
            return false;
        }
        /// <summary>
        /// Number of decimals in the currency
        /// </summary>
        /// <value>Number of decimals in the currency</value>
        /// <example>2</example>
        [DataMember(Name = "foreign_currency_decimal_places", EmitDefaultValue = false)]
        [JsonPropertyName("foreign_currency_decimal_places")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [JsonInclude]
        public int? ForeignCurrencyDecimalPlaces { get; private set; }

        /// <summary>
        /// Returns false as ForeignCurrencyDecimalPlaces should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeForeignCurrencyDecimalPlaces()
        {
            return false;
        }
        /// <summary>
        /// Returns the primary currency ID of the administration. This currency is used as the currency for all &#96;pc_*&#96; amount and balance fields of this account.
        /// </summary>
        /// <value>Returns the primary currency ID of the administration. This currency is used as the currency for all &#96;pc_*&#96; amount and balance fields of this account.</value>
        /// <example>12</example>
        [DataMember(Name = "primary_currency_id", EmitDefaultValue = false)]
        [JsonPropertyName("primary_currency_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [JsonInclude]
        public string PrimaryCurrencyId { get; private set; }

        /// <summary>
        /// Returns false as PrimaryCurrencyId should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializePrimaryCurrencyId()
        {
            return false;
        }
        /// <summary>
        /// Returns the primary currency code of the administration. This currency is used as the currency for all &#96;pc_*&#96; amount and balance fields of this account.
        /// </summary>
        /// <value>Returns the primary currency code of the administration. This currency is used as the currency for all &#96;pc_*&#96; amount and balance fields of this account.</value>
        /// <example>EUR</example>
        [DataMember(Name = "primary_currency_code", EmitDefaultValue = false)]
        [JsonPropertyName("primary_currency_code")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string PrimaryCurrencyCode { get; set; }

        /// <summary>
        /// See the other &#96;primary_*&#96; fields.
        /// </summary>
        /// <value>See the other &#96;primary_*&#96; fields.</value>
        /// <example>$</example>
        [DataMember(Name = "primary_currency_symbol", EmitDefaultValue = false)]
        [JsonPropertyName("primary_currency_symbol")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [JsonInclude]
        public string PrimaryCurrencySymbol { get; private set; }

        /// <summary>
        /// Returns false as PrimaryCurrencySymbol should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializePrimaryCurrencySymbol()
        {
            return false;
        }
        /// <summary>
        /// See the other &#96;primary_*&#96; fields.
        /// </summary>
        /// <value>See the other &#96;primary_*&#96; fields.</value>
        /// <example>2</example>
        [DataMember(Name = "primary_currency_decimal_places", EmitDefaultValue = false)]
        [JsonPropertyName("primary_currency_decimal_places")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [JsonInclude]
        public int? PrimaryCurrencyDecimalPlaces { get; private set; }

        /// <summary>
        /// Returns false as PrimaryCurrencyDecimalPlaces should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializePrimaryCurrencyDecimalPlaces()
        {
            return false;
        }
        /// <summary>
        /// Amount of the transaction.
        /// </summary>
        /// <value>Amount of the transaction.</value>
        /// <example>123.45</example>
        [DataMember(Name = "amount", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("amount")]
        public string Amount { get; set; }

        /// <summary>
        /// Amount of the transaction in the primary currency of this administration. The &#96;primary_currency_*&#96; fields reflect the currency used. This field is NULL if the user does have &#39;convert to primary&#39; set to true in their settings.
        /// </summary>
        /// <value>Amount of the transaction in the primary currency of this administration. The &#96;primary_currency_*&#96; fields reflect the currency used. This field is NULL if the user does have &#39;convert to primary&#39; set to true in their settings.</value>
        /// <example>123.45</example>
        [DataMember(Name = "pc_amount", EmitDefaultValue = true)]
        [JsonPropertyName("pc_amount")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string PcAmount { get; set; }

        /// <summary>
        /// The amount in a foreign currency.
        /// </summary>
        /// <value>The amount in a foreign currency.</value>
        /// <example>123.45</example>
        [DataMember(Name = "foreign_amount", EmitDefaultValue = false)]
        [JsonPropertyName("foreign_amount")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string ForeignAmount { get; set; }

        /// <summary>
        /// Foreign amount of the transaction in the primary currency of this administration. The &#96;primary_currency_*&#96; fields reflect the currency used. This field is NULL if the user does have &#39;convert to primary&#39; set to true in their settings.
        /// </summary>
        /// <value>Foreign amount of the transaction in the primary currency of this administration. The &#96;primary_currency_*&#96; fields reflect the currency used. This field is NULL if the user does have &#39;convert to primary&#39; set to true in their settings.</value>
        /// <example>123.45</example>
        [DataMember(Name = "pc_foreign_amount", EmitDefaultValue = true)]
        [JsonPropertyName("pc_foreign_amount")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string PcForeignAmount { get; set; }

        /// <summary>
        /// The balance of the source account. This is the balance in the account&#39;s currency which may be different from this transaction, and is not provided in this model.
        /// </summary>
        /// <value>The balance of the source account. This is the balance in the account&#39;s currency which may be different from this transaction, and is not provided in this model.</value>
        /// <example>123.45</example>
        [DataMember(Name = "source_balance_after", EmitDefaultValue = false)]
        [JsonPropertyName("source_balance_after")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string SourceBalanceAfter { get; set; }

        /// <summary>
        /// The balance of the source account in the primary currency of this administration. The &#96;primary_currency_*&#96; fields reflect the currency used. This field is NULL if the user does have &#39;convert to primary&#39; set to true in their settings.
        /// </summary>
        /// <value>The balance of the source account in the primary currency of this administration. The &#96;primary_currency_*&#96; fields reflect the currency used. This field is NULL if the user does have &#39;convert to primary&#39; set to true in their settings.</value>
        /// <example>123.45</example>
        [DataMember(Name = "pc_source_balance_after", EmitDefaultValue = false)]
        [JsonPropertyName("pc_source_balance_after")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string PcSourceBalanceAfter { get; set; }

        /// <summary>
        /// The balance of the destination account. This is the balance in the account&#39;s currency which may be different from this transaction, and is not provided in this model.
        /// </summary>
        /// <value>The balance of the destination account. This is the balance in the account&#39;s currency which may be different from this transaction, and is not provided in this model.</value>
        /// <example>123.45</example>
        [DataMember(Name = "destination_balance_after", EmitDefaultValue = false)]
        [JsonPropertyName("destination_balance_after")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string DestinationBalanceAfter { get; set; }

        /// <summary>
        /// The balance of the destination account in the primary currency of this administration. The &#96;primary_currency_*&#96; fields reflect the currency used. This field is NULL if the user does have &#39;convert to primary&#39; set to true in their settings.
        /// </summary>
        /// <value>The balance of the destination account in the primary currency of this administration. The &#96;primary_currency_*&#96; fields reflect the currency used. This field is NULL if the user does have &#39;convert to primary&#39; set to true in their settings.</value>
        /// <example>123.45</example>
        [DataMember(Name = "pc_destination_balance_after", EmitDefaultValue = false)]
        [JsonPropertyName("pc_destination_balance_after")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string PcDestinationBalanceAfter { get; set; }

        /// <summary>
        /// Description of the transaction.
        /// </summary>
        /// <value>Description of the transaction.</value>
        /// <example>Vegetables</example>
        [DataMember(Name = "description", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("description")]
        public string Description { get; set; }

        /// <summary>
        /// ID of the source account. For a withdrawal or a transfer, this must always be an asset account. For deposits, this must be a revenue account.
        /// </summary>
        /// <value>ID of the source account. For a withdrawal or a transfer, this must always be an asset account. For deposits, this must be a revenue account.</value>
        /// <example>2</example>
        [DataMember(Name = "source_id", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("source_id")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string SourceId { get; set; }

        /// <summary>
        /// Name of the source account. For a withdrawal or a transfer, this must always be an asset account. For deposits, this must be a revenue account. Can be used instead of the source_id. If the transaction is a deposit, the source_name can be filled in freely: the account will be created based on the name.
        /// </summary>
        /// <value>Name of the source account. For a withdrawal or a transfer, this must always be an asset account. For deposits, this must be a revenue account. Can be used instead of the source_id. If the transaction is a deposit, the source_name can be filled in freely: the account will be created based on the name.</value>
        /// <example>Checking account</example>
        [DataMember(Name = "source_name", EmitDefaultValue = false)]
        [JsonPropertyName("source_name")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string SourceName { get; set; }

        /// <summary>
        /// Gets or Sets SourceIban
        /// </summary>
        /// <example>NL02ABNA0123456789</example>
        [DataMember(Name = "source_iban", EmitDefaultValue = false)]
        [JsonPropertyName("source_iban")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [JsonInclude]
        public string SourceIban { get; private set; }

        /// <summary>
        /// Returns false as SourceIban should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeSourceIban()
        {
            return false;
        }
        /// <summary>
        /// ID of the destination account. For a deposit or a transfer, this must always be an asset account. For withdrawals this must be an expense account.
        /// </summary>
        /// <value>ID of the destination account. For a deposit or a transfer, this must always be an asset account. For withdrawals this must be an expense account.</value>
        /// <example>2</example>
        [DataMember(Name = "destination_id", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("destination_id")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string DestinationId { get; set; }

        /// <summary>
        /// Name of the destination account. You can submit the name instead of the ID. For everything except transfers, the account will be auto-generated if unknown, so submitting a name is enough.
        /// </summary>
        /// <value>Name of the destination account. You can submit the name instead of the ID. For everything except transfers, the account will be auto-generated if unknown, so submitting a name is enough.</value>
        /// <example>Buy and Large</example>
        [DataMember(Name = "destination_name", EmitDefaultValue = false)]
        [JsonPropertyName("destination_name")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string DestinationName { get; set; }

        /// <summary>
        /// Gets or Sets DestinationIban
        /// </summary>
        /// <example>NL02ABNA0123456789</example>
        [DataMember(Name = "destination_iban", EmitDefaultValue = false)]
        [JsonPropertyName("destination_iban")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [JsonInclude]
        public string DestinationIban { get; private set; }

        /// <summary>
        /// Returns false as DestinationIban should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeDestinationIban()
        {
            return false;
        }
        /// <summary>
        /// The budget ID for this transaction.
        /// </summary>
        /// <value>The budget ID for this transaction.</value>
        /// <example>4</example>
        [DataMember(Name = "budget_id", EmitDefaultValue = false)]
        [JsonPropertyName("budget_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string BudgetId { get; set; }

        /// <summary>
        /// The name of the budget to be used. If the budget name is unknown, the ID will be used or the value will be ignored.
        /// </summary>
        /// <value>The name of the budget to be used. If the budget name is unknown, the ID will be used or the value will be ignored.</value>
        /// <example>Groceries</example>
        [DataMember(Name = "budget_name", EmitDefaultValue = false)]
        [JsonPropertyName("budget_name")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [JsonInclude]
        public string BudgetName { get; private set; }

        /// <summary>
        /// Returns false as BudgetName should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeBudgetName()
        {
            return false;
        }
        /// <summary>
        /// The category ID for this transaction.
        /// </summary>
        /// <value>The category ID for this transaction.</value>
        /// <example>43</example>
        [DataMember(Name = "category_id", EmitDefaultValue = false)]
        [JsonPropertyName("category_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string CategoryId { get; set; }

        /// <summary>
        /// The name of the category to be used. If the category is unknown, it will be created. If the ID and the name point to different categories, the ID overrules the name.
        /// </summary>
        /// <value>The name of the category to be used. If the category is unknown, it will be created. If the ID and the name point to different categories, the ID overrules the name.</value>
        /// <example>Groceries</example>
        [DataMember(Name = "category_name", EmitDefaultValue = false)]
        [JsonPropertyName("category_name")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string CategoryName { get; set; }

        /// <summary>
        /// The associated subscription ID for this transaction. &#96;bill&#96; refers to the OLD name for subscriptions and this field will be removed.
        /// </summary>
        /// <value>The associated subscription ID for this transaction. &#96;bill&#96; refers to the OLD name for subscriptions and this field will be removed.</value>
        /// <example>111</example>
        [DataMember(Name = "bill_id", EmitDefaultValue = false)]
        [JsonPropertyName("bill_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string BillId { get; set; }

        /// <summary>
        /// The associated subscription name for this transaction. &#96;bill&#96; refers to the OLD name for subscriptions and this field will be removed.
        /// </summary>
        /// <value>The associated subscription name for this transaction. &#96;bill&#96; refers to the OLD name for subscriptions and this field will be removed.</value>
        /// <example>Monthly rent</example>
        [DataMember(Name = "bill_name", EmitDefaultValue = false)]
        [JsonPropertyName("bill_name")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string BillName { get; set; }

        /// <summary>
        /// The associated subscription ID for this transaction.
        /// </summary>
        /// <value>The associated subscription ID for this transaction.</value>
        /// <example>111</example>
        [DataMember(Name = "subscription_id", EmitDefaultValue = false)]
        [JsonPropertyName("subscription_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string SubscriptionId { get; set; }

        /// <summary>
        /// The associated subscription name for this transaction.
        /// </summary>
        /// <value>The associated subscription name for this transaction.</value>
        /// <example>Monthly rent</example>
        [DataMember(Name = "subscription_name", EmitDefaultValue = false)]
        [JsonPropertyName("subscription_name")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string SubscriptionName { get; set; }

        /// <summary>
        /// If the transaction has been reconciled already. When you set this, the amount can no longer be edited by the user.
        /// </summary>
        /// <value>If the transaction has been reconciled already. When you set this, the amount can no longer be edited by the user.</value>
        /// <example>false</example>
        [DataMember(Name = "reconciled", EmitDefaultValue = true)]
        [JsonPropertyName("reconciled")]
        public bool Reconciled { get; set; }

        /// <summary>
        /// Gets or Sets Notes
        /// </summary>
        /// <example>Some example notes</example>
        [DataMember(Name = "notes", EmitDefaultValue = false)]
        [JsonPropertyName("notes")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Notes { get; set; }

        /// <summary>
        /// Array of tags.
        /// </summary>
        /// <value>Array of tags.</value>
        [DataMember(Name = "tags", EmitDefaultValue = false)]
        [JsonPropertyName("tags")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public List<string> Tags { get; set; }

        /// <summary>
        /// Reference to internal reference of other systems.
        /// </summary>
        /// <value>Reference to internal reference of other systems.</value>
        [DataMember(Name = "internal_reference", EmitDefaultValue = false)]
        [JsonPropertyName("internal_reference")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string InternalReference { get; set; }

        /// <summary>
        /// Reference to external ID in other systems.
        /// </summary>
        /// <value>Reference to external ID in other systems.</value>
        [DataMember(Name = "external_id", EmitDefaultValue = false)]
        [JsonPropertyName("external_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string ExternalId { get; set; }

        /// <summary>
        /// External, custom URL for this transaction.
        /// </summary>
        /// <value>External, custom URL for this transaction.</value>
        [DataMember(Name = "external_url", EmitDefaultValue = false)]
        [JsonPropertyName("external_url")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string ExternalUrl { get; set; }

        /// <summary>
        /// System generated identifier for original creator of transaction.
        /// </summary>
        /// <value>System generated identifier for original creator of transaction.</value>
        [DataMember(Name = "original_source", EmitDefaultValue = false)]
        [JsonPropertyName("original_source")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [JsonInclude]
        public string OriginalSource { get; private set; }

        /// <summary>
        /// Returns false as OriginalSource should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeOriginalSource()
        {
            return false;
        }
        /// <summary>
        /// Reference to recurrence that made the transaction.
        /// </summary>
        /// <value>Reference to recurrence that made the transaction.</value>
        [DataMember(Name = "recurrence_id", EmitDefaultValue = false)]
        [JsonPropertyName("recurrence_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [JsonInclude]
        public string RecurrenceId { get; private set; }

        /// <summary>
        /// Returns false as RecurrenceId should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeRecurrenceId()
        {
            return false;
        }
        /// <summary>
        /// Total number of transactions expected to be created by this recurrence repetition. Will be 0 if infinite.
        /// </summary>
        /// <value>Total number of transactions expected to be created by this recurrence repetition. Will be 0 if infinite.</value>
        /// <example>0</example>
        [DataMember(Name = "recurrence_total", EmitDefaultValue = false)]
        [JsonPropertyName("recurrence_total")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [JsonInclude]
        public int? RecurrenceTotal { get; private set; }

        /// <summary>
        /// Returns false as RecurrenceTotal should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeRecurrenceTotal()
        {
            return false;
        }
        /// <summary>
        /// The # of the current transaction created under this recurrence.
        /// </summary>
        /// <value>The # of the current transaction created under this recurrence.</value>
        /// <example>12</example>
        [DataMember(Name = "recurrence_count", EmitDefaultValue = false)]
        [JsonPropertyName("recurrence_count")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [JsonInclude]
        public int? RecurrenceCount { get; private set; }

        /// <summary>
        /// Returns false as RecurrenceCount should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeRecurrenceCount()
        {
            return false;
        }
        /// <summary>
        /// Hash value of original import transaction (for duplicate detection).
        /// </summary>
        /// <value>Hash value of original import transaction (for duplicate detection).</value>
        [DataMember(Name = "import_hash_v2", EmitDefaultValue = false)]
        [JsonPropertyName("import_hash_v2")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [JsonInclude]
        public string ImportHashV2 { get; private set; }

        /// <summary>
        /// Returns false as ImportHashV2 should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeImportHashV2()
        {
            return false;
        }
        /// <summary>
        /// SEPA Clearing Code
        /// </summary>
        /// <value>SEPA Clearing Code</value>
        [DataMember(Name = "sepa_cc", EmitDefaultValue = false)]
        [JsonPropertyName("sepa_cc")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string SepaCc { get; set; }

        /// <summary>
        /// SEPA Opposing AccountProperties Identifier
        /// </summary>
        /// <value>SEPA Opposing AccountProperties Identifier</value>
        [DataMember(Name = "sepa_ct_op", EmitDefaultValue = false)]
        [JsonPropertyName("sepa_ct_op")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string SepaCtOp { get; set; }

        /// <summary>
        /// SEPA end-to-end Identifier
        /// </summary>
        /// <value>SEPA end-to-end Identifier</value>
        [DataMember(Name = "sepa_ct_id", EmitDefaultValue = false)]
        [JsonPropertyName("sepa_ct_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string SepaCtId { get; set; }

        /// <summary>
        /// SEPA mandate identifier
        /// </summary>
        /// <value>SEPA mandate identifier</value>
        [DataMember(Name = "sepa_db", EmitDefaultValue = false)]
        [JsonPropertyName("sepa_db")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string SepaDb { get; set; }

        /// <summary>
        /// SEPA Country
        /// </summary>
        /// <value>SEPA Country</value>
        [DataMember(Name = "sepa_country", EmitDefaultValue = false)]
        [JsonPropertyName("sepa_country")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string SepaCountry { get; set; }

        /// <summary>
        /// SEPA External Purpose indicator
        /// </summary>
        /// <value>SEPA External Purpose indicator</value>
        [DataMember(Name = "sepa_ep", EmitDefaultValue = false)]
        [JsonPropertyName("sepa_ep")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string SepaEp { get; set; }

        /// <summary>
        /// SEPA Creditor Identifier
        /// </summary>
        /// <value>SEPA Creditor Identifier</value>
        [DataMember(Name = "sepa_ci", EmitDefaultValue = false)]
        [JsonPropertyName("sepa_ci")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string SepaCi { get; set; }

        /// <summary>
        /// SEPA Batch ID
        /// </summary>
        /// <value>SEPA Batch ID</value>
        [DataMember(Name = "sepa_batch_id", EmitDefaultValue = false)]
        [JsonPropertyName("sepa_batch_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string SepaBatchId { get; set; }

        /// <summary>
        /// Gets or Sets InterestDate
        /// </summary>
        [DataMember(Name = "interest_date", EmitDefaultValue = false)]
        [JsonPropertyName("interest_date")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public DateTime? InterestDate { get; set; }

        /// <summary>
        /// Gets or Sets BookDate
        /// </summary>
        [DataMember(Name = "book_date", EmitDefaultValue = false)]
        [JsonPropertyName("book_date")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public DateTime? BookDate { get; set; }

        /// <summary>
        /// Gets or Sets ProcessDate
        /// </summary>
        [DataMember(Name = "process_date", EmitDefaultValue = false)]
        [JsonPropertyName("process_date")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public DateTime? ProcessDate { get; set; }

        /// <summary>
        /// Gets or Sets DueDate
        /// </summary>
        [DataMember(Name = "due_date", EmitDefaultValue = false)]
        [JsonPropertyName("due_date")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public DateTime? DueDate { get; set; }

        /// <summary>
        /// Gets or Sets PaymentDate
        /// </summary>
        [DataMember(Name = "payment_date", EmitDefaultValue = false)]
        [JsonPropertyName("payment_date")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public DateTime? PaymentDate { get; set; }

        /// <summary>
        /// Gets or Sets InvoiceDate
        /// </summary>
        [DataMember(Name = "invoice_date", EmitDefaultValue = false)]
        [JsonPropertyName("invoice_date")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public DateTime? InvoiceDate { get; set; }

        /// <summary>
        /// Latitude of the transaction&#39;s location, if applicable. Can be used to draw a map.
        /// </summary>
        /// <value>Latitude of the transaction&#39;s location, if applicable. Can be used to draw a map.</value>
        /// <example>51.983333</example>
        [DataMember(Name = "latitude", EmitDefaultValue = false)]
        [JsonPropertyName("latitude")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public double? Latitude { get; set; }

        /// <summary>
        /// Latitude of the transaction&#39;s location, if applicable. Can be used to draw a map.
        /// </summary>
        /// <value>Latitude of the transaction&#39;s location, if applicable. Can be used to draw a map.</value>
        /// <example>5.916667</example>
        [DataMember(Name = "longitude", EmitDefaultValue = false)]
        [JsonPropertyName("longitude")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public double? Longitude { get; set; }

        /// <summary>
        /// Zoom level for the map, if drawn. This to set the box right. Unfortunately this is a proprietary value because each map provider has different zoom levels.
        /// </summary>
        /// <value>Zoom level for the map, if drawn. This to set the box right. Unfortunately this is a proprietary value because each map provider has different zoom levels.</value>
        /// <example>6</example>
        [DataMember(Name = "zoom_level", EmitDefaultValue = false)]
        [JsonPropertyName("zoom_level")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public int? ZoomLevel { get; set; }

        /// <summary>
        /// If the transaction has attachments.
        /// </summary>
        /// <value>If the transaction has attachments.</value>
        /// <example>false</example>
        [DataMember(Name = "has_attachments", EmitDefaultValue = true)]
        [JsonPropertyName("has_attachments")]
        public bool HasAttachments { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class TransactionSplit {\n");
            sb.Append("  User: ").Append(User).Append("\n");
            sb.Append("  TransactionJournalId: ").Append(TransactionJournalId).Append("\n");
            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  Date: ").Append(Date).Append("\n");
            sb.Append("  Order: ").Append(Order).Append("\n");
            sb.Append("  ObjectHasCurrencySetting: ").Append(ObjectHasCurrencySetting).Append("\n");
            sb.Append("  CurrencyId: ").Append(CurrencyId).Append("\n");
            sb.Append("  CurrencyCode: ").Append(CurrencyCode).Append("\n");
            sb.Append("  CurrencySymbol: ").Append(CurrencySymbol).Append("\n");
            sb.Append("  CurrencyName: ").Append(CurrencyName).Append("\n");
            sb.Append("  CurrencyDecimalPlaces: ").Append(CurrencyDecimalPlaces).Append("\n");
            sb.Append("  ForeignCurrencyId: ").Append(ForeignCurrencyId).Append("\n");
            sb.Append("  ForeignCurrencyCode: ").Append(ForeignCurrencyCode).Append("\n");
            sb.Append("  ForeignCurrencySymbol: ").Append(ForeignCurrencySymbol).Append("\n");
            sb.Append("  ForeignCurrencyDecimalPlaces: ").Append(ForeignCurrencyDecimalPlaces).Append("\n");
            sb.Append("  PrimaryCurrencyId: ").Append(PrimaryCurrencyId).Append("\n");
            sb.Append("  PrimaryCurrencyCode: ").Append(PrimaryCurrencyCode).Append("\n");
            sb.Append("  PrimaryCurrencySymbol: ").Append(PrimaryCurrencySymbol).Append("\n");
            sb.Append("  PrimaryCurrencyDecimalPlaces: ").Append(PrimaryCurrencyDecimalPlaces).Append("\n");
            sb.Append("  Amount: ").Append(Amount).Append("\n");
            sb.Append("  PcAmount: ").Append(PcAmount).Append("\n");
            sb.Append("  ForeignAmount: ").Append(ForeignAmount).Append("\n");
            sb.Append("  PcForeignAmount: ").Append(PcForeignAmount).Append("\n");
            sb.Append("  SourceBalanceAfter: ").Append(SourceBalanceAfter).Append("\n");
            sb.Append("  PcSourceBalanceAfter: ").Append(PcSourceBalanceAfter).Append("\n");
            sb.Append("  DestinationBalanceAfter: ").Append(DestinationBalanceAfter).Append("\n");
            sb.Append("  PcDestinationBalanceAfter: ").Append(PcDestinationBalanceAfter).Append("\n");
            sb.Append("  Description: ").Append(Description).Append("\n");
            sb.Append("  SourceId: ").Append(SourceId).Append("\n");
            sb.Append("  SourceName: ").Append(SourceName).Append("\n");
            sb.Append("  SourceIban: ").Append(SourceIban).Append("\n");
            sb.Append("  SourceType: ").Append(SourceType).Append("\n");
            sb.Append("  DestinationId: ").Append(DestinationId).Append("\n");
            sb.Append("  DestinationName: ").Append(DestinationName).Append("\n");
            sb.Append("  DestinationIban: ").Append(DestinationIban).Append("\n");
            sb.Append("  DestinationType: ").Append(DestinationType).Append("\n");
            sb.Append("  BudgetId: ").Append(BudgetId).Append("\n");
            sb.Append("  BudgetName: ").Append(BudgetName).Append("\n");
            sb.Append("  CategoryId: ").Append(CategoryId).Append("\n");
            sb.Append("  CategoryName: ").Append(CategoryName).Append("\n");
            sb.Append("  BillId: ").Append(BillId).Append("\n");
            sb.Append("  BillName: ").Append(BillName).Append("\n");
            sb.Append("  SubscriptionId: ").Append(SubscriptionId).Append("\n");
            sb.Append("  SubscriptionName: ").Append(SubscriptionName).Append("\n");
            sb.Append("  Reconciled: ").Append(Reconciled).Append("\n");
            sb.Append("  Notes: ").Append(Notes).Append("\n");
            sb.Append("  Tags: ").Append(Tags).Append("\n");
            sb.Append("  InternalReference: ").Append(InternalReference).Append("\n");
            sb.Append("  ExternalId: ").Append(ExternalId).Append("\n");
            sb.Append("  ExternalUrl: ").Append(ExternalUrl).Append("\n");
            sb.Append("  OriginalSource: ").Append(OriginalSource).Append("\n");
            sb.Append("  RecurrenceId: ").Append(RecurrenceId).Append("\n");
            sb.Append("  RecurrenceTotal: ").Append(RecurrenceTotal).Append("\n");
            sb.Append("  RecurrenceCount: ").Append(RecurrenceCount).Append("\n");
            sb.Append("  ImportHashV2: ").Append(ImportHashV2).Append("\n");
            sb.Append("  SepaCc: ").Append(SepaCc).Append("\n");
            sb.Append("  SepaCtOp: ").Append(SepaCtOp).Append("\n");
            sb.Append("  SepaCtId: ").Append(SepaCtId).Append("\n");
            sb.Append("  SepaDb: ").Append(SepaDb).Append("\n");
            sb.Append("  SepaCountry: ").Append(SepaCountry).Append("\n");
            sb.Append("  SepaEp: ").Append(SepaEp).Append("\n");
            sb.Append("  SepaCi: ").Append(SepaCi).Append("\n");
            sb.Append("  SepaBatchId: ").Append(SepaBatchId).Append("\n");
            sb.Append("  InterestDate: ").Append(InterestDate).Append("\n");
            sb.Append("  BookDate: ").Append(BookDate).Append("\n");
            sb.Append("  ProcessDate: ").Append(ProcessDate).Append("\n");
            sb.Append("  DueDate: ").Append(DueDate).Append("\n");
            sb.Append("  PaymentDate: ").Append(PaymentDate).Append("\n");
            sb.Append("  InvoiceDate: ").Append(InvoiceDate).Append("\n");
            sb.Append("  Latitude: ").Append(Latitude).Append("\n");
            sb.Append("  Longitude: ").Append(Longitude).Append("\n");
            sb.Append("  ZoomLevel: ").Append(ZoomLevel).Append("\n");
            sb.Append("  HasAttachments: ").Append(HasAttachments).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns the JSON string presentation of the object
        /// </summary>
        /// <returns>JSON string presentation of the object</returns>
        public virtual string ToJson()
        {
            return System.Text.Json.JsonSerializer.Serialize(this, FireflyIIINet.Client.SerializerOptions.Indented);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        /// <param name="input">Object to be compared</param>
        /// <returns>Boolean</returns>
        public override bool Equals(object input)
        {
            return Equals(input as TransactionSplit);
        }

        /// <summary>
        /// Returns true if TransactionSplit instances are equal
        /// </summary>
        /// <param name="input">Instance of TransactionSplit to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(TransactionSplit input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    User == input.User ||
					User.Equals(input.User)
                ) && 
                (
                    TransactionJournalId == input.TransactionJournalId ||
					TransactionJournalId.Equals(input.TransactionJournalId)
                ) && 
                (
                    Type == input.Type ||
                    Type.Equals(input.Type)
                ) && 
                (
                    Date == input.Date ||
					Date.Equals(input.Date)
                ) && 
                (
                    Order == input.Order ||
                    (Order != null &&
                    Order.Equals(input.Order))
                ) &&
                (
                    ObjectHasCurrencySetting == input.ObjectHasCurrencySetting ||
                    ObjectHasCurrencySetting.Equals(input.ObjectHasCurrencySetting)
                ) &&
                (
                    CurrencyId == input.CurrencyId ||
                    (CurrencyId != null &&
                    CurrencyId.Equals(input.CurrencyId))
                ) && 
                (
                    CurrencyCode == input.CurrencyCode ||
                    (CurrencyCode != null &&
                    CurrencyCode.Equals(input.CurrencyCode))
                ) && 
                (
                    CurrencySymbol == input.CurrencySymbol ||
					CurrencySymbol.Equals(input.CurrencySymbol)
                ) && 
                (
                    CurrencyName == input.CurrencyName ||
					CurrencyName.Equals(input.CurrencyName)
                ) && 
                (
                    CurrencyDecimalPlaces == input.CurrencyDecimalPlaces ||
                    CurrencyDecimalPlaces.Equals(input.CurrencyDecimalPlaces)
                ) && 
                (
                    ForeignCurrencyId == input.ForeignCurrencyId ||
                    (ForeignCurrencyId != null &&
                    ForeignCurrencyId.Equals(input.ForeignCurrencyId))
                ) && 
                (
                    ForeignCurrencyCode == input.ForeignCurrencyCode ||
                    (ForeignCurrencyCode != null &&
                    ForeignCurrencyCode.Equals(input.ForeignCurrencyCode))
                ) && 
                (
                    ForeignCurrencySymbol == input.ForeignCurrencySymbol ||
                    (ForeignCurrencySymbol != null &&
                    ForeignCurrencySymbol.Equals(input.ForeignCurrencySymbol))
                ) && 
                (
                    ForeignCurrencyDecimalPlaces == input.ForeignCurrencyDecimalPlaces ||
                    (ForeignCurrencyDecimalPlaces != null &&
                    ForeignCurrencyDecimalPlaces.Equals(input.ForeignCurrencyDecimalPlaces))
                ) &&
                (
                    PrimaryCurrencyId == input.PrimaryCurrencyId ||
                    (PrimaryCurrencyId != null &&
                    PrimaryCurrencyId.Equals(input.PrimaryCurrencyId))
                ) &&
                (
                    PrimaryCurrencyCode == input.PrimaryCurrencyCode ||
                    (PrimaryCurrencyCode != null &&
                    PrimaryCurrencyCode.Equals(input.PrimaryCurrencyCode))
                ) &&
                (
                    PrimaryCurrencySymbol == input.PrimaryCurrencySymbol ||
                    (PrimaryCurrencySymbol != null &&
                    PrimaryCurrencySymbol.Equals(input.PrimaryCurrencySymbol))
                ) &&
                (
                    PrimaryCurrencyDecimalPlaces == input.PrimaryCurrencyDecimalPlaces ||
                    (PrimaryCurrencyDecimalPlaces != null &&
                    PrimaryCurrencyDecimalPlaces.Equals(input.PrimaryCurrencyDecimalPlaces))
                ) &&
                (
                    Amount == input.Amount ||
					Amount.Equals(input.Amount)
                ) &&
                (
                    PcAmount == input.PcAmount ||
					PcAmount.Equals(input.PcAmount)
                ) &&
                (
                    ForeignAmount == input.ForeignAmount ||
                    (ForeignAmount != null &&
                    ForeignAmount.Equals(input.ForeignAmount))
                ) &&
                (
                    PcForeignAmount == input.PcForeignAmount ||
					PcForeignAmount.Equals(input.PcForeignAmount)
                ) &&
                (
                    SourceBalanceAfter == input.SourceBalanceAfter ||
                    (SourceBalanceAfter != null &&
                    SourceBalanceAfter.Equals(input.SourceBalanceAfter))
                ) &&
                (
                    PcSourceBalanceAfter == input.PcSourceBalanceAfter ||
                    (PcSourceBalanceAfter != null &&
                    PcSourceBalanceAfter.Equals(input.PcSourceBalanceAfter))
                ) &&
                (
                    DestinationBalanceAfter == input.DestinationBalanceAfter ||
                    (DestinationBalanceAfter != null &&
                    DestinationBalanceAfter.Equals(input.DestinationBalanceAfter))
                ) &&
                (
                    PcDestinationBalanceAfter == input.PcDestinationBalanceAfter ||
                    (PcDestinationBalanceAfter != null &&
                    PcDestinationBalanceAfter.Equals(input.PcDestinationBalanceAfter))
                ) &&
                (
                    Description == input.Description ||
					Description.Equals(input.Description)
                ) && 
                (
                    SourceId == input.SourceId ||
                    (SourceId != null &&
                    SourceId.Equals(input.SourceId))
                ) && 
                (
                    SourceName == input.SourceName ||
                    (SourceName != null &&
                    SourceName.Equals(input.SourceName))
                ) && 
                (
                    SourceIban == input.SourceIban ||
                    (SourceIban != null &&
                    SourceIban.Equals(input.SourceIban))
                ) && 
                (
                    SourceType == input.SourceType ||
                    SourceType.Equals(input.SourceType)
                ) && 
                (
                    DestinationId == input.DestinationId ||
                    (DestinationId != null &&
                    DestinationId.Equals(input.DestinationId))
                ) && 
                (
                    DestinationName == input.DestinationName ||
                    (DestinationName != null &&
                    DestinationName.Equals(input.DestinationName))
                ) && 
                (
                    DestinationIban == input.DestinationIban ||
                    (DestinationIban != null &&
                    DestinationIban.Equals(input.DestinationIban))
                ) && 
                (
                    DestinationType == input.DestinationType ||
                    DestinationType.Equals(input.DestinationType)
                ) && 
                (
                    BudgetId == input.BudgetId ||
                    (BudgetId != null &&
                    BudgetId.Equals(input.BudgetId))
                ) && 
                (
                    BudgetName == input.BudgetName ||
                    (BudgetName != null &&
                    BudgetName.Equals(input.BudgetName))
                ) && 
                (
                    CategoryId == input.CategoryId ||
                    (CategoryId != null &&
                    CategoryId.Equals(input.CategoryId))
                ) && 
                (
                    CategoryName == input.CategoryName ||
                    (CategoryName != null &&
                    CategoryName.Equals(input.CategoryName))
                ) && 
                (
                    BillId == input.BillId ||
                    (BillId != null &&
                    BillId.Equals(input.BillId))
                ) && 
                (
                    BillName == input.BillName ||
                    (BillName != null &&
                    BillName.Equals(input.BillName))
                ) &&
                (
                    SubscriptionId == input.SubscriptionId ||
                    (SubscriptionId != null &&
                    SubscriptionId.Equals(input.SubscriptionId))
                ) &&
                (
                    SubscriptionName == input.SubscriptionName ||
                    (SubscriptionName != null &&
                    SubscriptionName.Equals(input.SubscriptionName))
                ) &&
                (
                    Reconciled == input.Reconciled ||
                    Reconciled.Equals(input.Reconciled)
                ) && 
                (
                    Notes == input.Notes ||
                    (Notes != null &&
                    Notes.Equals(input.Notes))
                ) && 
                (
                    Tags == input.Tags ||
                    Tags != null &&
                    input.Tags != null &&
                    Tags.SequenceEqual(input.Tags)
                ) && 
                (
                    InternalReference == input.InternalReference ||
                    (InternalReference != null &&
                    InternalReference.Equals(input.InternalReference))
                ) && 
                (
                    ExternalId == input.ExternalId ||
                    (ExternalId != null &&
                    ExternalId.Equals(input.ExternalId))
                ) && 
                (
                    ExternalUrl == input.ExternalUrl ||
                    (ExternalUrl != null &&
                    ExternalUrl.Equals(input.ExternalUrl))
                ) && 
                (
                    OriginalSource == input.OriginalSource ||
                    (OriginalSource != null &&
                    OriginalSource.Equals(input.OriginalSource))
                ) && 
                (
                    RecurrenceId == input.RecurrenceId ||
                    (RecurrenceId != null &&
                    RecurrenceId.Equals(input.RecurrenceId))
                ) && 
                (
                    RecurrenceTotal == input.RecurrenceTotal ||
                    (RecurrenceTotal != null &&
                    RecurrenceTotal.Equals(input.RecurrenceTotal))
                ) && 
                (
                    RecurrenceCount == input.RecurrenceCount ||
                    (RecurrenceCount != null &&
                    RecurrenceCount.Equals(input.RecurrenceCount))
                ) && 
                (
                    ImportHashV2 == input.ImportHashV2 ||
                    (ImportHashV2 != null &&
                    ImportHashV2.Equals(input.ImportHashV2))
                ) && 
                (
                    SepaCc == input.SepaCc ||
                    (SepaCc != null &&
                    SepaCc.Equals(input.SepaCc))
                ) && 
                (
                    SepaCtOp == input.SepaCtOp ||
                    (SepaCtOp != null &&
                    SepaCtOp.Equals(input.SepaCtOp))
                ) && 
                (
                    SepaCtId == input.SepaCtId ||
                    (SepaCtId != null &&
                    SepaCtId.Equals(input.SepaCtId))
                ) && 
                (
                    SepaDb == input.SepaDb ||
                    (SepaDb != null &&
                    SepaDb.Equals(input.SepaDb))
                ) && 
                (
                    SepaCountry == input.SepaCountry ||
                    (SepaCountry != null &&
                    SepaCountry.Equals(input.SepaCountry))
                ) && 
                (
                    SepaEp == input.SepaEp ||
                    (SepaEp != null &&
                    SepaEp.Equals(input.SepaEp))
                ) && 
                (
                    SepaCi == input.SepaCi ||
                    (SepaCi != null &&
                    SepaCi.Equals(input.SepaCi))
                ) && 
                (
                    SepaBatchId == input.SepaBatchId ||
                    (SepaBatchId != null &&
                    SepaBatchId.Equals(input.SepaBatchId))
                ) && 
                (
                    InterestDate == input.InterestDate ||
                    (InterestDate != null &&
                    InterestDate.Equals(input.InterestDate))
                ) && 
                (
                    BookDate == input.BookDate ||
                    (BookDate != null &&
                    BookDate.Equals(input.BookDate))
                ) && 
                (
                    ProcessDate == input.ProcessDate ||
                    (ProcessDate != null &&
                    ProcessDate.Equals(input.ProcessDate))
                ) && 
                (
                    DueDate == input.DueDate ||
                    (DueDate != null &&
                    DueDate.Equals(input.DueDate))
                ) && 
                (
                    PaymentDate == input.PaymentDate ||
                    (PaymentDate != null &&
                    PaymentDate.Equals(input.PaymentDate))
                ) && 
                (
                    InvoiceDate == input.InvoiceDate ||
                    (InvoiceDate != null &&
                    InvoiceDate.Equals(input.InvoiceDate))
                ) && 
                (
                    Latitude == input.Latitude ||
                    (Latitude != null &&
                    Latitude.Equals(input.Latitude))
                ) && 
                (
                    Longitude == input.Longitude ||
                    (Longitude != null &&
                    Longitude.Equals(input.Longitude))
                ) && 
                (
                    ZoomLevel == input.ZoomLevel ||
                    (ZoomLevel != null &&
                    ZoomLevel.Equals(input.ZoomLevel))
                ) && 
                (
                    HasAttachments == input.HasAttachments ||
                    HasAttachments.Equals(input.HasAttachments)
                );
        }

        /// <summary>
        /// Gets the hash code
        /// </summary>
        /// <returns>Hash code</returns>
        public override int GetHashCode()
        {
            unchecked // Overflow is fine, just wrap
            {
                int hashCode = 41;
				hashCode = (hashCode * 59) + (User?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (TransactionJournalId?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + Type.GetHashCode();
				hashCode = (hashCode * 59) + Date.GetHashCode();
                if (Order != null)
                {
                    hashCode = (hashCode * 59) + (Order?.GetHashCode() ?? 0);
                }
                hashCode = (hashCode * 59) + ObjectHasCurrencySetting.GetHashCode();
                if (CurrencyId != null)
                {
                    hashCode = (hashCode * 59) + (CurrencyId?.GetHashCode() ?? 0);
                }
                if (CurrencyCode != null)
                {
                    hashCode = (hashCode * 59) + (CurrencyCode?.GetHashCode() ?? 0);
                }
				hashCode = (hashCode * 59) + (CurrencySymbol?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (CurrencyName?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + CurrencyDecimalPlaces.GetHashCode();
                if (ForeignCurrencyId != null)
                {
                    hashCode = (hashCode * 59) + (ForeignCurrencyId?.GetHashCode() ?? 0);
                }
                if (ForeignCurrencyCode != null)
                {
                    hashCode = (hashCode * 59) + (ForeignCurrencyCode?.GetHashCode() ?? 0);
                }
                if (ForeignCurrencySymbol != null)
                {
                    hashCode = (hashCode * 59) + (ForeignCurrencySymbol?.GetHashCode() ?? 0);
                }
                if (ForeignCurrencyDecimalPlaces != null)
                {
                    hashCode = (hashCode * 59) + (ForeignCurrencyDecimalPlaces?.GetHashCode() ?? 0);
                }
                if (PrimaryCurrencyId != null)
                {
                    hashCode = (hashCode * 59) + (PrimaryCurrencyId?.GetHashCode() ?? 0);
                }
                if (PrimaryCurrencyCode != null)
                {
                    hashCode = (hashCode * 59) + (PrimaryCurrencyCode?.GetHashCode() ?? 0);
                }
                if (PrimaryCurrencySymbol != null)
                {
                    hashCode = (hashCode * 59) + (PrimaryCurrencySymbol?.GetHashCode() ?? 0);
                }
                if (PrimaryCurrencyDecimalPlaces != null)
                {
                    hashCode = (hashCode * 59) + (PrimaryCurrencyDecimalPlaces?.GetHashCode() ?? 0);
                }
				hashCode = (hashCode * 59) + (Amount?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (PcAmount?.GetHashCode() ?? 0);
                if (ForeignAmount != null)
                {
                    hashCode = (hashCode * 59) + (ForeignAmount?.GetHashCode() ?? 0);
                }
				hashCode = (hashCode * 59) + (PcForeignAmount?.GetHashCode() ?? 0);
                if (SourceBalanceAfter != null)
                {
                    hashCode = (hashCode * 59) + (SourceBalanceAfter?.GetHashCode() ?? 0);
                }
                if (PcSourceBalanceAfter != null)
                {
                    hashCode = (hashCode * 59) + (PcSourceBalanceAfter?.GetHashCode() ?? 0);
                }
                if (DestinationBalanceAfter != null)
                {
                    hashCode = (hashCode * 59) + (DestinationBalanceAfter?.GetHashCode() ?? 0);
                }
                if (PcDestinationBalanceAfter != null)
                {
                    hashCode = (hashCode * 59) + (PcDestinationBalanceAfter?.GetHashCode() ?? 0);
                }
				hashCode = (hashCode * 59) + (Description?.GetHashCode() ?? 0);
                if (SourceId != null)
                {
                    hashCode = (hashCode * 59) + (SourceId?.GetHashCode() ?? 0);
                }
                if (SourceName != null)
                {
                    hashCode = (hashCode * 59) + (SourceName?.GetHashCode() ?? 0);
                }
                if (SourceIban != null)
                {
                    hashCode = (hashCode * 59) + (SourceIban?.GetHashCode() ?? 0);
                }
                hashCode = (hashCode * 59) + (SourceType?.GetHashCode() ?? 0);
                if (DestinationId != null)
                {
                    hashCode = (hashCode * 59) + (DestinationId?.GetHashCode() ?? 0);
                }
                if (DestinationName != null)
                {
                    hashCode = (hashCode * 59) + (DestinationName?.GetHashCode() ?? 0);
                }
                if (DestinationIban != null)
                {
                    hashCode = (hashCode * 59) + (DestinationIban?.GetHashCode() ?? 0);
                }
                hashCode = (hashCode * 59) + (DestinationType?.GetHashCode() ?? 0);
                if (BudgetId != null)
                {
                    hashCode = (hashCode * 59) + (BudgetId?.GetHashCode() ?? 0);
                }
                if (BudgetName != null)
                {
                    hashCode = (hashCode * 59) + (BudgetName?.GetHashCode() ?? 0);
                }
                if (CategoryId != null)
                {
                    hashCode = (hashCode * 59) + (CategoryId?.GetHashCode() ?? 0);
                }
                if (CategoryName != null)
                {
                    hashCode = (hashCode * 59) + (CategoryName?.GetHashCode() ?? 0);
                }
                if (BillId != null)
                {
                    hashCode = (hashCode * 59) + (BillId?.GetHashCode() ?? 0);
                }
                if (BillName != null)
                {
                    hashCode = (hashCode * 59) + (BillName?.GetHashCode() ?? 0);
                }
                if (SubscriptionId != null)
                {
                    hashCode = (hashCode * 59) + (SubscriptionId?.GetHashCode() ?? 0);
                }
                if (SubscriptionName != null)
                {
                    hashCode = (hashCode * 59) + (SubscriptionName?.GetHashCode() ?? 0);
                }
                hashCode = (hashCode * 59) + Reconciled.GetHashCode();
                if (Notes != null)
                {
                    hashCode = (hashCode * 59) + (Notes?.GetHashCode() ?? 0);
                }
                if (Tags != null)
                {
                    hashCode = (hashCode * 59) + (Tags?.GetHashCode() ?? 0);
                }
                if (InternalReference != null)
                {
                    hashCode = (hashCode * 59) + (InternalReference?.GetHashCode() ?? 0);
                }
                if (ExternalId != null)
                {
                    hashCode = (hashCode * 59) + (ExternalId?.GetHashCode() ?? 0);
                }
                if (ExternalUrl != null)
                {
                    hashCode = (hashCode * 59) + (ExternalUrl?.GetHashCode() ?? 0);
                }
                if (OriginalSource != null)
                {
                    hashCode = (hashCode * 59) + (OriginalSource?.GetHashCode() ?? 0);
                }
                if (RecurrenceId != null)
                {
                    hashCode = (hashCode * 59) + (RecurrenceId?.GetHashCode() ?? 0);
                }
                if (RecurrenceTotal != null)
                {
                    hashCode = (hashCode * 59) + (RecurrenceTotal?.GetHashCode() ?? 0);
                }
                if (RecurrenceCount != null)
                {
                    hashCode = (hashCode * 59) + (RecurrenceCount?.GetHashCode() ?? 0);
                }
                if (ImportHashV2 != null)
                {
                    hashCode = (hashCode * 59) + (ImportHashV2?.GetHashCode() ?? 0);
                }
                if (SepaCc != null)
                {
                    hashCode = (hashCode * 59) + (SepaCc?.GetHashCode() ?? 0);
                }
                if (SepaCtOp != null)
                {
                    hashCode = (hashCode * 59) + (SepaCtOp?.GetHashCode() ?? 0);
                }
                if (SepaCtId != null)
                {
                    hashCode = (hashCode * 59) + (SepaCtId?.GetHashCode() ?? 0);
                }
                if (SepaDb != null)
                {
                    hashCode = (hashCode * 59) + (SepaDb?.GetHashCode() ?? 0);
                }
                if (SepaCountry != null)
                {
                    hashCode = (hashCode * 59) + (SepaCountry?.GetHashCode() ?? 0);
                }
                if (SepaEp != null)
                {
                    hashCode = (hashCode * 59) + (SepaEp?.GetHashCode() ?? 0);
                }
                if (SepaCi != null)
                {
                    hashCode = (hashCode * 59) + (SepaCi?.GetHashCode() ?? 0);
                }
                if (SepaBatchId != null)
                {
                    hashCode = (hashCode * 59) + (SepaBatchId?.GetHashCode() ?? 0);
                }
                if (InterestDate != null)
                {
                    hashCode = (hashCode * 59) + (InterestDate?.GetHashCode() ?? 0);
                }
                if (BookDate != null)
                {
                    hashCode = (hashCode * 59) + (BookDate?.GetHashCode() ?? 0);
                }
                if (ProcessDate != null)
                {
                    hashCode = (hashCode * 59) + (ProcessDate?.GetHashCode() ?? 0);
                }
                if (DueDate != null)
                {
                    hashCode = (hashCode * 59) + (DueDate?.GetHashCode() ?? 0);
                }
                if (PaymentDate != null)
                {
                    hashCode = (hashCode * 59) + (PaymentDate?.GetHashCode() ?? 0);
                }
                if (InvoiceDate != null)
                {
                    hashCode = (hashCode * 59) + (InvoiceDate?.GetHashCode() ?? 0);
                }
                if (Latitude != null)
                {
                    hashCode = (hashCode * 59) + (Latitude?.GetHashCode() ?? 0);
                }
                if (Longitude != null)
                {
                    hashCode = (hashCode * 59) + (Longitude?.GetHashCode() ?? 0);
                }
                if (ZoomLevel != null)
                {
                    hashCode = (hashCode * 59) + (ZoomLevel?.GetHashCode() ?? 0);
                }
                hashCode = (hashCode * 59) + HasAttachments.GetHashCode();
                return hashCode;
            }
        }

        /// <summary>
        /// To validate all properties of the instance
        /// </summary>
        /// <param name="validationContext">Validation context</param>
        /// <returns>Validation Result</returns>
        IEnumerable<ValidationResult> IValidatableObject.Validate(ValidationContext validationContext)
        {
            yield break;
        }
    }

}
