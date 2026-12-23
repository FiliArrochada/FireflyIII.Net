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
    /// WebhookMessageRead
    /// </summary>
    [DataContract(Name = "WebhookMessageRead")]
    public partial class WebhookMessageRead : IEquatable<WebhookMessageRead>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WebhookMessageRead" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected WebhookMessageRead() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="WebhookMessageRead" /> class.
        /// </summary>
        /// <param name="type">Immutable value (required).</param>
        /// <param name="id">id (required).</param>
        /// <param name="attributes">attributes (required).</param>
        public WebhookMessageRead(string type = default(string), string id = default(string), WebhookMessage attributes = default(WebhookMessage))
        {
            // to ensure "type" is required (not null)
            if (type == null)
            {
                throw new ArgumentNullException("type is a required property for WebhookMessageRead and cannot be null");
            }
            Type = type;
            // to ensure "id" is required (not null)
            if (id == null)
            {
                throw new ArgumentNullException("id is a required property for WebhookMessageRead and cannot be null");
            }
            Id = id;
            // to ensure "attributes" is required (not null)
            if (attributes == null)
            {
                throw new ArgumentNullException("attributes is a required property for WebhookMessageRead and cannot be null");
            }
            Attributes = attributes;
        }

        /// <summary>
        /// Immutable value
        /// </summary>
        /// <value>Immutable value</value>
        /// <example>webhook_messages</example>
        [DataMember(Name = "type", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("type")]
        public string Type { get; set; }

        /// <summary>
        /// Gets or Sets Id
        /// </summary>
        /// <example>2</example>
        [DataMember(Name = "id", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// Gets or Sets Attributes
        /// </summary>
        [DataMember(Name = "attributes", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("attributes")]
        public WebhookMessage Attributes { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class WebhookMessageRead {\n");
            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  Attributes: ").Append(Attributes).Append("\n");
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
            return Equals(input as WebhookMessageRead);
        }

        /// <summary>
        /// Returns true if WebhookMessageRead instances are equal
        /// </summary>
        /// <param name="input">Instance of WebhookMessageRead to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(WebhookMessageRead input)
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
                    Id == input.Id ||
					Id.Equals(input.Id)
                ) && 
                (
                    Attributes == input.Attributes ||
					Attributes.Equals(input.Attributes)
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
				hashCode = (hashCode * 59) + (Id?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Attributes?.GetHashCode() ?? 0);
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
