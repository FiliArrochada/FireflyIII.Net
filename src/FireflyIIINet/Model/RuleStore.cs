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
    /// RuleStore
    /// </summary>
    [DataContract(Name = "RuleStore")]
    public partial class RuleStore : IEquatable<RuleStore>, IValidatableObject
    {

        /// <summary>
        /// Gets or Sets Trigger
        /// </summary>
        [DataMember(Name = "trigger", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("trigger")]
        public RuleTriggerType Trigger { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="RuleStore" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected RuleStore() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="RuleStore" /> class.
        /// </summary>
        /// <param name="title">title (required).</param>
        /// <param name="description">description.</param>
        /// <param name="ruleGroupId">ID of the rule group under which the rule must be stored. Either this field or rule_group_title is mandatory. (required).</param>
        /// <param name="ruleGroupTitle">Title of the rule group under which the rule must be stored. Either this field or rule_group_id is mandatory..</param>
        /// <param name="order">order.</param>
        /// <param name="trigger">trigger (required).</param>
        /// <param name="active">Whether or not the rule is even active. Default is true. (default to true).</param>
        /// <param name="strict">If the rule is set to be strict, ALL triggers must hit in order for the rule to fire. Otherwise, just one is enough. Default value is true. (default to true).</param>
        /// <param name="stopProcessing">If this value is true and the rule is triggered, other rules  after this one in the group will be skipped. Default value is false..</param>
        /// <param name="triggers">triggers (required).</param>
        /// <param name="actions">actions (required).</param>
        public RuleStore(string title = default(string), string? description = default(string), string ruleGroupId = default(string), string? ruleGroupTitle = default(string), int order = default(int), RuleTriggerType trigger = default(RuleTriggerType), bool active = true, bool strict = true, bool stopProcessing = default(bool), List<RuleTriggerStore> triggers = default(List<RuleTriggerStore>), List<RuleActionStore> actions = default(List<RuleActionStore>))
        {
            // to ensure "title" is required (not null)
            if (title == null)
            {
                throw new ArgumentNullException("title is a required property for RuleStore and cannot be null");
            }
            Title = title;
            // to ensure "ruleGroupId" is required (not null)
            if (ruleGroupId == null)
            {
                throw new ArgumentNullException("ruleGroupId is a required property for RuleStore and cannot be null");
            }
            RuleGroupId = ruleGroupId;
            Trigger = trigger;
            // to ensure "triggers" is required (not null)
            if (triggers == null)
            {
                throw new ArgumentNullException("triggers is a required property for RuleStore and cannot be null");
            }
            Triggers = triggers;
            // to ensure "actions" is required (not null)
            if (actions == null)
            {
                throw new ArgumentNullException("actions is a required property for RuleStore and cannot be null");
            }
            Actions = actions;
            Description = description;
            RuleGroupTitle = ruleGroupTitle;
            Order = order;
            Active = active;
            Strict = strict;
            StopProcessing = stopProcessing;
        }

        /// <summary>
        /// Gets or Sets Title
        /// </summary>
        /// <example>First rule title.</example>
        [DataMember(Name = "title", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("title")]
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
        [DataMember(Name = "rule_group_id", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("rule_group_id")]
        public string RuleGroupId { get; set; }

        /// <summary>
        /// Title of the rule group under which the rule must be stored. Either this field or rule_group_id is mandatory.
        /// </summary>
        /// <value>Title of the rule group under which the rule must be stored. Either this field or rule_group_id is mandatory.</value>
        /// <example>New rule group</example>
        [DataMember(Name = "rule_group_title", EmitDefaultValue = false)]
        [JsonPropertyName("rule_group_title")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string RuleGroupTitle { get; set; }

        /// <summary>
        /// Gets or Sets Order
        /// </summary>
        /// <example>5</example>
        [DataMember(Name = "order", EmitDefaultValue = false)]
        [JsonPropertyName("order")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public int Order { get; set; }

        /// <summary>
        /// Whether or not the rule is even active. Default is true.
        /// </summary>
        /// <value>Whether or not the rule is even active. Default is true.</value>
        /// <example>true</example>
        [DataMember(Name = "active", EmitDefaultValue = true)]
        [JsonPropertyName("active")]
        public bool Active { get; set; }

        /// <summary>
        /// If the rule is set to be strict, ALL triggers must hit in order for the rule to fire. Otherwise, just one is enough. Default value is true.
        /// </summary>
        /// <value>If the rule is set to be strict, ALL triggers must hit in order for the rule to fire. Otherwise, just one is enough. Default value is true.</value>
        /// <example>true</example>
        [DataMember(Name = "strict", EmitDefaultValue = true)]
        [JsonPropertyName("strict")]
        public bool Strict { get; set; }

        /// <summary>
        /// If this value is true and the rule is triggered, other rules  after this one in the group will be skipped. Default value is false.
        /// </summary>
        /// <value>If this value is true and the rule is triggered, other rules  after this one in the group will be skipped. Default value is false.</value>
        /// <example>false</example>
        [DataMember(Name = "stop_processing", EmitDefaultValue = true)]
        [JsonPropertyName("stop_processing")]
        public bool StopProcessing { get; set; }

        /// <summary>
        /// Gets or Sets Triggers
        /// </summary>
        [DataMember(Name = "triggers", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("triggers")]
        public List<RuleTriggerStore> Triggers { get; set; }

        /// <summary>
        /// Gets or Sets Actions
        /// </summary>
        [DataMember(Name = "actions", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("actions")]
        public List<RuleActionStore> Actions { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class RuleStore {\n");
            sb.Append("  Title: ").Append(Title).Append("\n");
            sb.Append("  Description: ").Append(Description).Append("\n");
            sb.Append("  RuleGroupId: ").Append(RuleGroupId).Append("\n");
            sb.Append("  RuleGroupTitle: ").Append(RuleGroupTitle).Append("\n");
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
            return Equals(input as RuleStore);
        }

        /// <summary>
        /// Returns true if RuleStore instances are equal
        /// </summary>
        /// <param name="input">Instance of RuleStore to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(RuleStore input)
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
                    RuleGroupTitle == input.RuleGroupTitle ||
					RuleGroupTitle.Equals(input.RuleGroupTitle)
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
				hashCode = (hashCode * 59) + (RuleGroupTitle?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + Order.GetHashCode();
                hashCode = (hashCode * 59) + Trigger.GetHashCode();
                hashCode = (hashCode * 59) + Active.GetHashCode();
                hashCode = (hashCode * 59) + Strict.GetHashCode();
                hashCode = (hashCode * 59) + StopProcessing.GetHashCode();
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
