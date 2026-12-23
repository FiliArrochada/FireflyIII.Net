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
    /// AutocompleteTag
    /// </summary>
    [DataContract(Name = "AutocompleteTag")]
    public partial class AutocompleteTag : IEquatable<AutocompleteTag>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AutocompleteTag" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AutocompleteTag() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AutocompleteTag" /> class.
        /// </summary>
        /// <param name="id">id (required).</param>
        /// <param name="name">Name of the tag found by an auto-complete search. (required).</param>
        /// <param name="tag">Name of the tag found by an auto-complete search. (required).</param>
        public AutocompleteTag(string id = default(string), string name = default(string), string tag = default(string))
        {
            // to ensure "id" is required (not null)
            if (id == null)
            {
                throw new ArgumentNullException("id is a required property for AutocompleteTag and cannot be null");
            }
            Id = id;
            // to ensure "name" is required (not null)
            if (name == null)
            {
                throw new ArgumentNullException("name is a required property for AutocompleteTag and cannot be null");
            }
            Name = name;
            // to ensure "tag" is required (not null)
            if (tag == null)
            {
                throw new ArgumentNullException("tag is a required property for AutocompleteTag and cannot be null");
            }
            Tag = tag;
        }

        /// <summary>
        /// Gets or Sets Id
        /// </summary>
        /// <example>2</example>
        [DataMember(Name = "id", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// Name of the tag found by an auto-complete search.
        /// </summary>
        /// <value>Name of the tag found by an auto-complete search.</value>
        /// <example>too-expensive-tag-example</example>
        [DataMember(Name = "name", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("name")]
        public string Name { get; set; }

        /// <summary>
        /// Name of the tag found by an auto-complete search.
        /// </summary>
        /// <value>Name of the tag found by an auto-complete search.</value>
        /// <example>too-expensive-tag-example</example>
        [DataMember(Name = "tag", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("tag")]
        public string Tag { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class AutocompleteTag {\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Tag: ").Append(Tag).Append("\n");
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
            return Equals(input as AutocompleteTag);
        }

        /// <summary>
        /// Returns true if AutocompleteTag instances are equal
        /// </summary>
        /// <param name="input">Instance of AutocompleteTag to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AutocompleteTag input)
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
                    Tag == input.Tag ||
					Tag.Equals(input.Tag)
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
				hashCode = (hashCode * 59) + (Tag?.GetHashCode() ?? 0);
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
