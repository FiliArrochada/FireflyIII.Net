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
    /// TransactionStore
    /// </summary>
    [DataContract(Name = "TransactionStore")]
    public partial class TransactionStore : IEquatable<TransactionStore>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TransactionStore" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected TransactionStore() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="TransactionStore" /> class.
        /// </summary>
        /// <param name="errorIfDuplicateHash">Break if the submitted transaction exists already..</param>
        /// <param name="applyRules">Whether or not to apply rules when submitting transaction..</param>
        /// <param name="fireWebhooks">Whether or not to fire the webhooks that are related to this event. (default to true).</param>
        /// <param name="groupTitle">Title of the transaction if it has been split in more than one piece. Empty otherwise..</param>
        /// <param name="transactions">transactions (required).</param>
        public TransactionStore(bool errorIfDuplicateHash = default(bool), bool applyRules = default(bool), bool fireWebhooks = true, string? groupTitle = default(string), List<TransactionSplitStore> transactions = default(List<TransactionSplitStore>))
        {
            // to ensure "transactions" is required (not null)
            if (transactions == null)
            {
                throw new ArgumentNullException("transactions is a required property for TransactionStore and cannot be null");
            }
            Transactions = transactions;
            ErrorIfDuplicateHash = errorIfDuplicateHash;
            ApplyRules = applyRules;
            FireWebhooks = fireWebhooks;
            GroupTitle = groupTitle;
        }

        /// <summary>
        /// Break if the submitted transaction exists already.
        /// </summary>
        /// <value>Break if the submitted transaction exists already.</value>
        /// <example>false</example>
        [DataMember(Name = "error_if_duplicate_hash", EmitDefaultValue = true)]
        [JsonPropertyName("error_if_duplicate_hash")]
        public bool ErrorIfDuplicateHash { get; set; }

        /// <summary>
        /// Whether or not to apply rules when submitting transaction.
        /// </summary>
        /// <value>Whether or not to apply rules when submitting transaction.</value>
        /// <example>false</example>
        [DataMember(Name = "apply_rules", EmitDefaultValue = true)]
        [JsonPropertyName("apply_rules")]
        public bool ApplyRules { get; set; }

        /// <summary>
        /// Whether or not to fire the webhooks that are related to this event.
        /// </summary>
        /// <value>Whether or not to fire the webhooks that are related to this event.</value>
        /// <example>true</example>
        [DataMember(Name = "fire_webhooks", EmitDefaultValue = true)]
        [JsonPropertyName("fire_webhooks")]
        public bool FireWebhooks { get; set; }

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
        [DataMember(Name = "transactions", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("transactions")]
        public List<TransactionSplitStore> Transactions { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class TransactionStore {\n");
            sb.Append("  ErrorIfDuplicateHash: ").Append(ErrorIfDuplicateHash).Append("\n");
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
            return Equals(input as TransactionStore);
        }

        /// <summary>
        /// Returns true if TransactionStore instances are equal
        /// </summary>
        /// <param name="input">Instance of TransactionStore to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(TransactionStore input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    ErrorIfDuplicateHash == input.ErrorIfDuplicateHash ||
                    ErrorIfDuplicateHash.Equals(input.ErrorIfDuplicateHash)
                ) && 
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
                hashCode = (hashCode * 59) + ErrorIfDuplicateHash.GetHashCode();
                hashCode = (hashCode * 59) + ApplyRules.GetHashCode();
                hashCode = (hashCode * 59) + FireWebhooks.GetHashCode();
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
