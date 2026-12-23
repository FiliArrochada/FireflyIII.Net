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
    /// BillPaidDatesInner
    /// </summary>
    [DataContract(Name = "Bill_paid_dates_inner")]
    public partial class BillPaidDatesInner : IEquatable<BillPaidDatesInner>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BillPaidDatesInner" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected BillPaidDatesInner() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="BillPaidDatesInner" /> class.
        /// </summary>
        /// <param name="currencyId">The currency ID of the currency associated with this object..</param>
        /// <param name="currencyName">The currency name of the currency associated with this object..</param>
        /// <param name="currencyCode">The currency code of the currency associated with this object..</param>
        /// <param name="amount">The amount that was paid for this subscription in the subscription&#39;s currency..</param>
        /// <param name="pcAmount">The amount that was paid for this subscription in the administration&#39;s primary currency..</param>
        /// <param name="foreignAmount">The foreign amount that was paid for this subscription in the subscription&#39;s currency..</param>
        /// <param name="pcForeignAmount">The foreign amount that was paid for this subscription in the administration&#39;s primary currency..</param>
        public BillPaidDatesInner(string? currencyId = default(string), string? currencyName = default(string), string? currencyCode = default(string), string? amount = default(string), string? pcAmount = default(string), string? foreignAmount = default(string), string? pcForeignAmount = default(string))
        {
            CurrencyId = currencyId;
            CurrencyName = currencyName;
            CurrencyCode = currencyCode;
            Amount = amount;
            PcAmount = pcAmount;
            ForeignAmount = foreignAmount;
            PcForeignAmount = pcForeignAmount;
        }

        /// <summary>
        /// Transaction group ID of the transaction linked to this subscription.
        /// </summary>
        /// <value>Transaction group ID of the transaction linked to this subscription.</value>
        /// <example>123</example>
        [DataMember(Name = "transaction_group_id", EmitDefaultValue = true)]
        [JsonPropertyName("transaction_group_id")]
        [JsonInclude]
        public string TransactionGroupId { get; private set; }

        /// <summary>
        /// Returns false as TransactionGroupId should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeTransactionGroupId()
        {
            return false;
        }
        /// <summary>
        /// Transaction journal ID of the transaction linked to this subscription.
        /// </summary>
        /// <value>Transaction journal ID of the transaction linked to this subscription.</value>
        /// <example>123</example>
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
        /// Date the bill was paid.
        /// </summary>
        /// <value>Date the bill was paid.</value>
        /// <example>2018-09-17T12:46:47+01:00</example>
        [DataMember(Name = "date", EmitDefaultValue = true)]
        [JsonPropertyName("date")]
        [JsonInclude]
        public DateTime Date { get; private set; }

        /// <summary>
        /// Returns false as Date should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeDate()
        {
            return false;
        }
        /// <summary>
        /// ID of this subscription.
        /// </summary>
        /// <value>ID of this subscription.</value>
        /// <example>123</example>
        [DataMember(Name = "subscription_id", EmitDefaultValue = true)]
        [JsonPropertyName("subscription_id")]
        [JsonInclude]
        public string SubscriptionId { get; private set; }

        /// <summary>
        /// Returns false as SubscriptionId should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeSubscriptionId()
        {
            return false;
        }
        /// <summary>
        /// The currency ID of the currency associated with this object.
        /// </summary>
        /// <value>The currency ID of the currency associated with this object.</value>
        /// <example>5</example>
        [DataMember(Name = "currency_id", EmitDefaultValue = true)]
        [JsonPropertyName("currency_id")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string CurrencyId { get; set; }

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
        /// The currency code of the currency associated with this object.
        /// </summary>
        /// <value>The currency code of the currency associated with this object.</value>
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
        /// Gets or Sets CurrencyDecimalPlaces
        /// </summary>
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
        /// The amount that was paid for this subscription in the subscription&#39;s currency.
        /// </summary>
        /// <value>The amount that was paid for this subscription in the subscription&#39;s currency.</value>
        /// <example>123.45</example>
        [DataMember(Name = "amount", EmitDefaultValue = true)]
        [JsonPropertyName("amount")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Amount { get; set; }

        /// <summary>
        /// The amount that was paid for this subscription in the administration&#39;s primary currency.
        /// </summary>
        /// <value>The amount that was paid for this subscription in the administration&#39;s primary currency.</value>
        /// <example>123.45</example>
        [DataMember(Name = "pc_amount", EmitDefaultValue = true)]
        [JsonPropertyName("pc_amount")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string PcAmount { get; set; }

        /// <summary>
        /// The foreign amount that was paid for this subscription in the subscription&#39;s currency.
        /// </summary>
        /// <value>The foreign amount that was paid for this subscription in the subscription&#39;s currency.</value>
        /// <example>123.45</example>
        [DataMember(Name = "foreign_amount", EmitDefaultValue = true)]
        [JsonPropertyName("foreign_amount")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string ForeignAmount { get; set; }

        /// <summary>
        /// The foreign amount that was paid for this subscription in the administration&#39;s primary currency.
        /// </summary>
        /// <value>The foreign amount that was paid for this subscription in the administration&#39;s primary currency.</value>
        /// <example>123.45</example>
        [DataMember(Name = "pc_foreign_amount", EmitDefaultValue = true)]
        [JsonPropertyName("pc_foreign_amount")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string PcForeignAmount { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class BillPaidDatesInner {\n");
            sb.Append("  TransactionGroupId: ").Append(TransactionGroupId).Append("\n");
            sb.Append("  TransactionJournalId: ").Append(TransactionJournalId).Append("\n");
            sb.Append("  Date: ").Append(Date).Append("\n");
            sb.Append("  SubscriptionId: ").Append(SubscriptionId).Append("\n");
            sb.Append("  CurrencyId: ").Append(CurrencyId).Append("\n");
            sb.Append("  CurrencyName: ").Append(CurrencyName).Append("\n");
            sb.Append("  CurrencyCode: ").Append(CurrencyCode).Append("\n");
            sb.Append("  CurrencySymbol: ").Append(CurrencySymbol).Append("\n");
            sb.Append("  CurrencyDecimalPlaces: ").Append(CurrencyDecimalPlaces).Append("\n");
            sb.Append("  PrimaryCurrencyId: ").Append(PrimaryCurrencyId).Append("\n");
            sb.Append("  PrimaryCurrencyName: ").Append(PrimaryCurrencyName).Append("\n");
            sb.Append("  PrimaryCurrencyCode: ").Append(PrimaryCurrencyCode).Append("\n");
            sb.Append("  PrimaryCurrencySymbol: ").Append(PrimaryCurrencySymbol).Append("\n");
            sb.Append("  PrimaryCurrencyDecimalPlaces: ").Append(PrimaryCurrencyDecimalPlaces).Append("\n");
            sb.Append("  Amount: ").Append(Amount).Append("\n");
            sb.Append("  PcAmount: ").Append(PcAmount).Append("\n");
            sb.Append("  ForeignAmount: ").Append(ForeignAmount).Append("\n");
            sb.Append("  PcForeignAmount: ").Append(PcForeignAmount).Append("\n");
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
            return Equals(input as BillPaidDatesInner);
        }

        /// <summary>
        /// Returns true if BillPaidDatesInner instances are equal
        /// </summary>
        /// <param name="input">Instance of BillPaidDatesInner to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(BillPaidDatesInner input)
        {
            if (input == null)
            {
                return false;
            }
            return
                (
                    TransactionGroupId == input.TransactionGroupId ||
					TransactionGroupId.Equals(input.TransactionGroupId)
                ) &&
                (
                    TransactionJournalId == input.TransactionJournalId ||
					TransactionJournalId.Equals(input.TransactionJournalId)
                ) &&
                (
                    Date == input.Date ||
					Date.Equals(input.Date)
                ) &&
                (
                    SubscriptionId == input.SubscriptionId ||
					SubscriptionId.Equals(input.SubscriptionId)
                ) &&
                (
                    CurrencyId == input.CurrencyId ||
					CurrencyId.Equals(input.CurrencyId)
                ) &&
                (
                    CurrencyName == input.CurrencyName ||
					CurrencyName.Equals(input.CurrencyName)
                ) &&
                (
                    CurrencyCode == input.CurrencyCode ||
					CurrencyCode.Equals(input.CurrencyCode)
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
                    Amount == input.Amount ||
					Amount.Equals(input.Amount)
                ) &&
                (
                    PcAmount == input.PcAmount ||
					PcAmount.Equals(input.PcAmount)
                ) &&
                (
                    ForeignAmount == input.ForeignAmount ||
					ForeignAmount.Equals(input.ForeignAmount)
                ) &&
                (
                    PcForeignAmount == input.PcForeignAmount ||
					PcForeignAmount.Equals(input.PcForeignAmount)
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
				hashCode = (hashCode * 59) + (TransactionGroupId?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (TransactionJournalId?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + Date.GetHashCode();
				hashCode = (hashCode * 59) + (SubscriptionId?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (CurrencyId?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (CurrencyName?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (CurrencyCode?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (CurrencySymbol?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + CurrencyDecimalPlaces.GetHashCode();
				hashCode = (hashCode * 59) + (PrimaryCurrencyId?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (PrimaryCurrencyName?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (PrimaryCurrencyCode?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (PrimaryCurrencySymbol?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + PrimaryCurrencyDecimalPlaces.GetHashCode();
				hashCode = (hashCode * 59) + (Amount?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (PcAmount?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (ForeignAmount?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (PcForeignAmount?.GetHashCode() ?? 0);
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
