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
    /// BillUpdate
    /// </summary>
    [DataContract(Name = "BillUpdate")]
    public partial class BillUpdate : IEquatable<BillUpdate>, IValidatableObject
    {

        /// <summary>
        /// Gets or Sets RepeatFreq
        /// </summary>
        [DataMember(Name = "repeat_freq", EmitDefaultValue = false)]
        [JsonPropertyName("repeat_freq")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public BillRepeatFrequency? RepeatFreq { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="BillUpdate" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected BillUpdate() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="BillUpdate" /> class.
        /// </summary>
        /// <param name="currencyId">Use either currency_id or currency_code.</param>
        /// <param name="currencyCode">Use either currency_id or currency_code.</param>
        /// <param name="name">name (required).</param>
        /// <param name="amountMin">amountMin.</param>
        /// <param name="amountMax">amountMax.</param>
        /// <param name="date">date.</param>
        /// <param name="endDate">The date after which this bill is no longer valid or applicable.</param>
        /// <param name="extensionDate">The date before which the bill must be renewed (or cancelled).</param>
        /// <param name="repeatFreq">repeatFreq.</param>
        /// <param name="skip">How often the bill must be skipped. 1 means a bi-monthly bill..</param>
        /// <param name="active">If the bill is active..</param>
        /// <param name="notes">notes.</param>
        /// <param name="objectGroupId">The group ID of the group this object is part of. NULL if no group..</param>
        /// <param name="objectGroupTitle">The name of the group. NULL if no group..</param>
        public BillUpdate(string? currencyId = default(string), string? currencyCode = default(string), string name = default(string), string? amountMin = default(string), string? amountMax = default(string), DateTime? date = default(DateTime?), DateTime? endDate = default(DateTime?), DateTime? extensionDate = default(DateTime?), BillRepeatFrequency? repeatFreq = default(BillRepeatFrequency?), int? skip = default(int?), bool? active = default(bool?), string? notes = default(string), string? objectGroupId = default(string), string? objectGroupTitle = default(string))
        {
            // to ensure "name" is required (not null)
            if (name == null)
            {
                throw new ArgumentNullException("name is a required property for BillUpdate and cannot be null");
            }
            Name = name;
            CurrencyId = currencyId;
            CurrencyCode = currencyCode;
            AmountMin = amountMin;
            AmountMax = amountMax;
            Date = date ?? default(DateTime);
            EndDate = endDate;
            ExtensionDate = extensionDate;
            RepeatFreq = repeatFreq;
            Skip = skip;
            Active = active;
            Notes = notes;
            ObjectGroupId = objectGroupId;
            ObjectGroupTitle = objectGroupTitle;
        }

        /// <summary>
        /// Use either currency_id or currency_code
        /// </summary>
        /// <value>Use either currency_id or currency_code</value>
        /// <example>5</example>
        [DataMember(Name = "currency_id", EmitDefaultValue = false)]
        [JsonPropertyName("currency_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string CurrencyId { get; set; }

        /// <summary>
        /// Use either currency_id or currency_code
        /// </summary>
        /// <value>Use either currency_id or currency_code</value>
        /// <example>EUR</example>
        [DataMember(Name = "currency_code", EmitDefaultValue = false)]
        [JsonPropertyName("currency_code")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string CurrencyCode { get; set; }

        /// <summary>
        /// Gets or Sets Name
        /// </summary>
        /// <example>Rent</example>
        [DataMember(Name = "name", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or Sets AmountMin
        /// </summary>
        /// <example>123.45</example>
        [DataMember(Name = "amount_min", EmitDefaultValue = false)]
        [JsonPropertyName("amount_min")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string AmountMin { get; set; }

        /// <summary>
        /// Gets or Sets AmountMax
        /// </summary>
        /// <example>123.45</example>
        [DataMember(Name = "amount_max", EmitDefaultValue = false)]
        [JsonPropertyName("amount_max")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string AmountMax { get; set; }

        /// <summary>
        /// Gets or Sets Date
        /// </summary>
        /// <example>2018-09-17T12:46:47+01:00</example>
        [DataMember(Name = "date", EmitDefaultValue = false)]
        [JsonPropertyName("date")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public DateTime Date { get; set; }

        /// <summary>
        /// The date after which this bill is no longer valid or applicable
        /// </summary>
        /// <value>The date after which this bill is no longer valid or applicable</value>
        /// <example>2018-09-17T12:46:47+01:00</example>
        [DataMember(Name = "end_date", EmitDefaultValue = false)]
        [JsonPropertyName("end_date")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// The date before which the bill must be renewed (or cancelled)
        /// </summary>
        /// <value>The date before which the bill must be renewed (or cancelled)</value>
        /// <example>2018-09-17T12:46:47+01:00</example>
        [DataMember(Name = "extension_date", EmitDefaultValue = false)]
        [JsonPropertyName("extension_date")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public DateTime? ExtensionDate { get; set; }

        /// <summary>
        /// How often the bill must be skipped. 1 means a bi-monthly bill.
        /// </summary>
        /// <value>How often the bill must be skipped. 1 means a bi-monthly bill.</value>
        /// <example>0</example>
        [DataMember(Name = "skip", EmitDefaultValue = false)]
        [JsonPropertyName("skip")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public int? Skip { get; set; }

        /// <summary>
        /// If the bill is active.
        /// </summary>
        /// <value>If the bill is active.</value>
        /// <example>true</example>
        [DataMember(Name = "active", EmitDefaultValue = false)]
        [JsonPropertyName("active")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public bool? Active { get; set; }

        /// <summary>
        /// Gets or Sets Notes.
        /// Null leaves the key out and keeps the stored notes; assign "" to clear them.
        /// </summary>
        /// <example>Some example notes</example>
        [DataMember(Name = "notes", EmitDefaultValue = false)]
        [JsonPropertyName("notes")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Notes { get; set; }

        /// <summary>
        /// The group ID of the group this object is part of. NULL if no group.
        /// </summary>
        /// <value>The group ID of the group this object is part of. NULL if no group.</value>
        /// <example>5</example>
        [DataMember(Name = "object_group_id", EmitDefaultValue = false)]
        [JsonPropertyName("object_group_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string ObjectGroupId { get; set; }

        /// <summary>
        /// The name of the group. NULL if no group.
        /// </summary>
        /// <value>The name of the group. NULL if no group.</value>
        /// <example>Example Group</example>
        [DataMember(Name = "object_group_title", EmitDefaultValue = false)]
        [JsonPropertyName("object_group_title")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string ObjectGroupTitle { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class BillUpdate {\n");
            sb.Append("  CurrencyId: ").Append(CurrencyId).Append("\n");
            sb.Append("  CurrencyCode: ").Append(CurrencyCode).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  AmountMin: ").Append(AmountMin).Append("\n");
            sb.Append("  AmountMax: ").Append(AmountMax).Append("\n");
            sb.Append("  Date: ").Append(Date).Append("\n");
            sb.Append("  EndDate: ").Append(EndDate).Append("\n");
            sb.Append("  ExtensionDate: ").Append(ExtensionDate).Append("\n");
            sb.Append("  RepeatFreq: ").Append(RepeatFreq).Append("\n");
            sb.Append("  Skip: ").Append(Skip).Append("\n");
            sb.Append("  Active: ").Append(Active).Append("\n");
            sb.Append("  Notes: ").Append(Notes).Append("\n");
            sb.Append("  ObjectGroupId: ").Append(ObjectGroupId).Append("\n");
            sb.Append("  ObjectGroupTitle: ").Append(ObjectGroupTitle).Append("\n");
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
            return Equals(input as BillUpdate);
        }

        /// <summary>
        /// Returns true if BillUpdate instances are equal
        /// </summary>
        /// <param name="input">Instance of BillUpdate to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(BillUpdate input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    CurrencyId == input.CurrencyId ||
					CurrencyId.Equals(input.CurrencyId)
                ) && 
                (
                    CurrencyCode == input.CurrencyCode ||
					CurrencyCode.Equals(input.CurrencyCode)
                ) && 
                (
                    Name == input.Name ||
					Name.Equals(input.Name)
                ) && 
                (
                    AmountMin == input.AmountMin ||
					AmountMin.Equals(input.AmountMin)
                ) && 
                (
                    AmountMax == input.AmountMax ||
					AmountMax.Equals(input.AmountMax)
                ) && 
                (
                    Date == input.Date ||
					Date.Equals(input.Date)
                ) && 
                (
                    EndDate == input.EndDate ||
					EndDate.Equals(input.EndDate)
                ) && 
                (
                    ExtensionDate == input.ExtensionDate ||
					ExtensionDate.Equals(input.ExtensionDate)
                ) && 
                (
                    RepeatFreq == input.RepeatFreq ||
                    RepeatFreq.Equals(input.RepeatFreq)
                ) && 
                (
                    Skip == input.Skip ||
                    Skip.Equals(input.Skip)
                ) && 
                (
                    Active == input.Active ||
                    Active.Equals(input.Active)
                ) && 
                (
                    Notes == input.Notes ||
                    (Notes != null &&
                    Notes.Equals(input.Notes))
                ) && 
                (
                    ObjectGroupId == input.ObjectGroupId ||
                    (ObjectGroupId != null &&
                    ObjectGroupId.Equals(input.ObjectGroupId))
                ) && 
                (
                    ObjectGroupTitle == input.ObjectGroupTitle ||
                    (ObjectGroupTitle != null &&
                    ObjectGroupTitle.Equals(input.ObjectGroupTitle))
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
				hashCode = (hashCode * 59) + (CurrencyId?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (CurrencyCode?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Name?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (AmountMin?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (AmountMax?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + Date.GetHashCode();
				hashCode = (hashCode * 59) + (EndDate?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (ExtensionDate?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + (RepeatFreq?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + (Skip?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + (Active?.GetHashCode() ?? 0);
                if (Notes != null)
                {
                    hashCode = (hashCode * 59) + (Notes?.GetHashCode() ?? 0);
                }
                if (ObjectGroupId != null)
                {
                    hashCode = (hashCode * 59) + (ObjectGroupId?.GetHashCode() ?? 0);
                }
                if (ObjectGroupTitle != null)
                {
                    hashCode = (hashCode * 59) + (ObjectGroupTitle?.GetHashCode() ?? 0);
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
