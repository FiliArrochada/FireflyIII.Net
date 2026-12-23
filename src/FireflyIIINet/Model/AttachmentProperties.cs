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
    /// AttachmentProperties
    /// </summary>
    [DataContract(Name = "AttachmentProperties")]
    public partial class AttachmentProperties : IEquatable<AttachmentProperties>, IValidatableObject
    {

        /// <summary>
        /// Gets or Sets AttachableType
        /// </summary>
        [DataMember(Name = "attachable_type", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("attachable_type")]
        public AttachableType AttachableType { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="AttachmentProperties" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AttachmentProperties() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AttachmentProperties" /> class.
        /// </summary>
        /// <param name="attachableType">attachableType (required).</param>
        /// <param name="attachableId">ID of the model this attachment is linked to. (required).</param>
        /// <param name="md5">MD5 hash of the file for basic duplicate detection..</param>
        /// <param name="filename">filename (required).</param>
        /// <param name="downloadUrl">downloadUrl.</param>
        /// <param name="uploadUrl">uploadUrl.</param>
        /// <param name="title">title.</param>
        /// <param name="notes">notes.</param>
        /// <param name="hash">Hash of the file for basic duplicate detection. It&#39;s still md5 lol..</param>
        public AttachmentProperties(AttachableType attachableType = default(AttachableType), string attachableId = default(string), string? md5 = default(string), string filename = default(string), string? downloadUrl = default(string), string? uploadUrl = default(string), string? title = default(string), string? notes = default(string), string? hash = default(string))
        {
            AttachableType = attachableType;
            // to ensure "attachableId" is required (not null)
            if (attachableId == null)
            {
                throw new ArgumentNullException("attachableId is a required property for AttachmentProperties and cannot be null");
            }
            AttachableId = attachableId;
            // to ensure "filename" is required (not null)
            if (filename == null)
            {
                throw new ArgumentNullException("filename is a required property for AttachmentProperties and cannot be null");
            }
            Filename = filename;
            Md5 = md5;
            DownloadUrl = downloadUrl;
            UploadUrl = uploadUrl;
            Title = title;
            Notes = notes;
            Hash = hash;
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
        /// ID of the model this attachment is linked to.
        /// </summary>
        /// <value>ID of the model this attachment is linked to.</value>
        /// <example>134</example>
        [DataMember(Name = "attachable_id", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("attachable_id")]
        public string AttachableId { get; set; }

        /// <summary>
        /// MD5 hash of the file for basic duplicate detection.
        /// </summary>
        /// <value>MD5 hash of the file for basic duplicate detection.</value>
        /// <example>0c3f95f34370baa88f9fd9a671fea305</example>
        [DataMember(Name = "md5", EmitDefaultValue = true)]
        [JsonPropertyName("md5")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Md5 { get; set; }

        /// <summary>
        /// Hash of the file for basic duplicate detection. It&#39;s still md5 lol.
        /// </summary>
        /// <value>Hash of the file for basic duplicate detection. It&#39;s still md5 lol.</value>
        /// <example>0c3f95f34370baa88f9fd9a671fea305</example>
        [DataMember(Name = "hash", EmitDefaultValue = true)]
        [JsonPropertyName("hash")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Hash { get; set; }

        /// <summary>
        /// Gets or Sets Filename
        /// </summary>
        /// <example>file.pdf</example>
        [DataMember(Name = "filename", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("filename")]
        public string Filename { get; set; }

        /// <summary>
        /// Gets or Sets DownloadUrl
        /// </summary>
        /// <example>https://demo.firefly-iii.org/api/v1/attachments/191/download</example>
        [DataMember(Name = "download_url", EmitDefaultValue = true)]
        [JsonPropertyName("download_url")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string DownloadUrl { get; set; }

        /// <summary>
        /// Gets or Sets UploadUrl
        /// </summary>
        /// <example>https://demo.firefly-iii.org/api/v1/attachments/191/download</example>
        [DataMember(Name = "upload_url", EmitDefaultValue = true)]
        [JsonPropertyName("upload_url")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string UploadUrl { get; set; }

        /// <summary>
        /// Gets or Sets Title
        /// </summary>
        /// <example>Some PDF file</example>
        [DataMember(Name = "title", EmitDefaultValue = true)]
        [JsonPropertyName("title")]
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
        /// Gets or Sets Mime
        /// </summary>
        /// <example>application/pdf</example>
        [DataMember(Name = "mime", EmitDefaultValue = true)]
        [JsonPropertyName("mime")]
        [JsonInclude]
        public string Mime { get; private set; }

        /// <summary>
        /// Returns false as Mime should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeMime()
        {
            return false;
        }
        /// <summary>
        /// Gets or Sets Size
        /// </summary>
        /// <example>48211</example>
        [DataMember(Name = "size", EmitDefaultValue = true)]
        [JsonPropertyName("size")]
        [JsonInclude]
        public int Size { get; private set; }

        /// <summary>
        /// Returns false as Size should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeSize()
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
            sb.Append("class AttachmentProperties {\n");
            sb.Append("  CreatedAt: ").Append(CreatedAt).Append("\n");
            sb.Append("  UpdatedAt: ").Append(UpdatedAt).Append("\n");
            sb.Append("  AttachableType: ").Append(AttachableType).Append("\n");
            sb.Append("  AttachableId: ").Append(AttachableId).Append("\n");
            sb.Append("  Md5: ").Append(Md5).Append("\n");
            sb.Append("  Hash: ").Append(Hash).Append("\n");
            sb.Append("  Filename: ").Append(Filename).Append("\n");
            sb.Append("  DownloadUrl: ").Append(DownloadUrl).Append("\n");
            sb.Append("  UploadUrl: ").Append(UploadUrl).Append("\n");
            sb.Append("  Title: ").Append(Title).Append("\n");
            sb.Append("  Notes: ").Append(Notes).Append("\n");
            sb.Append("  Mime: ").Append(Mime).Append("\n");
            sb.Append("  Size: ").Append(Size).Append("\n");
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
            return Equals(input as AttachmentProperties);
        }

        /// <summary>
        /// Returns true if AttachmentProperties instances are equal
        /// </summary>
        /// <param name="input">Instance of AttachmentProperties to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AttachmentProperties input)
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
                    AttachableType == input.AttachableType ||
                    AttachableType.Equals(input.AttachableType)
                ) && 
                (
                    AttachableId == input.AttachableId ||
					AttachableId.Equals(input.AttachableId)
                ) && 
                (
                    Md5 == input.Md5 ||
					Md5.Equals(input.Md5)
                ) && 
                (
                    Hash == input.Hash ||
                    (Hash != null &&
                    Hash.Equals(input.Hash))
                ) && 
                (
                    Filename == input.Filename ||
					Filename.Equals(input.Filename)
                ) && 
                (
                    DownloadUrl == input.DownloadUrl ||
					DownloadUrl.Equals(input.DownloadUrl)
                ) && 
                (
                    UploadUrl == input.UploadUrl ||
					UploadUrl.Equals(input.UploadUrl)
                ) && 
                (
                    Title == input.Title ||
					Title.Equals(input.Title)
                ) && 
                (
                    Notes == input.Notes ||
                    (Notes != null &&
                    Notes.Equals(input.Notes))
                ) && 
                (
                    Mime == input.Mime ||
					Mime.Equals(input.Mime)
                ) && 
                (
                    Size == input.Size ||
                    Size.Equals(input.Size)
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
                hashCode = (hashCode * 59) + AttachableType.GetHashCode();
				hashCode = (hashCode * 59) + (AttachableId?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Md5?.GetHashCode() ?? 0);
                if (Hash != null)
                {
                    hashCode = (hashCode * 59) + (Hash?.GetHashCode() ?? 0);
                }
				hashCode = (hashCode * 59) + (Filename?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (DownloadUrl?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (UploadUrl?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Title?.GetHashCode() ?? 0);
                if (Notes != null)
                {
                    hashCode = (hashCode * 59) + (Notes?.GetHashCode() ?? 0);
                }
				hashCode = (hashCode * 59) + (Mime?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + Size.GetHashCode();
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
