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
    /// CurrencyExchangeRateStoreByDate
    /// </summary>
    [DataContract(Name = "CurrencyExchangeRateStoreByDate")]
    public partial class CurrencyExchangeRateStoreByDate : IEquatable<CurrencyExchangeRateStoreByDate>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CurrencyExchangeRateStoreByDate" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CurrencyExchangeRateStoreByDate() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CurrencyExchangeRateStoreByDate" /> class.
        /// </summary>
        /// <param name="from">The &#39;from&#39;-currency (required).</param>
        /// <param name="rates">The actual entries for this data set. They &#39;key&#39; value is &#39;to&#39; currency. The value is the exchange rate. (required).</param>
        public CurrencyExchangeRateStoreByDate(string from = default(string), Dictionary<string, string> rates = default(Dictionary<string, string>))
        {
            // to ensure "from" is required (not null)
            if (from == null)
            {
                throw new ArgumentNullException("from is a required property for CurrencyExchangeRateStoreByDate and cannot be null");
            }
            From = from;
            // to ensure "rates" is required (not null)
            if (rates == null)
            {
                throw new ArgumentNullException("rates is a required property for CurrencyExchangeRateStoreByDate and cannot be null");
            }
            Rates = rates;
        }

        /// <summary>
        /// The &#39;from&#39;-currency
        /// </summary>
        /// <value>The &#39;from&#39;-currency</value>
        /// <example>EUR</example>
        [DataMember(Name = "from", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("from")]
        public string From { get; set; }

        /// <summary>
        /// The actual entries for this data set. They &#39;key&#39; value is &#39;to&#39; currency. The value is the exchange rate.
        /// </summary>
        /// <value>The actual entries for this data set. They &#39;key&#39; value is &#39;to&#39; currency. The value is the exchange rate.</value>
        [DataMember(Name = "rates", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("rates")]
        public Dictionary<string, string> Rates { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CurrencyExchangeRateStoreByDate {\n");
            sb.Append("  From: ").Append(From).Append("\n");
            sb.Append("  Rates: ").Append(Rates).Append("\n");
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
            return Equals(input as CurrencyExchangeRateStoreByDate);
        }

        /// <summary>
        /// Returns true if CurrencyExchangeRateStoreByDate instances are equal
        /// </summary>
        /// <param name="input">Instance of CurrencyExchangeRateStoreByDate to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CurrencyExchangeRateStoreByDate input)
        {
            if (input == null)
            {
                return false;
            }
            return
                (
                    From == input.From ||
					From.Equals(input.From)
                ) &&
                (
                    Rates == input.Rates ||
                    Rates != null &&
                    input.Rates != null &&
                    Rates.Count == input.Rates.Count &&
                    !Rates.Except(input.Rates).Any()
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
				hashCode = (hashCode * 59) + (From?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Rates?.GetHashCode() ?? 0);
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
