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
    /// ChartDataSet
    /// </summary>
    [DataContract(Name = "ChartDataSet")]
    public partial class ChartDataSet : IEquatable<ChartDataSet>, IValidatableObject
    {

        /// <summary>
        /// Gets or Sets Period
        /// </summary>
        [DataMember(Name = "period", EmitDefaultValue = true)]
        [JsonPropertyName("period")]
        public ChartDatasetPeriodProperty? Period { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="ChartDataSet" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected ChartDataSet() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="ChartDataSet" /> class.
        /// </summary>
        /// <param name="label">This is the title of the current set. It can refer to an account, a budget or another object (by name)..</param>
        /// <param name="currencyId">The currency ID of the currency associated with this object..</param>
        /// <param name="currencyName">The currency name of the currency associated with this object..</param>
        /// <param name="currencyCode">The currency code of the currency associated with this object..</param>
        /// <param name="date">date.</param>
        /// <param name="startDate">startDate.</param>
        /// <param name="endDate">endDate.</param>
        /// <param name="type">Indicated the type of chart that is expected to be rendered. You can safely ignore this if you want..</param>
        /// <param name="period">period.</param>
        /// <param name="yAxisID">Used to indicate the Y axis for this data set. Is usually between 0 and 1 (left and right side of the chart)..</param>
        /// <param name="entries">The actual entries for this data set. They &#39;key&#39; value is the label for the data point. The value is the actual (numerical) value..</param>
        /// <param name="pcEntries">The actual entries for this data set. They &#39;key&#39; value is the label for the data point. The value is the actual (numerical) value..</param>
        public ChartDataSet(string? label = default(string), string? currencyId = default(string), string? currencyName = default(string), string? currencyCode = default(string), DateTime? date = default(DateTime?), DateTime? startDate = default(DateTime?), DateTime? endDate = default(DateTime?), string? type = default(string), ChartDatasetPeriodProperty? period = default(ChartDatasetPeriodProperty?), int yAxisID = default(int), List<ChartDataPoint>? entries = default(List<ChartDataPoint>), List<ChartDataPoint>? pcEntries = default(List<ChartDataPoint>))
        {
            Label = label;
            CurrencyId = currencyId;
            CurrencyName = currencyName;
            CurrencyCode = currencyCode;
            Date = date ?? default(DateTime);
            StartDate = startDate ?? default(DateTime);
            EndDate = endDate ?? default(DateTime);
            Type = type;
            Period = period;
            YAxisID = yAxisID;
            Entries = entries;
            PcEntries = pcEntries;
        }

        /// <summary>
        /// This is the title of the current set. It can refer to an account, a budget or another object (by name).
        /// </summary>
        /// <value>This is the title of the current set. It can refer to an account, a budget or another object (by name).</value>
        /// <example>Checking account</example>
        [DataMember(Name = "label", EmitDefaultValue = true)]
        [JsonPropertyName("label")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Label { get; set; }

        /// <summary>
        /// The currency ID of the currency associated with this object.
        /// </summary>
        /// <value>The currency ID of the currency associated with this object.</value>
        /// <example>5</example>
        [DataMember(Name = "currency_id", EmitDefaultValue = true)]
        [JsonPropertyName("currency_id")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string CurrencyId { get; set; }

        /// <summary>
        /// The currency name of the currency associated with this object.
        /// </summary>
        /// <value>The currency name of the currency associated with this object.</value>
        /// <example>Euro</example>
        [DataMember(Name = "currency_name", EmitDefaultValue = true)]
        [JsonPropertyName("currency_name")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string CurrencyName { get; set; }

        /// <summary>
        /// The currency code of the currency associated with this object.
        /// </summary>
        /// <value>The currency code of the currency associated with this object.</value>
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
        [JsonInclude]
        public string CurrencySymbol { get; private set; }

        /// <summary>
        /// Returns false as CurrencySymbol should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeCurrencySymbol()
        {
            return false;
        }
        /// <summary>
        /// Gets or Sets CurrencyDecimalPlaces
        /// </summary>
        /// <example>2</example>
        [DataMember(Name = "currency_decimal_places", EmitDefaultValue = true)]
        [JsonPropertyName("currency_decimal_places")]
        [JsonInclude]
        public int CurrencyDecimalPlaces { get; private set; }

        /// <summary>
        /// Returns false as CurrencyDecimalPlaces should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeCurrencyDecimalPlaces()
        {
            return false;
        }
        /// <summary>
        /// The currency ID of the administration&#39;s primary currency.
        /// </summary>
        /// <value>The currency ID of the administration&#39;s primary currency.</value>
        /// <example>5</example>
        [DataMember(Name = "primary_currency_id", EmitDefaultValue = true)]
        [JsonPropertyName("primary_currency_id")]
        [JsonInclude]
        public string PrimaryCurrencyId { get; private set; }

        /// <summary>
        /// Returns false as PrimaryCurrencyId should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializePrimaryCurrencyId()
        {
            return false;
        }
        /// <summary>
        /// The currency name of the administration&#39;s primary currency.
        /// </summary>
        /// <value>The currency name of the administration&#39;s primary currency.</value>
        /// <example>Euro</example>
        [DataMember(Name = "primary_currency_name", EmitDefaultValue = true)]
        [JsonPropertyName("primary_currency_name")]
        [JsonInclude]
        public string PrimaryCurrencyName { get; private set; }

        /// <summary>
        /// Returns false as PrimaryCurrencyName should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializePrimaryCurrencyName()
        {
            return false;
        }
        /// <summary>
        /// The currency code of the administration&#39;s primary currency.
        /// </summary>
        /// <value>The currency code of the administration&#39;s primary currency.</value>
        /// <example>EUR</example>
        [DataMember(Name = "primary_currency_code", EmitDefaultValue = true)]
        [JsonPropertyName("primary_currency_code")]
        [JsonInclude]
        public string PrimaryCurrencyCode { get; private set; }

        /// <summary>
        /// Returns false as PrimaryCurrencyCode should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializePrimaryCurrencyCode()
        {
            return false;
        }
        /// <summary>
        /// The currency symbol of the administration&#39;s primary currency.
        /// </summary>
        /// <value>The currency symbol of the administration&#39;s primary currency.</value>
        /// <example>$</example>
        [DataMember(Name = "primary_currency_symbol", EmitDefaultValue = true)]
        [JsonPropertyName("primary_currency_symbol")]
        [JsonInclude]
        public string PrimaryCurrencySymbol { get; private set; }

        /// <summary>
        /// Returns false as PrimaryCurrencySymbol should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializePrimaryCurrencySymbol()
        {
            return false;
        }
        /// <summary>
        /// The currency decimal places of the administration&#39;s primary currency.
        /// </summary>
        /// <value>The currency decimal places of the administration&#39;s primary currency.</value>
        /// <example>2</example>
        [DataMember(Name = "primary_currency_decimal_places", EmitDefaultValue = true)]
        [JsonPropertyName("primary_currency_decimal_places")]
        [JsonInclude]
        public int PrimaryCurrencyDecimalPlaces { get; private set; }

        /// <summary>
        /// Returns false as PrimaryCurrencyDecimalPlaces should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializePrimaryCurrencyDecimalPlaces()
        {
            return false;
        }
        /// <summary>
        /// Gets or Sets Date
        /// </summary>
        /// <example>2018-09-17T12:46:47+01:00</example>
        [DataMember(Name = "date", EmitDefaultValue = true)]
        [JsonPropertyName("date")]
        public DateTime Date { get; set; }

        /// <summary>
        /// Gets or Sets StartDate
        /// </summary>
        /// <example>2018-09-17T12:46:47+01:00</example>
        [DataMember(Name = "start_date", EmitDefaultValue = true)]
        [JsonPropertyName("start_date")]
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Gets or Sets EndDate
        /// </summary>
        /// <example>2018-09-17T12:46:47+01:00</example>
        [DataMember(Name = "end_date", EmitDefaultValue = true)]
        [JsonPropertyName("end_date")]
        public DateTime EndDate { get; set; }

        /// <summary>
        /// Indicated the type of chart that is expected to be rendered. You can safely ignore this if you want.
        /// </summary>
        /// <value>Indicated the type of chart that is expected to be rendered. You can safely ignore this if you want.</value>
        /// <example>line</example>
        [DataMember(Name = "type", EmitDefaultValue = true)]
        [JsonPropertyName("type")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Type { get; set; }

        /// <summary>
        /// Used to indicate the Y axis for this data set. Is usually between 0 and 1 (left and right side of the chart).
        /// </summary>
        /// <value>Used to indicate the Y axis for this data set. Is usually between 0 and 1 (left and right side of the chart).</value>
        /// <example>0</example>
        [DataMember(Name = "yAxisID", EmitDefaultValue = true)]
        [JsonPropertyName("yAxisID")]
        public int YAxisID { get; set; }

        /// <summary>
        /// The actual entries for this data set. They &#39;key&#39; value is the label for the data point. The value is the actual (numerical) value.
        /// </summary>
        /// <value>The actual entries for this data set. They &#39;key&#39; value is the label for the data point. The value is the actual (numerical) value.</value>
        [DataMember(Name = "entries", EmitDefaultValue = true)]
        [JsonPropertyName("entries")]
        [JsonConverter(typeof(FireflyIIINet.Client.ChartDataPointListConverter))]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public List<ChartDataPoint> Entries { get; set; }

        /// <summary>
        /// The actual entries for this data set. They &#39;key&#39; value is the label for the data point. The value is the actual (numerical) value.
        /// </summary>
        /// <value>The actual entries for this data set. They &#39;key&#39; value is the label for the data point. The value is the actual (numerical) value.</value>
        [DataMember(Name = "pc_entries", EmitDefaultValue = true)]
        [JsonPropertyName("pc_entries")]
        [JsonConverter(typeof(FireflyIIINet.Client.ChartDataPointListConverter))]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public List<ChartDataPoint> PcEntries { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ChartDataSet {\n");
            sb.Append("  Label: ").Append(Label).Append("\n");
            sb.Append("  CurrencyId: ").Append(CurrencyId).Append("\n");
            sb.Append("  CurrencyName: ").Append(CurrencyName).Append("\n");
            sb.Append("  CurrencyCode: ").Append(CurrencyCode).Append("\n");
            sb.Append("  CurrencySymbol: ").Append(CurrencySymbol).Append("\n");
            sb.Append("  CurrencyDecimalPlaces: ").Append(CurrencyDecimalPlaces).Append("\n");
            sb.Append("  PrimaryCurrencyId: ").Append(PrimaryCurrencyId).Append("\n");
            sb.Append("  PrimaryCurrencyName: ").Append(PrimaryCurrencyName).Append("\n");
            sb.Append("  PrimaryCurrencyCode: ").Append(PrimaryCurrencyCode).Append("\n");
            sb.Append("  PrimaryCurrencySymbol: ").Append(PrimaryCurrencySymbol).Append("\n");
            sb.Append("  PrimaryCurrencyDecimalPlaces: ").Append(PrimaryCurrencyDecimalPlaces).Append("\n");
            sb.Append("  Date: ").Append(Date).Append("\n");
            sb.Append("  StartDate: ").Append(StartDate).Append("\n");
            sb.Append("  EndDate: ").Append(EndDate).Append("\n");
            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  Period: ").Append(Period).Append("\n");
            sb.Append("  YAxisID: ").Append(YAxisID).Append("\n");
            sb.Append("  Entries: ").Append(Entries).Append("\n");
            sb.Append("  PcEntries: ").Append(PcEntries).Append("\n");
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
            return Equals(input as ChartDataSet);
        }

        /// <summary>
        /// Returns true if ChartDataSet instances are equal
        /// </summary>
        /// <param name="input">Instance of ChartDataSet to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(ChartDataSet input)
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
                    CurrencyName == input.CurrencyName ||
					CurrencyName.Equals(input.CurrencyName)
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
                    PrimaryCurrencyId == input.PrimaryCurrencyId ||
					PrimaryCurrencyId.Equals(input.PrimaryCurrencyId)
                ) &&
                (
                    PrimaryCurrencyName == input.PrimaryCurrencyName ||
					PrimaryCurrencyName.Equals(input.PrimaryCurrencyName)
                ) &&
                (
                    PrimaryCurrencyCode == input.PrimaryCurrencyCode ||
					PrimaryCurrencyCode.Equals(input.PrimaryCurrencyCode)
                ) &&
                (
                    PrimaryCurrencySymbol == input.PrimaryCurrencySymbol ||
					PrimaryCurrencySymbol.Equals(input.PrimaryCurrencySymbol)
                ) &&
                (
                    PrimaryCurrencyDecimalPlaces == input.PrimaryCurrencyDecimalPlaces ||
                    PrimaryCurrencyDecimalPlaces.Equals(input.PrimaryCurrencyDecimalPlaces)
                ) &&
                (
                    Date == input.Date ||
					Date.Equals(input.Date)
                ) &&
                (
                    StartDate == input.StartDate ||
					StartDate.Equals(input.StartDate)
                ) &&
                (
                    EndDate == input.EndDate ||
					EndDate.Equals(input.EndDate)
                ) &&
                (
                    Type == input.Type ||
					Type.Equals(input.Type)
                ) &&
                (
                    Period == input.Period ||
                    Period.Equals(input.Period)
                ) &&
                (
                    YAxisID == input.YAxisID ||
                    YAxisID.Equals(input.YAxisID)
                ) &&
                (
                    Entries == input.Entries ||
                    Entries != null &&
                    input.Entries != null &&
                    Entries.SequenceEqual(input.Entries)
                ) &&
                (
                    PcEntries == input.PcEntries ||
                    PcEntries != null &&
                    input.PcEntries != null &&
                    PcEntries.SequenceEqual(input.PcEntries)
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
				hashCode = (hashCode * 59) + (CurrencyName?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (CurrencyCode?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (CurrencySymbol?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + CurrencyDecimalPlaces.GetHashCode();
				hashCode = (hashCode * 59) + (PrimaryCurrencyId?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (PrimaryCurrencyName?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (PrimaryCurrencyCode?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (PrimaryCurrencySymbol?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + PrimaryCurrencyDecimalPlaces.GetHashCode();
				hashCode = (hashCode * 59) + Date.GetHashCode();
				hashCode = (hashCode * 59) + StartDate.GetHashCode();
				hashCode = (hashCode * 59) + EndDate.GetHashCode();
				hashCode = (hashCode * 59) + (Type?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + (Period?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + YAxisID.GetHashCode();
				hashCode = (hashCode * 59) + (Entries?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (PcEntries?.GetHashCode() ?? 0);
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
