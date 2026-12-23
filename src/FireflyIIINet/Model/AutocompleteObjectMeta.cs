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
    /// Array with optional meta-information. Fields will be different for each autocomplete entry.
    /// </summary>
    [DataContract(Name = "AutocompleteObject_meta")]
    public partial class AutocompleteObjectMeta : IEquatable<AutocompleteObjectMeta>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AutocompleteObjectMeta" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        public AutocompleteObjectMeta()
        {
        }

        /// <summary>
        /// AccountProperties type of the account found by the auto-complete search for accounts.
        /// </summary>
        /// <value>AccountProperties type of the account found by the auto-complete search for accounts.</value>
        /// <example>Asset account</example>
        [DataMember(Name = "type", EmitDefaultValue = true)]
        [JsonPropertyName("type")]
        [JsonInclude]
        public string Type { get; private set; }

        /// <summary>
        /// Returns false as Type should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeType()
        {
            return false;
        }
        /// <summary>
        /// The ID of the associated transaction. Only used in the transaction description autocomplete endpoint.
        /// </summary>
        /// <value>The ID of the associated transaction. Only used in the transaction description autocomplete endpoint.</value>
        /// <example>2</example>
        [DataMember(Name = "transaction_group_id", EmitDefaultValue = false)]
        [JsonPropertyName("transaction_group_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [JsonInclude]
        public string TransactionGroupId { get; private set; }

        /// <summary>
        /// Returns false as TransactionGroupId should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeTransactionGroupId()
        {
            return false;
        }
        /// <summary>
        /// ID for the currency used by this account. Only used in the account autocomplete endpoint.
        /// </summary>
        /// <value>ID for the currency used by this account. Only used in the account autocomplete endpoint.</value>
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
        /// CurrencyProperties name for the currency used by this account. Only used in the account autocomplete endpoint.
        /// </summary>
        /// <value>CurrencyProperties name for the currency used by this account. Only used in the account autocomplete endpoint.</value>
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
        /// CurrencyProperties code for the currency used by this account. Only used in the account autocomplete endpoint.
        /// </summary>
        /// <value>CurrencyProperties code for the currency used by this account. Only used in the account autocomplete endpoint.</value>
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
        /// CurrencyProperties symbol for the currency used by this account. Only used in the account autocomplete endpoint.
        /// </summary>
        /// <value>CurrencyProperties symbol for the currency used by this account. Only used in the account autocomplete endpoint.</value>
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
        /// Number of decimal places for the currency used by this account. Only used in the account autocomplete endpoint.
        /// </summary>
        /// <value>Number of decimal places for the currency used by this account. Only used in the account autocomplete endpoint.</value>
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
        /// The latest account balance(s) of the account. Only used in the account autocomplete endpoint.
        /// </summary>
        /// <value>The latest account balance(s) of the account. Only used in the account autocomplete endpoint.</value>
        [DataMember(Name = "account_balances", EmitDefaultValue = true)]
        [JsonPropertyName("account_balances")]
        [JsonInclude]
        public List<AutocompleteObjectMetaAccountBalancesInner> AccountBalances { get; private set; }

        /// <summary>
        /// Returns false as AccountBalances should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeAccountBalances()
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
            sb.Append("class AutocompleteObjectMeta {\n");
            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  TransactionGroupId: ").Append(TransactionGroupId).Append("\n");
            sb.Append("  CurrencyId: ").Append(CurrencyId).Append("\n");
            sb.Append("  CurrencyName: ").Append(CurrencyName).Append("\n");
            sb.Append("  CurrencyCode: ").Append(CurrencyCode).Append("\n");
            sb.Append("  CurrencySymbol: ").Append(CurrencySymbol).Append("\n");
            sb.Append("  CurrencyDecimalPlaces: ").Append(CurrencyDecimalPlaces).Append("\n");
            sb.Append("  AccountBalances: ").Append(AccountBalances).Append("\n");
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
            return Equals(input as AutocompleteObjectMeta);
        }

        /// <summary>
        /// Returns true if AutocompleteObjectMeta instances are equal
        /// </summary>
        /// <param name="input">Instance of AutocompleteObjectMeta to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AutocompleteObjectMeta input)
        {
            if (input == null)
            {
                return false;
            }
            return
                (
                    Type == input.Type ||
					Type.Equals(input.Type)
                ) &&
                (
                    TransactionGroupId == input.TransactionGroupId ||
                    (TransactionGroupId != null &&
                    TransactionGroupId.Equals(input.TransactionGroupId))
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
                    AccountBalances == input.AccountBalances ||
                    AccountBalances != null &&
                    input.AccountBalances != null &&
                    AccountBalances.SequenceEqual(input.AccountBalances)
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
				hashCode = (hashCode * 59) + (Type?.GetHashCode() ?? 0);
                if (TransactionGroupId != null)
                {
                    hashCode = (hashCode * 59) + (TransactionGroupId?.GetHashCode() ?? 0);
                }
				hashCode = (hashCode * 59) + (CurrencyId?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (CurrencyName?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (CurrencyCode?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (CurrencySymbol?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + CurrencyDecimalPlaces.GetHashCode();
				hashCode = (hashCode * 59) + (AccountBalances?.GetHashCode() ?? 0);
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
