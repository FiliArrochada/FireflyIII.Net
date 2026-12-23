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
    /// CurrencyExchangeRateUpdate
    /// </summary>
    [DataContract(Name = "CurrencyExchangeRateUpdate")]
    public partial class CurrencyExchangeRateUpdate : IEquatable<CurrencyExchangeRateUpdate>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CurrencyExchangeRateUpdate" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CurrencyExchangeRateUpdate() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CurrencyExchangeRateUpdate" /> class.
        /// </summary>
        /// <param name="date">The date to which the exchange rate is applicable. (required).</param>
        /// <param name="rate">The exchange rate from the base currency to the destination currency. (required).</param>
        /// <param name="from">The base currency code..</param>
        /// <param name="to">The destination currency code..</param>
        public CurrencyExchangeRateUpdate(DateTime? date = default(DateTime?), string rate = default(string), string? from = default(string), string? to = default(string))
        {
            Date = date ?? default(DateTime);
            // to ensure "rate" is required (not null)
            if (rate == null)
            {
                throw new ArgumentNullException("rate is a required property for CurrencyExchangeRateUpdate and cannot be null");
            }
            Rate = rate;
            From = from;
            To = to;
        }

        /// <summary>
        /// The date to which the exchange rate is applicable.
        /// </summary>
        /// <value>The date to which the exchange rate is applicable.</value>
        /// <example>Mon Sep 17 01:00:00 WEST 2018</example>
        [DataMember(Name = "date", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("date")]
        [JsonConverter(typeof(OpenAPIDateConverter))]
        public DateTime Date { get; set; }

        /// <summary>
        /// The exchange rate from the base currency to the destination currency.
        /// </summary>
        /// <value>The exchange rate from the base currency to the destination currency.</value>
        /// <example>2.3456</example>
        [DataMember(Name = "rate", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("rate")]
        public string Rate { get; set; }

        /// <summary>
        /// The base currency code.
        /// </summary>
        /// <value>The base currency code.</value>
        /// <example>USD</example>
        [DataMember(Name = "from", EmitDefaultValue = false)]
        [JsonPropertyName("from")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string From { get; set; }

        /// <summary>
        /// The destination currency code.
        /// </summary>
        /// <value>The destination currency code.</value>
        /// <example>EUR</example>
        [DataMember(Name = "to", EmitDefaultValue = false)]
        [JsonPropertyName("to")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string To { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CurrencyExchangeRateUpdate {\n");
            sb.Append("  Date: ").Append(Date).Append("\n");
            sb.Append("  Rate: ").Append(Rate).Append("\n");
            sb.Append("  From: ").Append(From).Append("\n");
            sb.Append("  To: ").Append(To).Append("\n");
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
            return Equals(input as CurrencyExchangeRateUpdate);
        }

        /// <summary>
        /// Returns true if CurrencyExchangeRateUpdate instances are equal
        /// </summary>
        /// <param name="input">Instance of CurrencyExchangeRateUpdate to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CurrencyExchangeRateUpdate input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    Date == input.Date ||
					Date.Equals(input.Date)
                ) && 
                (
                    Rate == input.Rate ||
					Rate.Equals(input.Rate)
                ) &&
                (
                    From == input.From ||
                    (From != null &&
                    From.Equals(input.From))
                ) &&
                (
                    To == input.To ||
                    (To != null &&
                    To.Equals(input.To))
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
				hashCode = (hashCode * 59) + Date.GetHashCode();
				hashCode = (hashCode * 59) + (Rate?.GetHashCode() ?? 0);
                if (From != null)
                {
                    hashCode = (hashCode * 59) + (From?.GetHashCode() ?? 0);
                }
                if (To != null)
                {
                    hashCode = (hashCode * 59) + (To?.GetHashCode() ?? 0);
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
