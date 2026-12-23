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
    /// WebhookAttemptArray
    /// </summary>
    [DataContract(Name = "WebhookAttemptArray")]
    public partial class WebhookAttemptArray : IEquatable<WebhookAttemptArray>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WebhookAttemptArray" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected WebhookAttemptArray() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="WebhookAttemptArray" /> class.
        /// </summary>
        /// <param name="data">data (required).</param>
        /// <param name="meta">meta (required).</param>
        public WebhookAttemptArray(List<WebhookAttemptRead> data = default(List<WebhookAttemptRead>), Meta meta = default(Meta))
        {
            // to ensure "data" is required (not null)
            if (data == null)
            {
                throw new ArgumentNullException("data is a required property for WebhookAttemptArray and cannot be null");
            }
            Data = data;
            // to ensure "meta" is required (not null)
            if (meta == null)
            {
                throw new ArgumentNullException("meta is a required property for WebhookAttemptArray and cannot be null");
            }
            Meta = meta;
        }

        /// <summary>
        /// Gets or Sets Data
        /// </summary>
        [DataMember(Name = "data", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("data")]
        public List<WebhookAttemptRead> Data { get; set; }

        /// <summary>
        /// Gets or Sets Meta
        /// </summary>
        [DataMember(Name = "meta", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("meta")]
        public Meta Meta { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class WebhookAttemptArray {\n");
            sb.Append("  Data: ").Append(Data).Append("\n");
            sb.Append("  Meta: ").Append(Meta).Append("\n");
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
            return Equals(input as WebhookAttemptArray);
        }

        /// <summary>
        /// Returns true if WebhookAttemptArray instances are equal
        /// </summary>
        /// <param name="input">Instance of WebhookAttemptArray to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(WebhookAttemptArray input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    Data == input.Data ||
                    Data != null &&
                    input.Data != null &&
                    Data.SequenceEqual(input.Data)
                ) && 
                (
                    Meta == input.Meta ||
					Meta.Equals(input.Meta)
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
				hashCode = (hashCode * 59) + (Data?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Meta?.GetHashCode() ?? 0);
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
