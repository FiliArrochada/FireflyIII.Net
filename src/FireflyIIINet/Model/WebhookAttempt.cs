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
    /// WebhookAttempt
    /// </summary>
    [DataContract(Name = "WebhookAttempt")]
    public partial class WebhookAttempt : IEquatable<WebhookAttempt>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WebhookAttempt" /> class.
        /// </summary>
        /// <param name="webhookMessageId">The ID of the webhook message this attempt belongs to..</param>
        /// <param name="statusCode">The HTTP status code of the error, if any..</param>
        /// <param name="logs">Internal log for this attempt. May contain sensitive user data..</param>
        /// <param name="response">WebhookProperties receiver response for this attempt, if any. May contain sensitive user data..</param>
        public WebhookAttempt(string? webhookMessageId = default(string), int? statusCode = default(int?), string? logs = default(string), string? response = default(string))
        {
            WebhookMessageId = webhookMessageId;
            StatusCode = statusCode;
            Logs = logs;
            Response = response;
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
        /// The ID of the webhook message this attempt belongs to.
        /// </summary>
        /// <value>The ID of the webhook message this attempt belongs to.</value>
        /// <example>5</example>
        [DataMember(Name = "webhook_message_id", EmitDefaultValue = true)]
        [JsonPropertyName("webhook_message_id")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string WebhookMessageId { get; set; }

        /// <summary>
        /// The HTTP status code of the error, if any.
        /// </summary>
        /// <value>The HTTP status code of the error, if any.</value>
        /// <example>404</example>
        [DataMember(Name = "status_code", EmitDefaultValue = false)]
        [JsonPropertyName("status_code")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public int? StatusCode { get; set; }

        /// <summary>
        /// Internal log for this attempt. May contain sensitive user data.
        /// </summary>
        /// <value>Internal log for this attempt. May contain sensitive user data.</value>
        /// <example>Page not found</example>
        [DataMember(Name = "logs", EmitDefaultValue = false)]
        [JsonPropertyName("logs")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Logs { get; set; }

        /// <summary>
        /// WebhookProperties receiver response for this attempt, if any. May contain sensitive user data.
        /// </summary>
        /// <value>WebhookProperties receiver response for this attempt, if any. May contain sensitive user data.</value>
        /// <example>Page not found</example>
        [DataMember(Name = "response", EmitDefaultValue = false)]
        [JsonPropertyName("response")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Response { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class WebhookAttempt {\n");
            sb.Append("  CreatedAt: ").Append(CreatedAt).Append("\n");
            sb.Append("  UpdatedAt: ").Append(UpdatedAt).Append("\n");
            sb.Append("  WebhookMessageId: ").Append(WebhookMessageId).Append("\n");
            sb.Append("  StatusCode: ").Append(StatusCode).Append("\n");
            sb.Append("  Logs: ").Append(Logs).Append("\n");
            sb.Append("  Response: ").Append(Response).Append("\n");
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
            return Equals(input as WebhookAttempt);
        }

        /// <summary>
        /// Returns true if WebhookAttempt instances are equal
        /// </summary>
        /// <param name="input">Instance of WebhookAttempt to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(WebhookAttempt input)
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
                    WebhookMessageId == input.WebhookMessageId ||
					WebhookMessageId.Equals(input.WebhookMessageId)
                ) && 
                (
                    StatusCode == input.StatusCode ||
                    (StatusCode != null &&
                    StatusCode.Equals(input.StatusCode))
                ) && 
                (
                    Logs == input.Logs ||
                    (Logs != null &&
                    Logs.Equals(input.Logs))
                ) && 
                (
                    Response == input.Response ||
                    (Response != null &&
                    Response.Equals(input.Response))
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
				hashCode = (hashCode * 59) + (WebhookMessageId?.GetHashCode() ?? 0);
                if (StatusCode != null)
                {
                    hashCode = (hashCode * 59) + (StatusCode?.GetHashCode() ?? 0);
                }
                if (Logs != null)
                {
                    hashCode = (hashCode * 59) + (Logs?.GetHashCode() ?? 0);
                }
                if (Response != null)
                {
                    hashCode = (hashCode * 59) + (Response?.GetHashCode() ?? 0);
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
