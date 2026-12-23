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
    /// CurrencyExchangeProperties
    /// </summary>
    [DataContract(Name = "CurrencyExchangeProperties")]
    public partial class CurrencyExchangeProperties : IEquatable<CurrencyExchangeProperties>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CurrencyExchangeProperties" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        public CurrencyExchangeProperties()
        {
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
        /// Base currency ID for this exchange rate entry.
        /// </summary>
        /// <value>Base currency ID for this exchange rate entry.</value>
        /// <example>12</example>
        [DataMember(Name = "from_currency_id", EmitDefaultValue = true)]
        [JsonPropertyName("from_currency_id")]
        [JsonInclude]
        public string FromCurrencyId { get; private set; }

        /// <summary>
        /// Returns false as FromCurrencyId should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeFromCurrencyId()
        {
            return false;
        }
        /// <summary>
        /// Base currency name for this exchange rate entry.
        /// </summary>
        /// <value>Base currency name for this exchange rate entry.</value>
        /// <example>Euro</example>
        [DataMember(Name = "from_currency_name", EmitDefaultValue = true)]
        [JsonPropertyName("from_currency_name")]
        [JsonInclude]
        public string FromCurrencyName { get; private set; }

        /// <summary>
        /// Returns false as FromCurrencyName should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeFromCurrencyName()
        {
            return false;
        }
        /// <summary>
        /// Base currency code for this exchange rate entry.
        /// </summary>
        /// <value>Base currency code for this exchange rate entry.</value>
        /// <example>EUR</example>
        [DataMember(Name = "from_currency_code", EmitDefaultValue = true)]
        [JsonPropertyName("from_currency_code")]
        [JsonInclude]
        public string FromCurrencyCode { get; private set; }

        /// <summary>
        /// Returns false as FromCurrencyCode should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeFromCurrencyCode()
        {
            return false;
        }
        /// <summary>
        /// Base currency symbol for this exchange rate entry.
        /// </summary>
        /// <value>Base currency symbol for this exchange rate entry.</value>
        /// <example>$</example>
        [DataMember(Name = "from_currency_symbol", EmitDefaultValue = true)]
        [JsonPropertyName("from_currency_symbol")]
        [JsonInclude]
        public string FromCurrencySymbol { get; private set; }

        /// <summary>
        /// Returns false as FromCurrencySymbol should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeFromCurrencySymbol()
        {
            return false;
        }
        /// <summary>
        /// Base currency decimal places for this exchange rate entry.
        /// </summary>
        /// <value>Base currency decimal places for this exchange rate entry.</value>
        /// <example>2</example>
        [DataMember(Name = "from_currency_decimal_places", EmitDefaultValue = true)]
        [JsonPropertyName("from_currency_decimal_places")]
        [JsonInclude]
        public int FromCurrencyDecimalPlaces { get; private set; }

        /// <summary>
        /// Returns false as FromCurrencyDecimalPlaces should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeFromCurrencyDecimalPlaces()
        {
            return false;
        }
        /// <summary>
        /// Destination currency ID for this exchange rate entry.
        /// </summary>
        /// <value>Destination currency ID for this exchange rate entry.</value>
        /// <example>12</example>
        [DataMember(Name = "to_currency_id", EmitDefaultValue = true)]
        [JsonPropertyName("to_currency_id")]
        [JsonInclude]
        public string ToCurrencyId { get; private set; }

        /// <summary>
        /// Returns false as ToCurrencyId should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeToCurrencyId()
        {
            return false;
        }
        /// <summary>
        /// Destination currency name for this exchange rate entry.
        /// </summary>
        /// <value>Destination currency name for this exchange rate entry.</value>
        /// <example>EUR</example>
        [DataMember(Name = "to_currency_name", EmitDefaultValue = true)]
        [JsonPropertyName("to_currency_name")]
        [JsonInclude]
        public string ToCurrencyName { get; private set; }

        /// <summary>
        /// Returns false as ToCurrencyName should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeToCurrencyName()
        {
            return false;
        }
        /// <summary>
        /// Destination currency code for this exchange rate entry.
        /// </summary>
        /// <value>Destination currency code for this exchange rate entry.</value>
        /// <example>EUR</example>
        [DataMember(Name = "to_currency_code", EmitDefaultValue = true)]
        [JsonPropertyName("to_currency_code")]
        [JsonInclude]
        public string ToCurrencyCode { get; private set; }

        /// <summary>
        /// Returns false as ToCurrencyCode should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeToCurrencyCode()
        {
            return false;
        }
        /// <summary>
        /// Destination currency symbol for this exchange rate entry.
        /// </summary>
        /// <value>Destination currency symbol for this exchange rate entry.</value>
        /// <example>$</example>
        [DataMember(Name = "to_currency_symbol", EmitDefaultValue = true)]
        [JsonPropertyName("to_currency_symbol")]
        [JsonInclude]
        public string ToCurrencySymbol { get; private set; }

        /// <summary>
        /// Returns false as ToCurrencySymbol should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeToCurrencySymbol()
        {
            return false;
        }
        /// <summary>
        /// Destination currency decimal places for this exchange rate entry.
        /// </summary>
        /// <value>Destination currency decimal places for this exchange rate entry.</value>
        /// <example>2</example>
        [DataMember(Name = "to_currency_decimal_places", EmitDefaultValue = true)]
        [JsonPropertyName("to_currency_decimal_places")]
        [JsonInclude]
        public int ToCurrencyDecimalPlaces { get; private set; }

        /// <summary>
        /// Returns false as ToCurrencyDecimalPlaces should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeToCurrencyDecimalPlaces()
        {
            return false;
        }
        /// <summary>
        /// The actual exchange rate. How many &#39;to&#39; currency will you get for 1 &#39;from&#39; currency?
        /// </summary>
        /// <value>The actual exchange rate. How many &#39;to&#39; currency will you get for 1 &#39;from&#39; currency?</value>
        /// <example>1.10340</example>
        [DataMember(Name = "rate", EmitDefaultValue = true)]
        [JsonPropertyName("rate")]
        [JsonInclude]
        public string Rate { get; private set; }

        /// <summary>
        /// Returns false as Rate should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeRate()
        {
            return false;
        }
        /// <summary>
        /// Date and time of the exchange rate.
        /// </summary>
        /// <value>Date and time of the exchange rate.</value>
        /// <example>2018-09-17T12:46:47+01:00</example>
        [DataMember(Name = "date", EmitDefaultValue = true)]
        [JsonPropertyName("date")]
        [JsonInclude]
        public DateTime Date { get; private set; }

        /// <summary>
        /// Returns false as Date should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeDate()
        {
            return false;
        }
        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CurrencyExchangeProperties {\n");
            sb.Append("  CreatedAt: ").Append(CreatedAt).Append("\n");
            sb.Append("  UpdatedAt: ").Append(UpdatedAt).Append("\n");
            sb.Append("  FromCurrencyId: ").Append(FromCurrencyId).Append("\n");
            sb.Append("  FromCurrencyName: ").Append(FromCurrencyName).Append("\n");
            sb.Append("  FromCurrencyCode: ").Append(FromCurrencyCode).Append("\n");
            sb.Append("  FromCurrencySymbol: ").Append(FromCurrencySymbol).Append("\n");
            sb.Append("  FromCurrencyDecimalPlaces: ").Append(FromCurrencyDecimalPlaces).Append("\n");
            sb.Append("  ToCurrencyId: ").Append(ToCurrencyId).Append("\n");
            sb.Append("  ToCurrencyName: ").Append(ToCurrencyName).Append("\n");
            sb.Append("  ToCurrencyCode: ").Append(ToCurrencyCode).Append("\n");
            sb.Append("  ToCurrencySymbol: ").Append(ToCurrencySymbol).Append("\n");
            sb.Append("  ToCurrencyDecimalPlaces: ").Append(ToCurrencyDecimalPlaces).Append("\n");
            sb.Append("  Rate: ").Append(Rate).Append("\n");
            sb.Append("  Date: ").Append(Date).Append("\n");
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
            return Equals(input as CurrencyExchangeProperties);
        }

        /// <summary>
        /// Returns true if CurrencyExchangeProperties instances are equal
        /// </summary>
        /// <param name="input">Instance of CurrencyExchangeProperties to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CurrencyExchangeProperties input)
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
                    FromCurrencyId == input.FromCurrencyId ||
					FromCurrencyId.Equals(input.FromCurrencyId)
                ) &&
                (
                    FromCurrencyName == input.FromCurrencyName ||
					FromCurrencyName.Equals(input.FromCurrencyName)
                ) &&
                (
                    FromCurrencyCode == input.FromCurrencyCode ||
					FromCurrencyCode.Equals(input.FromCurrencyCode)
                ) && 
                (
                    FromCurrencySymbol == input.FromCurrencySymbol ||
					FromCurrencySymbol.Equals(input.FromCurrencySymbol)
                ) && 
                (
                    FromCurrencyDecimalPlaces == input.FromCurrencyDecimalPlaces ||
                    FromCurrencyDecimalPlaces.Equals(input.FromCurrencyDecimalPlaces)
                ) && 
                (
                    ToCurrencyId == input.ToCurrencyId ||
					ToCurrencyId.Equals(input.ToCurrencyId)
                ) &&
                (
                    ToCurrencyName == input.ToCurrencyName ||
					ToCurrencyName.Equals(input.ToCurrencyName)
                ) &&
                (
                    ToCurrencyCode == input.ToCurrencyCode ||
					ToCurrencyCode.Equals(input.ToCurrencyCode)
                ) && 
                (
                    ToCurrencySymbol == input.ToCurrencySymbol ||
					ToCurrencySymbol.Equals(input.ToCurrencySymbol)
                ) && 
                (
                    ToCurrencyDecimalPlaces == input.ToCurrencyDecimalPlaces ||
                    ToCurrencyDecimalPlaces.Equals(input.ToCurrencyDecimalPlaces)
                ) && 
                (
                    Rate == input.Rate ||
					Rate.Equals(input.Rate)
                ) && 
                (
                    Date == input.Date ||
					Date.Equals(input.Date)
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
				hashCode = (hashCode * 59) + (FromCurrencyId?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (FromCurrencyName?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (FromCurrencyCode?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (FromCurrencySymbol?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + FromCurrencyDecimalPlaces.GetHashCode();
				hashCode = (hashCode * 59) + (ToCurrencyId?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (ToCurrencyName?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (ToCurrencyCode?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (ToCurrencySymbol?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + ToCurrencyDecimalPlaces.GetHashCode();
				hashCode = (hashCode * 59) + (Rate?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + Date.GetHashCode();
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
