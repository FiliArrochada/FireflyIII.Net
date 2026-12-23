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
    /// CurrencyStore
    /// </summary>
    [DataContract(Name = "CurrencyStore")]
    public partial class CurrencyStore : IEquatable<CurrencyStore>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CurrencyStore" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CurrencyStore() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CurrencyStore" /> class.
        /// </summary>
        /// <param name="enabled">Defaults to true (default to true).</param>
        /// <param name="varDefault">Make this currency the default currency..</param>
        /// <param name="code">code (required).</param>
        /// <param name="name">name (required).</param>
        /// <param name="symbol">symbol (required).</param>
        /// <param name="decimalPlaces">Supports 0-16 decimals..</param>
        public CurrencyStore(bool enabled = true, bool varDefault = default(bool), string code = default(string), string name = default(string), string symbol = default(string), int decimalPlaces = default(int))
        {
            // to ensure "code" is required (not null)
            if (code == null)
            {
                throw new ArgumentNullException("code is a required property for CurrencyStore and cannot be null");
            }
            Code = code;
            // to ensure "name" is required (not null)
            if (name == null)
            {
                throw new ArgumentNullException("name is a required property for CurrencyStore and cannot be null");
            }
            Name = name;
            // to ensure "symbol" is required (not null)
            if (symbol == null)
            {
                throw new ArgumentNullException("symbol is a required property for CurrencyStore and cannot be null");
            }
            Symbol = symbol;
            Enabled = enabled;
            VarDefault = varDefault;
            DecimalPlaces = decimalPlaces;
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
        /// Make this currency the default currency.
        /// Sent as <c>default</c>, the name the spec replaced with <c>primary</c> in Firefly III 6.3.0: use <see cref="Primary"/>.
        /// </summary>
        /// <value>Make this currency the default currency.</value>
        /// <example>false</example>
        [DataMember(Name = "default", EmitDefaultValue = true)]
        [JsonPropertyName("default")]
        public bool VarDefault { get; set; }

        /// <summary>
        /// Make this currency the primary currency (the spec's <c>primary</c>, which replaced
        /// <c>default</c>, still sent by <see cref="VarDefault"/>, in Firefly III 6.3.0).
        /// Left out of the request while null.
        /// </summary>
        /// <example>true</example>
        [DataMember(Name = "primary", EmitDefaultValue = false)]
        [JsonPropertyName("primary")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? Primary { get; set; }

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
            sb.Append("class CurrencyStore {\n");
            sb.Append("  Enabled: ").Append(Enabled).Append("\n");
            sb.Append("  VarDefault: ").Append(VarDefault).Append("\n");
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
            return Equals(input as CurrencyStore);
        }

        /// <summary>
        /// Returns true if CurrencyStore instances are equal
        /// </summary>
        /// <param name="input">Instance of CurrencyStore to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CurrencyStore input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    Enabled == input.Enabled ||
                    Enabled.Equals(input.Enabled)
                ) && 
                (
                    VarDefault == input.VarDefault ||
                    VarDefault.Equals(input.VarDefault)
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
                hashCode = (hashCode * 59) + Enabled.GetHashCode();
                hashCode = (hashCode * 59) + VarDefault.GetHashCode();
                hashCode = (hashCode * 59) + (Primary?.GetHashCode() ?? 0);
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
