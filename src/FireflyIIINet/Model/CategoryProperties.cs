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
    /// CategoryProperties
    /// </summary>
    [DataContract(Name = "CategoryProperties")]
    public partial class CategoryProperties : IEquatable<CategoryProperties>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CategoryProperties" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CategoryProperties() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CategoryProperties" /> class.
        /// </summary>
        /// <param name="name">name (required).</param>
        /// <param name="notes">notes.</param>
        /// <param name="objectHasCurrencySetting">This object never has its own currency setting, so this value is always false..</param>
        /// <param name="color">The color of the category in HEX format. Firefly III does not use this field, but your app might..</param>
        /// <param name="lastActivity">Last activity of the category..</param>
        public CategoryProperties(string name = default(string), string? notes = default(string), bool objectHasCurrencySetting = default(bool), string? color = default(string), DateTime? lastActivity = default(DateTime?))
        {
            // to ensure "name" is required (not null)
            if (name == null)
            {
                throw new ArgumentNullException("name is a required property for CategoryProperties and cannot be null");
            }
            Name = name;
            Notes = notes;
            ObjectHasCurrencySetting = objectHasCurrencySetting;
            Color = color;
            LastActivity = lastActivity;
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
        /// <example>Lunch</example>
        [DataMember(Name = "name", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("name")]
        public string Name { get; set; }

        /// <summary>
        /// The color of the category in HEX format. Firefly III does not use this field, but your app might.
        /// </summary>
        /// <value>The color of the category in HEX format. Firefly III does not use this field, but your app might.</value>
        /// <example>FF0000</example>
        [DataMember(Name = "color", EmitDefaultValue = false)]
        [JsonPropertyName("color")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Color { get; set; }

        /// <summary>
        /// Last activity of the category.
        /// </summary>
        /// <value>Last activity of the category.</value>
        /// <example>2026-10-01T00:00:00+00:00</example>
        [DataMember(Name = "last_activity", EmitDefaultValue = false)]
        [JsonPropertyName("last_activity")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public DateTime? LastActivity { get; set; }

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
        /// This object never has its own currency setting, so this value is always false.
        /// </summary>
        /// <value>This object never has its own currency setting, so this value is always false.</value>
        /// <example>false</example>
        [DataMember(Name = "object_has_currency_setting", EmitDefaultValue = true)]
        [JsonPropertyName("object_has_currency_setting")]
        public bool ObjectHasCurrencySetting { get; set; }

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
        /// Amount(s) spent in the currencies in the database for this category. ONLY present when start and date are set.
        /// </summary>
        /// <value>Amount(s) spent in the currencies in the database for this category. ONLY present when start and date are set.</value>
        [DataMember(Name = "spent", EmitDefaultValue = true)]
        [JsonPropertyName("spent")]
        [JsonInclude]
        public List<ArrayEntryWithCurrencyAndSum> Spent { get; private set; }

        /// <summary>
        /// Returns false as Spent should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeSpent()
        {
            return false;
        }
        /// <summary>
        /// Amount(s) spent in the primary currency in the database for this category. ONLY present when start and date are set.
        /// </summary>
        /// <value>Amount(s) spent in the primary currency in the database for this category. ONLY present when start and date are set.</value>
        [DataMember(Name = "pc_spent", EmitDefaultValue = true)]
        [JsonPropertyName("pc_spent")]
        [JsonInclude]
        public List<ArrayEntryWithCurrencyAndSum> PcSpent { get; private set; }

        /// <summary>
        /// Returns false as PcSpent should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializePcSpent()
        {
            return false;
        }
        /// <summary>
        /// Amount(s) earned in the currencies in the database for this category. ONLY present when start and date are set.
        /// </summary>
        /// <value>Amount(s) earned in the currencies in the database for this category. ONLY present when start and date are set.</value>
        [DataMember(Name = "earned", EmitDefaultValue = true)]
        [JsonPropertyName("earned")]
        [JsonInclude]
        public List<ArrayEntryWithCurrencyAndSum> Earned { get; private set; }

        /// <summary>
        /// Returns false as Earned should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeEarned()
        {
            return false;
        }
        /// <summary>
        /// Amount(s) earned in the primary currency in the database for this category. ONLY present when start and date are set.
        /// </summary>
        /// <value>Amount(s) earned in the primary currency in the database for this category. ONLY present when start and date are set.</value>
        [DataMember(Name = "pc_earned", EmitDefaultValue = true)]
        [JsonPropertyName("pc_earned")]
        [JsonInclude]
        public List<ArrayEntryWithCurrencyAndSum> PcEarned { get; private set; }

        /// <summary>
        /// Returns false as PcEarned should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializePcEarned()
        {
            return false;
        }
        /// <summary>
        /// Amount(s) transferred in the currencies in the database for this category. ONLY present when start and date are set.
        /// </summary>
        /// <value>Amount(s) transferred in the currencies in the database for this category. ONLY present when start and date are set.</value>
        [DataMember(Name = "transferred", EmitDefaultValue = true)]
        [JsonPropertyName("transferred")]
        [JsonInclude]
        public List<ArrayEntryWithCurrencyAndSum> Transferred { get; private set; }

        /// <summary>
        /// Returns false as Transferred should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeTransferred()
        {
            return false;
        }
        /// <summary>
        /// Amount(s) transferred in primary currency in the database for this category. ONLY present when start and date are set.
        /// </summary>
        /// <value>Amount(s) transferred in primary currency in the database for this category. ONLY present when start and date are set.</value>
        [DataMember(Name = "pc_transferred", EmitDefaultValue = true)]
        [JsonPropertyName("pc_transferred")]
        [JsonInclude]
        public List<ArrayEntryWithCurrencyAndSum> PcTransferred { get; private set; }

        /// <summary>
        /// Returns false as PcTransferred should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializePcTransferred()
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
            sb.Append("class CategoryProperties {\n");
            sb.Append("  CreatedAt: ").Append(CreatedAt).Append("\n");
            sb.Append("  UpdatedAt: ").Append(UpdatedAt).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Color: ").Append(Color).Append("\n");
            sb.Append("  LastActivity: ").Append(LastActivity).Append("\n");
            sb.Append("  Notes: ").Append(Notes).Append("\n");
            sb.Append("  ObjectHasCurrencySetting: ").Append(ObjectHasCurrencySetting).Append("\n");
            sb.Append("  PrimaryCurrencyId: ").Append(PrimaryCurrencyId).Append("\n");
            sb.Append("  PrimaryCurrencyName: ").Append(PrimaryCurrencyName).Append("\n");
            sb.Append("  PrimaryCurrencyCode: ").Append(PrimaryCurrencyCode).Append("\n");
            sb.Append("  PrimaryCurrencySymbol: ").Append(PrimaryCurrencySymbol).Append("\n");
            sb.Append("  PrimaryCurrencyDecimalPlaces: ").Append(PrimaryCurrencyDecimalPlaces).Append("\n");
            sb.Append("  Spent: ").Append(Spent).Append("\n");
            sb.Append("  PcSpent: ").Append(PcSpent).Append("\n");
            sb.Append("  Earned: ").Append(Earned).Append("\n");
            sb.Append("  PcEarned: ").Append(PcEarned).Append("\n");
            sb.Append("  Transferred: ").Append(Transferred).Append("\n");
            sb.Append("  PcTransferred: ").Append(PcTransferred).Append("\n");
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
            return Equals(input as CategoryProperties);
        }

        /// <summary>
        /// Returns true if CategoryProperties instances are equal
        /// </summary>
        /// <param name="input">Instance of CategoryProperties to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CategoryProperties input)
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
                    Color == input.Color ||
                    (Color != null &&
                    Color.Equals(input.Color))
                ) &&
                (
                    LastActivity == input.LastActivity ||
                    (LastActivity != null &&
                    LastActivity.Equals(input.LastActivity))
                ) &&
                (
                    Notes == input.Notes ||
                    (Notes != null &&
                    Notes.Equals(input.Notes))
                ) &&
                (
                    ObjectHasCurrencySetting == input.ObjectHasCurrencySetting ||
                    ObjectHasCurrencySetting.Equals(input.ObjectHasCurrencySetting)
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
                    Spent == input.Spent ||
                    Spent != null &&
                    input.Spent != null &&
                    Spent.SequenceEqual(input.Spent)
                ) &&
                (
                    PcSpent == input.PcSpent ||
                    PcSpent != null &&
                    input.PcSpent != null &&
                    PcSpent.SequenceEqual(input.PcSpent)
                ) &&
                (
                    Earned == input.Earned ||
                    Earned != null &&
                    input.Earned != null &&
                    Earned.SequenceEqual(input.Earned)
                ) &&
                (
                    PcEarned == input.PcEarned ||
                    PcEarned != null &&
                    input.PcEarned != null &&
                    PcEarned.SequenceEqual(input.PcEarned)
                ) &&
                (
                    Transferred == input.Transferred ||
                    Transferred != null &&
                    input.Transferred != null &&
                    Transferred.SequenceEqual(input.Transferred)
                ) &&
                (
                    PcTransferred == input.PcTransferred ||
                    PcTransferred != null &&
                    input.PcTransferred != null &&
                    PcTransferred.SequenceEqual(input.PcTransferred)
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
                if (Color != null)
                {
                    hashCode = (hashCode * 59) + (Color?.GetHashCode() ?? 0);
                }
                if (LastActivity != null)
                {
                    hashCode = (hashCode * 59) + (LastActivity?.GetHashCode() ?? 0);
                }
                if (Notes != null)
                {
                    hashCode = (hashCode * 59) + (Notes?.GetHashCode() ?? 0);
                }
                hashCode = (hashCode * 59) + ObjectHasCurrencySetting.GetHashCode();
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
				hashCode = (hashCode * 59) + (Spent?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (PcSpent?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Earned?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (PcEarned?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Transferred?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (PcTransferred?.GetHashCode() ?? 0);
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
