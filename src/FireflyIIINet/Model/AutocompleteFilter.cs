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
    /// AutocompleteFilter
    /// </summary>
    [DataContract(Name = "AutocompleteFilter")]
    public partial class AutocompleteFilter : IEquatable<AutocompleteFilter>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AutocompleteFilter" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AutocompleteFilter() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AutocompleteFilter" /> class.
        /// </summary>
        /// <param name="query">query.</param>
        /// <param name="accountTypes">accountTypes.</param>
        public AutocompleteFilter(string? query = default(string), List<AccountTypeFilter>? accountTypes = default(List<AccountTypeFilter>))
        {
            Query = query;
            AccountTypes = accountTypes;
        }

        /// <summary>
        /// Gets or Sets Query
        /// </summary>
        [DataMember(Name = "query", EmitDefaultValue = true)]
        [JsonPropertyName("query")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Query { get; set; }

        /// <summary>
        /// Gets or Sets AccountTypes
        /// </summary>
        [DataMember(Name = "account_types", EmitDefaultValue = true)]
        [JsonPropertyName("account_types")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public List<AccountTypeFilter> AccountTypes { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class AutocompleteFilter {\n");
            sb.Append("  Query: ").Append(Query).Append("\n");
            sb.Append("  AccountTypes: ").Append(AccountTypes).Append("\n");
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
            return Equals(input as AutocompleteFilter);
        }

        /// <summary>
        /// Returns true if AutocompleteFilter instances are equal
        /// </summary>
        /// <param name="input">Instance of AutocompleteFilter to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AutocompleteFilter input)
        {
            if (input == null)
            {
                return false;
            }
            return
                (
                    Query == input.Query ||
					Query.Equals(input.Query)
                ) &&
                (
                    AccountTypes == input.AccountTypes ||
                    AccountTypes != null &&
                    input.AccountTypes != null &&
                    AccountTypes.SequenceEqual(input.AccountTypes)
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
				hashCode = (hashCode * 59) + (Query?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (AccountTypes?.GetHashCode() ?? 0);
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
