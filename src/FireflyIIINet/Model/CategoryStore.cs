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
    /// CategoryStore
    /// </summary>
    [DataContract(Name = "CategoryStore")]
    public partial class CategoryStore : IEquatable<CategoryStore>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CategoryStore" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CategoryStore() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CategoryStore" /> class.
        /// </summary>
        /// <param name="name">name (required).</param>
        /// <param name="notes">notes.</param>
        /// <param name="color">The color of the category in HEX format. Firefly III does not use this field, but your app might..</param>
        public CategoryStore(string name = default(string), string? notes = default(string), string? color = default(string))
        {
            // to ensure "name" is required (not null)
            if (name == null)
            {
                throw new ArgumentNullException("name is a required property for CategoryStore and cannot be null");
            }
            Name = name;
            Notes = notes;
            Color = color;
        }

        /// <summary>
        /// Gets or Sets Name
        /// </summary>
        /// <example>Lunch</example>
        [DataMember(Name = "name", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or Sets Notes
        /// </summary>
        /// <example>Some example notes</example>
        [DataMember(Name = "notes", EmitDefaultValue = false)]
        [JsonPropertyName("notes")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Notes { get; set; }

        /// <summary>
        /// The color of the category in HEX format. Firefly III does not use this field, but your app might.
        /// </summary>
        /// <value>The color of the category in HEX format. Firefly III does not use this field, but your app might.</value>
        /// <example>FF0000</example>
        [DataMember(Name = "color", EmitDefaultValue = false)]
        [JsonPropertyName("color")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Color { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CategoryStore {\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Notes: ").Append(Notes).Append("\n");
            sb.Append("  Color: ").Append(Color).Append("\n");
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
            return Equals(input as CategoryStore);
        }

        /// <summary>
        /// Returns true if CategoryStore instances are equal
        /// </summary>
        /// <param name="input">Instance of CategoryStore to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CategoryStore input)
        {
            if (input == null)
            {
                return false;
            }
            return
                (
                    Name == input.Name ||
					Name.Equals(input.Name)
                ) &&
                (
                    Notes == input.Notes ||
                    (Notes != null &&
                    Notes.Equals(input.Notes))
                ) &&
                (
                    Color == input.Color ||
                    (Color != null &&
                    Color.Equals(input.Color))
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
				hashCode = (hashCode * 59) + (Name?.GetHashCode() ?? 0);
                if (Notes != null)
                {
                    hashCode = (hashCode * 59) + (Notes?.GetHashCode() ?? 0);
                }
                if (Color != null)
                {
                    hashCode = (hashCode * 59) + (Color?.GetHashCode() ?? 0);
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
