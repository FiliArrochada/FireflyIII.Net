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
    /// UserGroupUpdate
    /// </summary>
    [DataContract(Name = "UserGroupUpdate")]
    public partial class UserGroupUpdate : IEquatable<UserGroupUpdate>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserGroupUpdate" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected UserGroupUpdate() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="UserGroupUpdate" /> class.
        /// </summary>
        /// <param name="title">A descriptive title for the user group. (required).</param>
        /// <param name="primaryCurrencyId">Use either primary_currency_id or primary_currency_code. This will set the primary currency for the user group (&#39;financial administration&#39;)..</param>
        /// <param name="primaryCurrencyCode">Use either primary_currency_id or primary_currency_code. This will set the primary currency for the user group (&#39;financial administration&#39;)..</param>
        public UserGroupUpdate(string title = default(string), string? primaryCurrencyId = default(string), string? primaryCurrencyCode = default(string))
        {
            // to ensure "title" is required (not null)
            if (title == null)
            {
                throw new ArgumentNullException("title is a required property for UserGroupUpdate and cannot be null");
            }
            Title = title;
            PrimaryCurrencyId = primaryCurrencyId;
            PrimaryCurrencyCode = primaryCurrencyCode;
        }

        /// <summary>
        /// A descriptive title for the user group.
        /// </summary>
        /// <value>A descriptive title for the user group.</value>
        /// <example>New user group title</example>
        [DataMember(Name = "title", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("title")]
        public string Title { get; set; }

        /// <summary>
        /// Use either primary_currency_id or primary_currency_code. This will set the primary currency for the user group (&#39;financial administration&#39;).
        /// </summary>
        /// <value>Use either primary_currency_id or primary_currency_code. This will set the primary currency for the user group (&#39;financial administration&#39;).</value>
        /// <example>1</example>
        [DataMember(Name = "primary_currency_id", EmitDefaultValue = false)]
        [JsonPropertyName("primary_currency_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string PrimaryCurrencyId { get; set; }

        /// <summary>
        /// Use either primary_currency_id or primary_currency_code. This will set the primary currency for the user group (&#39;financial administration&#39;).
        /// </summary>
        /// <value>Use either primary_currency_id or primary_currency_code. This will set the primary currency for the user group (&#39;financial administration&#39;).</value>
        /// <example>EUR</example>
        [DataMember(Name = "primary_currency_code", EmitDefaultValue = false)]
        [JsonPropertyName("primary_currency_code")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string PrimaryCurrencyCode { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class UserGroupUpdate {\n");
            sb.Append("  Title: ").Append(Title).Append("\n");
            sb.Append("  PrimaryCurrencyId: ").Append(PrimaryCurrencyId).Append("\n");
            sb.Append("  PrimaryCurrencyCode: ").Append(PrimaryCurrencyCode).Append("\n");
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
            return Equals(input as UserGroupUpdate);
        }

        /// <summary>
        /// Returns true if UserGroupUpdate instances are equal
        /// </summary>
        /// <param name="input">Instance of UserGroupUpdate to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(UserGroupUpdate input)
        {
            if (input == null)
            {
                return false;
            }
            return
                (
                    Title == input.Title ||
					Title.Equals(input.Title)
                ) &&
                (
                    PrimaryCurrencyId == input.PrimaryCurrencyId ||
                    (PrimaryCurrencyId != null &&
                    PrimaryCurrencyId.Equals(input.PrimaryCurrencyId))
                ) &&
                (
                    PrimaryCurrencyCode == input.PrimaryCurrencyCode ||
                    (PrimaryCurrencyCode != null &&
                    PrimaryCurrencyCode.Equals(input.PrimaryCurrencyCode))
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
				hashCode = (hashCode * 59) + (Title?.GetHashCode() ?? 0);
                if (PrimaryCurrencyId != null)
                {
                    hashCode = (hashCode * 59) + (PrimaryCurrencyId?.GetHashCode() ?? 0);
                }
                if (PrimaryCurrencyCode != null)
                {
                    hashCode = (hashCode * 59) + (PrimaryCurrencyCode?.GetHashCode() ?? 0);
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
