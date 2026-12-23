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
    /// ObjectLink
    /// </summary>
    [DataContract(Name = "ObjectLink")]
    public partial class ObjectLink : IEquatable<ObjectLink>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ObjectLink" /> class.
        /// </summary>
        /// <param name="var0">var0.</param>
        /// <param name="self">self.</param>
        public ObjectLink(ObjectLink0? var0 = default(ObjectLink0), string? self = default(string))
        {
            Var0 = var0;
            Self = self;
        }

        /// <summary>
        /// Gets or Sets Var0
        /// </summary>
        [DataMember(Name = "0", EmitDefaultValue = true)]
        [JsonPropertyName("0")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public ObjectLink0 Var0 { get; set; }

        /// <summary>
        /// Gets or Sets Self
        /// </summary>
        /// <example>https://demo.firefly-iii.org/api/v1/OBJECTS/1</example>
        [DataMember(Name = "self", EmitDefaultValue = true)]
        [JsonPropertyName("self")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Self { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ObjectLink {\n");
            sb.Append("  Var0: ").Append(Var0).Append("\n");
            sb.Append("  Self: ").Append(Self).Append("\n");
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
            return Equals(input as ObjectLink);
        }

        /// <summary>
        /// Returns true if ObjectLink instances are equal
        /// </summary>
        /// <param name="input">Instance of ObjectLink to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(ObjectLink input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    Var0 == input.Var0 ||
					Var0.Equals(input.Var0)
                ) && 
                (
                    Self == input.Self ||
					Self.Equals(input.Self)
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
				hashCode = (hashCode * 59) + (Var0?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Self?.GetHashCode() ?? 0);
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
