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
    /// CurrencyExchangeRateRead
    /// </summary>
    [DataContract(Name = "CurrencyExchangeRateRead")]
    public partial class CurrencyExchangeRateRead : IEquatable<CurrencyExchangeRateRead>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CurrencyExchangeRateRead" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CurrencyExchangeRateRead() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CurrencyExchangeRateRead" /> class.
        /// </summary>
        /// <param name="attributes">attributes.</param>
        /// <param name="links">links.</param>
        public CurrencyExchangeRateRead(CurrencyExchangeProperties? attributes = default(CurrencyExchangeProperties), ObjectLink? links = default(ObjectLink))
        {
            Attributes = attributes;
            Links = links;
        }

        /// <summary>
        /// Immutable value
        /// </summary>
        /// <value>Immutable value</value>
        /// <example>currency_exchange_rates</example>
        [DataMember(Name = "type", EmitDefaultValue = true)]
        [JsonPropertyName("type")]
        [JsonInclude]
        public string Type { get; private set; }

        /// <summary>
        /// Returns false as Type should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeType()
        {
            return false;
        }
        /// <summary>
        /// Gets or Sets Id
        /// </summary>
        /// <example>2</example>
        [DataMember(Name = "id", EmitDefaultValue = true)]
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
        /// Gets or Sets Attributes
        /// </summary>
        [DataMember(Name = "attributes", EmitDefaultValue = true)]
        [JsonPropertyName("attributes")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public CurrencyExchangeProperties Attributes { get; set; }

        /// <summary>
        /// Gets or Sets Links
        /// </summary>
        [DataMember(Name = "links", EmitDefaultValue = true)]
        [JsonPropertyName("links")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public ObjectLink Links { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CurrencyExchangeRateRead {\n");
            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  Attributes: ").Append(Attributes).Append("\n");
            sb.Append("  Links: ").Append(Links).Append("\n");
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
            return Equals(input as CurrencyExchangeRateRead);
        }

        /// <summary>
        /// Returns true if CurrencyExchangeRateRead instances are equal
        /// </summary>
        /// <param name="input">Instance of CurrencyExchangeRateRead to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CurrencyExchangeRateRead input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    Type == input.Type ||
					Type.Equals(input.Type)
                ) && 
                (
                    Id == input.Id ||
					Id.Equals(input.Id)
                ) && 
                (
                    Attributes == input.Attributes ||
                    (Attributes != null &&
                    Attributes.Equals(input.Attributes))
                ) &&
                (
                    Links == input.Links ||
                    (Links != null &&
                    Links.Equals(input.Links))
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
				hashCode = (hashCode * 59) + (Type?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Id?.GetHashCode() ?? 0);
                if (Attributes != null)
                {
                    hashCode = (hashCode * 59) + (Attributes?.GetHashCode() ?? 0);
                }
                if (Links != null)
                {
                    hashCode = (hashCode * 59) + (Links?.GetHashCode() ?? 0);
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
