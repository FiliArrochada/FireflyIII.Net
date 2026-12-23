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
    /// CurrencyUpdate
    /// </summary>
    [DataContract(Name = "CurrencyUpdate")]
    public partial class CurrencyUpdate : IEquatable<CurrencyUpdate>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CurrencyUpdate" /> class.
        /// </summary>
        /// <param name="enabled">If the currency is enabled.</param>
        /// <param name="varDefault">If the currency must be the default for the user. You can only submit TRUE..</param>
        /// <param name="code">The currency code.</param>
        /// <param name="name">The currency name.</param>
        /// <param name="symbol">The currency symbol.</param>
        /// <param name="decimalPlaces">How many decimals to use when displaying this currency. Between 0 and 16..</param>
        public CurrencyUpdate(bool? enabled = default(bool?), bool? varDefault = default(bool?), string? code = default(string), string? name = default(string), string? symbol = default(string), int? decimalPlaces = default(int?))
        {
            Enabled = enabled;
            VarDefault = varDefault;
            Code = code;
            Name = name;
            Symbol = symbol;
            DecimalPlaces = decimalPlaces;
        }

        /// <summary>
        /// If the currency is enabled
        /// </summary>
        /// <value>If the currency is enabled</value>
        /// <example>true</example>
        [DataMember(Name = "enabled", EmitDefaultValue = false)]
        [JsonPropertyName("enabled")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public bool? Enabled { get; set; }

        /// <summary>
        /// If the currency must be the default for the user. You can only submit TRUE.
        /// Sent as <c>default</c>, the name the spec replaced with <c>primary</c> in Firefly III 6.3.0: use <see cref="Primary"/>.
        /// </summary>
        /// <value>If the currency must be the default for the user. You can only submit TRUE.</value>
        /// <example>true</example>
        [DataMember(Name = "default", EmitDefaultValue = false)]
        [JsonPropertyName("default")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public bool? VarDefault { get; set; }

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
        /// The currency code
        /// </summary>
        /// <value>The currency code</value>
        /// <example>AMS</example>
        [DataMember(Name = "code", EmitDefaultValue = false)]
        [JsonPropertyName("code")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Code { get; set; }

        /// <summary>
        /// The currency name
        /// </summary>
        /// <value>The currency name</value>
        /// <example>Ankh-Morpork dollar</example>
        [DataMember(Name = "name", EmitDefaultValue = false)]
        [JsonPropertyName("name")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Name { get; set; }

        /// <summary>
        /// The currency symbol
        /// </summary>
        /// <value>The currency symbol</value>
        /// <example>AM$</example>
        [DataMember(Name = "symbol", EmitDefaultValue = false)]
        [JsonPropertyName("symbol")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Symbol { get; set; }

        /// <summary>
        /// How many decimals to use when displaying this currency. Between 0 and 16.
        /// </summary>
        /// <value>How many decimals to use when displaying this currency. Between 0 and 16.</value>
        /// <example>2</example>
        [DataMember(Name = "decimal_places", EmitDefaultValue = false)]
        [JsonPropertyName("decimal_places")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public int? DecimalPlaces { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CurrencyUpdate {\n");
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
            return Equals(input as CurrencyUpdate);
        }

        /// <summary>
        /// Returns true if CurrencyUpdate instances are equal
        /// </summary>
        /// <param name="input">Instance of CurrencyUpdate to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CurrencyUpdate input)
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
                hashCode = (hashCode * 59) + (Enabled?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + (VarDefault?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + (Primary?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Code?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Name?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Symbol?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + (DecimalPlaces?.GetHashCode() ?? 0);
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
