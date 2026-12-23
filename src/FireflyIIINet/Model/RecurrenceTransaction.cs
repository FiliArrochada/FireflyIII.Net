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
    /// RecurrenceTransaction
    /// </summary>
    [DataContract(Name = "RecurrenceTransaction")]
    public partial class RecurrenceTransaction : IEquatable<RecurrenceTransaction>, IValidatableObject
    {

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
        /// Initializes a new instance of the <see cref="RecurrenceTransaction" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected RecurrenceTransaction() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="RecurrenceTransaction" /> class.
        /// </summary>
        /// <param name="description">description (required).</param>
        /// <param name="amount">Amount of the transaction. (required).</param>
        /// <param name="foreignAmount">Foreign amount of the transaction..</param>
        /// <param name="currencyId">Submit either a currency_id or a currency_code..</param>
        /// <param name="currencyCode">Submit either a currency_id or a currency_code..</param>
        /// <param name="foreignCurrencyId">Submit either a foreign_currency_id or a foreign_currency_code, or neither..</param>
        /// <param name="foreignCurrencyCode">Submit either a foreign_currency_id or a foreign_currency_code, or neither..</param>
        /// <param name="budgetId">The budget ID for this transaction..</param>
        /// <param name="categoryId">CategoryProperties ID for this transaction..</param>
        /// <param name="categoryName">CategoryProperties name for this transaction..</param>
        /// <param name="sourceId">ID of the source account. Submit either this or source_name..</param>
        /// <param name="sourceName">Name of the source account. Submit either this or source_id..</param>
        /// <param name="sourceType">sourceType.</param>
        /// <param name="destinationId">ID of the destination account. Submit either this or destination_name..</param>
        /// <param name="destinationName">Name of the destination account. Submit either this or destination_id..</param>
        /// <param name="destinationType">destinationType.</param>
        /// <param name="tags">Array of tags..</param>
        /// <param name="piggyBankId">Optional. Use either this or the piggy_bank_name.</param>
        /// <param name="piggyBankName">Optional. Use either this or the piggy_bank_id.</param>
        /// <param name="subscriptionId">subscriptionId.</param>
        /// <param name="subscriptionName">subscriptionName.</param>
        /// <param name="id">ID of the recurring transaction. Not to be confused with the ID of the recurrence itself..</param>
        /// <param name="currencyName">The currency name of the currency associated with this object..</param>
        /// <param name="foreignCurrencyName">foreignCurrencyName.</param>
        /// <param name="pcAmount">Amount of the transaction in primary currency..</param>
        /// <param name="pcForeignAmount">Foreign amount of the transaction..</param>
        public RecurrenceTransaction(string description = default(string), string amount = default(string), string? foreignAmount = default(string), string? currencyId = default(string), string? currencyCode = default(string), string? foreignCurrencyId = default(string), string? foreignCurrencyCode = default(string), string? budgetId = default(string), string? categoryId = default(string), string? categoryName = default(string), string? sourceId = default(string), string? sourceName = default(string), AccountTypeProperty? sourceType = default(AccountTypeProperty?), string? destinationId = default(string), string? destinationName = default(string), AccountTypeProperty? destinationType = default(AccountTypeProperty?), List<string>? tags = default(List<string>), string? piggyBankId = default(string), string? piggyBankName = default(string), string? subscriptionId = default(string), string? subscriptionName = default(string), string? id = default(string), string? currencyName = default(string), string? foreignCurrencyName = default(string), string? pcAmount = default(string), string? pcForeignAmount = default(string))
        {
            // to ensure "description" is required (not null)
            if (description == null)
            {
                throw new ArgumentNullException("description is a required property for RecurrenceTransaction and cannot be null");
            }
            Description = description;
            // to ensure "amount" is required (not null)
            if (amount == null)
            {
                throw new ArgumentNullException("amount is a required property for RecurrenceTransaction and cannot be null");
            }
            Amount = amount;
            ForeignAmount = foreignAmount;
            CurrencyId = currencyId;
            CurrencyCode = currencyCode;
            ForeignCurrencyId = foreignCurrencyId;
            ForeignCurrencyCode = foreignCurrencyCode;
            BudgetId = budgetId;
            CategoryId = categoryId;
            CategoryName = categoryName;
            SourceId = sourceId;
            SourceName = sourceName;
            SourceType = sourceType;
            DestinationId = destinationId;
            DestinationName = destinationName;
            DestinationType = destinationType;
            Tags = tags;
            PiggyBankId = piggyBankId;
            PiggyBankName = piggyBankName;
            SubscriptionId = subscriptionId;
            SubscriptionName = subscriptionName;
            Id = id;
            CurrencyName = currencyName;
            ForeignCurrencyName = foreignCurrencyName;
            PcAmount = pcAmount;
            PcForeignAmount = pcForeignAmount;
        }

        /// <summary>
        /// ID of the recurring transaction. Not to be confused with the ID of the recurrence itself.
        /// </summary>
        /// <value>ID of the recurring transaction. Not to be confused with the ID of the recurrence itself.</value>
        [DataMember(Name = "id", EmitDefaultValue = true)]
        [JsonPropertyName("id")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Id { get; set; }

        /// <summary>
        /// Gets or Sets Description
        /// </summary>
        /// <example>Rent for the current month</example>
        [DataMember(Name = "description", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("description")]
        public string Description { get; set; }

        /// <summary>
        /// Indicates whether the object has a currency setting. If false, the object uses the administration&#39;s primary currency.
        /// </summary>
        /// <value>Indicates whether the object has a currency setting. If false, the object uses the administration&#39;s primary currency.</value>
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
        /// Amount of the transaction.
        /// </summary>
        /// <value>Amount of the transaction.</value>
        /// <example>123.45</example>
        [DataMember(Name = "amount", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("amount")]
        public string Amount { get; set; }

        /// <summary>
        /// Amount of the transaction in primary currency.
        /// </summary>
        /// <value>Amount of the transaction in primary currency.</value>
        /// <example>123.45</example>
        [DataMember(Name = "pc_amount", EmitDefaultValue = true)]
        [JsonPropertyName("pc_amount")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string PcAmount { get; set; }

        /// <summary>
        /// Foreign amount of the transaction.
        /// </summary>
        /// <value>Foreign amount of the transaction.</value>
        /// <example>123.45</example>
        [DataMember(Name = "foreign_amount", EmitDefaultValue = false)]
        [JsonPropertyName("foreign_amount")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string ForeignAmount { get; set; }

        /// <summary>
        /// Foreign amount of the transaction.
        /// </summary>
        /// <value>Foreign amount of the transaction.</value>
        /// <example>123.45</example>
        [DataMember(Name = "pc_foreign_amount", EmitDefaultValue = false)]
        [JsonPropertyName("pc_foreign_amount")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string PcForeignAmount { get; set; }

        /// <summary>
        /// Submit either a currency_id or a currency_code.
        /// </summary>
        /// <value>Submit either a currency_id or a currency_code.</value>
        /// <example>3</example>
        [DataMember(Name = "currency_id", EmitDefaultValue = true)]
        [JsonPropertyName("currency_id")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string CurrencyId { get; set; }

        /// <summary>
        /// Submit either a currency_id or a currency_code.
        /// </summary>
        /// <value>Submit either a currency_id or a currency_code.</value>
        /// <example>EUR</example>
        [DataMember(Name = "currency_code", EmitDefaultValue = true)]
        [JsonPropertyName("currency_code")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string CurrencyCode { get; set; }

        /// <summary>
        /// The currency name of the currency associated with this object.
        /// </summary>
        /// <value>The currency name of the currency associated with this object.</value>
        /// <example>Euro</example>
        [DataMember(Name = "currency_name", EmitDefaultValue = true)]
        [JsonPropertyName("currency_name")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string CurrencyName { get; set; }

        /// <summary>
        /// Gets or Sets CurrencySymbol
        /// </summary>
        /// <example>€</example>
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
        /// Number of decimals in the currency
        /// </summary>
        /// <value>Number of decimals in the currency</value>
        /// <example>2</example>
        [DataMember(Name = "currency_decimal_places", EmitDefaultValue = true)]
        [JsonPropertyName("currency_decimal_places")]
        [JsonInclude]
        public int CurrencyDecimalPlaces { get; private set; }

        /// <summary>
        /// Returns false as CurrencyDecimalPlaces should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeCurrencyDecimalPlaces()
        {
            return false;
        }
        /// <summary>
        /// The currency ID of the administration&#39;s primary currency.
        /// </summary>
        /// <value>The currency ID of the administration&#39;s primary currency.</value>
        /// <example>5</example>
        [DataMember(Name = "primary_currency_id", EmitDefaultValue = true)]
        [JsonPropertyName("primary_currency_id")]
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
        /// The currency name of the administration&#39;s primary currency.
        /// </summary>
        /// <value>The currency name of the administration&#39;s primary currency.</value>
        /// <example>Euro</example>
        [DataMember(Name = "primary_currency_name", EmitDefaultValue = true)]
        [JsonPropertyName("primary_currency_name")]
        [JsonInclude]
        public string PrimaryCurrencyName { get; private set; }

        /// <summary>
        /// Returns false as PrimaryCurrencyName should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializePrimaryCurrencyName()
        {
            return false;
        }
        /// <summary>
        /// The currency code of the administration&#39;s primary currency.
        /// </summary>
        /// <value>The currency code of the administration&#39;s primary currency.</value>
        /// <example>EUR</example>
        [DataMember(Name = "primary_currency_code", EmitDefaultValue = true)]
        [JsonPropertyName("primary_currency_code")]
        [JsonInclude]
        public string PrimaryCurrencyCode { get; private set; }

        /// <summary>
        /// Returns false as PrimaryCurrencyCode should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializePrimaryCurrencyCode()
        {
            return false;
        }
        /// <summary>
        /// The currency symbol of the administration&#39;s primary currency.
        /// </summary>
        /// <value>The currency symbol of the administration&#39;s primary currency.</value>
        /// <example>$</example>
        [DataMember(Name = "primary_currency_symbol", EmitDefaultValue = true)]
        [JsonPropertyName("primary_currency_symbol")]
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
        /// The currency decimal places of the administration&#39;s primary currency.
        /// </summary>
        /// <value>The currency decimal places of the administration&#39;s primary currency.</value>
        /// <example>2</example>
        [DataMember(Name = "primary_currency_decimal_places", EmitDefaultValue = true)]
        [JsonPropertyName("primary_currency_decimal_places")]
        [JsonInclude]
        public int PrimaryCurrencyDecimalPlaces { get; private set; }

        /// <summary>
        /// Returns false as PrimaryCurrencyDecimalPlaces should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializePrimaryCurrencyDecimalPlaces()
        {
            return false;
        }
        /// <summary>
        /// Submit either a foreign_currency_id or a foreign_currency_code, or neither.
        /// </summary>
        /// <value>Submit either a foreign_currency_id or a foreign_currency_code, or neither.</value>
        /// <example>17</example>
        [DataMember(Name = "foreign_currency_id", EmitDefaultValue = false)]
        [JsonPropertyName("foreign_currency_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string ForeignCurrencyId { get; set; }

        /// <summary>
        /// Gets or Sets ForeignCurrencyName
        /// </summary>
        /// <example>British Pound</example>
        [DataMember(Name = "foreign_currency_name", EmitDefaultValue = false)]
        [JsonPropertyName("foreign_currency_name")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string ForeignCurrencyName { get; set; }

        /// <summary>
        /// Submit either a foreign_currency_id or a foreign_currency_code, or neither.
        /// </summary>
        /// <value>Submit either a foreign_currency_id or a foreign_currency_code, or neither.</value>
        /// <example>GBP</example>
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
        /// The budget ID for this transaction.
        /// </summary>
        /// <value>The budget ID for this transaction.</value>
        /// <example>4</example>
        [DataMember(Name = "budget_id", EmitDefaultValue = true)]
        [JsonPropertyName("budget_id")]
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
        /// CategoryProperties ID for this transaction.
        /// </summary>
        /// <value>CategoryProperties ID for this transaction.</value>
        /// <example>211</example>
        [DataMember(Name = "category_id", EmitDefaultValue = true)]
        [JsonPropertyName("category_id")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string CategoryId { get; set; }

        /// <summary>
        /// CategoryProperties name for this transaction.
        /// </summary>
        /// <value>CategoryProperties name for this transaction.</value>
        /// <example>Bills</example>
        [DataMember(Name = "category_name", EmitDefaultValue = true)]
        [JsonPropertyName("category_name")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string CategoryName { get; set; }

        /// <summary>
        /// ID of the source account. Submit either this or source_name.
        /// </summary>
        /// <value>ID of the source account. Submit either this or source_name.</value>
        /// <example>913</example>
        [DataMember(Name = "source_id", EmitDefaultValue = true)]
        [JsonPropertyName("source_id")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string SourceId { get; set; }

        /// <summary>
        /// Name of the source account. Submit either this or source_id.
        /// </summary>
        /// <value>Name of the source account. Submit either this or source_id.</value>
        /// <example>Checking account</example>
        [DataMember(Name = "source_name", EmitDefaultValue = true)]
        [JsonPropertyName("source_name")]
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
        /// ID of the destination account. Submit either this or destination_name.
        /// </summary>
        /// <value>ID of the destination account. Submit either this or destination_name.</value>
        /// <example>258</example>
        [DataMember(Name = "destination_id", EmitDefaultValue = true)]
        [JsonPropertyName("destination_id")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string DestinationId { get; set; }

        /// <summary>
        /// Name of the destination account. Submit either this or destination_id.
        /// </summary>
        /// <value>Name of the destination account. Submit either this or destination_id.</value>
        /// <example>Buy and Large</example>
        [DataMember(Name = "destination_name", EmitDefaultValue = true)]
        [JsonPropertyName("destination_name")]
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
        /// Array of tags.
        /// </summary>
        /// <value>Array of tags.</value>
        [DataMember(Name = "tags", EmitDefaultValue = false)]
        [JsonPropertyName("tags")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public List<string> Tags { get; set; }

        /// <summary>
        /// Optional. Use either this or the piggy_bank_name
        /// </summary>
        /// <value>Optional. Use either this or the piggy_bank_name</value>
        /// <example>123</example>
        [DataMember(Name = "piggy_bank_id", EmitDefaultValue = false)]
        [JsonPropertyName("piggy_bank_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string PiggyBankId { get; set; }

        /// <summary>
        /// Optional. Use either this or the piggy_bank_id
        /// </summary>
        /// <value>Optional. Use either this or the piggy_bank_id</value>
        [DataMember(Name = "piggy_bank_name", EmitDefaultValue = false)]
        [JsonPropertyName("piggy_bank_name")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string PiggyBankName { get; set; }

        /// <summary>
        /// Gets or Sets SubscriptionId
        /// </summary>
        /// <example>123</example>
        [DataMember(Name = "subscription_id", EmitDefaultValue = false)]
        [JsonPropertyName("subscription_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string SubscriptionId { get; set; }

        /// <summary>
        /// Gets or Sets SubscriptionName
        /// </summary>
        [DataMember(Name = "subscription_name", EmitDefaultValue = false)]
        [JsonPropertyName("subscription_name")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string SubscriptionName { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class RecurrenceTransaction {\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  Description: ").Append(Description).Append("\n");
            sb.Append("  ObjectHasCurrencySetting: ").Append(ObjectHasCurrencySetting).Append("\n");
            sb.Append("  Amount: ").Append(Amount).Append("\n");
            sb.Append("  PcAmount: ").Append(PcAmount).Append("\n");
            sb.Append("  ForeignAmount: ").Append(ForeignAmount).Append("\n");
            sb.Append("  PcForeignAmount: ").Append(PcForeignAmount).Append("\n");
            sb.Append("  CurrencyId: ").Append(CurrencyId).Append("\n");
            sb.Append("  CurrencyCode: ").Append(CurrencyCode).Append("\n");
            sb.Append("  CurrencyName: ").Append(CurrencyName).Append("\n");
            sb.Append("  CurrencySymbol: ").Append(CurrencySymbol).Append("\n");
            sb.Append("  CurrencyDecimalPlaces: ").Append(CurrencyDecimalPlaces).Append("\n");
            sb.Append("  PrimaryCurrencyId: ").Append(PrimaryCurrencyId).Append("\n");
            sb.Append("  PrimaryCurrencyName: ").Append(PrimaryCurrencyName).Append("\n");
            sb.Append("  PrimaryCurrencyCode: ").Append(PrimaryCurrencyCode).Append("\n");
            sb.Append("  PrimaryCurrencySymbol: ").Append(PrimaryCurrencySymbol).Append("\n");
            sb.Append("  PrimaryCurrencyDecimalPlaces: ").Append(PrimaryCurrencyDecimalPlaces).Append("\n");
            sb.Append("  ForeignCurrencyId: ").Append(ForeignCurrencyId).Append("\n");
            sb.Append("  ForeignCurrencyName: ").Append(ForeignCurrencyName).Append("\n");
            sb.Append("  ForeignCurrencyCode: ").Append(ForeignCurrencyCode).Append("\n");
            sb.Append("  ForeignCurrencySymbol: ").Append(ForeignCurrencySymbol).Append("\n");
            sb.Append("  ForeignCurrencyDecimalPlaces: ").Append(ForeignCurrencyDecimalPlaces).Append("\n");
            sb.Append("  BudgetId: ").Append(BudgetId).Append("\n");
            sb.Append("  BudgetName: ").Append(BudgetName).Append("\n");
            sb.Append("  CategoryId: ").Append(CategoryId).Append("\n");
            sb.Append("  CategoryName: ").Append(CategoryName).Append("\n");
            sb.Append("  SourceId: ").Append(SourceId).Append("\n");
            sb.Append("  SourceName: ").Append(SourceName).Append("\n");
            sb.Append("  SourceIban: ").Append(SourceIban).Append("\n");
            sb.Append("  SourceType: ").Append(SourceType).Append("\n");
            sb.Append("  DestinationId: ").Append(DestinationId).Append("\n");
            sb.Append("  DestinationName: ").Append(DestinationName).Append("\n");
            sb.Append("  DestinationIban: ").Append(DestinationIban).Append("\n");
            sb.Append("  DestinationType: ").Append(DestinationType).Append("\n");
            sb.Append("  Tags: ").Append(Tags).Append("\n");
            sb.Append("  PiggyBankId: ").Append(PiggyBankId).Append("\n");
            sb.Append("  PiggyBankName: ").Append(PiggyBankName).Append("\n");
            sb.Append("  SubscriptionId: ").Append(SubscriptionId).Append("\n");
            sb.Append("  SubscriptionName: ").Append(SubscriptionName).Append("\n");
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
            return Equals(input as RecurrenceTransaction);
        }

        /// <summary>
        /// Returns true if RecurrenceTransaction instances are equal
        /// </summary>
        /// <param name="input">Instance of RecurrenceTransaction to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(RecurrenceTransaction input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    Description == input.Description ||
					Description.Equals(input.Description)
                ) &&
                (
                    ObjectHasCurrencySetting == input.ObjectHasCurrencySetting ||
                    ObjectHasCurrencySetting.Equals(input.ObjectHasCurrencySetting)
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
                    (PcForeignAmount != null &&
                    PcForeignAmount.Equals(input.PcForeignAmount))
                ) &&
                (
                    CurrencyId == input.CurrencyId ||
					CurrencyId.Equals(input.CurrencyId)
                ) &&
                (
                    CurrencyCode == input.CurrencyCode ||
					CurrencyCode.Equals(input.CurrencyCode)
                ) &&
                (
                    CurrencyName == input.CurrencyName ||
					CurrencyName.Equals(input.CurrencyName)
                ) &&
                (
                    CurrencySymbol == input.CurrencySymbol ||
					CurrencySymbol.Equals(input.CurrencySymbol)
                ) &&
                (
                    CurrencyDecimalPlaces == input.CurrencyDecimalPlaces ||
                    CurrencyDecimalPlaces.Equals(input.CurrencyDecimalPlaces)
                ) &&
                (
                    PrimaryCurrencyId == input.PrimaryCurrencyId ||
					PrimaryCurrencyId.Equals(input.PrimaryCurrencyId)
                ) &&
                (
                    PrimaryCurrencyName == input.PrimaryCurrencyName ||
					PrimaryCurrencyName.Equals(input.PrimaryCurrencyName)
                ) &&
                (
                    PrimaryCurrencyCode == input.PrimaryCurrencyCode ||
					PrimaryCurrencyCode.Equals(input.PrimaryCurrencyCode)
                ) &&
                (
                    PrimaryCurrencySymbol == input.PrimaryCurrencySymbol ||
					PrimaryCurrencySymbol.Equals(input.PrimaryCurrencySymbol)
                ) &&
                (
                    PrimaryCurrencyDecimalPlaces == input.PrimaryCurrencyDecimalPlaces ||
                    PrimaryCurrencyDecimalPlaces.Equals(input.PrimaryCurrencyDecimalPlaces)
                ) &&
                (
                    ForeignCurrencyId == input.ForeignCurrencyId ||
                    (ForeignCurrencyId != null &&
                    ForeignCurrencyId.Equals(input.ForeignCurrencyId))
                ) &&
                (
                    ForeignCurrencyName == input.ForeignCurrencyName ||
                    (ForeignCurrencyName != null &&
                    ForeignCurrencyName.Equals(input.ForeignCurrencyName))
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
                    BudgetId == input.BudgetId ||
					BudgetId.Equals(input.BudgetId)
                ) && 
                (
                    BudgetName == input.BudgetName ||
                    (BudgetName != null &&
                    BudgetName.Equals(input.BudgetName))
                ) && 
                (
                    CategoryId == input.CategoryId ||
					CategoryId.Equals(input.CategoryId)
                ) && 
                (
                    CategoryName == input.CategoryName ||
					CategoryName.Equals(input.CategoryName)
                ) && 
                (
                    SourceId == input.SourceId ||
					SourceId.Equals(input.SourceId)
                ) && 
                (
                    SourceName == input.SourceName ||
					SourceName.Equals(input.SourceName)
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
					DestinationId.Equals(input.DestinationId)
                ) && 
                (
                    DestinationName == input.DestinationName ||
					DestinationName.Equals(input.DestinationName)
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
                    Tags == input.Tags ||
                    Tags != null &&
                    input.Tags != null &&
                    Tags.SequenceEqual(input.Tags)
                ) && 
                (
                    PiggyBankId == input.PiggyBankId ||
                    (PiggyBankId != null &&
                    PiggyBankId.Equals(input.PiggyBankId))
                ) && 
                (
                    PiggyBankName == input.PiggyBankName ||
                    (PiggyBankName != null &&
                    PiggyBankName.Equals(input.PiggyBankName))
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
                    Id == input.Id ||
                    (Id != null &&
                    Id.Equals(input.Id))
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
				hashCode = (hashCode * 59) + (Description?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + ObjectHasCurrencySetting.GetHashCode();
				hashCode = (hashCode * 59) + (Amount?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (PcAmount?.GetHashCode() ?? 0);
                if (ForeignAmount != null)
                {
                    hashCode = (hashCode * 59) + (ForeignAmount?.GetHashCode() ?? 0);
                }
                if (PcForeignAmount != null)
                {
                    hashCode = (hashCode * 59) + (PcForeignAmount?.GetHashCode() ?? 0);
                }
				hashCode = (hashCode * 59) + (CurrencyId?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (CurrencyCode?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (CurrencyName?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (CurrencySymbol?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + CurrencyDecimalPlaces.GetHashCode();
				hashCode = (hashCode * 59) + (PrimaryCurrencyId?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (PrimaryCurrencyName?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (PrimaryCurrencyCode?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (PrimaryCurrencySymbol?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + PrimaryCurrencyDecimalPlaces.GetHashCode();
                if (ForeignCurrencyId != null)
                {
                    hashCode = (hashCode * 59) + (ForeignCurrencyId?.GetHashCode() ?? 0);
                }
                if (ForeignCurrencyName != null)
                {
                    hashCode = (hashCode * 59) + (ForeignCurrencyName?.GetHashCode() ?? 0);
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
				hashCode = (hashCode * 59) + (BudgetId?.GetHashCode() ?? 0);
                if (BudgetName != null)
                {
                    hashCode = (hashCode * 59) + (BudgetName?.GetHashCode() ?? 0);
                }
				hashCode = (hashCode * 59) + (CategoryId?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (CategoryName?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (SourceId?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (SourceName?.GetHashCode() ?? 0);
                if (SourceIban != null)
                {
                    hashCode = (hashCode * 59) + (SourceIban?.GetHashCode() ?? 0);
                }
                hashCode = (hashCode * 59) + (SourceType?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (DestinationId?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (DestinationName?.GetHashCode() ?? 0);
                if (DestinationIban != null)
                {
                    hashCode = (hashCode * 59) + (DestinationIban?.GetHashCode() ?? 0);
                }
                hashCode = (hashCode * 59) + (DestinationType?.GetHashCode() ?? 0);
                if (Tags != null)
                {
                    hashCode = (hashCode * 59) + (Tags?.GetHashCode() ?? 0);
                }
                if (PiggyBankId != null)
                {
                    hashCode = (hashCode * 59) + (PiggyBankId?.GetHashCode() ?? 0);
                }
                if (PiggyBankName != null)
                {
                    hashCode = (hashCode * 59) + (PiggyBankName?.GetHashCode() ?? 0);
                }
                if (SubscriptionId != null)
                {
                    hashCode = (hashCode * 59) + (SubscriptionId?.GetHashCode() ?? 0);
                }
                if (SubscriptionName != null)
                {
                    hashCode = (hashCode * 59) + (SubscriptionName?.GetHashCode() ?? 0);
                }
                if (Id != null)
                {
                    hashCode = (hashCode * 59) + (Id?.GetHashCode() ?? 0);
                }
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
