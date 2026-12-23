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
    /// InsightTransferEntry
    /// </summary>
    [DataContract(Name = "InsightTransferEntry")]
    public partial class InsightTransferEntry : IEquatable<InsightTransferEntry>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InsightTransferEntry" /> class.
        /// </summary>
        /// <param name="id">This ID is a reference to the original object..</param>
        /// <param name="name">This is the name of the object..</param>
        /// <param name="difference">The total amount transferred between start date and end date, a number defined as a string, for this asset account..</param>
        /// <param name="differenceFloat">The total amount transferred between start date and end date, a number as a float, for this asset account. May have rounding errors..</param>
        /// <param name="varIn">The total amount transferred TO this account between start date and end date, a number defined as a string, for this asset account..</param>
        /// <param name="inFloat">The total amount transferred FROM this account between start date and end date, a number as a float, for this asset account. May have rounding errors..</param>
        /// <param name="varOut">The total amount transferred FROM this account between start date and end date, a number defined as a string, for this asset account..</param>
        /// <param name="outFloat">The total amount transferred TO this account between start date and end date, a number as a float, for this asset account. May have rounding errors..</param>
        /// <param name="currencyId">The currency ID of the expenses listed for this account..</param>
        /// <param name="currencyCode">The currency code of the expenses listed for this account..</param>
        public InsightTransferEntry(string? id = default(string), string? name = default(string), string? difference = default(string), double differenceFloat = default(double), string? varIn = default(string), double inFloat = default(double), string? varOut = default(string), double outFloat = default(double), string? currencyId = default(string), string? currencyCode = default(string))
        {
            Id = id;
            Name = name;
            Difference = difference;
            DifferenceFloat = differenceFloat;
            VarIn = varIn;
            InFloat = inFloat;
            VarOut = varOut;
            OutFloat = outFloat;
            CurrencyId = currencyId;
            CurrencyCode = currencyCode;
        }

        /// <summary>
        /// This ID is a reference to the original object.
        /// </summary>
        /// <value>This ID is a reference to the original object.</value>
        /// <example>123</example>
        [DataMember(Name = "id", EmitDefaultValue = true)]
        [JsonPropertyName("id")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Id { get; set; }

        /// <summary>
        /// This is the name of the object.
        /// </summary>
        /// <value>This is the name of the object.</value>
        /// <example>Land lord</example>
        [DataMember(Name = "name", EmitDefaultValue = true)]
        [JsonPropertyName("name")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Name { get; set; }

        /// <summary>
        /// The total amount transferred between start date and end date, a number defined as a string, for this asset account.
        /// </summary>
        /// <value>The total amount transferred between start date and end date, a number defined as a string, for this asset account.</value>
        /// <example>-123.45</example>
        [DataMember(Name = "difference", EmitDefaultValue = true)]
        [JsonPropertyName("difference")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Difference { get; set; }

        /// <summary>
        /// The total amount transferred between start date and end date, a number as a float, for this asset account. May have rounding errors.
        /// </summary>
        /// <value>The total amount transferred between start date and end date, a number as a float, for this asset account. May have rounding errors.</value>
        /// <example>-123.45</example>
        [DataMember(Name = "difference_float", EmitDefaultValue = true)]
        [JsonPropertyName("difference_float")]
        public double DifferenceFloat { get; set; }

        /// <summary>
        /// The total amount transferred TO this account between start date and end date, a number defined as a string, for this asset account.
        /// </summary>
        /// <value>The total amount transferred TO this account between start date and end date, a number defined as a string, for this asset account.</value>
        /// <example>123.45</example>
        [DataMember(Name = "in", EmitDefaultValue = true)]
        [JsonPropertyName("in")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string VarIn { get; set; }

        /// <summary>
        /// The total amount transferred FROM this account between start date and end date, a number as a float, for this asset account. May have rounding errors.
        /// </summary>
        /// <value>The total amount transferred FROM this account between start date and end date, a number as a float, for this asset account. May have rounding errors.</value>
        /// <example>123.45</example>
        [DataMember(Name = "in_float", EmitDefaultValue = true)]
        [JsonPropertyName("in_float")]
        public double InFloat { get; set; }

        /// <summary>
        /// The total amount transferred FROM this account between start date and end date, a number defined as a string, for this asset account.
        /// </summary>
        /// <value>The total amount transferred FROM this account between start date and end date, a number defined as a string, for this asset account.</value>
        /// <example>123.45</example>
        [DataMember(Name = "out", EmitDefaultValue = true)]
        [JsonPropertyName("out")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string VarOut { get; set; }

        /// <summary>
        /// The total amount transferred TO this account between start date and end date, a number as a float, for this asset account. May have rounding errors.
        /// </summary>
        /// <value>The total amount transferred TO this account between start date and end date, a number as a float, for this asset account. May have rounding errors.</value>
        /// <example>123.45</example>
        [DataMember(Name = "out_float", EmitDefaultValue = true)]
        [JsonPropertyName("out_float")]
        public double OutFloat { get; set; }

        /// <summary>
        /// The currency ID of the expenses listed for this account.
        /// </summary>
        /// <value>The currency ID of the expenses listed for this account.</value>
        /// <example>5</example>
        [DataMember(Name = "currency_id", EmitDefaultValue = true)]
        [JsonPropertyName("currency_id")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string CurrencyId { get; set; }

        /// <summary>
        /// The currency code of the expenses listed for this account.
        /// </summary>
        /// <value>The currency code of the expenses listed for this account.</value>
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
            sb.Append("class InsightTransferEntry {\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Difference: ").Append(Difference).Append("\n");
            sb.Append("  DifferenceFloat: ").Append(DifferenceFloat).Append("\n");
            sb.Append("  VarIn: ").Append(VarIn).Append("\n");
            sb.Append("  InFloat: ").Append(InFloat).Append("\n");
            sb.Append("  VarOut: ").Append(VarOut).Append("\n");
            sb.Append("  OutFloat: ").Append(OutFloat).Append("\n");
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
            return Equals(input as InsightTransferEntry);
        }

        /// <summary>
        /// Returns true if InsightTransferEntry instances are equal
        /// </summary>
        /// <param name="input">Instance of InsightTransferEntry to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(InsightTransferEntry input)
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
                    Difference == input.Difference ||
					Difference.Equals(input.Difference)
                ) && 
                (
                    DifferenceFloat == input.DifferenceFloat ||
                    DifferenceFloat.Equals(input.DifferenceFloat)
                ) && 
                (
                    VarIn == input.VarIn ||
					VarIn.Equals(input.VarIn)
                ) && 
                (
                    InFloat == input.InFloat ||
                    InFloat.Equals(input.InFloat)
                ) && 
                (
                    VarOut == input.VarOut ||
					VarOut.Equals(input.VarOut)
                ) && 
                (
                    OutFloat == input.OutFloat ||
                    OutFloat.Equals(input.OutFloat)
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
				hashCode = (hashCode * 59) + (Id?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Name?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Difference?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + DifferenceFloat.GetHashCode();
				hashCode = (hashCode * 59) + (VarIn?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + InFloat.GetHashCode();
				hashCode = (hashCode * 59) + (VarOut?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + OutFloat.GetHashCode();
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
