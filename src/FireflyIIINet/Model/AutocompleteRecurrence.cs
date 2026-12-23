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
    /// AutocompleteRecurrence
    /// </summary>
    [DataContract(Name = "AutocompleteRecurrence")]
    public partial class AutocompleteRecurrence : IEquatable<AutocompleteRecurrence>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AutocompleteRecurrence" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AutocompleteRecurrence() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AutocompleteRecurrence" /> class.
        /// </summary>
        /// <param name="id">id (required).</param>
        /// <param name="name">Name of the recurrence found by an auto-complete search. (required).</param>
        /// <param name="description">Description of the recurrence found by auto-complete..</param>
        /// <param name="active">Is the recurring transaction active or not?.</param>
        public AutocompleteRecurrence(string id = default(string), string name = default(string), string? description = default(string), bool active = default(bool))
        {
            // to ensure "id" is required (not null)
            if (id == null)
            {
                throw new ArgumentNullException("id is a required property for AutocompleteRecurrence and cannot be null");
            }
            Id = id;
            // to ensure "name" is required (not null)
            if (name == null)
            {
                throw new ArgumentNullException("name is a required property for AutocompleteRecurrence and cannot be null");
            }
            Name = name;
            Description = description;
            Active = active;
        }

        /// <summary>
        /// Gets or Sets Id
        /// </summary>
        /// <example>2</example>
        [DataMember(Name = "id", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// Name of the recurrence found by an auto-complete search.
        /// </summary>
        /// <value>Name of the recurrence found by an auto-complete search.</value>
        /// <example>Yearly bill</example>
        [DataMember(Name = "name", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("name")]
        public string Name { get; set; }

        /// <summary>
        /// Description of the recurrence found by auto-complete.
        /// </summary>
        /// <value>Description of the recurrence found by auto-complete.</value>
        /// <example>Should trigger daily.</example>
        [DataMember(Name = "description", EmitDefaultValue = true)]
        [JsonPropertyName("description")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Description { get; set; }

        /// <summary>
        /// Is the recurring transaction active or not?
        /// </summary>
        /// <value>Is the recurring transaction active or not?</value>
        /// <example>true</example>
        [DataMember(Name = "active", EmitDefaultValue = true)]
        [JsonPropertyName("active")]
        public bool Active { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class AutocompleteRecurrence {\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Description: ").Append(Description).Append("\n");
            sb.Append("  Active: ").Append(Active).Append("\n");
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
            return Equals(input as AutocompleteRecurrence);
        }

        /// <summary>
        /// Returns true if AutocompleteRecurrence instances are equal
        /// </summary>
        /// <param name="input">Instance of AutocompleteRecurrence to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AutocompleteRecurrence input)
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
                    Name == input.Name ||
					Name.Equals(input.Name)
                ) && 
                (
                    Description == input.Description ||
					Description.Equals(input.Description)
                ) &&
                (
                    Active == input.Active ||
                    Active.Equals(input.Active)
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
				hashCode = (hashCode * 59) + (Name?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Description?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + Active.GetHashCode();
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
