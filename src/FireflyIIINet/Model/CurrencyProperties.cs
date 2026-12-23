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
    /// CurrencyProperties
    /// </summary>
    [DataContract(Name = "CurrencyProperties")]
    public partial class CurrencyProperties : IEquatable<CurrencyProperties>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CurrencyProperties" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CurrencyProperties() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CurrencyProperties" /> class.
        /// </summary>
        /// <param name="enabled">Defaults to true (default to true).</param>
        /// <param name="primary">Is the primary currency?.</param>
        /// <param name="code">code (required).</param>
        /// <param name="name">name (required).</param>
        /// <param name="symbol">symbol (required).</param>
        /// <param name="decimalPlaces">Supports 0-16 decimals..</param>
        public CurrencyProperties(bool enabled = true, bool primary = default(bool), string code = default(string), string name = default(string), string symbol = default(string), int decimalPlaces = default(int))
        {
            // to ensure "code" is required (not null)
            if (code == null)
            {
                throw new ArgumentNullException("code is a required property for CurrencyProperties and cannot be null");
            }
            Code = code;
            // to ensure "name" is required (not null)
            if (name == null)
            {
                throw new ArgumentNullException("name is a required property for CurrencyProperties and cannot be null");
            }
            Name = name;
            // to ensure "symbol" is required (not null)
            if (symbol == null)
            {
                throw new ArgumentNullException("symbol is a required property for CurrencyProperties and cannot be null");
            }
            Symbol = symbol;
            Enabled = enabled;
            Primary = primary;
            DecimalPlaces = decimalPlaces;
        }

        /// <summary>
        /// Gets or Sets CreatedAt
        /// </summary>
        /// <example>2018-09-17T12:46:47+01:00</example>
        [DataMember(Name = "created_at", EmitDefaultValue = true)]
        [JsonPropertyName("created_at")]
        [JsonInclude]
        public DateTime CreatedAt { get; private set; }

        /// <summary>
        /// Returns false as CreatedAt should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeCreatedAt()
        {
            return false;
        }
        /// <summary>
        /// Gets or Sets UpdatedAt
        /// </summary>
        /// <example>2018-09-17T12:46:47+01:00</example>
        [DataMember(Name = "updated_at", EmitDefaultValue = true)]
        [JsonPropertyName("updated_at")]
        [JsonInclude]
        public DateTime UpdatedAt { get; private set; }

        /// <summary>
        /// Returns false as UpdatedAt should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeUpdatedAt()
        {
            return false;
        }
        /// <summary>
        /// Defaults to true
        /// </summary>
        /// <value>Defaults to true</value>
        /// <example>true</example>
        [DataMember(Name = "enabled", EmitDefaultValue = true)]
        [JsonPropertyName("enabled")]
        public bool Enabled { get; set; }

        /// <summary>
        /// Is the primary currency?
        /// </summary>
        /// <value>Is the primary currency?</value>
        /// <example>false</example>
        [DataMember(Name = "primary", EmitDefaultValue = true)]
        [JsonPropertyName("primary")]
        public bool Primary { get; set; }

        /// <summary>
        /// Gets or Sets Code
        /// </summary>
        /// <example>AMS</example>
        [DataMember(Name = "code", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("code")]
        public string Code { get; set; }

        /// <summary>
        /// Gets or Sets Name
        /// </summary>
        /// <example>Ankh-Morpork dollar</example>
        [DataMember(Name = "name", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or Sets Symbol
        /// </summary>
        /// <example>AM$</example>
        [DataMember(Name = "symbol", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("symbol")]
        public string Symbol { get; set; }

        /// <summary>
        /// Supports 0-16 decimals.
        /// </summary>
        /// <value>Supports 0-16 decimals.</value>
        /// <example>2</example>
        [DataMember(Name = "decimal_places", EmitDefaultValue = true)]
        [JsonPropertyName("decimal_places")]
        public int DecimalPlaces { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CurrencyProperties {\n");
            sb.Append("  CreatedAt: ").Append(CreatedAt).Append("\n");
            sb.Append("  UpdatedAt: ").Append(UpdatedAt).Append("\n");
            sb.Append("  Enabled: ").Append(Enabled).Append("\n");
            sb.Append("  Primary: ").Append(Primary).Append("\n");
            sb.Append("  Code: ").Append(Code).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Symbol: ").Append(Symbol).Append("\n");
            sb.Append("  DecimalPlaces: ").Append(DecimalPlaces).Append("\n");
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
            return Equals(input as CurrencyProperties);
        }

        /// <summary>
        /// Returns true if CurrencyProperties instances are equal
        /// </summary>
        /// <param name="input">Instance of CurrencyProperties to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CurrencyProperties input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    CreatedAt == input.CreatedAt ||
					CreatedAt.Equals(input.CreatedAt)
                ) && 
                (
                    UpdatedAt == input.UpdatedAt ||
					UpdatedAt.Equals(input.UpdatedAt)
                ) && 
                (
                    Enabled == input.Enabled ||
                    Enabled.Equals(input.Enabled)
                ) && 
                (
                    Primary == input.Primary ||
                    Primary.Equals(input.Primary)
                ) &&
                (
                    Code == input.Code ||
					Code.Equals(input.Code)
                ) && 
                (
                    Name == input.Name ||
					Name.Equals(input.Name)
                ) && 
                (
                    Symbol == input.Symbol ||
					Symbol.Equals(input.Symbol)
                ) && 
                (
                    DecimalPlaces == input.DecimalPlaces ||
                    DecimalPlaces.Equals(input.DecimalPlaces)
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
				hashCode = (hashCode * 59) + CreatedAt.GetHashCode();
				hashCode = (hashCode * 59) + UpdatedAt.GetHashCode();
                hashCode = (hashCode * 59) + Enabled.GetHashCode();
                hashCode = (hashCode * 59) + Primary.GetHashCode();
				hashCode = (hashCode * 59) + (Code?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Name?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Symbol?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + DecimalPlaces.GetHashCode();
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
