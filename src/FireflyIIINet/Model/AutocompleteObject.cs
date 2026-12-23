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
    /// AutocompleteObject
    /// </summary>
    [DataContract(Name = "AutocompleteObject")]
    public partial class AutocompleteObject : IEquatable<AutocompleteObject>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AutocompleteObject" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AutocompleteObject() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AutocompleteObject" /> class.
        /// </summary>
        /// <param name="meta">Array with optional meta-information. Fields will be different for each autocomplete entry. (required).</param>
        public AutocompleteObject(AutocompleteObjectMeta meta = default(AutocompleteObjectMeta))
        {
            // to ensure "meta" is required (not null)
            if (meta == null)
            {
                throw new ArgumentNullException("meta is a required property for AutocompleteObject and cannot be null");
            }
            Meta = meta;
        }

        /// <summary>
        /// The ID of the object as a string.
        /// </summary>
        /// <value>The ID of the object as a string.</value>
        /// <example>2</example>
        [DataMember(Name = "id", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("id")]
        [JsonInclude]
        public string Id { get; private set; }

        /// <summary>
        /// Returns false as Id should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeId()
        {
            return false;
        }
        /// <summary>
        /// The autocomplete value that your dropdown can use. This could be an account or category name.
        /// </summary>
        /// <value>The autocomplete value that your dropdown can use. This could be an account or category name.</value>
        /// <example>Some object</example>
        [DataMember(Name = "title", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("title")]
        [JsonInclude]
        public string Title { get; private set; }

        /// <summary>
        /// Returns false as Title should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeTitle()
        {
            return false;
        }
        /// <summary>
        /// Optional. The ID of the object as a string. This is only used in the tags autocomplete endpoint because the JS library I use doesn&#39;t support &quot;id&quot; as the value field.
        /// </summary>
        /// <value>Optional. The ID of the object as a string. This is only used in the tags autocomplete endpoint because the JS library I use doesn&#39;t support &quot;id&quot; as the value field.</value>
        /// <example>2</example>
        [DataMember(Name = "value", EmitDefaultValue = false)]
        [JsonPropertyName("value")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [JsonInclude]
        public string Value { get; private set; }

        /// <summary>
        /// Returns false as Value should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeValue()
        {
            return false;
        }
        /// <summary>
        /// The autocomplete value that your dropdown can use. This is only used in the tags autocomplete endpoint because the JS library I use doesn&#39;t support &quot;title&quot; as the value field.
        /// </summary>
        /// <value>The autocomplete value that your dropdown can use. This is only used in the tags autocomplete endpoint because the JS library I use doesn&#39;t support &quot;title&quot; as the value field.</value>
        /// <example>Some object</example>
        [DataMember(Name = "label", EmitDefaultValue = true)]
        [JsonPropertyName("label")]
        [JsonInclude]
        public string Label { get; private set; }

        /// <summary>
        /// Returns false as Label should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeLabel()
        {
            return false;
        }
        /// <summary>
        /// Array with optional meta-information. Fields will be different for each autocomplete entry.
        /// </summary>
        /// <value>Array with optional meta-information. Fields will be different for each autocomplete entry.</value>
        [DataMember(Name = "meta", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("meta")]
        public AutocompleteObjectMeta Meta { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class AutocompleteObject {\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  Title: ").Append(Title).Append("\n");
            sb.Append("  Value: ").Append(Value).Append("\n");
            sb.Append("  Label: ").Append(Label).Append("\n");
            sb.Append("  Meta: ").Append(Meta).Append("\n");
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
            return Equals(input as AutocompleteObject);
        }

        /// <summary>
        /// Returns true if AutocompleteObject instances are equal
        /// </summary>
        /// <param name="input">Instance of AutocompleteObject to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AutocompleteObject input)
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
                    Title == input.Title ||
					Title.Equals(input.Title)
                ) &&
                (
                    Value == input.Value ||
                    (Value != null &&
                    Value.Equals(input.Value))
                ) &&
                (
                    Label == input.Label ||
					Label.Equals(input.Label)
                ) &&
                (
                    Meta == input.Meta ||
					Meta.Equals(input.Meta)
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
				hashCode = (hashCode * 59) + (Title?.GetHashCode() ?? 0);
                if (Value != null)
                {
                    hashCode = (hashCode * 59) + (Value?.GetHashCode() ?? 0);
                }
				hashCode = (hashCode * 59) + (Label?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Meta?.GetHashCode() ?? 0);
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
