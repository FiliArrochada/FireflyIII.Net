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
    /// TransactionUpdate
    /// </summary>
    [DataContract(Name = "TransactionUpdate")]
    public partial class TransactionUpdate : IEquatable<TransactionUpdate>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TransactionUpdate" /> class.
        /// </summary>
        /// <param name="applyRules">Whether or not to apply rules when submitting transaction..</param>
        /// <param name="fireWebhooks">Whether or not to fire the webhooks that are related to this event. (default to true).</param>
        /// <param name="groupTitle">Title of the transaction if it has been split in more than one piece. Empty otherwise..</param>
        /// <param name="transactions">transactions.</param>
        public TransactionUpdate(bool? applyRules = default(bool?), bool? fireWebhooks = default(bool?), string? groupTitle = default(string), List<TransactionSplitUpdate>? transactions = default(List<TransactionSplitUpdate>))
        {
            ApplyRules = applyRules;
            FireWebhooks = fireWebhooks;
            GroupTitle = groupTitle;
            Transactions = transactions;
        }

        /// <summary>
        /// Whether or not to apply rules when submitting transaction.
        /// </summary>
        /// <value>Whether or not to apply rules when submitting transaction.</value>
        /// <example>false</example>
        [DataMember(Name = "apply_rules", EmitDefaultValue = false)]
        [JsonPropertyName("apply_rules")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public bool? ApplyRules { get; set; }

        /// <summary>
        /// Whether or not to fire the webhooks that are related to this event.
        /// </summary>
        /// <value>Whether or not to fire the webhooks that are related to this event.</value>
        /// <example>true</example>
        [DataMember(Name = "fire_webhooks", EmitDefaultValue = false)]
        [JsonPropertyName("fire_webhooks")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public bool? FireWebhooks { get; set; }

        /// <summary>
        /// Title of the transaction if it has been split in more than one piece. Empty otherwise.
        /// </summary>
        /// <value>Title of the transaction if it has been split in more than one piece. Empty otherwise.</value>
        /// <example>Split transaction title.</example>
        [DataMember(Name = "group_title", EmitDefaultValue = false)]
        [JsonPropertyName("group_title")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string GroupTitle { get; set; }

        /// <summary>
        /// Gets or Sets Transactions
        /// </summary>
        [DataMember(Name = "transactions", EmitDefaultValue = false)]
        [JsonPropertyName("transactions")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public List<TransactionSplitUpdate> Transactions { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class TransactionUpdate {\n");
            sb.Append("  ApplyRules: ").Append(ApplyRules).Append("\n");
            sb.Append("  FireWebhooks: ").Append(FireWebhooks).Append("\n");
            sb.Append("  GroupTitle: ").Append(GroupTitle).Append("\n");
            sb.Append("  Transactions: ").Append(Transactions).Append("\n");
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
            return Equals(input as TransactionUpdate);
        }

        /// <summary>
        /// Returns true if TransactionUpdate instances are equal
        /// </summary>
        /// <param name="input">Instance of TransactionUpdate to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(TransactionUpdate input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    ApplyRules == input.ApplyRules ||
                    ApplyRules.Equals(input.ApplyRules)
                ) && 
                (
                    FireWebhooks == input.FireWebhooks ||
                    FireWebhooks.Equals(input.FireWebhooks)
                ) && 
                (
                    GroupTitle == input.GroupTitle ||
                    (GroupTitle != null &&
                    GroupTitle.Equals(input.GroupTitle))
                ) && 
                (
                    Transactions == input.Transactions ||
                    Transactions != null &&
                    input.Transactions != null &&
                    Transactions.SequenceEqual(input.Transactions)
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
                hashCode = (hashCode * 59) + (ApplyRules?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + (FireWebhooks?.GetHashCode() ?? 0);
                if (GroupTitle != null)
                {
                    hashCode = (hashCode * 59) + (GroupTitle?.GetHashCode() ?? 0);
                }
				hashCode = (hashCode * 59) + (Transactions?.GetHashCode() ?? 0);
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
