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
    /// WebhookMessage
    /// </summary>
    [DataContract(Name = "WebhookMessage")]
    public partial class WebhookMessage : IEquatable<WebhookMessage>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WebhookMessage" /> class.
        /// </summary>
        /// <param name="sent">If this message is sent yet..</param>
        /// <param name="errored">If this message has errored out..</param>
        /// <param name="webhookId">The ID of the webhook this message belongs to..</param>
        /// <param name="uuid">Long UUID string for identification of this webhook message..</param>
        /// <param name="message">The actual message that is sent or will be sent as JSON string..</param>
        public WebhookMessage(bool sent = default(bool), bool errored = default(bool), string? webhookId = default(string), string? uuid = default(string), string? message = default(string))
        {
            Sent = sent;
            Errored = errored;
            WebhookId = webhookId;
            Uuid = uuid;
            Message = message;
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
        /// If this message is sent yet.
        /// </summary>
        /// <value>If this message is sent yet.</value>
        /// <example>false</example>
        [DataMember(Name = "sent", EmitDefaultValue = true)]
        [JsonPropertyName("sent")]
        public bool Sent { get; set; }

        /// <summary>
        /// If this message has errored out.
        /// </summary>
        /// <value>If this message has errored out.</value>
        /// <example>false</example>
        [DataMember(Name = "errored", EmitDefaultValue = true)]
        [JsonPropertyName("errored")]
        public bool Errored { get; set; }

        /// <summary>
        /// The ID of the webhook this message belongs to.
        /// </summary>
        /// <value>The ID of the webhook this message belongs to.</value>
        /// <example>5</example>
        [DataMember(Name = "webhook_id", EmitDefaultValue = true)]
        [JsonPropertyName("webhook_id")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string WebhookId { get; set; }

        /// <summary>
        /// Long UUID string for identification of this webhook message.
        /// </summary>
        /// <value>Long UUID string for identification of this webhook message.</value>
        /// <example>7a344c02-5b52-46b1-90e6-a437431dcf07</example>
        [DataMember(Name = "uuid", EmitDefaultValue = true)]
        [JsonPropertyName("uuid")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Uuid { get; set; }

        /// <summary>
        /// The actual message that is sent or will be sent as JSON string.
        /// </summary>
        /// <value>The actual message that is sent or will be sent as JSON string.</value>
        /// <example>{some:message}</example>
        [DataMember(Name = "message", EmitDefaultValue = false)]
        [JsonPropertyName("message")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Message { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class WebhookMessage {\n");
            sb.Append("  CreatedAt: ").Append(CreatedAt).Append("\n");
            sb.Append("  UpdatedAt: ").Append(UpdatedAt).Append("\n");
            sb.Append("  Sent: ").Append(Sent).Append("\n");
            sb.Append("  Errored: ").Append(Errored).Append("\n");
            sb.Append("  WebhookId: ").Append(WebhookId).Append("\n");
            sb.Append("  Uuid: ").Append(Uuid).Append("\n");
            sb.Append("  Message: ").Append(Message).Append("\n");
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
            return Equals(input as WebhookMessage);
        }

        /// <summary>
        /// Returns true if WebhookMessage instances are equal
        /// </summary>
        /// <param name="input">Instance of WebhookMessage to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(WebhookMessage input)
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
                    Sent == input.Sent ||
                    Sent.Equals(input.Sent)
                ) && 
                (
                    Errored == input.Errored ||
                    Errored.Equals(input.Errored)
                ) && 
                (
                    WebhookId == input.WebhookId ||
					WebhookId.Equals(input.WebhookId)
                ) && 
                (
                    Uuid == input.Uuid ||
					Uuid.Equals(input.Uuid)
                ) && 
                (
                    Message == input.Message ||
                    (Message != null &&
                    Message.Equals(input.Message))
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
                hashCode = (hashCode * 59) + Sent.GetHashCode();
                hashCode = (hashCode * 59) + Errored.GetHashCode();
				hashCode = (hashCode * 59) + (WebhookId?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Uuid?.GetHashCode() ?? 0);
                if (Message != null)
                {
                    hashCode = (hashCode * 59) + (Message?.GetHashCode() ?? 0);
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
