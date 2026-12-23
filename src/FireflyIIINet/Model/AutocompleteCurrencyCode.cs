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
    /// AutocompleteCurrencyCode
    /// </summary>
    [DataContract(Name = "AutocompleteCurrencyCode")]
    public partial class AutocompleteCurrencyCode : IEquatable<AutocompleteCurrencyCode>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AutocompleteCurrencyCode" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AutocompleteCurrencyCode() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AutocompleteCurrencyCode" /> class.
        /// </summary>
        /// <param name="id">id (required).</param>
        /// <param name="name">CurrencyProperties name with the code between brackets. (required).</param>
        /// <param name="code">CurrencyProperties code. (required).</param>
        /// <param name="symbol">symbol (required).</param>
        /// <param name="decimalPlaces">decimalPlaces (required).</param>
        public AutocompleteCurrencyCode(string id = default(string), string name = default(string), string code = default(string), string symbol = default(string), int decimalPlaces = default(int))
        {
            // to ensure "id" is required (not null)
            if (id == null)
            {
                throw new ArgumentNullException("id is a required property for AutocompleteCurrencyCode and cannot be null");
            }
            Id = id;
            // to ensure "name" is required (not null)
            if (name == null)
            {
                throw new ArgumentNullException("name is a required property for AutocompleteCurrencyCode and cannot be null");
            }
            Name = name;
            // to ensure "code" is required (not null)
            if (code == null)
            {
                throw new ArgumentNullException("code is a required property for AutocompleteCurrencyCode and cannot be null");
            }
            Code = code;
            // to ensure "symbol" is required (not null)
            if (symbol == null)
            {
                throw new ArgumentNullException("symbol is a required property for AutocompleteCurrencyCode and cannot be null");
            }
            Symbol = symbol;
            DecimalPlaces = decimalPlaces;
        }

        /// <summary>
        /// Gets or Sets Id
        /// </summary>
        /// <example>2</example>
        [DataMember(Name = "id", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// CurrencyProperties name with the code between brackets.
        /// </summary>
        /// <value>CurrencyProperties name with the code between brackets.</value>
        /// <example>CurrencyProperties name (XCN)</example>
        [DataMember(Name = "name", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("name")]
        public string Name { get; set; }

        /// <summary>
        /// CurrencyProperties code.
        /// </summary>
        /// <value>CurrencyProperties code.</value>
        /// <example>EUR</example>
        [DataMember(Name = "code", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("code")]
        public string Code { get; set; }

        /// <summary>
        /// Gets or Sets Symbol
        /// </summary>
        /// <example>$</example>
        [DataMember(Name = "symbol", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("symbol")]
        public string Symbol { get; set; }

        /// <summary>
        /// Gets or Sets DecimalPlaces
        /// </summary>
        /// <example>2</example>
        [DataMember(Name = "decimal_places", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("decimal_places")]
        public int DecimalPlaces { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class AutocompleteCurrencyCode {\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Code: ").Append(Code).Append("\n");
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
            return Equals(input as AutocompleteCurrencyCode);
        }

        /// <summary>
        /// Returns true if AutocompleteCurrencyCode instances are equal
        /// </summary>
        /// <param name="input">Instance of AutocompleteCurrencyCode to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AutocompleteCurrencyCode input)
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
                    Code == input.Code ||
					Code.Equals(input.Code)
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
				hashCode = (hashCode * 59) + (Id?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Name?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Code?.GetHashCode() ?? 0);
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
