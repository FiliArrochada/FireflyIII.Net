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
    /// AccountStore
    /// </summary>
    [DataContract(Name = "AccountStore")]
    public partial class AccountStore : IEquatable<AccountStore>, IValidatableObject
    {

        /// <summary>
        /// Gets or Sets Type
        /// </summary>
        [DataMember(Name = "type", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("type")]
        public ShortAccountTypeProperty Type { get; set; }

        /// <summary>
        /// Gets or Sets AccountRole
        /// </summary>
        [DataMember(Name = "account_role", EmitDefaultValue = false)]
        [JsonPropertyName("account_role")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public AccountRoleProperty? AccountRole { get; set; }

        /// <summary>
        /// Gets or Sets CreditCardTypeProperty
        /// </summary>
        [DataMember(Name = "credit_card_type", EmitDefaultValue = false)]
        [JsonPropertyName("credit_card_type")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public CreditCardTypeProperty? CreditCardTypeProperty { get; set; }

        /// <summary>
        /// Gets or Sets LiabilityTypeProperty
        /// </summary>
        [DataMember(Name = "liability_type", EmitDefaultValue = false)]
        [JsonPropertyName("liability_type")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public LiabilityTypeProperty? LiabilityTypeProperty { get; set; }

        /// <summary>
        /// Gets or Sets LiabilityDirectionProperty
        /// </summary>
        [DataMember(Name = "liability_direction", EmitDefaultValue = false)]
        [JsonPropertyName("liability_direction")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public LiabilityDirectionProperty? LiabilityDirectionProperty { get; set; }

        /// <summary>
        /// Gets or Sets InterestPeriodProperty
        /// </summary>
        [DataMember(Name = "interest_period", EmitDefaultValue = false)]
        [JsonPropertyName("interest_period")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public InterestPeriodProperty? InterestPeriodProperty { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="AccountStore" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AccountStore() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AccountStore" /> class.
        /// </summary>
        /// <param name="name">name (required).</param>
        /// <param name="type">type (required).</param>
        /// <param name="iban">iban.</param>
        /// <param name="bic">bic.</param>
        /// <param name="accountNumber">accountNumber.</param>
        /// <param name="openingBalance">Represents the opening balance, the initial amount this account holds..</param>
        /// <param name="openingBalanceDate">Represents the date of the opening balance..</param>
        /// <param name="virtualBalance">virtualBalance.</param>
        /// <param name="currencyId">Use either currency_id or currency_code. Defaults to the user&#39;s default currency..</param>
        /// <param name="currencyCode">Use either currency_id or currency_code. Defaults to the user&#39;s default currency..</param>
        /// <param name="active">If omitted, defaults to true. (default to true).</param>
        /// <param name="order">Order of the account.</param>
        /// <param name="includeNetWorth">If omitted, defaults to true. (default to true).</param>
        /// <param name="accountRole">accountRole.</param>
        /// <param name="creditCardType">creditCardType.</param>
        /// <param name="monthlyPaymentDate">Mandatory when the account_role is ccAsset. Moment at which CC payment installments are asked for by the bank..</param>
        /// <param name="liabilityType">liabilityType.</param>
        /// <param name="liabilityDirection">liabilityDirection.</param>
        /// <param name="interest">Mandatory when type is liability. Interest percentage. (default to &quot;0&quot;).</param>
        /// <param name="interestPeriod">interestPeriod.</param>
        /// <param name="notes">notes.</param>
        /// <param name="latitude">Latitude of the accounts&#39;s location, if applicable. Can be used to draw a map..</param>
        /// <param name="longitude">Latitude of the accounts&#39;s location, if applicable. Can be used to draw a map..</param>
        /// <param name="zoomLevel">Zoom level for the map, if drawn. This to set the box right. Unfortunately this is a proprietary value because each map provider has different zoom levels..</param>
        public AccountStore(string name = default(string), ShortAccountTypeProperty type = default(ShortAccountTypeProperty), string? iban = default(string), string? bic = default(string), string? accountNumber = default(string), string? openingBalance = default(string), DateTime? openingBalanceDate = default(DateTime?), string? virtualBalance = default(string), string? currencyId = default(string), string? currencyCode = default(string), bool active = true, int order = default(int), bool includeNetWorth = true, AccountRoleProperty? accountRole = default(AccountRoleProperty?), CreditCardTypeProperty? creditCardType = default(CreditCardTypeProperty?), DateTime? monthlyPaymentDate = default(DateTime?), LiabilityTypeProperty? liabilityType = default(LiabilityTypeProperty?), LiabilityDirectionProperty? liabilityDirection = default(LiabilityDirectionProperty?), string? interest = @"0", InterestPeriodProperty? interestPeriod = default(InterestPeriodProperty?), string? notes = default(string), double? latitude = default(double?), double? longitude = default(double?), int? zoomLevel = default(int?))
        {
            // to ensure "name" is required (not null)
            if (name == null)
            {
                throw new ArgumentNullException("name is a required property for AccountStore and cannot be null");
            }
            Name = name;
            Type = type;
            Iban = iban;
            Bic = bic;
            AccountNumber = accountNumber;
            OpeningBalance = openingBalance;
            OpeningBalanceDate = openingBalanceDate;
            VirtualBalance = virtualBalance;
            CurrencyId = currencyId;
            CurrencyCode = currencyCode;
            Active = active;
            Order = order;
            IncludeNetWorth = includeNetWorth;
            AccountRole = accountRole;
            CreditCardTypeProperty = creditCardType;
            MonthlyPaymentDate = monthlyPaymentDate;
            LiabilityTypeProperty = liabilityType;
            LiabilityDirectionProperty = liabilityDirection;
            // use default value if no "interest" provided
            Interest = interest ?? @"0";
            InterestPeriodProperty = interestPeriod;
            Notes = notes;
            Latitude = latitude;
            Longitude = longitude;
            ZoomLevel = zoomLevel;
        }

        /// <summary>
        /// Gets or Sets Name
        /// </summary>
        /// <example>My checking account</example>
        [DataMember(Name = "name", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or Sets Iban
        /// </summary>
        /// <example>GB98MIDL07009312345678</example>
        [DataMember(Name = "iban", EmitDefaultValue = false)]
        [JsonPropertyName("iban")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Iban { get; set; }

        /// <summary>
        /// Gets or Sets Bic
        /// </summary>
        /// <example>BOFAUS3N</example>
        [DataMember(Name = "bic", EmitDefaultValue = false)]
        [JsonPropertyName("bic")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Bic { get; set; }

        /// <summary>
        /// Gets or Sets AccountNumber
        /// </summary>
        /// <example>7009312345678</example>
        [DataMember(Name = "account_number", EmitDefaultValue = false)]
        [JsonPropertyName("account_number")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string AccountNumber { get; set; }

        /// <summary>
        /// Represents the opening balance, the initial amount this account holds.
        /// </summary>
        /// <value>Represents the opening balance, the initial amount this account holds.</value>
        /// <example>-1012.12</example>
        [DataMember(Name = "opening_balance", EmitDefaultValue = false)]
        [JsonPropertyName("opening_balance")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string OpeningBalance { get; set; }

        /// <summary>
        /// Represents the date of the opening balance.
        /// </summary>
        /// <value>Represents the date of the opening balance.</value>
        /// <example>2018-09-17T12:46:47+01:00</example>
        [DataMember(Name = "opening_balance_date", EmitDefaultValue = false)]
        [JsonPropertyName("opening_balance_date")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public DateTime? OpeningBalanceDate { get; set; }

        /// <summary>
        /// Gets or Sets VirtualBalance
        /// </summary>
        /// <example>123.45</example>
        [DataMember(Name = "virtual_balance", EmitDefaultValue = false)]
        [JsonPropertyName("virtual_balance")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string VirtualBalance { get; set; }

        /// <summary>
        /// Use either currency_id or currency_code. Defaults to the user&#39;s default currency.
        /// </summary>
        /// <value>Use either currency_id or currency_code. Defaults to the user&#39;s default currency.</value>
        /// <example>12</example>
        [DataMember(Name = "currency_id", EmitDefaultValue = false)]
        [JsonPropertyName("currency_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string CurrencyId { get; set; }

        /// <summary>
        /// Use either currency_id or currency_code. Defaults to the user&#39;s default currency.
        /// </summary>
        /// <value>Use either currency_id or currency_code. Defaults to the user&#39;s default currency.</value>
        /// <example>EUR</example>
        [DataMember(Name = "currency_code", EmitDefaultValue = false)]
        [JsonPropertyName("currency_code")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string CurrencyCode { get; set; }

        /// <summary>
        /// If omitted, defaults to true.
        /// </summary>
        /// <value>If omitted, defaults to true.</value>
        /// <example>false</example>
        [DataMember(Name = "active", EmitDefaultValue = true)]
        [JsonPropertyName("active")]
        public bool Active { get; set; }

        /// <summary>
        /// Order of the account
        /// </summary>
        /// <value>Order of the account</value>
        /// <example>1</example>
        [DataMember(Name = "order", EmitDefaultValue = false)]
        [JsonPropertyName("order")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public int Order { get; set; }

        /// <summary>
        /// If omitted, defaults to true.
        /// </summary>
        /// <value>If omitted, defaults to true.</value>
        /// <example>true</example>
        [DataMember(Name = "include_net_worth", EmitDefaultValue = true)]
        [JsonPropertyName("include_net_worth")]
        public bool IncludeNetWorth { get; set; }

        /// <summary>
        /// Mandatory when the account_role is ccAsset. Moment at which CC payment installments are asked for by the bank.
        /// </summary>
        /// <value>Mandatory when the account_role is ccAsset. Moment at which CC payment installments are asked for by the bank.</value>
        /// <example>2018-09-17T12:46:47+01:00</example>
        [DataMember(Name = "monthly_payment_date", EmitDefaultValue = false)]
        [JsonPropertyName("monthly_payment_date")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public DateTime? MonthlyPaymentDate { get; set; }

        /// <summary>
        /// Mandatory when type is liability. Interest percentage.
        /// </summary>
        /// <value>Mandatory when type is liability. Interest percentage.</value>
        /// <example>5.3</example>
        [DataMember(Name = "interest", EmitDefaultValue = false)]
        [JsonPropertyName("interest")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Interest { get; set; }

        /// <summary>
        /// Gets or Sets Notes
        /// </summary>
        /// <example>Some example notes</example>
        [DataMember(Name = "notes", EmitDefaultValue = false)]
        [JsonPropertyName("notes")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Notes { get; set; }

        /// <summary>
        /// Latitude of the accounts&#39;s location, if applicable. Can be used to draw a map.
        /// </summary>
        /// <value>Latitude of the accounts&#39;s location, if applicable. Can be used to draw a map.</value>
        /// <example>51.983333</example>
        [DataMember(Name = "latitude", EmitDefaultValue = false)]
        [JsonPropertyName("latitude")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public double? Latitude { get; set; }

        /// <summary>
        /// Latitude of the accounts&#39;s location, if applicable. Can be used to draw a map.
        /// </summary>
        /// <value>Latitude of the accounts&#39;s location, if applicable. Can be used to draw a map.</value>
        /// <example>5.916667</example>
        [DataMember(Name = "longitude", EmitDefaultValue = false)]
        [JsonPropertyName("longitude")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public double? Longitude { get; set; }

        /// <summary>
        /// Zoom level for the map, if drawn. This to set the box right. Unfortunately this is a proprietary value because each map provider has different zoom levels.
        /// </summary>
        /// <value>Zoom level for the map, if drawn. This to set the box right. Unfortunately this is a proprietary value because each map provider has different zoom levels.</value>
        /// <example>6</example>
        [DataMember(Name = "zoom_level", EmitDefaultValue = false)]
        [JsonPropertyName("zoom_level")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public int? ZoomLevel { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class AccountStore {\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  Iban: ").Append(Iban).Append("\n");
            sb.Append("  Bic: ").Append(Bic).Append("\n");
            sb.Append("  AccountNumber: ").Append(AccountNumber).Append("\n");
            sb.Append("  OpeningBalance: ").Append(OpeningBalance).Append("\n");
            sb.Append("  OpeningBalanceDate: ").Append(OpeningBalanceDate).Append("\n");
            sb.Append("  VirtualBalance: ").Append(VirtualBalance).Append("\n");
            sb.Append("  CurrencyId: ").Append(CurrencyId).Append("\n");
            sb.Append("  CurrencyCode: ").Append(CurrencyCode).Append("\n");
            sb.Append("  Active: ").Append(Active).Append("\n");
            sb.Append("  Order: ").Append(Order).Append("\n");
            sb.Append("  IncludeNetWorth: ").Append(IncludeNetWorth).Append("\n");
            sb.Append("  AccountRole: ").Append(AccountRole).Append("\n");
            sb.Append("  CreditCardTypeProperty: ").Append(CreditCardTypeProperty).Append("\n");
            sb.Append("  MonthlyPaymentDate: ").Append(MonthlyPaymentDate).Append("\n");
            sb.Append("  LiabilityTypeProperty: ").Append(LiabilityTypeProperty).Append("\n");
            sb.Append("  LiabilityDirectionProperty: ").Append(LiabilityDirectionProperty).Append("\n");
            sb.Append("  Interest: ").Append(Interest).Append("\n");
            sb.Append("  InterestPeriodProperty: ").Append(InterestPeriodProperty).Append("\n");
            sb.Append("  Notes: ").Append(Notes).Append("\n");
            sb.Append("  Latitude: ").Append(Latitude).Append("\n");
            sb.Append("  Longitude: ").Append(Longitude).Append("\n");
            sb.Append("  ZoomLevel: ").Append(ZoomLevel).Append("\n");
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
            return Equals(input as AccountStore);
        }

        /// <summary>
        /// Returns true if AccountStore instances are equal
        /// </summary>
        /// <param name="input">Instance of AccountStore to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AccountStore input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    Name == input.Name ||
					Name.Equals(input.Name)
                ) && 
                (
                    Type == input.Type ||
                    Type.Equals(input.Type)
                ) && 
                (
                    Iban == input.Iban ||
                    (Iban != null &&
                    Iban.Equals(input.Iban))
                ) && 
                (
                    Bic == input.Bic ||
                    (Bic != null &&
                    Bic.Equals(input.Bic))
                ) && 
                (
                    AccountNumber == input.AccountNumber ||
                    (AccountNumber != null &&
                    AccountNumber.Equals(input.AccountNumber))
                ) && 
                (
                    OpeningBalance == input.OpeningBalance ||
					OpeningBalance.Equals(input.OpeningBalance)
                ) && 
                (
                    OpeningBalanceDate == input.OpeningBalanceDate ||
                    (OpeningBalanceDate != null &&
                    OpeningBalanceDate.Equals(input.OpeningBalanceDate))
                ) && 
                (
                    VirtualBalance == input.VirtualBalance ||
					VirtualBalance.Equals(input.VirtualBalance)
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
                    Active == input.Active ||
                    Active.Equals(input.Active)
                ) && 
                (
                    Order == input.Order ||
                    Order.Equals(input.Order)
                ) && 
                (
                    IncludeNetWorth == input.IncludeNetWorth ||
                    IncludeNetWorth.Equals(input.IncludeNetWorth)
                ) && 
                (
                    AccountRole == input.AccountRole ||
                    AccountRole.Equals(input.AccountRole)
                ) && 
                (
                    CreditCardTypeProperty == input.CreditCardTypeProperty ||
                    CreditCardTypeProperty.Equals(input.CreditCardTypeProperty)
                ) && 
                (
                    MonthlyPaymentDate == input.MonthlyPaymentDate ||
                    (MonthlyPaymentDate != null &&
                    MonthlyPaymentDate.Equals(input.MonthlyPaymentDate))
                ) && 
                (
                    LiabilityTypeProperty == input.LiabilityTypeProperty ||
                    LiabilityTypeProperty.Equals(input.LiabilityTypeProperty)
                ) && 
                (
                    LiabilityDirectionProperty == input.LiabilityDirectionProperty ||
                    LiabilityDirectionProperty.Equals(input.LiabilityDirectionProperty)
                ) && 
                (
                    Interest == input.Interest ||
                    (Interest != null &&
                    Interest.Equals(input.Interest))
                ) && 
                (
                    InterestPeriodProperty == input.InterestPeriodProperty ||
                    InterestPeriodProperty.Equals(input.InterestPeriodProperty)
                ) && 
                (
                    Notes == input.Notes ||
                    (Notes != null &&
                    Notes.Equals(input.Notes))
                ) && 
                (
                    Latitude == input.Latitude ||
                    (Latitude != null &&
                    Latitude.Equals(input.Latitude))
                ) && 
                (
                    Longitude == input.Longitude ||
                    (Longitude != null &&
                    Longitude.Equals(input.Longitude))
                ) && 
                (
                    ZoomLevel == input.ZoomLevel ||
                    (ZoomLevel != null &&
                    ZoomLevel.Equals(input.ZoomLevel))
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
				hashCode = (hashCode * 59) + (Name?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + Type.GetHashCode();
                if (Iban != null)
                {
                    hashCode = (hashCode * 59) + (Iban?.GetHashCode() ?? 0);
                }
                if (Bic != null)
                {
                    hashCode = (hashCode * 59) + (Bic?.GetHashCode() ?? 0);
                }
                if (AccountNumber != null)
                {
                    hashCode = (hashCode * 59) + (AccountNumber?.GetHashCode() ?? 0);
                }
				hashCode = (hashCode * 59) + (OpeningBalance?.GetHashCode() ?? 0);
                if (OpeningBalanceDate != null)
                {
                    hashCode = (hashCode * 59) + (OpeningBalanceDate?.GetHashCode() ?? 0);
                }
				hashCode = (hashCode * 59) + (VirtualBalance?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (CurrencyId?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (CurrencyCode?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + Active.GetHashCode();
                hashCode = (hashCode * 59) + Order.GetHashCode();
                hashCode = (hashCode * 59) + IncludeNetWorth.GetHashCode();
                hashCode = (hashCode * 59) + (AccountRole?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + (CreditCardTypeProperty?.GetHashCode() ?? 0);
                if (MonthlyPaymentDate != null)
                {
                    hashCode = (hashCode * 59) + (MonthlyPaymentDate?.GetHashCode() ?? 0);
                }
                hashCode = (hashCode * 59) + (LiabilityTypeProperty?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + (LiabilityDirectionProperty?.GetHashCode() ?? 0);
                if (Interest != null)
                {
                    hashCode = (hashCode * 59) + (Interest?.GetHashCode() ?? 0);
                }
                hashCode = (hashCode * 59) + (InterestPeriodProperty?.GetHashCode() ?? 0);
                if (Notes != null)
                {
                    hashCode = (hashCode * 59) + (Notes?.GetHashCode() ?? 0);
                }
                if (Latitude != null)
                {
                    hashCode = (hashCode * 59) + (Latitude?.GetHashCode() ?? 0);
                }
                if (Longitude != null)
                {
                    hashCode = (hashCode * 59) + (Longitude?.GetHashCode() ?? 0);
                }
                if (ZoomLevel != null)
                {
                    hashCode = (hashCode * 59) + (ZoomLevel?.GetHashCode() ?? 0);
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
