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
    /// PiggyBankEventProperties
    /// </summary>
    [DataContract(Name = "PiggyBankEventProperties")]
    public partial class PiggyBankEventProperties : IEquatable<PiggyBankEventProperties>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PiggyBankEventProperties" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected PiggyBankEventProperties() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="PiggyBankEventProperties" /> class.
        /// </summary>
        /// <param name="createdAt">createdAt.</param>
        /// <param name="updatedAt">updatedAt.</param>
        /// <param name="amount">amount.</param>
        /// <param name="pcAmount">pcAmount.</param>
        /// <param name="currencyId">The currency ID of the currency associated with this object..</param>
        /// <param name="currencyName">The currency name of the currency associated with this object..</param>
        /// <param name="currencyCode">The currency code of the currency associated with this object..</param>
        /// <param name="transactionJournalId">The journal associated with the event..</param>
        /// <param name="transactionGroupId">The transaction group associated with the event..</param>
        public PiggyBankEventProperties(DateTime? createdAt = default(DateTime?), DateTime? updatedAt = default(DateTime?), string? amount = default(string), string? pcAmount = default(string), string? currencyId = default(string), string? currencyName = default(string), string? currencyCode = default(string), string? transactionJournalId = default(string), string? transactionGroupId = default(string))
        {
            CreatedAt = createdAt ?? default(DateTime);
            UpdatedAt = updatedAt ?? default(DateTime);
            Amount = amount;
            PcAmount = pcAmount;
            CurrencyId = currencyId;
            CurrencyName = currencyName;
            CurrencyCode = currencyCode;
            TransactionJournalId = transactionJournalId;
            TransactionGroupId = transactionGroupId;
        }

        /// <summary>
        /// Gets or Sets CreatedAt
        /// </summary>
        /// <example>2018-09-17T12:46:47+01:00</example>
        [DataMember(Name = "created_at", EmitDefaultValue = true)]
        [JsonPropertyName("created_at")]
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets or Sets UpdatedAt
        /// </summary>
        /// <example>2018-09-17T12:46:47+01:00</example>
        [DataMember(Name = "updated_at", EmitDefaultValue = true)]
        [JsonPropertyName("updated_at")]
        public DateTime UpdatedAt { get; set; }

        /// <summary>
        /// Gets or Sets Amount
        /// </summary>
        /// <example>123.45</example>
        [DataMember(Name = "amount", EmitDefaultValue = true)]
        [JsonPropertyName("amount")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Amount { get; set; }

        /// <summary>
        /// Gets or Sets PcAmount
        /// </summary>
        /// <example>123.45</example>
        [DataMember(Name = "pc_amount", EmitDefaultValue = true)]
        [JsonPropertyName("pc_amount")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string PcAmount { get; set; }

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
        /// The journal associated with the event.
        /// </summary>
        /// <value>The journal associated with the event.</value>
        /// <example>4291</example>
        [DataMember(Name = "transaction_journal_id", EmitDefaultValue = true)]
        [JsonPropertyName("transaction_journal_id")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string TransactionJournalId { get; set; }

        /// <summary>
        /// The transaction group associated with the event.
        /// </summary>
        /// <value>The transaction group associated with the event.</value>
        /// <example>4291</example>
        [DataMember(Name = "transaction_group_id", EmitDefaultValue = true)]
        [JsonPropertyName("transaction_group_id")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string TransactionGroupId { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class PiggyBankEventProperties {\n");
            sb.Append("  CreatedAt: ").Append(CreatedAt).Append("\n");
            sb.Append("  UpdatedAt: ").Append(UpdatedAt).Append("\n");
            sb.Append("  Amount: ").Append(Amount).Append("\n");
            sb.Append("  PcAmount: ").Append(PcAmount).Append("\n");
            sb.Append("  ObjectHasCurrencySetting: ").Append(ObjectHasCurrencySetting).Append("\n");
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
            sb.Append("  TransactionJournalId: ").Append(TransactionJournalId).Append("\n");
            sb.Append("  TransactionGroupId: ").Append(TransactionGroupId).Append("\n");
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
            return Equals(input as PiggyBankEventProperties);
        }

        /// <summary>
        /// Returns true if PiggyBankEventProperties instances are equal
        /// </summary>
        /// <param name="input">Instance of PiggyBankEventProperties to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(PiggyBankEventProperties input)
        {
            if (input == null)
            {
                return false;
            }
            return
                (
                    CreatedAt == input.CreatedAt ||
					CreatedAt.Equals(input.CreatedAt)
                ) &&
                (
                    UpdatedAt == input.UpdatedAt ||
					UpdatedAt.Equals(input.UpdatedAt)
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
                    ObjectHasCurrencySetting == input.ObjectHasCurrencySetting ||
                    ObjectHasCurrencySetting.Equals(input.ObjectHasCurrencySetting)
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
                    TransactionJournalId == input.TransactionJournalId ||
					TransactionJournalId.Equals(input.TransactionJournalId)
                ) &&
                (
                    TransactionGroupId == input.TransactionGroupId ||
					TransactionGroupId.Equals(input.TransactionGroupId)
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
				hashCode = (hashCode * 59) + CreatedAt.GetHashCode();
				hashCode = (hashCode * 59) + UpdatedAt.GetHashCode();
				hashCode = (hashCode * 59) + (Amount?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (PcAmount?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + ObjectHasCurrencySetting.GetHashCode();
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
				hashCode = (hashCode * 59) + (TransactionJournalId?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (TransactionGroupId?.GetHashCode() ?? 0);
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
