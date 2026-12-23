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
    /// BillProperties
    /// </summary>
    [DataContract(Name = "BillProperties")]
    public partial class BillProperties : IEquatable<BillProperties>, IValidatableObject
    {

        /// <summary>
        /// Gets or Sets RepeatFreq
        /// </summary>
        [DataMember(Name = "repeat_freq", EmitDefaultValue = false)]
        [JsonPropertyName("repeat_freq")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public BillRepeatFrequency? RepeatFreq { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="BillProperties" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected BillProperties() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="BillProperties" /> class.
        /// </summary>
        /// <param name="name">The name of the subscription..</param>
        /// <param name="currencyId">The currency ID of the currency associated with this object..</param>
        /// <param name="currencyName">The currency name of the currency associated with this object..</param>
        /// <param name="currencyCode">The currency code of the currency associated with this object..</param>
        /// <param name="amountMin">The minimum amount that is expected for this subscription in the subscription&#39;s currency..</param>
        /// <param name="pcAmountMin">The minimum amount that is expected for this subscription in the administration&#39;s primary currency..</param>
        /// <param name="amountMax">The maximum amount that is expected for this subscription in the subscription&#39;s currency..</param>
        /// <param name="pcAmountMax">The maximum amount that is expected for this subscription in the administration&#39;s primary currency..</param>
        /// <param name="amountAvg">The average amount that is expected for this subscription in the subscription&#39;s currency..</param>
        /// <param name="pcAmountAvg">The average amount that is expected for this subscription in the administration&#39;s primary currency..</param>
        /// <param name="date">date.</param>
        /// <param name="endDate">The date after which this subscription is no longer valid or applicable.</param>
        /// <param name="extensionDate">The date before which the subscription must be renewed (or cancelled).</param>
        /// <param name="repeatFreq">repeatFreq.</param>
        /// <param name="skip">How often the subscription will be skipped. 1 means a bi-monthly subscription..</param>
        /// <param name="active">If the subscription is active..</param>
        /// <param name="order">Order of the subscription..</param>
        /// <param name="notes">notes.</param>
        /// <param name="objectGroupId">The group ID of the group this object is part of. NULL if no group..</param>
        /// <param name="objectGroupTitle">The name of the group. NULL if no group..</param>
        public BillProperties(string? name = default(string), string? currencyId = default(string), string? currencyName = default(string), string? currencyCode = default(string), string? amountMin = default(string), string? pcAmountMin = default(string), string? amountMax = default(string), string? pcAmountMax = default(string), string? amountAvg = default(string), string? pcAmountAvg = default(string), DateTime? date = default(DateTime?), DateTime? endDate = default(DateTime?), DateTime? extensionDate = default(DateTime?), BillRepeatFrequency? repeatFreq = default(BillRepeatFrequency?), int skip = default(int), bool active = default(bool), int order = default(int), string? notes = default(string), string? objectGroupId = default(string), string? objectGroupTitle = default(string))
        {
            Name = name;
            CurrencyId = currencyId;
            CurrencyName = currencyName;
            CurrencyCode = currencyCode;
            AmountMin = amountMin;
            PcAmountMin = pcAmountMin;
            AmountMax = amountMax;
            PcAmountMax = pcAmountMax;
            AmountAvg = amountAvg;
            PcAmountAvg = pcAmountAvg;
            Date = date ?? default(DateTime);
            EndDate = endDate;
            ExtensionDate = extensionDate;
            RepeatFreq = repeatFreq;
            Skip = skip;
            Active = active;
            Order = order;
            Notes = notes;
            ObjectGroupId = objectGroupId;
            ObjectGroupTitle = objectGroupTitle;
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
        /// The name of the subscription.
        /// </summary>
        /// <value>The name of the subscription.</value>
        /// <example>Rent</example>
        [DataMember(Name = "name", EmitDefaultValue = true)]
        [JsonPropertyName("name")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Name { get; set; }

        /// <summary>
        /// Indicates whether the object has a currency setting. If false, the object uses the administration&#39;s primary currency.
        /// </summary>
        /// <value>Indicates whether the object has a currency setting. If false, the object uses the administration&#39;s primary currency.</value>
        /// <example>true</example>
        [DataMember(Name = "object_has_currency_setting", EmitDefaultValue = true)]
        [JsonPropertyName("object_has_currency_setting")]
        [JsonInclude]
        public bool ObjectHasCurrencySetting { get; private set; }

        /// <summary>
        /// Returns false as ObjectHasCurrencySetting should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeObjectHasCurrencySetting()
        {
            return false;
        }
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
        /// The minimum amount that is expected for this subscription in the subscription&#39;s currency.
        /// </summary>
        /// <value>The minimum amount that is expected for this subscription in the subscription&#39;s currency.</value>
        /// <example>123.45</example>
        [DataMember(Name = "amount_min", EmitDefaultValue = true)]
        [JsonPropertyName("amount_min")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string AmountMin { get; set; }

        /// <summary>
        /// The minimum amount that is expected for this subscription in the administration&#39;s primary currency.
        /// </summary>
        /// <value>The minimum amount that is expected for this subscription in the administration&#39;s primary currency.</value>
        /// <example>123.45</example>
        [DataMember(Name = "pc_amount_min", EmitDefaultValue = true)]
        [JsonPropertyName("pc_amount_min")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string PcAmountMin { get; set; }

        /// <summary>
        /// The maximum amount that is expected for this subscription in the subscription&#39;s currency.
        /// </summary>
        /// <value>The maximum amount that is expected for this subscription in the subscription&#39;s currency.</value>
        /// <example>123.45</example>
        [DataMember(Name = "amount_max", EmitDefaultValue = true)]
        [JsonPropertyName("amount_max")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string AmountMax { get; set; }

        /// <summary>
        /// The maximum amount that is expected for this subscription in the administration&#39;s primary currency.
        /// </summary>
        /// <value>The maximum amount that is expected for this subscription in the administration&#39;s primary currency.</value>
        /// <example>123.45</example>
        [DataMember(Name = "pc_amount_max", EmitDefaultValue = true)]
        [JsonPropertyName("pc_amount_max")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string PcAmountMax { get; set; }

        /// <summary>
        /// The average amount that is expected for this subscription in the subscription&#39;s currency.
        /// </summary>
        /// <value>The average amount that is expected for this subscription in the subscription&#39;s currency.</value>
        /// <example>123.45</example>
        [DataMember(Name = "amount_avg", EmitDefaultValue = true)]
        [JsonPropertyName("amount_avg")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string AmountAvg { get; set; }

        /// <summary>
        /// The average amount that is expected for this subscription in the administration&#39;s primary currency.
        /// </summary>
        /// <value>The average amount that is expected for this subscription in the administration&#39;s primary currency.</value>
        /// <example>123.45</example>
        [DataMember(Name = "pc_amount_avg", EmitDefaultValue = true)]
        [JsonPropertyName("pc_amount_avg")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string PcAmountAvg { get; set; }

        /// <summary>
        /// Gets or Sets Date
        /// </summary>
        /// <example>2018-09-17T12:46:47+01:00</example>
        [DataMember(Name = "date", EmitDefaultValue = true)]
        [JsonPropertyName("date")]
        public DateTime Date { get; set; }

        /// <summary>
        /// The date after which this subscription is no longer valid or applicable
        /// </summary>
        /// <value>The date after which this subscription is no longer valid or applicable</value>
        /// <example>2018-09-17T12:46:47+01:00</example>
        [DataMember(Name = "end_date", EmitDefaultValue = true)]
        [JsonPropertyName("end_date")]
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// The date before which the subscription must be renewed (or cancelled)
        /// </summary>
        /// <value>The date before which the subscription must be renewed (or cancelled)</value>
        /// <example>2018-09-17T12:46:47+01:00</example>
        [DataMember(Name = "extension_date", EmitDefaultValue = true)]
        [JsonPropertyName("extension_date")]
        public DateTime? ExtensionDate { get; set; }

        /// <summary>
        /// How often the subscription will be skipped. 1 means a bi-monthly subscription.
        /// </summary>
        /// <value>How often the subscription will be skipped. 1 means a bi-monthly subscription.</value>
        /// <example>0</example>
        [DataMember(Name = "skip", EmitDefaultValue = true)]
        [JsonPropertyName("skip")]
        public int Skip { get; set; }

        /// <summary>
        /// If the subscription is active.
        /// </summary>
        /// <value>If the subscription is active.</value>
        /// <example>true</example>
        [DataMember(Name = "active", EmitDefaultValue = true)]
        [JsonPropertyName("active")]
        public bool Active { get; set; }

        /// <summary>
        /// Order of the subscription.
        /// </summary>
        /// <value>Order of the subscription.</value>
        /// <example>1</example>
        [DataMember(Name = "order", EmitDefaultValue = true)]
        [JsonPropertyName("order")]
        public int Order { get; set; }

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
        /// The group ID of the group this object is part of. NULL if no group.
        /// </summary>
        /// <value>The group ID of the group this object is part of. NULL if no group.</value>
        /// <example>5</example>
        [DataMember(Name = "object_group_id", EmitDefaultValue = false)]
        [JsonPropertyName("object_group_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string ObjectGroupId { get; set; }

        /// <summary>
        /// The order of the group. At least 1, for the highest sorting.
        /// </summary>
        /// <value>The order of the group. At least 1, for the highest sorting.</value>
        /// <example>5</example>
        [DataMember(Name = "object_group_order", EmitDefaultValue = false)]
        [JsonPropertyName("object_group_order")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [JsonInclude]
        public int? ObjectGroupOrder { get; private set; }

        /// <summary>
        /// Returns false as ObjectGroupOrder should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeObjectGroupOrder()
        {
            return false;
        }
        /// <summary>
        /// The name of the group. NULL if no group.
        /// </summary>
        /// <value>The name of the group. NULL if no group.</value>
        /// <example>Example Group</example>
        [DataMember(Name = "object_group_title", EmitDefaultValue = false)]
        [JsonPropertyName("object_group_title")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string ObjectGroupTitle { get; set; }

        /// <summary>
        /// Array of past transactions when the subscription was paid.
        /// </summary>
        /// <value>Array of past transactions when the subscription was paid.</value>
        [DataMember(Name = "paid_dates", EmitDefaultValue = true)]
        [JsonPropertyName("paid_dates")]
        [JsonInclude]
        public List<BillPaidDatesInner> PaidDates { get; private set; }

        /// <summary>
        /// Returns false as PaidDates should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializePaidDates()
        {
            return false;
        }
        /// <summary>
        /// Array of future dates when the bill is expected to be paid. Autogenerated.
        /// </summary>
        /// <value>Array of future dates when the bill is expected to be paid. Autogenerated.</value>
        [DataMember(Name = "pay_dates", EmitDefaultValue = true)]
        [JsonPropertyName("pay_dates")]
        [JsonInclude]
        public List<DateTime> PayDates { get; private set; }

        /// <summary>
        /// Returns false as PayDates should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializePayDates()
        {
            return false;
        }
        /// <summary>
        /// When the subscription is expected to be due.
        /// </summary>
        /// <value>When the subscription is expected to be due.</value>
        /// <example>2018-09-17T12:46:47+01:00</example>
        [DataMember(Name = "next_expected_match", EmitDefaultValue = false)]
        [JsonPropertyName("next_expected_match")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [JsonInclude]
        public DateTime? NextExpectedMatch { get; private set; }

        /// <summary>
        /// Returns false as NextExpectedMatch should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeNextExpectedMatch()
        {
            return false;
        }
        /// <summary>
        /// Formatted (locally) when the subscription is due.
        /// </summary>
        /// <value>Formatted (locally) when the subscription is due.</value>
        /// <example>today</example>
        [DataMember(Name = "next_expected_match_diff", EmitDefaultValue = false)]
        [JsonPropertyName("next_expected_match_diff")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [JsonInclude]
        public string NextExpectedMatchDiff { get; private set; }

        /// <summary>
        /// Returns false as NextExpectedMatchDiff should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeNextExpectedMatchDiff()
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
            sb.Append("class BillProperties {\n");
            sb.Append("  CreatedAt: ").Append(CreatedAt).Append("\n");
            sb.Append("  UpdatedAt: ").Append(UpdatedAt).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  ObjectHasCurrencySetting: ").Append(ObjectHasCurrencySetting).Append("\n");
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
            sb.Append("  AmountMin: ").Append(AmountMin).Append("\n");
            sb.Append("  PcAmountMin: ").Append(PcAmountMin).Append("\n");
            sb.Append("  AmountMax: ").Append(AmountMax).Append("\n");
            sb.Append("  PcAmountMax: ").Append(PcAmountMax).Append("\n");
            sb.Append("  AmountAvg: ").Append(AmountAvg).Append("\n");
            sb.Append("  PcAmountAvg: ").Append(PcAmountAvg).Append("\n");
            sb.Append("  Date: ").Append(Date).Append("\n");
            sb.Append("  EndDate: ").Append(EndDate).Append("\n");
            sb.Append("  ExtensionDate: ").Append(ExtensionDate).Append("\n");
            sb.Append("  RepeatFreq: ").Append(RepeatFreq).Append("\n");
            sb.Append("  Skip: ").Append(Skip).Append("\n");
            sb.Append("  Active: ").Append(Active).Append("\n");
            sb.Append("  Order: ").Append(Order).Append("\n");
            sb.Append("  Notes: ").Append(Notes).Append("\n");
            sb.Append("  ObjectGroupId: ").Append(ObjectGroupId).Append("\n");
            sb.Append("  ObjectGroupOrder: ").Append(ObjectGroupOrder).Append("\n");
            sb.Append("  ObjectGroupTitle: ").Append(ObjectGroupTitle).Append("\n");
            sb.Append("  PaidDates: ").Append(PaidDates).Append("\n");
            sb.Append("  PayDates: ").Append(PayDates).Append("\n");
            sb.Append("  NextExpectedMatch: ").Append(NextExpectedMatch).Append("\n");
            sb.Append("  NextExpectedMatchDiff: ").Append(NextExpectedMatchDiff).Append("\n");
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
            return Equals(input as BillProperties);
        }

        /// <summary>
        /// Returns true if BillProperties instances are equal
        /// </summary>
        /// <param name="input">Instance of BillProperties to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(BillProperties input)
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
                    Name == input.Name ||
					Name.Equals(input.Name)
                ) &&
                (
                    ObjectHasCurrencySetting == input.ObjectHasCurrencySetting ||
                    ObjectHasCurrencySetting.Equals(input.ObjectHasCurrencySetting)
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
                    (PrimaryCurrencyId != null &&
                    PrimaryCurrencyId.Equals(input.PrimaryCurrencyId))
                ) &&
                (
                    PrimaryCurrencyName == input.PrimaryCurrencyName ||
                    (PrimaryCurrencyName != null &&
                    PrimaryCurrencyName.Equals(input.PrimaryCurrencyName))
                ) &&
                (
                    PrimaryCurrencyCode == input.PrimaryCurrencyCode ||
                    (PrimaryCurrencyCode != null &&
                    PrimaryCurrencyCode.Equals(input.PrimaryCurrencyCode))
                ) &&
                (
                    PrimaryCurrencySymbol == input.PrimaryCurrencySymbol ||
                    (PrimaryCurrencySymbol != null &&
                    PrimaryCurrencySymbol.Equals(input.PrimaryCurrencySymbol))
                ) &&
                (
                    PrimaryCurrencyDecimalPlaces == input.PrimaryCurrencyDecimalPlaces ||
                    PrimaryCurrencyDecimalPlaces.Equals(input.PrimaryCurrencyDecimalPlaces)
                ) &&
                (
                    AmountMin == input.AmountMin ||
					AmountMin.Equals(input.AmountMin)
                ) &&
                (
                    PcAmountMin == input.PcAmountMin ||
					PcAmountMin.Equals(input.PcAmountMin)
                ) &&
                (
                    AmountMax == input.AmountMax ||
					AmountMax.Equals(input.AmountMax)
                ) &&
                (
                    PcAmountMax == input.PcAmountMax ||
					PcAmountMax.Equals(input.PcAmountMax)
                ) &&
                (
                    AmountAvg == input.AmountAvg ||
					AmountAvg.Equals(input.AmountAvg)
                ) &&
                (
                    PcAmountAvg == input.PcAmountAvg ||
					PcAmountAvg.Equals(input.PcAmountAvg)
                ) &&
                (
                    Date == input.Date ||
					Date.Equals(input.Date)
                ) &&
                (
                    EndDate == input.EndDate ||
					EndDate.Equals(input.EndDate)
                ) &&
                (
                    ExtensionDate == input.ExtensionDate ||
					ExtensionDate.Equals(input.ExtensionDate)
                ) &&
                (
                    RepeatFreq == input.RepeatFreq ||
                    RepeatFreq.Equals(input.RepeatFreq)
                ) &&
                (
                    Skip == input.Skip ||
                    Skip.Equals(input.Skip)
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
                    Notes == input.Notes ||
                    (Notes != null &&
                    Notes.Equals(input.Notes))
                ) &&
                (
                    ObjectGroupId == input.ObjectGroupId ||
                    (ObjectGroupId != null &&
                    ObjectGroupId.Equals(input.ObjectGroupId))
                ) &&
                (
                    ObjectGroupOrder == input.ObjectGroupOrder ||
                    (ObjectGroupOrder != null &&
                    ObjectGroupOrder.Equals(input.ObjectGroupOrder))
                ) &&
                (
                    ObjectGroupTitle == input.ObjectGroupTitle ||
                    (ObjectGroupTitle != null &&
                    ObjectGroupTitle.Equals(input.ObjectGroupTitle))
                ) &&
                (
                    PaidDates == input.PaidDates ||
                    PaidDates != null &&
                    input.PaidDates != null &&
                    PaidDates.SequenceEqual(input.PaidDates)
                ) &&
                (
                    PayDates == input.PayDates ||
                    PayDates != null &&
                    input.PayDates != null &&
                    PayDates.SequenceEqual(input.PayDates)
                ) &&
                (
                    NextExpectedMatch == input.NextExpectedMatch ||
                    (NextExpectedMatch != null &&
                    NextExpectedMatch.Equals(input.NextExpectedMatch))
                ) &&
                (
                    NextExpectedMatchDiff == input.NextExpectedMatchDiff ||
                    (NextExpectedMatchDiff != null &&
                    NextExpectedMatchDiff.Equals(input.NextExpectedMatchDiff))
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
				hashCode = (hashCode * 59) + (Name?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + ObjectHasCurrencySetting.GetHashCode();
				hashCode = (hashCode * 59) + (CurrencyId?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (CurrencyName?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (CurrencyCode?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (CurrencySymbol?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + CurrencyDecimalPlaces.GetHashCode();
                if (PrimaryCurrencyId != null)
                {
                    hashCode = (hashCode * 59) + (PrimaryCurrencyId?.GetHashCode() ?? 0);
                }
                if (PrimaryCurrencyName != null)
                {
                    hashCode = (hashCode * 59) + (PrimaryCurrencyName?.GetHashCode() ?? 0);
                }
                if (PrimaryCurrencyCode != null)
                {
                    hashCode = (hashCode * 59) + (PrimaryCurrencyCode?.GetHashCode() ?? 0);
                }
                if (PrimaryCurrencySymbol != null)
                {
                    hashCode = (hashCode * 59) + (PrimaryCurrencySymbol?.GetHashCode() ?? 0);
                }
                hashCode = (hashCode * 59) + PrimaryCurrencyDecimalPlaces.GetHashCode();
				hashCode = (hashCode * 59) + (AmountMin?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (PcAmountMin?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (AmountMax?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (PcAmountMax?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (AmountAvg?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (PcAmountAvg?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + Date.GetHashCode();
				hashCode = (hashCode * 59) + (EndDate?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (ExtensionDate?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + (RepeatFreq?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + Skip.GetHashCode();
                hashCode = (hashCode * 59) + Active.GetHashCode();
                hashCode = (hashCode * 59) + Order.GetHashCode();
                if (Notes != null)
                {
                    hashCode = (hashCode * 59) + (Notes?.GetHashCode() ?? 0);
                }
                if (ObjectGroupId != null)
                {
                    hashCode = (hashCode * 59) + (ObjectGroupId?.GetHashCode() ?? 0);
                }
                if (ObjectGroupOrder != null)
                {
                    hashCode = (hashCode * 59) + (ObjectGroupOrder?.GetHashCode() ?? 0);
                }
                if (ObjectGroupTitle != null)
                {
                    hashCode = (hashCode * 59) + (ObjectGroupTitle?.GetHashCode() ?? 0);
                }
				hashCode = (hashCode * 59) + (PaidDates?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (PayDates?.GetHashCode() ?? 0);
                if (NextExpectedMatch != null)
                {
                    hashCode = (hashCode * 59) + (NextExpectedMatch?.GetHashCode() ?? 0);
                }
                if (NextExpectedMatchDiff != null)
                {
                    hashCode = (hashCode * 59) + (NextExpectedMatchDiff?.GetHashCode() ?? 0);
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
