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
    /// BudgetStore
    /// </summary>
    [DataContract(Name = "BudgetStore")]
    public partial class BudgetStore : IEquatable<BudgetStore>, IValidatableObject
    {

        /// <summary>
        /// Gets or Sets AutoBudgetType
        /// </summary>
        [DataMember(Name = "auto_budget_type", EmitDefaultValue = false)]
        [JsonPropertyName("auto_budget_type")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public AutoBudgetType? AutoBudgetType { get; set; }

        /// <summary>
        /// Gets or Sets AutoBudgetPeriod
        /// </summary>
        [DataMember(Name = "auto_budget_period", EmitDefaultValue = false)]
        [JsonPropertyName("auto_budget_period")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public AutoBudgetPeriod? AutoBudgetPeriod { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="BudgetStore" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected BudgetStore() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="BudgetStore" /> class.
        /// </summary>
        /// <param name="name">name (required).</param>
        /// <param name="active">active.</param>
        /// <param name="notes">notes.</param>
        /// <param name="autoBudgetType">autoBudgetType.</param>
        /// <param name="autoBudgetCurrencyId">Use either currency_id or currency_code. Defaults to the user&#39;s default currency..</param>
        /// <param name="autoBudgetCurrencyCode">Use either currency_id or currency_code. Defaults to the user&#39;s default currency..</param>
        /// <param name="autoBudgetAmount">autoBudgetAmount.</param>
        /// <param name="autoBudgetPeriod">autoBudgetPeriod.</param>
        /// <param name="fireWebhooks">Whether or not to fire the webhooks that are related to this event. (default to true).</param>
        public BudgetStore(string name = default(string), bool active = true, string? notes = default(string), AutoBudgetType? autoBudgetType = default(AutoBudgetType?), string? autoBudgetCurrencyId = default(string), string? autoBudgetCurrencyCode = default(string), string? autoBudgetAmount = default(string), AutoBudgetPeriod? autoBudgetPeriod = default(AutoBudgetPeriod?), bool fireWebhooks = true)
        {
            // to ensure "name" is required (not null)
            if (name == null)
            {
                throw new ArgumentNullException("name is a required property for BudgetStore and cannot be null");
            }
            Name = name;
            Active = active;
            Notes = notes;
            AutoBudgetType = autoBudgetType;
            AutoBudgetCurrencyId = autoBudgetCurrencyId;
            AutoBudgetCurrencyCode = autoBudgetCurrencyCode;
            AutoBudgetAmount = autoBudgetAmount;
            AutoBudgetPeriod = autoBudgetPeriod;
            FireWebhooks = fireWebhooks;
        }

        /// <summary>
        /// Gets or Sets Name
        /// </summary>
        /// <example>Bills</example>
        [DataMember(Name = "name", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or Sets Active
        /// </summary>
        /// <example>false</example>
        [DataMember(Name = "active", EmitDefaultValue = true)]
        [JsonPropertyName("active")]
        public bool Active { get; set; }

        /// <summary>
        /// Gets or Sets Order
        /// </summary>
        /// <example>5</example>
        [DataMember(Name = "order", EmitDefaultValue = false)]
        [JsonPropertyName("order")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [JsonInclude]
        public int Order { get; private set; }

        /// <summary>
        /// Returns false as Order should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeOrder()
        {
            return false;
        }
        /// <summary>
        /// Gets or Sets Notes
        /// </summary>
        /// <example>Some notes</example>
        [DataMember(Name = "notes", EmitDefaultValue = false)]
        [JsonPropertyName("notes")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Notes { get; set; }

        /// <summary>
        /// Use either currency_id or currency_code. Defaults to the user&#39;s default currency.
        /// </summary>
        /// <value>Use either currency_id or currency_code. Defaults to the user&#39;s default currency.</value>
        /// <example>12</example>
        [DataMember(Name = "auto_budget_currency_id", EmitDefaultValue = false)]
        [JsonPropertyName("auto_budget_currency_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string AutoBudgetCurrencyId { get; set; }

        /// <summary>
        /// Use either currency_id or currency_code. Defaults to the user&#39;s default currency.
        /// </summary>
        /// <value>Use either currency_id or currency_code. Defaults to the user&#39;s default currency.</value>
        /// <example>EUR</example>
        [DataMember(Name = "auto_budget_currency_code", EmitDefaultValue = false)]
        [JsonPropertyName("auto_budget_currency_code")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string AutoBudgetCurrencyCode { get; set; }

        /// <summary>
        /// Gets or Sets AutoBudgetAmount
        /// </summary>
        /// <example>-1012.12</example>
        [DataMember(Name = "auto_budget_amount", EmitDefaultValue = false)]
        [JsonPropertyName("auto_budget_amount")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string AutoBudgetAmount { get; set; }

        /// <summary>
        /// Whether or not to fire the webhooks that are related to this event.
        /// </summary>
        /// <value>Whether or not to fire the webhooks that are related to this event.</value>
        /// <example>true</example>
        [DataMember(Name = "fire_webhooks", EmitDefaultValue = true)]
        [JsonPropertyName("fire_webhooks")]
        public bool FireWebhooks { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class BudgetStore {\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Active: ").Append(Active).Append("\n");
            sb.Append("  Order: ").Append(Order).Append("\n");
            sb.Append("  Notes: ").Append(Notes).Append("\n");
            sb.Append("  AutoBudgetType: ").Append(AutoBudgetType).Append("\n");
            sb.Append("  AutoBudgetCurrencyId: ").Append(AutoBudgetCurrencyId).Append("\n");
            sb.Append("  AutoBudgetCurrencyCode: ").Append(AutoBudgetCurrencyCode).Append("\n");
            sb.Append("  AutoBudgetAmount: ").Append(AutoBudgetAmount).Append("\n");
            sb.Append("  AutoBudgetPeriod: ").Append(AutoBudgetPeriod).Append("\n");
            sb.Append("  FireWebhooks: ").Append(FireWebhooks).Append("\n");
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
            return Equals(input as BudgetStore);
        }

        /// <summary>
        /// Returns true if BudgetStore instances are equal
        /// </summary>
        /// <param name="input">Instance of BudgetStore to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(BudgetStore input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    Name == input.Name ||
					Name.Equals(input.Name)
                ) && 
                (
                    Active == input.Active ||
                    Active.Equals(input.Active)
                ) && 
                (
                    Order == input.Order ||
                    Order.Equals(input.Order)
                ) && 
                (
                    Notes == input.Notes ||
                    (Notes != null &&
                    Notes.Equals(input.Notes))
                ) && 
                (
                    AutoBudgetType == input.AutoBudgetType ||
                    AutoBudgetType.Equals(input.AutoBudgetType)
                ) && 
                (
                    AutoBudgetCurrencyId == input.AutoBudgetCurrencyId ||
                    (AutoBudgetCurrencyId != null &&
                    AutoBudgetCurrencyId.Equals(input.AutoBudgetCurrencyId))
                ) && 
                (
                    AutoBudgetCurrencyCode == input.AutoBudgetCurrencyCode ||
                    (AutoBudgetCurrencyCode != null &&
                    AutoBudgetCurrencyCode.Equals(input.AutoBudgetCurrencyCode))
                ) && 
                (
                    AutoBudgetAmount == input.AutoBudgetAmount ||
                    (AutoBudgetAmount != null &&
                    AutoBudgetAmount.Equals(input.AutoBudgetAmount))
                ) && 
                (
                    AutoBudgetPeriod == input.AutoBudgetPeriod ||
                    AutoBudgetPeriod.Equals(input.AutoBudgetPeriod)
                ) &&
                (
                    FireWebhooks == input.FireWebhooks ||
                    FireWebhooks.Equals(input.FireWebhooks)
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
				hashCode = (hashCode * 59) + (Name?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + Active.GetHashCode();
                hashCode = (hashCode * 59) + Order.GetHashCode();
                if (Notes != null)
                {
                    hashCode = (hashCode * 59) + (Notes?.GetHashCode() ?? 0);
                }
                hashCode = (hashCode * 59) + (AutoBudgetType?.GetHashCode() ?? 0);
                if (AutoBudgetCurrencyId != null)
                {
                    hashCode = (hashCode * 59) + (AutoBudgetCurrencyId?.GetHashCode() ?? 0);
                }
                if (AutoBudgetCurrencyCode != null)
                {
                    hashCode = (hashCode * 59) + (AutoBudgetCurrencyCode?.GetHashCode() ?? 0);
                }
                if (AutoBudgetAmount != null)
                {
                    hashCode = (hashCode * 59) + (AutoBudgetAmount?.GetHashCode() ?? 0);
                }
                hashCode = (hashCode * 59) + (AutoBudgetPeriod?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + FireWebhooks.GetHashCode();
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
