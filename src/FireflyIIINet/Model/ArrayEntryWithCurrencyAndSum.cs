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
    /// ArrayEntryWithCurrencyAndSum
    /// </summary>
    [DataContract(Name = "ArrayEntryWithCurrencyAndSum")]
    public partial class ArrayEntryWithCurrencyAndSum : IEquatable<ArrayEntryWithCurrencyAndSum>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ArrayEntryWithCurrencyAndSum" /> class.
        /// </summary>
        /// <param name="currencyId">currencyId.</param>
        /// <param name="currencyCode">currencyCode.</param>
        /// <param name="currencySymbol">currencySymbol.</param>
        /// <param name="currencyDecimalPlaces">Number of decimals supported by the currency.</param>
        /// <param name="sum">The amount earned, spent or transferred..</param>
        public ArrayEntryWithCurrencyAndSum(string? currencyId = default(string), string? currencyCode = default(string), string? currencySymbol = default(string), int currencyDecimalPlaces = default(int), string? sum = default(string))
        {
            CurrencyId = currencyId;
            CurrencyCode = currencyCode;
            CurrencySymbol = currencySymbol;
            CurrencyDecimalPlaces = currencyDecimalPlaces;
            Sum = sum;
        }

        /// <summary>
        /// Gets or Sets CurrencyId
        /// </summary>
        /// <example>5</example>
        [DataMember(Name = "currency_id", EmitDefaultValue = true)]
        [JsonPropertyName("currency_id")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string CurrencyId { get; set; }

        /// <summary>
        /// Gets or Sets CurrencyCode
        /// </summary>
        /// <example>USD</example>
        [DataMember(Name = "currency_code", EmitDefaultValue = true)]
        [JsonPropertyName("currency_code")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string CurrencyCode { get; set; }

        /// <summary>
        /// Gets or Sets CurrencySymbol
        /// </summary>
        /// <example>$</example>
        [DataMember(Name = "currency_symbol", EmitDefaultValue = true)]
        [JsonPropertyName("currency_symbol")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string CurrencySymbol { get; set; }

        /// <summary>
        /// Number of decimals supported by the currency
        /// </summary>
        /// <value>Number of decimals supported by the currency</value>
        /// <example>2</example>
        [DataMember(Name = "currency_decimal_places", EmitDefaultValue = true)]
        [JsonPropertyName("currency_decimal_places")]
        public int CurrencyDecimalPlaces { get; set; }

        /// <summary>
        /// The amount earned, spent or transferred.
        /// </summary>
        /// <value>The amount earned, spent or transferred.</value>
        /// <example>123.45</example>
        [DataMember(Name = "sum", EmitDefaultValue = true)]
        [JsonPropertyName("sum")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Sum { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ArrayEntryWithCurrencyAndSum {\n");
            sb.Append("  CurrencyId: ").Append(CurrencyId).Append("\n");
            sb.Append("  CurrencyCode: ").Append(CurrencyCode).Append("\n");
            sb.Append("  CurrencySymbol: ").Append(CurrencySymbol).Append("\n");
            sb.Append("  CurrencyDecimalPlaces: ").Append(CurrencyDecimalPlaces).Append("\n");
            sb.Append("  Sum: ").Append(Sum).Append("\n");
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
            return Equals(input as ArrayEntryWithCurrencyAndSum);
        }

        /// <summary>
        /// Returns true if ArrayEntryWithCurrencyAndSum instances are equal
        /// </summary>
        /// <param name="input">Instance of ArrayEntryWithCurrencyAndSum to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(ArrayEntryWithCurrencyAndSum input)
        {
            if (input == null)
            {
                return false;
            }
            return
                (
                    CurrencyId == input.CurrencyId ||
					CurrencyId.Equals(input.CurrencyId)
                ) &&
                (
                    CurrencyCode == input.CurrencyCode ||
					CurrencyCode.Equals(input.CurrencyCode)
                ) &&
                (
                    CurrencySymbol == input.CurrencySymbol ||
					CurrencySymbol.Equals(input.CurrencySymbol)
                ) &&
                (
                    CurrencyDecimalPlaces == input.CurrencyDecimalPlaces ||
                    CurrencyDecimalPlaces.Equals(input.CurrencyDecimalPlaces)
                ) &&
                (
                    Sum == input.Sum ||
					Sum.Equals(input.Sum)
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
				hashCode = (hashCode * 59) + (CurrencyId?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (CurrencyCode?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (CurrencySymbol?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + CurrencyDecimalPlaces.GetHashCode();
				hashCode = (hashCode * 59) + (Sum?.GetHashCode() ?? 0);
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
