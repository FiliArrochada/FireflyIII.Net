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
    /// PiggyBankAccountUpdate
    /// </summary>
    [DataContract(Name = "PiggyBankAccountUpdate")]
    public partial class PiggyBankAccountUpdate : IEquatable<PiggyBankAccountUpdate>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PiggyBankAccountUpdate" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected PiggyBankAccountUpdate() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="PiggyBankAccountUpdate" /> class.
        /// </summary>
        /// <param name="accountId">The ID of the account. (required).</param>
        /// <param name="name">The name of the account..</param>
        /// <param name="currentAmount">The amount saved currently..</param>
        public PiggyBankAccountUpdate(string accountId = default(string), string? name = default(string), string? currentAmount = default(string))
        {
            // to ensure "accountId" is required (not null)
            if (accountId == null)
            {
                throw new ArgumentNullException("accountId is a required property for PiggyBankAccountUpdate and cannot be null");
            }
            AccountId = accountId;
            Name = name;
            CurrentAmount = currentAmount;
        }

        /// <summary>
        /// The ID of the account.
        /// </summary>
        /// <value>The ID of the account.</value>
        /// <example>3</example>
        [DataMember(Name = "account_id", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("account_id")]
        public string AccountId { get; set; }

        /// <summary>
        /// The name of the account.
        /// </summary>
        /// <value>The name of the account.</value>
        /// <example>Checking account</example>
        [DataMember(Name = "name", EmitDefaultValue = false)]
        [JsonPropertyName("name")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Name { get; set; }

        /// <summary>
        /// The amount saved currently.
        /// </summary>
        /// <value>The amount saved currently.</value>
        /// <example>123.45</example>
        [DataMember(Name = "current_amount", EmitDefaultValue = false)]
        [JsonPropertyName("current_amount")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string CurrentAmount { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class PiggyBankAccountUpdate {\n");
            sb.Append("  AccountId: ").Append(AccountId).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  CurrentAmount: ").Append(CurrentAmount).Append("\n");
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
            return Equals(input as PiggyBankAccountUpdate);
        }

        /// <summary>
        /// Returns true if PiggyBankAccountUpdate instances are equal
        /// </summary>
        /// <param name="input">Instance of PiggyBankAccountUpdate to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(PiggyBankAccountUpdate input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    AccountId == input.AccountId ||
					AccountId.Equals(input.AccountId)
                ) &&
                (
                    Name == input.Name ||
                    (Name != null &&
                    Name.Equals(input.Name))
                ) && 
                (
                    CurrentAmount == input.CurrentAmount ||
                    (CurrentAmount != null &&
                    CurrentAmount.Equals(input.CurrentAmount))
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
				hashCode = (hashCode * 59) + (AccountId?.GetHashCode() ?? 0);
                if (Name != null)
                {
                    hashCode = (hashCode * 59) + (Name?.GetHashCode() ?? 0);
                }
                if (CurrentAmount != null)
                {
                    hashCode = (hashCode * 59) + (CurrentAmount?.GetHashCode() ?? 0);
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
