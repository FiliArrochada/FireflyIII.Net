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
    /// InsightTotalEntry
    /// </summary>
    [DataContract(Name = "InsightTotalEntry")]
    public partial class InsightTotalEntry : IEquatable<InsightTotalEntry>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InsightTotalEntry" /> class.
        /// </summary>
        /// <param name="difference">The amount spent between start date and end date, defined as a string, for this expense account and all asset accounts..</param>
        /// <param name="differenceFloat">The amount spent between start date and end date, defined as a string, for this expense account and all asset accounts. This number is a float (double) and may have rounding errors..</param>
        /// <param name="currencyId">The currency ID of the expenses listed for this expense account..</param>
        /// <param name="currencyCode">The currency code of the expenses listed for this expense account..</param>
        public InsightTotalEntry(string? difference = default(string), double differenceFloat = default(double), string? currencyId = default(string), string? currencyCode = default(string))
        {
            Difference = difference;
            DifferenceFloat = differenceFloat;
            CurrencyId = currencyId;
            CurrencyCode = currencyCode;
        }

        /// <summary>
        /// The amount spent between start date and end date, defined as a string, for this expense account and all asset accounts.
        /// </summary>
        /// <value>The amount spent between start date and end date, defined as a string, for this expense account and all asset accounts.</value>
        /// <example>123.45</example>
        [DataMember(Name = "difference", EmitDefaultValue = true)]
        [JsonPropertyName("difference")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Difference { get; set; }

        /// <summary>
        /// The amount spent between start date and end date, defined as a string, for this expense account and all asset accounts. This number is a float (double) and may have rounding errors.
        /// </summary>
        /// <value>The amount spent between start date and end date, defined as a string, for this expense account and all asset accounts. This number is a float (double) and may have rounding errors.</value>
        /// <example>123.45</example>
        [DataMember(Name = "difference_float", EmitDefaultValue = true)]
        [JsonPropertyName("difference_float")]
        public double DifferenceFloat { get; set; }

        /// <summary>
        /// The currency ID of the expenses listed for this expense account.
        /// </summary>
        /// <value>The currency ID of the expenses listed for this expense account.</value>
        /// <example>5</example>
        [DataMember(Name = "currency_id", EmitDefaultValue = true)]
        [JsonPropertyName("currency_id")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string CurrencyId { get; set; }

        /// <summary>
        /// The currency code of the expenses listed for this expense account.
        /// </summary>
        /// <value>The currency code of the expenses listed for this expense account.</value>
        /// <example>EUR</example>
        [DataMember(Name = "currency_code", EmitDefaultValue = true)]
        [JsonPropertyName("currency_code")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string CurrencyCode { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class InsightTotalEntry {\n");
            sb.Append("  Difference: ").Append(Difference).Append("\n");
            sb.Append("  DifferenceFloat: ").Append(DifferenceFloat).Append("\n");
            sb.Append("  CurrencyId: ").Append(CurrencyId).Append("\n");
            sb.Append("  CurrencyCode: ").Append(CurrencyCode).Append("\n");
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
            return Equals(input as InsightTotalEntry);
        }

        /// <summary>
        /// Returns true if InsightTotalEntry instances are equal
        /// </summary>
        /// <param name="input">Instance of InsightTotalEntry to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(InsightTotalEntry input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    Difference == input.Difference ||
					Difference.Equals(input.Difference)
                ) && 
                (
                    DifferenceFloat == input.DifferenceFloat ||
                    DifferenceFloat.Equals(input.DifferenceFloat)
                ) && 
                (
                    CurrencyId == input.CurrencyId ||
					CurrencyId.Equals(input.CurrencyId)
                ) && 
                (
                    CurrencyCode == input.CurrencyCode ||
					CurrencyCode.Equals(input.CurrencyCode)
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
				hashCode = (hashCode * 59) + (Difference?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + DifferenceFloat.GetHashCode();
				hashCode = (hashCode * 59) + (CurrencyId?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (CurrencyCode?.GetHashCode() ?? 0);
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
