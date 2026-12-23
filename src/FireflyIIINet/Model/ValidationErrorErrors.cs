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
    /// ValidationErrorErrors
    /// </summary>
    [DataContract(Name = "ValidationError_errors")]
    public partial class ValidationErrorErrors : IEquatable<ValidationErrorErrors>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ValidationErrorErrors" /> class.
        /// </summary>
        /// <param name="email">email.</param>
        /// <param name="blocked">blocked.</param>
        /// <param name="role">role.</param>
        /// <param name="blockedCode">blockedCode.</param>
        /// <param name="name">name.</param>
        /// <param name="type">type.</param>
        /// <param name="iban">iban.</param>
        /// <param name="start">start.</param>
        /// <param name="end">end.</param>
        /// <param name="date">date.</param>
        /// <param name="force">force.</param>
        /// <param name="field">field.</param>
        public ValidationErrorErrors(List<string>? email = default(List<string>), List<string>? blocked = default(List<string>), List<string>? role = default(List<string>), List<string>? blockedCode = default(List<string>), List<string>? name = default(List<string>), List<string>? type = default(List<string>), List<string>? iban = default(List<string>), List<string>? start = default(List<string>), List<string>? end = default(List<string>), List<string>? date = default(List<string>), List<string>? force = default(List<string>), List<string>? field = default(List<string>))
        {
            Email = email;
            Force = force;
            Field = field;
            Blocked = blocked;
            Role = role;
            BlockedCode = blockedCode;
            Name = name;
            Type = type;
            Iban = iban;
            Start = start;
            End = end;
            Date = date;
        }

        /// <summary>
        /// Gets or Sets Email
        /// </summary>
        [DataMember(Name = "email", EmitDefaultValue = true)]
        [JsonPropertyName("email")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public List<string> Email { get; set; }

        /// <summary>
        /// Gets or Sets Force
        /// </summary>
        [DataMember(Name = "force", EmitDefaultValue = true)]
        [JsonPropertyName("force")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public List<string> Force { get; set; }

        /// <summary>
        /// Gets or Sets Blocked
        /// </summary>
        [DataMember(Name = "blocked", EmitDefaultValue = true)]
        [JsonPropertyName("blocked")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public List<string> Blocked { get; set; }

        /// <summary>
        /// Gets or Sets Field
        /// </summary>
        [DataMember(Name = "field", EmitDefaultValue = true)]
        [JsonPropertyName("field")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public List<string> Field { get; set; }

        /// <summary>
        /// Gets or Sets Role
        /// </summary>
        [DataMember(Name = "role", EmitDefaultValue = true)]
        [JsonPropertyName("role")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public List<string> Role { get; set; }

        /// <summary>
        /// Gets or Sets BlockedCode
        /// </summary>
        [DataMember(Name = "blocked_code", EmitDefaultValue = true)]
        [JsonPropertyName("blocked_code")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public List<string> BlockedCode { get; set; }

        /// <summary>
        /// Gets or Sets Name
        /// </summary>
        [DataMember(Name = "name", EmitDefaultValue = true)]
        [JsonPropertyName("name")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public List<string> Name { get; set; }

        /// <summary>
        /// Gets or Sets Type
        /// </summary>
        [DataMember(Name = "type", EmitDefaultValue = true)]
        [JsonPropertyName("type")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public List<string> Type { get; set; }

        /// <summary>
        /// Gets or Sets Iban
        /// </summary>
        [DataMember(Name = "iban", EmitDefaultValue = true)]
        [JsonPropertyName("iban")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public List<string> Iban { get; set; }

        /// <summary>
        /// Gets or Sets Start
        /// </summary>
        [DataMember(Name = "start", EmitDefaultValue = true)]
        [JsonPropertyName("start")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public List<string> Start { get; set; }

        /// <summary>
        /// Gets or Sets End
        /// </summary>
        [DataMember(Name = "end", EmitDefaultValue = true)]
        [JsonPropertyName("end")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public List<string> End { get; set; }

        /// <summary>
        /// Gets or Sets Date
        /// </summary>
        [DataMember(Name = "date", EmitDefaultValue = true)]
        [JsonPropertyName("date")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public List<string> Date { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ValidationErrorErrors {\n");
            sb.Append("  Email: ").Append(Email).Append("\n");
            sb.Append("  Force: ").Append(Force).Append("\n");
            sb.Append("  Blocked: ").Append(Blocked).Append("\n");
            sb.Append("  Field: ").Append(Field).Append("\n");
            sb.Append("  Role: ").Append(Role).Append("\n");
            sb.Append("  BlockedCode: ").Append(BlockedCode).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  Iban: ").Append(Iban).Append("\n");
            sb.Append("  Start: ").Append(Start).Append("\n");
            sb.Append("  End: ").Append(End).Append("\n");
            sb.Append("  Date: ").Append(Date).Append("\n");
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
            return Equals(input as ValidationErrorErrors);
        }

        /// <summary>
        /// Returns true if ValidationErrorErrors instances are equal
        /// </summary>
        /// <param name="input">Instance of ValidationErrorErrors to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(ValidationErrorErrors input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    Email == input.Email ||
                    Email != null &&
                    input.Email != null &&
                    Email.SequenceEqual(input.Email)
                ) && 
                (
                    Blocked == input.Blocked ||
                    Blocked != null &&
                    input.Blocked != null &&
                    Blocked.SequenceEqual(input.Blocked)
                ) && 
                (
                    Role == input.Role ||
                    Role != null &&
                    input.Role != null &&
                    Role.SequenceEqual(input.Role)
                ) && 
                (
                    BlockedCode == input.BlockedCode ||
                    BlockedCode != null &&
                    input.BlockedCode != null &&
                    BlockedCode.SequenceEqual(input.BlockedCode)
                ) && 
                (
                    Name == input.Name ||
                    Name != null &&
                    input.Name != null &&
                    Name.SequenceEqual(input.Name)
                ) && 
                (
                    Type == input.Type ||
                    Type != null &&
                    input.Type != null &&
                    Type.SequenceEqual(input.Type)
                ) && 
                (
                    Iban == input.Iban ||
                    Iban != null &&
                    input.Iban != null &&
                    Iban.SequenceEqual(input.Iban)
                ) && 
                (
                    Start == input.Start ||
                    Start != null &&
                    input.Start != null &&
                    Start.SequenceEqual(input.Start)
                ) && 
                (
                    End == input.End ||
                    End != null &&
                    input.End != null &&
                    End.SequenceEqual(input.End)
                ) && 
                (
                    Date == input.Date ||
                    Date != null &&
                    input.Date != null &&
                    Date.SequenceEqual(input.Date)
                ) &&
                (
                    Force == input.Force ||
                    Force != null &&
                    input.Force != null &&
                    Force.SequenceEqual(input.Force)
                ) &&
                (
                    Field == input.Field ||
                    Field != null &&
                    input.Field != null &&
                    Field.SequenceEqual(input.Field)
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
				hashCode = (hashCode * 59) + (Email?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Blocked?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Role?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (BlockedCode?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Name?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Type?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Iban?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Start?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (End?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Date?.GetHashCode() ?? 0);
                if (Force != null)
                {
                    hashCode = (hashCode * 59) + (Force?.GetHashCode() ?? 0);
                }
                if (Field != null)
                {
                    hashCode = (hashCode * 59) + (Field?.GetHashCode() ?? 0);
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
