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
    /// ValidationErrorResponse
    /// </summary>
    [DataContract(Name = "ValidationErrorResponse")]
    public partial class ValidationErrorResponse : IEquatable<ValidationErrorResponse>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ValidationErrorResponse" /> class.
        /// </summary>
        /// <param name="message">message.</param>
        /// <param name="errors">errors.</param>
        public ValidationErrorResponse(string? message = default(string), ValidationErrorErrors? errors = default(ValidationErrorErrors))
        {
            Message = message;
            Errors = errors;
        }

        /// <summary>
        /// Gets or Sets Message
        /// </summary>
        /// <example>The given data was invalid.</example>
        [DataMember(Name = "message", EmitDefaultValue = true)]
        [JsonPropertyName("message")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Message { get; set; }

        /// <summary>
        /// Gets or Sets Errors
        /// </summary>
        [DataMember(Name = "errors", EmitDefaultValue = true)]
        [JsonPropertyName("errors")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public ValidationErrorErrors Errors { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ValidationErrorResponse {\n");
            sb.Append("  Message: ").Append(Message).Append("\n");
            sb.Append("  Errors: ").Append(Errors).Append("\n");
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
            return Equals(input as ValidationErrorResponse);
        }

        /// <summary>
        /// Returns true if ValidationErrorResponse instances are equal
        /// </summary>
        /// <param name="input">Instance of ValidationErrorResponse to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(ValidationErrorResponse input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    Message == input.Message ||
					Message.Equals(input.Message)
                ) && 
                (
                    Errors == input.Errors ||
					Errors.Equals(input.Errors)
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
				hashCode = (hashCode * 59) + (Message?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Errors?.GetHashCode() ?? 0);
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
