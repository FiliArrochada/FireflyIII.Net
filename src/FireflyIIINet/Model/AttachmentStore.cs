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
    /// AttachmentStore
    /// </summary>
    [DataContract(Name = "AttachmentStore")]
    public partial class AttachmentStore : IEquatable<AttachmentStore>, IValidatableObject
    {

        /// <summary>
        /// Gets or Sets AttachableType
        /// </summary>
        [DataMember(Name = "attachable_type", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("attachable_type")]
        public AttachableType AttachableType { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="AttachmentStore" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AttachmentStore() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AttachmentStore" /> class.
        /// </summary>
        /// <param name="filename">filename (required).</param>
        /// <param name="attachableType">attachableType (required).</param>
        /// <param name="attachableId">ID of the model this attachment is linked to. (required).</param>
        /// <param name="title">title.</param>
        /// <param name="notes">notes.</param>
        public AttachmentStore(string filename = default(string), AttachableType attachableType = default(AttachableType), string attachableId = default(string), string? title = default(string), string? notes = default(string))
        {
            // to ensure "filename" is required (not null)
            if (filename == null)
            {
                throw new ArgumentNullException("filename is a required property for AttachmentStore and cannot be null");
            }
            Filename = filename;
            AttachableType = attachableType;
            // to ensure "attachableId" is required (not null)
            if (attachableId == null)
            {
                throw new ArgumentNullException("attachableId is a required property for AttachmentStore and cannot be null");
            }
            AttachableId = attachableId;
            Title = title;
            Notes = notes;
        }

        /// <summary>
        /// Gets or Sets Filename
        /// </summary>
        /// <example>file.pdf</example>
        [DataMember(Name = "filename", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("filename")]
        public string Filename { get; set; }

        /// <summary>
        /// ID of the model this attachment is linked to.
        /// </summary>
        /// <value>ID of the model this attachment is linked to.</value>
        /// <example>134</example>
        [DataMember(Name = "attachable_id", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("attachable_id")]
        public string AttachableId { get; set; }

        /// <summary>
        /// Gets or Sets Title
        /// </summary>
        /// <example>Some PDF file</example>
        [DataMember(Name = "title", EmitDefaultValue = false)]
        [JsonPropertyName("title")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Title { get; set; }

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
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class AttachmentStore {\n");
            sb.Append("  Filename: ").Append(Filename).Append("\n");
            sb.Append("  AttachableType: ").Append(AttachableType).Append("\n");
            sb.Append("  AttachableId: ").Append(AttachableId).Append("\n");
            sb.Append("  Title: ").Append(Title).Append("\n");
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
            return Equals(input as AttachmentStore);
        }

        /// <summary>
        /// Returns true if AttachmentStore instances are equal
        /// </summary>
        /// <param name="input">Instance of AttachmentStore to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AttachmentStore input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    Filename == input.Filename ||
					Filename.Equals(input.Filename)
                ) && 
                (
                    AttachableType == input.AttachableType ||
                    AttachableType.Equals(input.AttachableType)
                ) && 
                (
                    AttachableId == input.AttachableId ||
					AttachableId.Equals(input.AttachableId)
                ) && 
                (
                    Title == input.Title ||
					Title.Equals(input.Title)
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
				hashCode = (hashCode * 59) + (Filename?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + AttachableType.GetHashCode();
				hashCode = (hashCode * 59) + (AttachableId?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Title?.GetHashCode() ?? 0);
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
