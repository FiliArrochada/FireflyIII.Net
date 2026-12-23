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
    /// AutocompleteObjectMetaAccountBalancesInner
    /// </summary>
    [DataContract(Name = "AutocompleteObject_meta_account_balances_inner")]
    public partial class AutocompleteObjectMetaAccountBalancesInner : IEquatable<AutocompleteObjectMetaAccountBalancesInner>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AutocompleteObjectMetaAccountBalancesInner" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AutocompleteObjectMetaAccountBalancesInner() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AutocompleteObjectMetaAccountBalancesInner" /> class.
        /// </summary>
        /// <param name="nativeAmount">The account balance in the user&#39;s default currency..</param>
        /// <param name="amount">The account balance..</param>
        public AutocompleteObjectMetaAccountBalancesInner(string? nativeAmount = default(string), string? amount = default(string))
        {
            NativeAmount = nativeAmount;
            Amount = amount;
        }

        /// <summary>
        /// The account balance in the user&#39;s default currency.
        /// </summary>
        /// <value>The account balance in the user&#39;s default currency.</value>
        /// <example>123.45</example>
        [DataMember(Name = "native_amount", EmitDefaultValue = true)]
        [JsonPropertyName("native_amount")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string NativeAmount { get; set; }

        /// <summary>
        /// The account balance.
        /// </summary>
        /// <value>The account balance.</value>
        /// <example>123.45</example>
        [DataMember(Name = "amount", EmitDefaultValue = true)]
        [JsonPropertyName("amount")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Amount { get; set; }

        /// <summary>
        /// ID for the currency of the amount.
        /// </summary>
        /// <value>ID for the currency of the amount.</value>
        /// <example>12</example>
        [DataMember(Name = "currency_id", EmitDefaultValue = true)]
        [JsonPropertyName("currency_id")]
        [JsonInclude]
        public string CurrencyId { get; private set; }

        /// <summary>
        /// Returns false as CurrencyId should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeCurrencyId()
        {
            return false;
        }
        /// <summary>
        /// CurrencyProperties name for the currency of the amount.
        /// </summary>
        /// <value>CurrencyProperties name for the currency of the amount.</value>
        /// <example>Euro</example>
        [DataMember(Name = "currency_name", EmitDefaultValue = true)]
        [JsonPropertyName("currency_name")]
        [JsonInclude]
        public string CurrencyName { get; private set; }

        /// <summary>
        /// Returns false as CurrencyName should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeCurrencyName()
        {
            return false;
        }
        /// <summary>
        /// CurrencyProperties code for the currency of the amount.
        /// </summary>
        /// <value>CurrencyProperties code for the currency of the amount.</value>
        /// <example>EUR</example>
        [DataMember(Name = "currency_code", EmitDefaultValue = true)]
        [JsonPropertyName("currency_code")]
        [JsonInclude]
        public string CurrencyCode { get; private set; }

        /// <summary>
        /// Returns false as CurrencyCode should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeCurrencyCode()
        {
            return false;
        }
        /// <summary>
        /// CurrencyProperties symbol for the currency of the amount.
        /// </summary>
        /// <value>CurrencyProperties symbol for the currency of the amount.</value>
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
        /// Number of decimal places for the currency of the amount.
        /// </summary>
        /// <value>Number of decimal places for the currency of the amount.</value>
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
        /// ID for the native currency of the user, so the currency of the native amount field.
        /// </summary>
        /// <value>ID for the native currency of the user, so the currency of the native amount field.</value>
        /// <example>12</example>
        [DataMember(Name = "native_currency_id", EmitDefaultValue = true)]
        [JsonPropertyName("native_currency_id")]
        [JsonInclude]
        public string NativeCurrencyId { get; private set; }

        /// <summary>
        /// Returns false as NativeCurrencyId should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeNativeCurrencyId()
        {
            return false;
        }
        /// <summary>
        /// CurrencyProperties name for the native currency of the user, so the currency of the native amount field.
        /// </summary>
        /// <value>CurrencyProperties name for the native currency of the user, so the currency of the native amount field.</value>
        /// <example>Euro</example>
        [DataMember(Name = "native_currency_name", EmitDefaultValue = true)]
        [JsonPropertyName("native_currency_name")]
        [JsonInclude]
        public string NativeCurrencyName { get; private set; }

        /// <summary>
        /// Returns false as NativeCurrencyName should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeNativeCurrencyName()
        {
            return false;
        }
        /// <summary>
        /// CurrencyProperties code for the native currency of the user, so the currency of the native amount field.
        /// </summary>
        /// <value>CurrencyProperties code for the native currency of the user, so the currency of the native amount field.</value>
        /// <example>EUR</example>
        [DataMember(Name = "native_currency_code", EmitDefaultValue = true)]
        [JsonPropertyName("native_currency_code")]
        [JsonInclude]
        public string NativeCurrencyCode { get; private set; }

        /// <summary>
        /// Returns false as NativeCurrencyCode should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeNativeCurrencyCode()
        {
            return false;
        }
        /// <summary>
        /// CurrencyProperties symbol for the native currency of the user, so the currency of the native amount field.
        /// </summary>
        /// <value>CurrencyProperties symbol for the native currency of the user, so the currency of the native amount field.</value>
        /// <example>$</example>
        [DataMember(Name = "native_currency_symbol", EmitDefaultValue = true)]
        [JsonPropertyName("native_currency_symbol")]
        [JsonInclude]
        public string NativeCurrencySymbol { get; private set; }

        /// <summary>
        /// Returns false as NativeCurrencySymbol should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeNativeCurrencySymbol()
        {
            return false;
        }
        /// <summary>
        /// Number of decimal places for for the native currency of the user, so the currency of the native amount field.
        /// </summary>
        /// <value>Number of decimal places for for the native currency of the user, so the currency of the native amount field.</value>
        /// <example>2</example>
        [DataMember(Name = "native_currency_decimal_places", EmitDefaultValue = true)]
        [JsonPropertyName("native_currency_decimal_places")]
        [JsonInclude]
        public int NativeCurrencyDecimalPlaces { get; private set; }

        /// <summary>
        /// Returns false as NativeCurrencyDecimalPlaces should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeNativeCurrencyDecimalPlaces()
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
            sb.Append("class AutocompleteObjectMetaAccountBalancesInner {\n");
            sb.Append("  NativeAmount: ").Append(NativeAmount).Append("\n");
            sb.Append("  Amount: ").Append(Amount).Append("\n");
            sb.Append("  CurrencyId: ").Append(CurrencyId).Append("\n");
            sb.Append("  CurrencyName: ").Append(CurrencyName).Append("\n");
            sb.Append("  CurrencyCode: ").Append(CurrencyCode).Append("\n");
            sb.Append("  CurrencySymbol: ").Append(CurrencySymbol).Append("\n");
            sb.Append("  CurrencyDecimalPlaces: ").Append(CurrencyDecimalPlaces).Append("\n");
            sb.Append("  NativeCurrencyId: ").Append(NativeCurrencyId).Append("\n");
            sb.Append("  NativeCurrencyName: ").Append(NativeCurrencyName).Append("\n");
            sb.Append("  NativeCurrencyCode: ").Append(NativeCurrencyCode).Append("\n");
            sb.Append("  NativeCurrencySymbol: ").Append(NativeCurrencySymbol).Append("\n");
            sb.Append("  NativeCurrencyDecimalPlaces: ").Append(NativeCurrencyDecimalPlaces).Append("\n");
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
            return Equals(input as AutocompleteObjectMetaAccountBalancesInner);
        }

        /// <summary>
        /// Returns true if AutocompleteObjectMetaAccountBalancesInner instances are equal
        /// </summary>
        /// <param name="input">Instance of AutocompleteObjectMetaAccountBalancesInner to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AutocompleteObjectMetaAccountBalancesInner input)
        {
            if (input == null)
            {
                return false;
            }
            return
                (
                    NativeAmount == input.NativeAmount ||
					NativeAmount.Equals(input.NativeAmount)
                ) &&
                (
                    Amount == input.Amount ||
					Amount.Equals(input.Amount)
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
                    NativeCurrencyId == input.NativeCurrencyId ||
					NativeCurrencyId.Equals(input.NativeCurrencyId)
                ) &&
                (
                    NativeCurrencyName == input.NativeCurrencyName ||
					NativeCurrencyName.Equals(input.NativeCurrencyName)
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
				hashCode = (hashCode * 59) + (NativeAmount?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Amount?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (CurrencyId?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (CurrencyName?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (CurrencyCode?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (CurrencySymbol?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + CurrencyDecimalPlaces.GetHashCode();
				hashCode = (hashCode * 59) + (NativeCurrencyId?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (NativeCurrencyName?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (NativeCurrencyCode?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (NativeCurrencySymbol?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + NativeCurrencyDecimalPlaces.GetHashCode();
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
