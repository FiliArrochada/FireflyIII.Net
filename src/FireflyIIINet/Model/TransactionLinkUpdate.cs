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
    /// TransactionLinkUpdate. The server needs LinkTypeId, InwardId and OutwardId on every update (it fails with 500 without them), and clears the notes unless Notes is sent again.
    /// </summary>
    [DataContract(Name = "TransactionLinkUpdate")]
    public partial class TransactionLinkUpdate : IEquatable<TransactionLinkUpdate>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TransactionLinkUpdate" /> class.
        /// </summary>
        /// <param name="linkTypeId">The link type ID to use. Use this field OR use the link_type_name field..</param>
        /// <param name="linkTypeName">The link type name to use. Use this field OR use the link_type_id field..</param>
        /// <param name="inwardId">The inward transaction transaction_journal_id for the link. This becomes the &#39;is paid by&#39; transaction of the set..</param>
        /// <param name="outwardId">The outward transaction transaction_journal_id for the link. This becomes the &#39;pays for&#39; transaction of the set..</param>
        /// <param name="notes">Optional. Some notes. If you submit an empty string the current notes will be removed.</param>
        public TransactionLinkUpdate(string? linkTypeId = default(string), string? linkTypeName = default(string), string? inwardId = default(string), string? outwardId = default(string), string? notes = default(string))
        {
            LinkTypeId = linkTypeId;
            LinkTypeName = linkTypeName;
            InwardId = inwardId;
            OutwardId = outwardId;
            Notes = notes;
        }

        /// <summary>
        /// The link type ID to use. Use this field OR use the link_type_name field.
        /// </summary>
        /// <value>The link type ID to use. Use this field OR use the link_type_name field.</value>
        /// <example>5</example>
        [DataMember(Name = "link_type_id", EmitDefaultValue = false)]
        [JsonPropertyName("link_type_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string LinkTypeId { get; set; }

        /// <summary>
        /// The link type name to use. Use this field OR use the link_type_id field.
        /// </summary>
        /// <value>The link type name to use. Use this field OR use the link_type_id field.</value>
        /// <example>Is paid by</example>
        [DataMember(Name = "link_type_name", EmitDefaultValue = false)]
        [JsonPropertyName("link_type_name")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string LinkTypeName { get; set; }

        /// <summary>
        /// The inward transaction transaction_journal_id for the link. This becomes the &#39;is paid by&#39; transaction of the set.
        /// </summary>
        /// <value>The inward transaction transaction_journal_id for the link. This becomes the &#39;is paid by&#39; transaction of the set.</value>
        /// <example>131</example>
        [DataMember(Name = "inward_id", EmitDefaultValue = false)]
        [JsonPropertyName("inward_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string InwardId { get; set; }

        /// <summary>
        /// The outward transaction transaction_journal_id for the link. This becomes the &#39;pays for&#39; transaction of the set.
        /// </summary>
        /// <value>The outward transaction transaction_journal_id for the link. This becomes the &#39;pays for&#39; transaction of the set.</value>
        /// <example>131</example>
        [DataMember(Name = "outward_id", EmitDefaultValue = false)]
        [JsonPropertyName("outward_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string OutwardId { get; set; }

        /// <summary>
        /// Optional. Some notes. If you submit an empty string the current notes will be removed
        /// Unlike the other updates, the server also removes the notes when the key is left out, which
        /// null does: to keep the notes, send them again.
        /// </summary>
        /// <value>Optional. Some notes. If you submit an empty string the current notes will be removed</value>
        /// <example>Some example notes</example>
        [DataMember(Name = "notes", EmitDefaultValue = false)]
        [JsonPropertyName("notes")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Notes { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class TransactionLinkUpdate {\n");
            sb.Append("  LinkTypeId: ").Append(LinkTypeId).Append("\n");
            sb.Append("  LinkTypeName: ").Append(LinkTypeName).Append("\n");
            sb.Append("  InwardId: ").Append(InwardId).Append("\n");
            sb.Append("  OutwardId: ").Append(OutwardId).Append("\n");
            sb.Append("  Notes: ").Append(Notes).Append("\n");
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
            return Equals(input as TransactionLinkUpdate);
        }

        /// <summary>
        /// Returns true if TransactionLinkUpdate instances are equal
        /// </summary>
        /// <param name="input">Instance of TransactionLinkUpdate to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(TransactionLinkUpdate input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    LinkTypeId == input.LinkTypeId ||
					LinkTypeId.Equals(input.LinkTypeId)
                ) && 
                (
                    LinkTypeName == input.LinkTypeName ||
					LinkTypeName.Equals(input.LinkTypeName)
                ) && 
                (
                    InwardId == input.InwardId ||
					InwardId.Equals(input.InwardId)
                ) && 
                (
                    OutwardId == input.OutwardId ||
					OutwardId.Equals(input.OutwardId)
                ) && 
                (
                    Notes == input.Notes ||
                    (Notes != null &&
                    Notes.Equals(input.Notes))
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
				hashCode = (hashCode * 59) + (LinkTypeId?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (LinkTypeName?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (InwardId?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (OutwardId?.GetHashCode() ?? 0);
                if (Notes != null)
                {
                    hashCode = (hashCode * 59) + (Notes?.GetHashCode() ?? 0);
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
