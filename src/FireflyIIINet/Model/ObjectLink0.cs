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
    /// ObjectLink0
    /// </summary>
    [DataContract(Name = "ObjectLink_0")]
    public partial class ObjectLink0 : IEquatable<ObjectLink0>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ObjectLink0" /> class.
        /// </summary>
        /// <param name="rel">rel.</param>
        /// <param name="uri">uri.</param>
        public ObjectLink0(string? rel = default(string), string? uri = default(string))
        {
            Rel = rel;
            Uri = uri;
        }

        /// <summary>
        /// Gets or Sets Rel
        /// </summary>
        /// <example>self</example>
        [DataMember(Name = "rel", EmitDefaultValue = true)]
        [JsonPropertyName("rel")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Rel { get; set; }

        /// <summary>
        /// Gets or Sets Uri
        /// </summary>
        /// <example>/OBJECTS/1</example>
        [DataMember(Name = "uri", EmitDefaultValue = true)]
        [JsonPropertyName("uri")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Uri { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ObjectLink0 {\n");
            sb.Append("  Rel: ").Append(Rel).Append("\n");
            sb.Append("  Uri: ").Append(Uri).Append("\n");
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
            return Equals(input as ObjectLink0);
        }

        /// <summary>
        /// Returns true if ObjectLink0 instances are equal
        /// </summary>
        /// <param name="input">Instance of ObjectLink0 to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(ObjectLink0 input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    Rel == input.Rel ||
					Rel.Equals(input.Rel)
                ) && 
                (
                    Uri == input.Uri ||
					Uri.Equals(input.Uri)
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
				hashCode = (hashCode * 59) + (Rel?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Uri?.GetHashCode() ?? 0);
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
