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
    /// WebhookStore
    /// </summary>
    [DataContract(Name = "WebhookStore")]
    public partial class WebhookStore : IEquatable<WebhookStore>, IValidatableObject
    {

        /// <summary>
        /// Gets or Sets Triggers
        /// </summary>
        [DataMember(Name = "triggers", IsRequired = true, EmitDefaultValue = false)]
        [JsonPropertyName("triggers")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public List<WebhookTrigger> Triggers { get; set; }

        /// <summary>
        /// Gets or Sets Responses
        /// </summary>
        [DataMember(Name = "responses", IsRequired = true, EmitDefaultValue = false)]
        [JsonPropertyName("responses")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public List<WebhookResponse> Responses { get; set; }

        /// <summary>
        /// Gets or Sets Deliveries
        /// </summary>
        [DataMember(Name = "deliveries", IsRequired = true, EmitDefaultValue = false)]
        [JsonPropertyName("deliveries")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public List<WebhookDelivery> Deliveries { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="WebhookStore" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected WebhookStore() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="WebhookStore" /> class.
        /// </summary>
        /// <param name="active">Boolean to indicate if the webhook is active.</param>
        /// <param name="title">A title for the webhook for easy recognition. (required).</param>
        /// <param name="triggers">triggers (required).</param>
        /// <param name="responses">responses (required).</param>
        /// <param name="deliveries">deliveries (required).</param>
        /// <param name="url">The URL of the webhook. Has to start with &#x60;https&#x60;. (required).</param>
        public WebhookStore(bool active = default(bool), string title = default(string), List<WebhookTrigger>? triggers = default(List<WebhookTrigger>), List<WebhookResponse>? responses = default(List<WebhookResponse>), List<WebhookDelivery>? deliveries = default(List<WebhookDelivery>), string url = default(string))
        {
            // to ensure "title" is required (not null)
            if (title == null)
            {
                throw new ArgumentNullException("title is a required property for WebhookStore and cannot be null");
            }
            Title = title;
            Triggers = triggers;
            Responses = responses;
            Deliveries = deliveries;
            // to ensure "url" is required (not null)
            if (url == null)
            {
                throw new ArgumentNullException("url is a required property for WebhookStore and cannot be null");
            }
            Url = url;
            Active = active;
        }

        /// <summary>
        /// Boolean to indicate if the webhook is active
        /// </summary>
        /// <value>Boolean to indicate if the webhook is active</value>
        /// <example>false</example>
        [DataMember(Name = "active", EmitDefaultValue = true)]
        [JsonPropertyName("active")]
        public bool Active { get; set; }

        /// <summary>
        /// A title for the webhook for easy recognition.
        /// </summary>
        /// <value>A title for the webhook for easy recognition.</value>
        /// <example>Update magic mirror on new transaction</example>
        [DataMember(Name = "title", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("title")]
        public string Title { get; set; }

        /// <summary>
        /// The URL of the webhook. Has to start with &#x60;https&#x60;.
        /// </summary>
        /// <value>The URL of the webhook. Has to start with &#x60;https&#x60;.</value>
        /// <example>https://example.com</example>
        [DataMember(Name = "url", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("url")]
        public string Url { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class WebhookStore {\n");
            sb.Append("  Active: ").Append(Active).Append("\n");
            sb.Append("  Title: ").Append(Title).Append("\n");
            sb.Append("  Triggers: ").Append(Triggers).Append("\n");
            sb.Append("  Responses: ").Append(Responses).Append("\n");
            sb.Append("  Deliveries: ").Append(Deliveries).Append("\n");
            sb.Append("  Url: ").Append(Url).Append("\n");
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
            return Equals(input as WebhookStore);
        }

        /// <summary>
        /// Returns true if WebhookStore instances are equal
        /// </summary>
        /// <param name="input">Instance of WebhookStore to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(WebhookStore input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    Active == input.Active ||
                    Active.Equals(input.Active)
                ) && 
                (
                    Title == input.Title ||
					Title.Equals(input.Title)
                ) && 
                (
                    Triggers == input.Triggers ||
                    Triggers != null &&
                    input.Triggers != null &&
                    Triggers.SequenceEqual(input.Triggers)
                ) && 
                (
                    Responses == input.Responses ||
                    Responses != null &&
                    input.Responses != null &&
                    Responses.SequenceEqual(input.Responses)
                ) && 
                (
                    Deliveries == input.Deliveries ||
                    Deliveries != null &&
                    input.Deliveries != null &&
                    Deliveries.SequenceEqual(input.Deliveries)
                ) && 
                (
                    Url == input.Url ||
					Url.Equals(input.Url)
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
                hashCode = (hashCode * 59) + Active.GetHashCode();
				hashCode = (hashCode * 59) + (Title?.GetHashCode() ?? 0);
                if (Triggers != null)
                {
                    hashCode = (hashCode * 59) + (Triggers?.GetHashCode() ?? 0);
                }
                if (Responses != null)
                {
                    hashCode = (hashCode * 59) + (Responses?.GetHashCode() ?? 0);
                }
                if (Deliveries != null)
                {
                    hashCode = (hashCode * 59) + (Deliveries?.GetHashCode() ?? 0);
                }
				hashCode = (hashCode * 59) + (Url?.GetHashCode() ?? 0);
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
