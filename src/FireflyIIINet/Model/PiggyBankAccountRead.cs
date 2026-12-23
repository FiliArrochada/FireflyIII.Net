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
    /// PiggyBankAccountRead
    /// </summary>
    [DataContract(Name = "PiggyBankAccountRead")]
    public partial class PiggyBankAccountRead : IEquatable<PiggyBankAccountRead>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PiggyBankAccountRead" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected PiggyBankAccountRead() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="PiggyBankAccountRead" /> class.
        /// </summary>
        /// <param name="currentAmount">currentAmount.</param>
        /// <param name="pcCurrentAmount">If convertToPrimary is on, this will show the amount in the primary currency..</param>
        public PiggyBankAccountRead(string? currentAmount = default(string), string? pcCurrentAmount = default(string))
        {
            CurrentAmount = currentAmount;
            PcCurrentAmount = pcCurrentAmount;
        }

        /// <summary>
        /// The ID of the account.
        /// </summary>
        /// <value>The ID of the account.</value>
        /// <example>3</example>
        [DataMember(Name = "account_id", EmitDefaultValue = true)]
        [JsonPropertyName("account_id")]
        [JsonInclude]
        public string AccountId { get; private set; }

        /// <summary>
        /// Returns false as AccountId should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeAccountId()
        {
            return false;
        }
        /// <summary>
        /// Gets or Sets Name
        /// </summary>
        /// <example>Checking account</example>
        [DataMember(Name = "name", EmitDefaultValue = true)]
        [JsonPropertyName("name")]
        [JsonInclude]
        public string Name { get; private set; }

        /// <summary>
        /// Returns false as Name should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeName()
        {
            return false;
        }
        /// <summary>
        /// Gets or Sets CurrentAmount
        /// </summary>
        /// <example>123.45</example>
        [DataMember(Name = "current_amount", EmitDefaultValue = true)]
        [JsonPropertyName("current_amount")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string CurrentAmount { get; set; }

        /// <summary>
        /// If convertToPrimary is on, this will show the amount in the primary currency.
        /// </summary>
        /// <value>If convertToPrimary is on, this will show the amount in the primary currency.</value>
        /// <example>123.45</example>
        [DataMember(Name = "pc_current_amount", EmitDefaultValue = true)]
        [JsonPropertyName("pc_current_amount")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string PcCurrentAmount { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class PiggyBankAccountRead {\n");
            sb.Append("  AccountId: ").Append(AccountId).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  CurrentAmount: ").Append(CurrentAmount).Append("\n");
            sb.Append("  PcCurrentAmount: ").Append(PcCurrentAmount).Append("\n");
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
            return Equals(input as PiggyBankAccountRead);
        }

        /// <summary>
        /// Returns true if PiggyBankAccountRead instances are equal
        /// </summary>
        /// <param name="input">Instance of PiggyBankAccountRead to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(PiggyBankAccountRead input)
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
					Name.Equals(input.Name)
                ) &&
                (
                    CurrentAmount == input.CurrentAmount ||
                    (CurrentAmount != null &&
                    CurrentAmount.Equals(input.CurrentAmount))
                ) &&
                (
                    PcCurrentAmount == input.PcCurrentAmount ||
                    (PcCurrentAmount != null &&
                    PcCurrentAmount.Equals(input.PcCurrentAmount))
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
				hashCode = (hashCode * 59) + (Name?.GetHashCode() ?? 0);
                if (CurrentAmount != null)
                {
                    hashCode = (hashCode * 59) + (CurrentAmount?.GetHashCode() ?? 0);
                }
                if (PcCurrentAmount != null)
                {
                    hashCode = (hashCode * 59) + (PcCurrentAmount?.GetHashCode() ?? 0);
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
