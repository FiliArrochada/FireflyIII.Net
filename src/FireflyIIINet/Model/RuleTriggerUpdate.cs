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
    /// RuleTriggerUpdate
    /// </summary>
    [DataContract(Name = "RuleTriggerUpdate")]
    public partial class RuleTriggerUpdate : IEquatable<RuleTriggerUpdate>, IValidatableObject
    {

        /// <summary>
        /// Gets or Sets Type
        /// </summary>
        [DataMember(Name = "type", EmitDefaultValue = false)]
        [JsonPropertyName("type")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public RuleTriggerKeyword? Type { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="RuleTriggerUpdate" /> class.
        /// </summary>
        /// <param name="type">type.</param>
        /// <param name="value">The accompanying value the trigger responds to. This value is often mandatory, but this depends on the trigger..</param>
        /// <param name="order">Order of the trigger.</param>
        /// <param name="active">If the trigger is active..</param>
        /// <param name="stopProcessing">When true, other triggers will not be checked if this trigger was triggered..</param>
        /// <param name="prohibited">When true, the trigger is negated ("NOT"); see <see cref="Prohibited"/>.</param>
        public RuleTriggerUpdate(RuleTriggerKeyword? type = default(RuleTriggerKeyword?), string? value = default(string), int? order = default(int?), bool? active = default(bool?), bool? stopProcessing = default(bool?), bool? prohibited = default(bool?))
        {
            Type = type;
            Value = value;
            Order = order;
            Active = active;
            StopProcessing = stopProcessing;
            Prohibited = prohibited;
        }

        /// <summary>
        /// The accompanying value the trigger responds to. This value is often mandatory, but this depends on the trigger.
        /// </summary>
        /// <value>The accompanying value the trigger responds to. This value is often mandatory, but this depends on the trigger.</value>
        /// <example>tag1</example>
        [DataMember(Name = "value", EmitDefaultValue = false)]
        [JsonPropertyName("value")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Value { get; set; }

        /// <summary>
        /// Order of the trigger
        /// </summary>
        /// <value>Order of the trigger</value>
        /// <example>5</example>
        [DataMember(Name = "order", EmitDefaultValue = false)]
        [JsonPropertyName("order")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public int? Order { get; set; }

        /// <summary>
        /// If the trigger is active.
        /// </summary>
        /// <value>If the trigger is active.</value>
        /// <example>true</example>
        [DataMember(Name = "active", EmitDefaultValue = false)]
        [JsonPropertyName("active")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public bool? Active { get; set; }

        /// <summary>
        /// When true, other triggers will not be checked if this trigger was triggered.
        /// </summary>
        /// <value>When true, other triggers will not be checked if this trigger was triggered.</value>
        /// <example>false</example>
        [DataMember(Name = "stop_processing", EmitDefaultValue = false)]
        [JsonPropertyName("stop_processing")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public bool? StopProcessing { get; set; }

        /// <summary>
        /// When true, the trigger is negated: the rule fires when it does NOT match. The spec leaves it
        /// out of RuleTriggerUpdate (RuleTriggerStore has it), but the server reads it on update too:
        /// without it, an edited rule loses every "NOT" trigger.
        /// </summary>
        /// <value>When true, the trigger is negated.</value>
        /// <example>false</example>
        [DataMember(Name = "prohibited", EmitDefaultValue = false)]
        [JsonPropertyName("prohibited")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public bool? Prohibited { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class RuleTriggerUpdate {\n");
            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  Value: ").Append(Value).Append("\n");
            sb.Append("  Order: ").Append(Order).Append("\n");
            sb.Append("  Active: ").Append(Active).Append("\n");
            sb.Append("  StopProcessing: ").Append(StopProcessing).Append("\n");
            sb.Append("  Prohibited: ").Append(Prohibited).Append("\n");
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
            return Equals(input as RuleTriggerUpdate);
        }

        /// <summary>
        /// Returns true if RuleTriggerUpdate instances are equal
        /// </summary>
        /// <param name="input">Instance of RuleTriggerUpdate to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(RuleTriggerUpdate input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    Type == input.Type ||
                    Type.Equals(input.Type)
                ) && 
                (
                    Value == input.Value ||
					Value.Equals(input.Value)
                ) && 
                (
                    Order == input.Order ||
                    Order.Equals(input.Order)
                ) && 
                (
                    Active == input.Active ||
                    Active.Equals(input.Active)
                ) && 
                (
                    StopProcessing == input.StopProcessing ||
                    StopProcessing.Equals(input.StopProcessing)
                ) && 
                (
                    Prohibited == input.Prohibited ||
                    Prohibited.Equals(input.Prohibited)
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
                hashCode = (hashCode * 59) + (Type?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Value?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + (Order?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + (Active?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + (StopProcessing?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + (Prohibited?.GetHashCode() ?? 0);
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
