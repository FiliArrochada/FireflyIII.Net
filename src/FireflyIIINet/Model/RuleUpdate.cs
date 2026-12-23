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
    /// RuleUpdate
    /// </summary>
    [DataContract(Name = "RuleUpdate")]
    public partial class RuleUpdate : IEquatable<RuleUpdate>, IValidatableObject
    {

        /// <summary>
        /// Gets or Sets Trigger
        /// </summary>
        [DataMember(Name = "trigger", EmitDefaultValue = false)]
        [JsonPropertyName("trigger")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public RuleTriggerType? Trigger { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="RuleUpdate" /> class.
        /// </summary>
        /// <param name="title">title.</param>
        /// <param name="description">description.</param>
        /// <param name="ruleGroupId">ID of the rule group under which the rule must be stored. Either this field or rule_group_title is mandatory..</param>
        /// <param name="order">order.</param>
        /// <param name="trigger">trigger.</param>
        /// <param name="active">Whether or not the rule is even active. Default is true. (default to true).</param>
        /// <param name="strict">If the rule is set to be strict, ALL triggers must hit in order for the rule to fire. Otherwise, just one is enough. Default value is true..</param>
        /// <param name="stopProcessing">If this value is true and the rule is triggered, other rules  after this one in the group will be skipped. Default value is false. (default to false).</param>
        /// <param name="triggers">triggers.</param>
        /// <param name="actions">actions.</param>
        public RuleUpdate(string? title = default(string), string? description = default(string), string? ruleGroupId = default(string), int? order = default(int?), RuleTriggerType? trigger = default(RuleTriggerType?), bool? active = default(bool?), bool? strict = default(bool?), bool? stopProcessing = default(bool?), List<RuleTriggerUpdate>? triggers = default(List<RuleTriggerUpdate>), List<RuleActionUpdate>? actions = default(List<RuleActionUpdate>))
        {
            Title = title;
            Description = description;
            RuleGroupId = ruleGroupId;
            Order = order;
            Trigger = trigger;
            Active = active;
            Strict = strict;
            StopProcessing = stopProcessing;
            Triggers = triggers;
            Actions = actions;
        }

        /// <summary>
        /// Gets or Sets Title
        /// </summary>
        /// <example>First rule title.</example>
        [DataMember(Name = "title", EmitDefaultValue = false)]
        [JsonPropertyName("title")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Title { get; set; }

        /// <summary>
        /// Gets or Sets Description
        /// </summary>
        /// <example>First rule description</example>
        [DataMember(Name = "description", EmitDefaultValue = false)]
        [JsonPropertyName("description")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Description { get; set; }

        /// <summary>
        /// ID of the rule group under which the rule must be stored. Either this field or rule_group_title is mandatory.
        /// </summary>
        /// <value>ID of the rule group under which the rule must be stored. Either this field or rule_group_title is mandatory.</value>
        /// <example>81</example>
        [DataMember(Name = "rule_group_id", EmitDefaultValue = false)]
        [JsonPropertyName("rule_group_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string RuleGroupId { get; set; }

        /// <summary>
        /// Gets or Sets Order
        /// </summary>
        /// <example>5</example>
        [DataMember(Name = "order", EmitDefaultValue = false)]
        [JsonPropertyName("order")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public int? Order { get; set; }

        /// <summary>
        /// Whether or not the rule is even active. Default is true.
        /// </summary>
        /// <value>Whether or not the rule is even active. Default is true.</value>
        /// <example>true</example>
        [DataMember(Name = "active", EmitDefaultValue = false)]
        [JsonPropertyName("active")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public bool? Active { get; set; }

        /// <summary>
        /// If the rule is set to be strict, ALL triggers must hit in order for the rule to fire. Otherwise, just one is enough. Default value is true.
        /// </summary>
        /// <value>If the rule is set to be strict, ALL triggers must hit in order for the rule to fire. Otherwise, just one is enough. Default value is true.</value>
        /// <example>true</example>
        [DataMember(Name = "strict", EmitDefaultValue = false)]
        [JsonPropertyName("strict")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public bool? Strict { get; set; }

        /// <summary>
        /// If this value is true and the rule is triggered, other rules  after this one in the group will be skipped. Default value is false.
        /// </summary>
        /// <value>If this value is true and the rule is triggered, other rules  after this one in the group will be skipped. Default value is false.</value>
        /// <example>false</example>
        [DataMember(Name = "stop_processing", EmitDefaultValue = false)]
        [JsonPropertyName("stop_processing")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public bool? StopProcessing { get; set; }

        /// <summary>
        /// Gets or Sets Triggers
        /// </summary>
        [DataMember(Name = "triggers", EmitDefaultValue = false)]
        [JsonPropertyName("triggers")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public List<RuleTriggerUpdate> Triggers { get; set; }

        /// <summary>
        /// Gets or Sets Actions
        /// </summary>
        [DataMember(Name = "actions", EmitDefaultValue = false)]
        [JsonPropertyName("actions")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public List<RuleActionUpdate> Actions { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class RuleUpdate {\n");
            sb.Append("  Title: ").Append(Title).Append("\n");
            sb.Append("  Description: ").Append(Description).Append("\n");
            sb.Append("  RuleGroupId: ").Append(RuleGroupId).Append("\n");
            sb.Append("  Order: ").Append(Order).Append("\n");
            sb.Append("  Trigger: ").Append(Trigger).Append("\n");
            sb.Append("  Active: ").Append(Active).Append("\n");
            sb.Append("  Strict: ").Append(Strict).Append("\n");
            sb.Append("  StopProcessing: ").Append(StopProcessing).Append("\n");
            sb.Append("  Triggers: ").Append(Triggers).Append("\n");
            sb.Append("  Actions: ").Append(Actions).Append("\n");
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
            return Equals(input as RuleUpdate);
        }

        /// <summary>
        /// Returns true if RuleUpdate instances are equal
        /// </summary>
        /// <param name="input">Instance of RuleUpdate to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(RuleUpdate input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    Title == input.Title ||
					Title.Equals(input.Title)
                ) && 
                (
                    Description == input.Description ||
					Description.Equals(input.Description)
                ) && 
                (
                    RuleGroupId == input.RuleGroupId ||
					RuleGroupId.Equals(input.RuleGroupId)
                ) && 
                (
                    Order == input.Order ||
                    Order.Equals(input.Order)
                ) && 
                (
                    Trigger == input.Trigger ||
                    Trigger.Equals(input.Trigger)
                ) && 
                (
                    Active == input.Active ||
                    Active.Equals(input.Active)
                ) && 
                (
                    Strict == input.Strict ||
                    Strict.Equals(input.Strict)
                ) && 
                (
                    StopProcessing == input.StopProcessing ||
                    StopProcessing.Equals(input.StopProcessing)
                ) && 
                (
                    Triggers == input.Triggers ||
                    Triggers != null &&
                    input.Triggers != null &&
                    Triggers.SequenceEqual(input.Triggers)
                ) && 
                (
                    Actions == input.Actions ||
                    Actions != null &&
                    input.Actions != null &&
                    Actions.SequenceEqual(input.Actions)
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
				hashCode = (hashCode * 59) + (Title?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Description?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (RuleGroupId?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + (Order?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + (Trigger?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + (Active?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + (Strict?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + (StopProcessing?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Triggers?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Actions?.GetHashCode() ?? 0);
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
