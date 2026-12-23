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
    /// PiggyBankProperties
    /// </summary>
    [DataContract(Name = "PiggyBankProperties")]
    public partial class PiggyBankProperties : IEquatable<PiggyBankProperties>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PiggyBankProperties" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected PiggyBankProperties() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="PiggyBankProperties" /> class.
        /// </summary>
        /// <param name="name">name (required).</param>
        /// <param name="startDate">The date you started with this piggy bank..</param>
        /// <param name="targetDate">The date you intend to finish saving money..</param>
        /// <param name="order">order.</param>
        /// <param name="notes">notes.</param>
        /// <param name="objectGroupId">The group ID of the group this object is part of. NULL if no group..</param>
        /// <param name="objectGroupTitle">The name of the group. NULL if no group..</param>
        /// <param name="accounts">accounts.</param>
        /// <param name="currencyId">The currency ID of the currency associated with this object..</param>
        /// <param name="currencyName">The currency name of the currency associated with this object..</param>
        /// <param name="currencyCode">The currency code of the currency associated with this object..</param>
        /// <param name="targetAmount">targetAmount (required).</param>
        /// <param name="pcTargetAmount">The target amount in the primary currency of the administration..</param>
        /// <param name="currentAmount">currentAmount.</param>
        /// <param name="pcCurrentAmount">The current amount in the primary currency of the administration..</param>
        /// <param name="leftToSave">leftToSave.</param>
        /// <param name="pcLeftToSave">pcLeftToSave.</param>
        public PiggyBankProperties(string name = default(string), DateTime? startDate = default(DateTime?), DateTime? targetDate = default(DateTime?), int order = default(int), string? notes = default(string), string? objectGroupId = default(string), string? objectGroupTitle = default(string), List<PiggyBankAccountRead>? accounts = default(List<PiggyBankAccountRead>), string? currencyId = default(string), string? currencyName = default(string), string? currencyCode = default(string), string? targetAmount = default(string), string? pcTargetAmount = default(string), string? currentAmount = default(string), string? pcCurrentAmount = default(string), string? leftToSave = default(string), string? pcLeftToSave = default(string))
        {
            // to ensure "name" is required (not null)
            if (name == null)
            {
                throw new ArgumentNullException("name is a required property for PiggyBankProperties and cannot be null");
            }
            Name = name;
            TargetAmount = targetAmount;
            StartDate = startDate ?? default(DateTime);
            TargetDate = targetDate;
            Order = order;
            Notes = notes;
            ObjectGroupId = objectGroupId;
            ObjectGroupTitle = objectGroupTitle;
            Accounts = accounts;
            CurrencyId = currencyId;
            CurrencyName = currencyName;
            CurrencyCode = currencyCode;
            PcTargetAmount = pcTargetAmount;
            CurrentAmount = currentAmount;
            PcCurrentAmount = pcCurrentAmount;
            LeftToSave = leftToSave;
            PcLeftToSave = pcLeftToSave;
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
        /// Gets or Sets Name
        /// </summary>
        /// <example>New digital camera</example>
        [DataMember(Name = "name", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("name")]
        public string Name { get; set; }

        /// <summary>
        /// The percentage of the target amount that has been saved, if a target amount is set.
        /// </summary>
        /// <value>The percentage of the target amount that has been saved, if a target amount is set.</value>
        /// <example>12</example>
        [DataMember(Name = "percentage", EmitDefaultValue = false)]
        [JsonPropertyName("percentage")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [JsonInclude]
        public int? Percentage { get; private set; }

        /// <summary>
        /// Returns false as Percentage should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializePercentage()
        {
            return false;
        }
        /// <summary>
        /// The date you started with this piggy bank.
        /// </summary>
        /// <value>The date you started with this piggy bank.</value>
        /// <example>2018-09-17T12:46:47+01:00</example>
        [DataMember(Name = "start_date", EmitDefaultValue = true)]
        [JsonPropertyName("start_date")]
        public DateTime StartDate { get; set; }

        /// <summary>
        /// The date you intend to finish saving money.
        /// </summary>
        /// <value>The date you intend to finish saving money.</value>
        /// <example>2018-09-17T12:46:47+01:00</example>
        [DataMember(Name = "target_date", EmitDefaultValue = false)]
        [JsonPropertyName("target_date")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public DateTime? TargetDate { get; set; }

        /// <summary>
        /// Gets or Sets Order
        /// </summary>
        /// <example>5</example>
        [DataMember(Name = "order", EmitDefaultValue = true)]
        [JsonPropertyName("order")]
        public int Order { get; set; }

        /// <summary>
        /// Gets or Sets Active
        /// </summary>
        /// <example>true</example>
        [DataMember(Name = "active", EmitDefaultValue = true)]
        [JsonPropertyName("active")]
        [JsonInclude]
        public bool Active { get; private set; }

        /// <summary>
        /// Returns false as Active should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeActive()
        {
            return false;
        }
        /// <summary>
        /// Gets or Sets Notes
        /// </summary>
        /// <example>Some notes</example>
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
        /// Gets or Sets Accounts
        /// </summary>
        [DataMember(Name = "accounts", EmitDefaultValue = true)]
        [JsonPropertyName("accounts")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public List<PiggyBankAccountRead> Accounts { get; set; }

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
        /// Gets or Sets TargetAmount
        /// </summary>
        /// <example>123.45</example>
        [DataMember(Name = "target_amount", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("target_amount")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string TargetAmount { get; set; }

        /// <summary>
        /// The target amount in the primary currency of the administration.
        /// </summary>
        /// <value>The target amount in the primary currency of the administration.</value>
        /// <example>123.45</example>
        [DataMember(Name = "pc_target_amount", EmitDefaultValue = false)]
        [JsonPropertyName("pc_target_amount")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string PcTargetAmount { get; set; }

        /// <summary>
        /// Gets or Sets CurrentAmount
        /// </summary>
        /// <example>123.45</example>
        [DataMember(Name = "current_amount", EmitDefaultValue = true)]
        [JsonPropertyName("current_amount")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string CurrentAmount { get; set; }

        /// <summary>
        /// The current amount in the primary currency of the administration.
        /// </summary>
        /// <value>The current amount in the primary currency of the administration.</value>
        /// <example>123.45</example>
        [DataMember(Name = "pc_current_amount", EmitDefaultValue = true)]
        [JsonPropertyName("pc_current_amount")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string PcCurrentAmount { get; set; }

        /// <summary>
        /// Gets or Sets LeftToSave
        /// </summary>
        /// <example>700.00</example>
        [DataMember(Name = "left_to_save", EmitDefaultValue = false)]
        [JsonPropertyName("left_to_save")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string LeftToSave { get; set; }

        /// <summary>
        /// Gets or Sets PcLeftToSave
        /// </summary>
        /// <example>700.00</example>
        [DataMember(Name = "pc_left_to_save", EmitDefaultValue = false)]
        [JsonPropertyName("pc_left_to_save")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string PcLeftToSave { get; set; }

        /// <summary>
        /// Gets or Sets SavePerMonth
        /// </summary>
        /// <example>12.45</example>
        [DataMember(Name = "save_per_month", EmitDefaultValue = false)]
        [JsonPropertyName("save_per_month")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [JsonInclude]
        public string SavePerMonth { get; private set; }

        /// <summary>
        /// Returns false as SavePerMonth should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeSavePerMonth()
        {
            return false;
        }
        /// <summary>
        /// Gets or Sets PcSavePerMonth
        /// </summary>
        /// <example>12.45</example>
        [DataMember(Name = "pc_save_per_month", EmitDefaultValue = false)]
        [JsonPropertyName("pc_save_per_month")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [JsonInclude]
        public string PcSavePerMonth { get; private set; }

        /// <summary>
        /// Returns false as PcSavePerMonth should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializePcSavePerMonth()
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
            sb.Append("class PiggyBankProperties {\n");
            sb.Append("  CreatedAt: ").Append(CreatedAt).Append("\n");
            sb.Append("  UpdatedAt: ").Append(UpdatedAt).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Percentage: ").Append(Percentage).Append("\n");
            sb.Append("  StartDate: ").Append(StartDate).Append("\n");
            sb.Append("  TargetDate: ").Append(TargetDate).Append("\n");
            sb.Append("  Order: ").Append(Order).Append("\n");
            sb.Append("  Active: ").Append(Active).Append("\n");
            sb.Append("  Notes: ").Append(Notes).Append("\n");
            sb.Append("  ObjectGroupId: ").Append(ObjectGroupId).Append("\n");
            sb.Append("  ObjectGroupOrder: ").Append(ObjectGroupOrder).Append("\n");
            sb.Append("  ObjectGroupTitle: ").Append(ObjectGroupTitle).Append("\n");
            sb.Append("  Accounts: ").Append(Accounts).Append("\n");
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
            sb.Append("  TargetAmount: ").Append(TargetAmount).Append("\n");
            sb.Append("  PcTargetAmount: ").Append(PcTargetAmount).Append("\n");
            sb.Append("  CurrentAmount: ").Append(CurrentAmount).Append("\n");
            sb.Append("  PcCurrentAmount: ").Append(PcCurrentAmount).Append("\n");
            sb.Append("  LeftToSave: ").Append(LeftToSave).Append("\n");
            sb.Append("  PcLeftToSave: ").Append(PcLeftToSave).Append("\n");
            sb.Append("  SavePerMonth: ").Append(SavePerMonth).Append("\n");
            sb.Append("  PcSavePerMonth: ").Append(PcSavePerMonth).Append("\n");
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
            return Equals(input as PiggyBankProperties);
        }

        /// <summary>
        /// Returns true if PiggyBankProperties instances are equal
        /// </summary>
        /// <param name="input">Instance of PiggyBankProperties to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(PiggyBankProperties input)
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
                    Percentage == input.Percentage ||
                    (Percentage != null &&
                    Percentage.Equals(input.Percentage))
                ) &&
                (
                    StartDate == input.StartDate ||
					StartDate.Equals(input.StartDate)
                ) &&
                (
                    TargetDate == input.TargetDate ||
                    (TargetDate != null &&
                    TargetDate.Equals(input.TargetDate))
                ) &&
                (
                    Order == input.Order ||
                    Order.Equals(input.Order)
                ) &&
                (
                    Active == input.Active ||
                    Active.Equals(input.Active)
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
                    Accounts == input.Accounts ||
                    Accounts != null &&
                    input.Accounts != null &&
                    Accounts.SequenceEqual(input.Accounts)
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
                    TargetAmount == input.TargetAmount ||
                    (TargetAmount != null &&
                    TargetAmount.Equals(input.TargetAmount))
                ) &&
                (
                    PcTargetAmount == input.PcTargetAmount ||
                    (PcTargetAmount != null &&
                    PcTargetAmount.Equals(input.PcTargetAmount))
                ) &&
                (
                    CurrentAmount == input.CurrentAmount ||
					CurrentAmount.Equals(input.CurrentAmount)
                ) &&
                (
                    PcCurrentAmount == input.PcCurrentAmount ||
					PcCurrentAmount.Equals(input.PcCurrentAmount)
                ) &&
                (
                    LeftToSave == input.LeftToSave ||
                    (LeftToSave != null &&
                    LeftToSave.Equals(input.LeftToSave))
                ) &&
                (
                    PcLeftToSave == input.PcLeftToSave ||
                    (PcLeftToSave != null &&
                    PcLeftToSave.Equals(input.PcLeftToSave))
                ) &&
                (
                    SavePerMonth == input.SavePerMonth ||
                    (SavePerMonth != null &&
                    SavePerMonth.Equals(input.SavePerMonth))
                ) &&
                (
                    PcSavePerMonth == input.PcSavePerMonth ||
                    (PcSavePerMonth != null &&
                    PcSavePerMonth.Equals(input.PcSavePerMonth))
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
                if (Percentage != null)
                {
                    hashCode = (hashCode * 59) + (Percentage?.GetHashCode() ?? 0);
                }
				hashCode = (hashCode * 59) + StartDate.GetHashCode();
                if (TargetDate != null)
                {
                    hashCode = (hashCode * 59) + (TargetDate?.GetHashCode() ?? 0);
                }
                hashCode = (hashCode * 59) + Order.GetHashCode();
                hashCode = (hashCode * 59) + Active.GetHashCode();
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
                if (Accounts != null)
                {
                    hashCode = (hashCode * 59) + (Accounts?.GetHashCode() ?? 0);
                }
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
                if (TargetAmount != null)
                {
                    hashCode = (hashCode * 59) + (TargetAmount?.GetHashCode() ?? 0);
                }
                if (PcTargetAmount != null)
                {
                    hashCode = (hashCode * 59) + (PcTargetAmount?.GetHashCode() ?? 0);
                }
				hashCode = (hashCode * 59) + (CurrentAmount?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (PcCurrentAmount?.GetHashCode() ?? 0);
                if (LeftToSave != null)
                {
                    hashCode = (hashCode * 59) + (LeftToSave?.GetHashCode() ?? 0);
                }
                if (PcLeftToSave != null)
                {
                    hashCode = (hashCode * 59) + (PcLeftToSave?.GetHashCode() ?? 0);
                }
                if (SavePerMonth != null)
                {
                    hashCode = (hashCode * 59) + (SavePerMonth?.GetHashCode() ?? 0);
                }
                if (PcSavePerMonth != null)
                {
                    hashCode = (hashCode * 59) + (PcSavePerMonth?.GetHashCode() ?? 0);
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
