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
    /// CurrencyExchangeRateUpdateNoDate
    /// </summary>
    [DataContract(Name = "CurrencyExchangeRateUpdateNoDate")]
    public partial class CurrencyExchangeRateUpdateNoDate : IEquatable<CurrencyExchangeRateUpdateNoDate>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CurrencyExchangeRateUpdateNoDate" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CurrencyExchangeRateUpdateNoDate() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CurrencyExchangeRateUpdateNoDate" /> class.
        /// </summary>
        /// <param name="rate">The exchange rate from the base currency to the destination currency. (required).</param>
        public CurrencyExchangeRateUpdateNoDate(string rate = default(string))
        {
            // to ensure "rate" is required (not null)
            if (rate == null)
            {
                throw new ArgumentNullException("rate is a required property for CurrencyExchangeRateUpdateNoDate and cannot be null");
            }
            Rate = rate;
        }

        /// <summary>
        /// The exchange rate from the base currency to the destination currency.
        /// </summary>
        /// <value>The exchange rate from the base currency to the destination currency.</value>
        /// <example>2.3456</example>
        [DataMember(Name = "rate", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("rate")]
        public string Rate { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CurrencyExchangeRateUpdateNoDate {\n");
            sb.Append("  Rate: ").Append(Rate).Append("\n");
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
            return Equals(input as CurrencyExchangeRateUpdateNoDate);
        }

        /// <summary>
        /// Returns true if CurrencyExchangeRateUpdateNoDate instances are equal
        /// </summary>
        /// <param name="input">Instance of CurrencyExchangeRateUpdateNoDate to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CurrencyExchangeRateUpdateNoDate input)
        {
            if (input == null)
            {
                return false;
            }
            return
                (
                    Rate == input.Rate ||
					Rate.Equals(input.Rate)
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
				hashCode = (hashCode * 59) + (Rate?.GetHashCode() ?? 0);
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
