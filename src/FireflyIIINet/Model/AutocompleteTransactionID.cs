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
    /// AutocompleteTransactionID
    /// </summary>
    [DataContract(Name = "AutocompleteTransactionID")]
    public partial class AutocompleteTransactionID : IEquatable<AutocompleteTransactionID>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AutocompleteTransactionID" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AutocompleteTransactionID() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AutocompleteTransactionID" /> class.
        /// </summary>
        /// <param name="id">The ID of a transaction journal (basically a single split). (required).</param>
        /// <param name="transactionGroupId">The ID of the underlying transaction group..</param>
        /// <param name="name">Transaction description with ID in the name. (required).</param>
        /// <param name="description">Transaction description with ID in the name. (required).</param>
        public AutocompleteTransactionID(string id = default(string), string? transactionGroupId = default(string), string name = default(string), string description = default(string))
        {
            // to ensure "id" is required (not null)
            if (id == null)
            {
                throw new ArgumentNullException("id is a required property for AutocompleteTransactionID and cannot be null");
            }
            Id = id;
            // to ensure "name" is required (not null)
            if (name == null)
            {
                throw new ArgumentNullException("name is a required property for AutocompleteTransactionID and cannot be null");
            }
            Name = name;
            // to ensure "description" is required (not null)
            if (description == null)
            {
                throw new ArgumentNullException("description is a required property for AutocompleteTransactionID and cannot be null");
            }
            Description = description;
            TransactionGroupId = transactionGroupId;
        }

        /// <summary>
        /// The ID of a transaction journal (basically a single split).
        /// </summary>
        /// <value>The ID of a transaction journal (basically a single split).</value>
        /// <example>2</example>
        [DataMember(Name = "id", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// The ID of the underlying transaction group.
        /// </summary>
        /// <value>The ID of the underlying transaction group.</value>
        /// <example>2</example>
        [DataMember(Name = "transaction_group_id", EmitDefaultValue = true)]
        [JsonPropertyName("transaction_group_id")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string TransactionGroupId { get; set; }

        /// <summary>
        /// Transaction description with ID in the name.
        /// </summary>
        /// <value>Transaction description with ID in the name.</value>
        /// <example>#12: Transaction</example>
        [DataMember(Name = "name", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("name")]
        public string Name { get; set; }

        /// <summary>
        /// Transaction description with ID in the name.
        /// </summary>
        /// <value>Transaction description with ID in the name.</value>
        /// <example>#12: Transaction</example>
        [DataMember(Name = "description", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("description")]
        public string Description { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class AutocompleteTransactionID {\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  TransactionGroupId: ").Append(TransactionGroupId).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Description: ").Append(Description).Append("\n");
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
            return Equals(input as AutocompleteTransactionID);
        }

        /// <summary>
        /// Returns true if AutocompleteTransactionID instances are equal
        /// </summary>
        /// <param name="input">Instance of AutocompleteTransactionID to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AutocompleteTransactionID input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    Id == input.Id ||
					Id.Equals(input.Id)
                ) && 
                (
                    TransactionGroupId == input.TransactionGroupId ||
					TransactionGroupId.Equals(input.TransactionGroupId)
                ) && 
                (
                    Name == input.Name ||
					Name.Equals(input.Name)
                ) && 
                (
                    Description == input.Description ||
					Description.Equals(input.Description)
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
				hashCode = (hashCode * 59) + (Id?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (TransactionGroupId?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Name?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Description?.GetHashCode() ?? 0);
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
