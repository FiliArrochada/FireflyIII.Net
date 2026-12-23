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
    /// ChartDataSetV2
    /// </summary>
    [DataContract(Name = "ChartDataSetV2")]
    public partial class ChartDataSetV2 : IEquatable<ChartDataSetV2>, IValidatableObject
    {

        /// <summary>
        /// Gets or Sets Period
        /// </summary>
        [DataMember(Name = "period", EmitDefaultValue = true)]
        [JsonPropertyName("period")]
        public PeriodProperty? Period { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="ChartDataSetV2" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected ChartDataSetV2() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="ChartDataSetV2" /> class.
        /// </summary>
        /// <param name="label">This is the label of the current data-set. It can refer to an object by name, or a collected set of data..</param>
        /// <param name="currencyId">The currency ID of the currency associated to the data in the entries..</param>
        /// <param name="currencyCode">currencyCode.</param>
        /// <param name="currencySymbol">currencySymbol.</param>
        /// <param name="currencyDecimalPlaces">Number of decimals for the currency associated to the data in the entries..</param>
        /// <param name="nativeCurrencyId">The currency ID of the user&#39;s native (default) currency..</param>
        /// <param name="nativeCurrencyCode">The currency code of the user&#39;s native (default) currency..</param>
        /// <param name="nativeCurrencySymbol">The currency symbol of the user&#39;s native (default) currency..</param>
        /// <param name="nativeCurrencyDecimalPlaces">Number of decimals for the native (default) currency of the user..</param>
        /// <param name="start">Holds the date and time of start of the range of data collected..</param>
        /// <param name="end">Holds the date and time of END of the range of data collected..</param>
        /// <param name="period">period.</param>
        /// <param name="entries">The actual entries for this data set. They &#39;key&#39; value is the label for the data point. The value is the actual (numerical) value..</param>
        /// <param name="nativeEntries">The entries for this data set converted to the user&#39;s native (default) currency..</param>
        public ChartDataSetV2(string? label = default(string), string? currencyId = default(string), string? currencyCode = default(string), string? currencySymbol = default(string), int currencyDecimalPlaces = default(int), string? nativeCurrencyId = default(string), string? nativeCurrencyCode = default(string), string? nativeCurrencySymbol = default(string), int nativeCurrencyDecimalPlaces = default(int), DateTime? start = default(DateTime?), DateTime? end = default(DateTime?), PeriodProperty? period = default(PeriodProperty?), List<ChartDataPointV2>? entries = default(List<ChartDataPointV2>), List<ChartDataPointV2>? nativeEntries = default(List<ChartDataPointV2>))
        {
            Label = label;
            CurrencyId = currencyId;
            CurrencyCode = currencyCode;
            CurrencySymbol = currencySymbol;
            CurrencyDecimalPlaces = currencyDecimalPlaces;
            NativeCurrencyId = nativeCurrencyId;
            NativeCurrencyCode = nativeCurrencyCode;
            NativeCurrencySymbol = nativeCurrencySymbol;
            NativeCurrencyDecimalPlaces = nativeCurrencyDecimalPlaces;
            Start = start ?? default(DateTime);
            End = end ?? default(DateTime);
            Period = period;
            Entries = entries;
            NativeEntries = nativeEntries;
        }

        /// <summary>
        /// This is the label of the current data-set. It can refer to an object by name, or a collected set of data.
        /// </summary>
        /// <value>This is the label of the current data-set. It can refer to an object by name, or a collected set of data.</value>
        /// <example>earned-EUR</example>
        [DataMember(Name = "label", EmitDefaultValue = true)]
        [JsonPropertyName("label")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Label { get; set; }

        /// <summary>
        /// The currency ID of the currency associated to the data in the entries.
        /// </summary>
        /// <value>The currency ID of the currency associated to the data in the entries.</value>
        /// <example>5</example>
        [DataMember(Name = "currency_id", EmitDefaultValue = true)]
        [JsonPropertyName("currency_id")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string CurrencyId { get; set; }

        /// <summary>
        /// Gets or Sets CurrencyCode
        /// </summary>
        /// <example>EUR</example>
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
        /// Number of decimals for the currency associated to the data in the entries.
        /// </summary>
        /// <value>Number of decimals for the currency associated to the data in the entries.</value>
        /// <example>2</example>
        [DataMember(Name = "currency_decimal_places", EmitDefaultValue = true)]
        [JsonPropertyName("currency_decimal_places")]
        public int CurrencyDecimalPlaces { get; set; }

        /// <summary>
        /// The currency ID of the user&#39;s native (default) currency.
        /// </summary>
        /// <value>The currency ID of the user&#39;s native (default) currency.</value>
        /// <example>5</example>
        [DataMember(Name = "native_currency_id", EmitDefaultValue = true)]
        [JsonPropertyName("native_currency_id")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string NativeCurrencyId { get; set; }

        /// <summary>
        /// The currency code of the user&#39;s native (default) currency.
        /// </summary>
        /// <value>The currency code of the user&#39;s native (default) currency.</value>
        /// <example>EUR</example>
        [DataMember(Name = "native_currency_code", EmitDefaultValue = true)]
        [JsonPropertyName("native_currency_code")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string NativeCurrencyCode { get; set; }

        /// <summary>
        /// The currency symbol of the user&#39;s native (default) currency.
        /// </summary>
        /// <value>The currency symbol of the user&#39;s native (default) currency.</value>
        /// <example>$</example>
        [DataMember(Name = "native_currency_symbol", EmitDefaultValue = true)]
        [JsonPropertyName("native_currency_symbol")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string NativeCurrencySymbol { get; set; }

        /// <summary>
        /// Number of decimals for the native (default) currency of the user.
        /// </summary>
        /// <value>Number of decimals for the native (default) currency of the user.</value>
        /// <example>2</example>
        [DataMember(Name = "native_currency_decimal_places", EmitDefaultValue = true)]
        [JsonPropertyName("native_currency_decimal_places")]
        public int NativeCurrencyDecimalPlaces { get; set; }

        /// <summary>
        /// Holds the date and time of start of the range of data collected. It could be there was no data for this point in time, but this is the start of the requested range.
        /// </summary>
        /// <value>Holds the date and time of start of the range of data collected. It could be there was no data for this point in time, but this is the start of the requested range.</value>
        /// <example>2018-09-17T12:46:47+01:00</example>
        [DataMember(Name = "start", EmitDefaultValue = true)]
        [JsonPropertyName("start")]
        public DateTime Start { get; set; }

        /// <summary>
        /// Holds the date and time of END of the range of data collected. It could be there was no data for this point in time, but this is the end of the requested range.
        /// </summary>
        /// <value>Holds the date and time of END of the range of data collected. It could be there was no data for this point in time, but this is the end of the requested range.</value>
        /// <example>2018-09-17T12:46:47+01:00</example>
        [DataMember(Name = "end", EmitDefaultValue = true)]
        [JsonPropertyName("end")]
        public DateTime End { get; set; }

        /// <summary>
        /// The actual entries for this data set. They &#39;key&#39; value is the label for the data point. The value is the actual (numerical) value.
        /// </summary>
        /// <value>The actual entries for this data set. They &#39;key&#39; value is the label for the data point. The value is the actual (numerical) value.</value>
        [DataMember(Name = "entries", EmitDefaultValue = true)]
        [JsonPropertyName("entries")]
        [JsonConverter(typeof(FireflyIIINet.Client.ChartDataPointV2ListConverter))]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public List<ChartDataPointV2> Entries { get; set; }

        /// <summary>
        /// The entries for this data set converted to the user&#39;s native (default) currency. They &#39;key&#39; value is the label for the data point. The value is the actual (numerical) value.
        /// </summary>
        /// <value>The entries for this data set converted to the user&#39;s native (default) currency. They &#39;key&#39; value is the label for the data point. The value is the actual (numerical) value.</value>
        [DataMember(Name = "native_entries", EmitDefaultValue = true)]
        [JsonPropertyName("native_entries")]
        [JsonConverter(typeof(FireflyIIINet.Client.ChartDataPointV2ListConverter))]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public List<ChartDataPointV2> NativeEntries { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ChartDataSetV2 {\n");
            sb.Append("  Label: ").Append(Label).Append("\n");
            sb.Append("  CurrencyId: ").Append(CurrencyId).Append("\n");
            sb.Append("  CurrencyCode: ").Append(CurrencyCode).Append("\n");
            sb.Append("  CurrencySymbol: ").Append(CurrencySymbol).Append("\n");
            sb.Append("  CurrencyDecimalPlaces: ").Append(CurrencyDecimalPlaces).Append("\n");
            sb.Append("  NativeCurrencyId: ").Append(NativeCurrencyId).Append("\n");
            sb.Append("  NativeCurrencyCode: ").Append(NativeCurrencyCode).Append("\n");
            sb.Append("  NativeCurrencySymbol: ").Append(NativeCurrencySymbol).Append("\n");
            sb.Append("  NativeCurrencyDecimalPlaces: ").Append(NativeCurrencyDecimalPlaces).Append("\n");
            sb.Append("  Start: ").Append(Start).Append("\n");
            sb.Append("  End: ").Append(End).Append("\n");
            sb.Append("  Period: ").Append(Period).Append("\n");
            sb.Append("  Entries: ").Append(Entries).Append("\n");
            sb.Append("  NativeEntries: ").Append(NativeEntries).Append("\n");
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
            return Equals(input as ChartDataSetV2);
        }

        /// <summary>
        /// Returns true if ChartDataSetV2 instances are equal
        /// </summary>
        /// <param name="input">Instance of ChartDataSetV2 to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(ChartDataSetV2 input)
        {
            if (input == null)
            {
                return false;
            }
            return
                (
                    Label == input.Label ||
					Label.Equals(input.Label)
                ) &&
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
                    NativeCurrencyId == input.NativeCurrencyId ||
					NativeCurrencyId.Equals(input.NativeCurrencyId)
                ) &&
                (
                    NativeCurrencyCode == input.NativeCurrencyCode ||
					NativeCurrencyCode.Equals(input.NativeCurrencyCode)
                ) &&
                (
                    NativeCurrencySymbol == input.NativeCurrencySymbol ||
					NativeCurrencySymbol.Equals(input.NativeCurrencySymbol)
                ) &&
                (
                    NativeCurrencyDecimalPlaces == input.NativeCurrencyDecimalPlaces ||
                    NativeCurrencyDecimalPlaces.Equals(input.NativeCurrencyDecimalPlaces)
                ) &&
                (
                    Start == input.Start ||
					Start.Equals(input.Start)
                ) &&
                (
                    End == input.End ||
					End.Equals(input.End)
                ) &&
                (
                    Period == input.Period ||
                    Period.Equals(input.Period)
                ) &&
                (
                    Entries == input.Entries ||
                    Entries != null &&
                    input.Entries != null &&
                    Entries.SequenceEqual(input.Entries)
                ) &&
                (
                    NativeEntries == input.NativeEntries ||
                    NativeEntries != null &&
                    input.NativeEntries != null &&
                    NativeEntries.SequenceEqual(input.NativeEntries)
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
				hashCode = (hashCode * 59) + (Label?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (CurrencyId?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (CurrencyCode?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (CurrencySymbol?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + CurrencyDecimalPlaces.GetHashCode();
				hashCode = (hashCode * 59) + (NativeCurrencyId?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (NativeCurrencyCode?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (NativeCurrencySymbol?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + NativeCurrencyDecimalPlaces.GetHashCode();
				hashCode = (hashCode * 59) + Start.GetHashCode();
				hashCode = (hashCode * 59) + End.GetHashCode();
                hashCode = (hashCode * 59) + (Period?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Entries?.GetHashCode() ?? 0);
                if (NativeEntries != null)
                {
                    hashCode = (hashCode * 59) + (NativeEntries?.GetHashCode() ?? 0);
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
