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
    /// RecurrenceProperties
    /// </summary>
    [DataContract(Name = "RecurrenceProperties")]
    public partial class RecurrenceProperties : IEquatable<RecurrenceProperties>, IValidatableObject
    {

        /// <summary>
        /// Gets or Sets Type
        /// </summary>
        [DataMember(Name = "type", EmitDefaultValue = true)]
        [JsonPropertyName("type")]
        public RecurrenceTransactionType? Type { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="RecurrenceProperties" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected RecurrenceProperties() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="RecurrenceProperties" /> class.
        /// </summary>
        /// <param name="type">type.</param>
        /// <param name="title">title.</param>
        /// <param name="description">Not to be confused with the description of the actual transaction(s) being created..</param>
        /// <param name="firstDate">First time the recurring transaction will fire. Must be after today..</param>
        /// <param name="repeatUntil">Date until the recurring transaction can fire. Use either this field or repetitions..</param>
        /// <param name="nrOfRepetitions">Max number of created transactions. Use either this field or repeat_until..</param>
        /// <param name="applyRules">Whether or not to fire the rules after the creation of a transaction..</param>
        /// <param name="active">If the recurrence is even active..</param>
        /// <param name="notes">notes.</param>
        /// <param name="repetitions">repetitions.</param>
        /// <param name="transactions">transactions.</param>
        public RecurrenceProperties(RecurrenceTransactionType? type = default(RecurrenceTransactionType?), string? title = default(string), string? description = default(string), DateTime? firstDate = default(DateTime?), DateTime? repeatUntil = default(DateTime?), int? nrOfRepetitions = default(int?), bool applyRules = default(bool), bool active = default(bool), string? notes = default(string), List<RecurrenceRepetition>? repetitions = default(List<RecurrenceRepetition>), List<RecurrenceTransaction>? transactions = default(List<RecurrenceTransaction>))
        {
            Type = type;
            Title = title;
            Description = description;
            FirstDate = firstDate ?? default(DateTime);
            RepeatUntil = repeatUntil;
            NrOfRepetitions = nrOfRepetitions;
            ApplyRules = applyRules;
            Active = active;
            Notes = notes;
            Repetitions = repetitions;
            Transactions = transactions;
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
        /// Gets or Sets Title
        /// </summary>
        /// <example>Rent</example>
        [DataMember(Name = "title", EmitDefaultValue = true)]
        [JsonPropertyName("title")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Title { get; set; }

        /// <summary>
        /// Not to be confused with the description of the actual transaction(s) being created.
        /// </summary>
        /// <value>Not to be confused with the description of the actual transaction(s) being created.</value>
        /// <example>Recurring transaction for the monthly rent</example>
        [DataMember(Name = "description", EmitDefaultValue = true)]
        [JsonPropertyName("description")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Description { get; set; }

        /// <summary>
        /// First time the recurring transaction will fire. Must be after today.
        /// </summary>
        /// <value>First time the recurring transaction will fire. Must be after today.</value>
        /// <example>Mon Sep 17 01:00:00 WEST 2018</example>
        [DataMember(Name = "first_date", EmitDefaultValue = true)]
        [JsonPropertyName("first_date")]
        [JsonConverter(typeof(OpenAPIDateConverter))]
        public DateTime FirstDate { get; set; }

        /// <summary>
        /// Last time the recurring transaction has fired.
        /// </summary>
        /// <value>Last time the recurring transaction has fired.</value>
        /// <example>Mon Sep 17 01:00:00 WEST 2018</example>
        [DataMember(Name = "latest_date", EmitDefaultValue = false)]
        [JsonPropertyName("latest_date")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [JsonConverter(typeof(OpenAPIDateConverter))]
        [JsonInclude]
        public DateTime? LatestDate { get; private set; }

        /// <summary>
        /// Returns false as LatestDate should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeLatestDate()
        {
            return false;
        }
        /// <summary>
        /// Date until the recurring transaction can fire. Use either this field or repetitions.
        /// </summary>
        /// <value>Date until the recurring transaction can fire. Use either this field or repetitions.</value>
        /// <example>Mon Sep 17 01:00:00 WEST 2018</example>
        [DataMember(Name = "repeat_until", EmitDefaultValue = false)]
        [JsonPropertyName("repeat_until")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [JsonConverter(typeof(OpenAPIDateConverter))]
        public DateTime? RepeatUntil { get; set; }

        /// <summary>
        /// Max number of created transactions. Use either this field or repeat_until.
        /// </summary>
        /// <value>Max number of created transactions. Use either this field or repeat_until.</value>
        /// <example>5</example>
        [DataMember(Name = "nr_of_repetitions", EmitDefaultValue = false)]
        [JsonPropertyName("nr_of_repetitions")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public int? NrOfRepetitions { get; set; }

        /// <summary>
        /// Whether or not to fire the rules after the creation of a transaction.
        /// </summary>
        /// <value>Whether or not to fire the rules after the creation of a transaction.</value>
        /// <example>true</example>
        [DataMember(Name = "apply_rules", EmitDefaultValue = true)]
        [JsonPropertyName("apply_rules")]
        public bool ApplyRules { get; set; }

        /// <summary>
        /// If the recurrence is even active.
        /// </summary>
        /// <value>If the recurrence is even active.</value>
        /// <example>true</example>
        [DataMember(Name = "active", EmitDefaultValue = true)]
        [JsonPropertyName("active")]
        public bool Active { get; set; }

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
        /// Gets or Sets Repetitions
        /// </summary>
        [DataMember(Name = "repetitions", EmitDefaultValue = true)]
        [JsonPropertyName("repetitions")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public List<RecurrenceRepetition> Repetitions { get; set; }

        /// <summary>
        /// Gets or Sets Transactions
        /// </summary>
        [DataMember(Name = "transactions", EmitDefaultValue = true)]
        [JsonPropertyName("transactions")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public List<RecurrenceTransaction> Transactions { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class RecurrenceProperties {\n");
            sb.Append("  CreatedAt: ").Append(CreatedAt).Append("\n");
            sb.Append("  UpdatedAt: ").Append(UpdatedAt).Append("\n");
            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  Title: ").Append(Title).Append("\n");
            sb.Append("  Description: ").Append(Description).Append("\n");
            sb.Append("  FirstDate: ").Append(FirstDate).Append("\n");
            sb.Append("  LatestDate: ").Append(LatestDate).Append("\n");
            sb.Append("  RepeatUntil: ").Append(RepeatUntil).Append("\n");
            sb.Append("  NrOfRepetitions: ").Append(NrOfRepetitions).Append("\n");
            sb.Append("  ApplyRules: ").Append(ApplyRules).Append("\n");
            sb.Append("  Active: ").Append(Active).Append("\n");
            sb.Append("  Notes: ").Append(Notes).Append("\n");
            sb.Append("  Repetitions: ").Append(Repetitions).Append("\n");
            sb.Append("  Transactions: ").Append(Transactions).Append("\n");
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
            return Equals(input as RecurrenceProperties);
        }

        /// <summary>
        /// Returns true if RecurrenceProperties instances are equal
        /// </summary>
        /// <param name="input">Instance of RecurrenceProperties to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(RecurrenceProperties input)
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
                    Type == input.Type ||
                    Type.Equals(input.Type)
                ) && 
                (
                    Title == input.Title ||
					Title.Equals(input.Title)
                ) && 
                (
                    Description == input.Description ||
					Description.Equals(input.Description)
                ) && 
                (
                    FirstDate == input.FirstDate ||
					FirstDate.Equals(input.FirstDate)
                ) && 
                (
                    LatestDate == input.LatestDate ||
                    (LatestDate != null &&
                    LatestDate.Equals(input.LatestDate))
                ) && 
                (
                    RepeatUntil == input.RepeatUntil ||
                    (RepeatUntil != null &&
                    RepeatUntil.Equals(input.RepeatUntil))
                ) && 
                (
                    NrOfRepetitions == input.NrOfRepetitions ||
                    (NrOfRepetitions != null &&
                    NrOfRepetitions.Equals(input.NrOfRepetitions))
                ) && 
                (
                    ApplyRules == input.ApplyRules ||
                    ApplyRules.Equals(input.ApplyRules)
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
                    Repetitions == input.Repetitions ||
                    Repetitions != null &&
                    input.Repetitions != null &&
                    Repetitions.SequenceEqual(input.Repetitions)
                ) && 
                (
                    Transactions == input.Transactions ||
                    Transactions != null &&
                    input.Transactions != null &&
                    Transactions.SequenceEqual(input.Transactions)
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
                hashCode = (hashCode * 59) + (Type?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Title?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Description?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + FirstDate.GetHashCode();
                if (LatestDate != null)
                {
                    hashCode = (hashCode * 59) + (LatestDate?.GetHashCode() ?? 0);
                }
                if (RepeatUntil != null)
                {
                    hashCode = (hashCode * 59) + (RepeatUntil?.GetHashCode() ?? 0);
                }
                if (NrOfRepetitions != null)
                {
                    hashCode = (hashCode * 59) + (NrOfRepetitions?.GetHashCode() ?? 0);
                }
                hashCode = (hashCode * 59) + ApplyRules.GetHashCode();
                hashCode = (hashCode * 59) + Active.GetHashCode();
                if (Notes != null)
                {
                    hashCode = (hashCode * 59) + (Notes?.GetHashCode() ?? 0);
                }
				hashCode = (hashCode * 59) + (Repetitions?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Transactions?.GetHashCode() ?? 0);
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
