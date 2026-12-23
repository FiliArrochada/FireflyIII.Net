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
    /// RecurrenceTransactionUpdate
    /// </summary>
    [DataContract(Name = "RecurrenceTransactionUpdate")]
    public partial class RecurrenceTransactionUpdate : IEquatable<RecurrenceTransactionUpdate>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecurrenceTransactionUpdate" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected RecurrenceTransactionUpdate() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="RecurrenceTransactionUpdate" /> class.
        /// </summary>
        /// <param name="description">description.</param>
        /// <param name="amount">Amount of the transaction..</param>
        /// <param name="foreignAmount">Foreign amount of the transaction..</param>
        /// <param name="currencyId">Submit either a currency_id or a currency_code..</param>
        /// <param name="currencyCode">Submit either a currency_id or a currency_code..</param>
        /// <param name="foreignCurrencyId">Submit either a foreign_currency_id or a foreign_currency_code, or neither..</param>
        /// <param name="budgetId">The budget ID for this transaction..</param>
        /// <param name="categoryId">CategoryProperties ID for this transaction..</param>
        /// <param name="sourceId">ID of the source account. Submit either this or source_name..</param>
        /// <param name="destinationId">ID of the destination account. Submit either this or destination_name..</param>
        /// <param name="tags">Array of tags..</param>
        /// <param name="piggyBankId">piggyBankId.</param>
        /// <param name="billId">Optional..</param>
        /// <param name="id">ID of the recurring transaction. Not to be confused with the ID of the recurrence itself. Is marked as REQUIRED but can be skipped when there is only ONE transaction. (required).</param>
        public RecurrenceTransactionUpdate(string? description = default(string), string? amount = default(string), string? foreignAmount = default(string), string? currencyId = default(string), string? currencyCode = default(string), string? foreignCurrencyId = default(string), string? budgetId = default(string), string? categoryId = default(string), string? sourceId = default(string), string? destinationId = default(string), List<string>? tags = default(List<string>), string? piggyBankId = default(string), string? billId = default(string), string id = default(string))
        {
            // to ensure "id" is required (not null)
            if (id == null)
            {
                throw new ArgumentNullException("id is a required property for RecurrenceTransactionUpdate and cannot be null");
            }
            Id = id;
            Description = description;
            Amount = amount;
            ForeignAmount = foreignAmount;
            CurrencyId = currencyId;
            CurrencyCode = currencyCode;
            ForeignCurrencyId = foreignCurrencyId;
            BudgetId = budgetId;
            CategoryId = categoryId;
            SourceId = sourceId;
            DestinationId = destinationId;
            Tags = tags;
            PiggyBankId = piggyBankId;
            BillId = billId;
        }

        /// <summary>
        /// ID of the recurring transaction. Not to be confused with the ID of the recurrence itself. Is marked as REQUIRED but can be skipped when there is only ONE transaction.
        /// </summary>
        /// <value>ID of the recurring transaction. Not to be confused with the ID of the recurrence itself. Is marked as REQUIRED but can be skipped when there is only ONE transaction.</value>
        [DataMember(Name = "id", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// Gets or Sets Description
        /// </summary>
        /// <example>Rent for the current month</example>
        [DataMember(Name = "description", EmitDefaultValue = false)]
        [JsonPropertyName("description")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Description { get; set; }

        /// <summary>
        /// Amount of the transaction.
        /// </summary>
        /// <value>Amount of the transaction.</value>
        /// <example>123.45</example>
        [DataMember(Name = "amount", EmitDefaultValue = false)]
        [JsonPropertyName("amount")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Amount { get; set; }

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
        /// Submit either a currency_id or a currency_code.
        /// </summary>
        /// <value>Submit either a currency_id or a currency_code.</value>
        /// <example>3</example>
        [DataMember(Name = "currency_id", EmitDefaultValue = false)]
        [JsonPropertyName("currency_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string CurrencyId { get; set; }

        /// <summary>
        /// Submit either a currency_id or a currency_code.
        /// </summary>
        /// <value>Submit either a currency_id or a currency_code.</value>
        /// <example>EUR</example>
        [DataMember(Name = "currency_code", EmitDefaultValue = false)]
        [JsonPropertyName("currency_code")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string CurrencyCode { get; set; }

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
        /// CategoryProperties ID for this transaction.
        /// </summary>
        /// <value>CategoryProperties ID for this transaction.</value>
        /// <example>211</example>
        [DataMember(Name = "category_id", EmitDefaultValue = false)]
        [JsonPropertyName("category_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string CategoryId { get; set; }

        /// <summary>
        /// ID of the source account. Submit either this or source_name.
        /// </summary>
        /// <value>ID of the source account. Submit either this or source_name.</value>
        /// <example>913</example>
        [DataMember(Name = "source_id", EmitDefaultValue = false)]
        [JsonPropertyName("source_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string SourceId { get; set; }

        /// <summary>
        /// ID of the destination account. Submit either this or destination_name.
        /// </summary>
        /// <value>ID of the destination account. Submit either this or destination_name.</value>
        /// <example>258</example>
        [DataMember(Name = "destination_id", EmitDefaultValue = false)]
        [JsonPropertyName("destination_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string DestinationId { get; set; }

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
        /// Gets or Sets PiggyBankId
        /// </summary>
        /// <example>123</example>
        [DataMember(Name = "piggy_bank_id", EmitDefaultValue = false)]
        [JsonPropertyName("piggy_bank_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string PiggyBankId { get; set; }

        /// <summary>
        /// Optional.
        /// </summary>
        /// <value>Optional.</value>
        /// <example>123</example>
        [DataMember(Name = "bill_id", EmitDefaultValue = false)]
        [JsonPropertyName("bill_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string BillId { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class RecurrenceTransactionUpdate {\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  Description: ").Append(Description).Append("\n");
            sb.Append("  Amount: ").Append(Amount).Append("\n");
            sb.Append("  ForeignAmount: ").Append(ForeignAmount).Append("\n");
            sb.Append("  CurrencyId: ").Append(CurrencyId).Append("\n");
            sb.Append("  CurrencyCode: ").Append(CurrencyCode).Append("\n");
            sb.Append("  ForeignCurrencyId: ").Append(ForeignCurrencyId).Append("\n");
            sb.Append("  BudgetId: ").Append(BudgetId).Append("\n");
            sb.Append("  CategoryId: ").Append(CategoryId).Append("\n");
            sb.Append("  SourceId: ").Append(SourceId).Append("\n");
            sb.Append("  DestinationId: ").Append(DestinationId).Append("\n");
            sb.Append("  Tags: ").Append(Tags).Append("\n");
            sb.Append("  PiggyBankId: ").Append(PiggyBankId).Append("\n");
            sb.Append("  BillId: ").Append(BillId).Append("\n");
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
            return Equals(input as RecurrenceTransactionUpdate);
        }

        /// <summary>
        /// Returns true if RecurrenceTransactionUpdate instances are equal
        /// </summary>
        /// <param name="input">Instance of RecurrenceTransactionUpdate to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(RecurrenceTransactionUpdate input)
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
                    Amount == input.Amount ||
					Amount.Equals(input.Amount)
                ) && 
                (
                    ForeignAmount == input.ForeignAmount ||
                    (ForeignAmount != null &&
                    ForeignAmount.Equals(input.ForeignAmount))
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
                    ForeignCurrencyId == input.ForeignCurrencyId ||
                    (ForeignCurrencyId != null &&
                    ForeignCurrencyId.Equals(input.ForeignCurrencyId))
                ) && 
                (
                    BudgetId == input.BudgetId ||
					BudgetId.Equals(input.BudgetId)
                ) && 
                (
                    CategoryId == input.CategoryId ||
					CategoryId.Equals(input.CategoryId)
                ) && 
                (
                    SourceId == input.SourceId ||
					SourceId.Equals(input.SourceId)
                ) && 
                (
                    DestinationId == input.DestinationId ||
					DestinationId.Equals(input.DestinationId)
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
                    BillId == input.BillId ||
                    (BillId != null &&
                    BillId.Equals(input.BillId))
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
				hashCode = (hashCode * 59) + (Amount?.GetHashCode() ?? 0);
                if (ForeignAmount != null)
                {
                    hashCode = (hashCode * 59) + (ForeignAmount?.GetHashCode() ?? 0);
                }
				hashCode = (hashCode * 59) + (CurrencyId?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (CurrencyCode?.GetHashCode() ?? 0);
                if (ForeignCurrencyId != null)
                {
                    hashCode = (hashCode * 59) + (ForeignCurrencyId?.GetHashCode() ?? 0);
                }
				hashCode = (hashCode * 59) + (BudgetId?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (CategoryId?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (SourceId?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (DestinationId?.GetHashCode() ?? 0);
                if (Tags != null)
                {
                    hashCode = (hashCode * 59) + (Tags?.GetHashCode() ?? 0);
                }
                if (PiggyBankId != null)
                {
                    hashCode = (hashCode * 59) + (PiggyBankId?.GetHashCode() ?? 0);
                }
                if (BillId != null)
                {
                    hashCode = (hashCode * 59) + (BillId?.GetHashCode() ?? 0);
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
