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
    /// CronResultRow
    /// </summary>
    [DataContract(Name = "CronResultRow")]
    public partial class CronResultRow : IEquatable<CronResultRow>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CronResultRow" /> class.
        /// </summary>
        /// <param name="jobFired">This value tells you if this specific cron job actually fired. It may not fire. Some cron jobs only fire every 24 hours, for example. .</param>
        /// <param name="jobSucceeded">This value tells you if this specific cron job actually did something. The job may fire but not change anything. .</param>
        /// <param name="jobErrored">If the cron job ran into some kind of an error, this value will be true..</param>
        /// <param name="message">If the cron job ran into some kind of an error, this value will be the error message. The success message if the job actually ran OK. .</param>
        /// <param name="user">The user for which this particular job result is. (6.7.0).</param>
        public CronResultRow(bool? jobFired = default(bool?), bool? jobSucceeded = default(bool?), bool? jobErrored = default(bool?), string? message = default(string), string? user = default(string))
        {
            JobFired = jobFired;
            JobSucceeded = jobSucceeded;
            JobErrored = jobErrored;
            Message = message;
            User = user;
        }

        /// <summary>
        /// This value tells you if this specific cron job actually fired. It may not fire. Some cron jobs only fire every 24 hours, for example. 
        /// </summary>
        /// <value>This value tells you if this specific cron job actually fired. It may not fire. Some cron jobs only fire every 24 hours, for example. </value>
        /// <example>true</example>
        [DataMember(Name = "job_fired", EmitDefaultValue = true)]
        [JsonPropertyName("job_fired")]
        public bool? JobFired { get; set; }

        /// <summary>
        /// This value tells you if this specific cron job actually did something. The job may fire but not change anything. 
        /// </summary>
        /// <value>This value tells you if this specific cron job actually did something. The job may fire but not change anything. </value>
        /// <example>true</example>
        [DataMember(Name = "job_succeeded", EmitDefaultValue = true)]
        [JsonPropertyName("job_succeeded")]
        public bool? JobSucceeded { get; set; }

        /// <summary>
        /// If the cron job ran into some kind of an error, this value will be true.
        /// </summary>
        /// <value>If the cron job ran into some kind of an error, this value will be true.</value>
        /// <example>false</example>
        [DataMember(Name = "job_errored", EmitDefaultValue = true)]
        [JsonPropertyName("job_errored")]
        public bool? JobErrored { get; set; }

        /// <summary>
        /// If the cron job ran into some kind of an error, this value will be the error message. The success message if the job actually ran OK. 
        /// </summary>
        /// <value>If the cron job ran into some kind of an error, this value will be the error message. The success message if the job actually ran OK. </value>
        /// <example>Cron result message</example>
        [DataMember(Name = "message", EmitDefaultValue = false)]
        [JsonPropertyName("message")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Message { get; set; }

        /// <summary>
        /// The user for which this particular job result is.
        /// </summary>
        /// <value>The user for which this particular job result is.</value>
        /// <example>1</example>
        [DataMember(Name = "user", EmitDefaultValue = false)]
        [JsonPropertyName("user")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string User { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CronResultRow {\n");
            sb.Append("  JobFired: ").Append(JobFired).Append("\n");
            sb.Append("  JobSucceeded: ").Append(JobSucceeded).Append("\n");
            sb.Append("  JobErrored: ").Append(JobErrored).Append("\n");
            sb.Append("  Message: ").Append(Message).Append("\n");
            sb.Append("  User: ").Append(User).Append("\n");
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
            return Equals(input as CronResultRow);
        }

        /// <summary>
        /// Returns true if CronResultRow instances are equal
        /// </summary>
        /// <param name="input">Instance of CronResultRow to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CronResultRow input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    JobFired == input.JobFired ||
                    (JobFired != null &&
                    JobFired.Equals(input.JobFired))
                ) && 
                (
                    JobSucceeded == input.JobSucceeded ||
                    (JobSucceeded != null &&
                    JobSucceeded.Equals(input.JobSucceeded))
                ) && 
                (
                    JobErrored == input.JobErrored ||
                    (JobErrored != null &&
                    JobErrored.Equals(input.JobErrored))
                ) && 
                (
                    Message == input.Message ||
                    (Message != null &&
                    Message.Equals(input.Message))
                ) &&
                (
                    User == input.User ||
                    (User != null &&
                    User.Equals(input.User))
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
                if (JobFired != null)
                {
                    hashCode = (hashCode * 59) + (JobFired?.GetHashCode() ?? 0);
                }
                if (JobSucceeded != null)
                {
                    hashCode = (hashCode * 59) + (JobSucceeded?.GetHashCode() ?? 0);
                }
                if (JobErrored != null)
                {
                    hashCode = (hashCode * 59) + (JobErrored?.GetHashCode() ?? 0);
                }
                if (Message != null)
                {
                    hashCode = (hashCode * 59) + (Message?.GetHashCode() ?? 0);
                }
                if (User != null)
                {
                    hashCode = (hashCode * 59) + (User?.GetHashCode() ?? 0);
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
