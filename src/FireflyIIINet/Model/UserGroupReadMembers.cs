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
    /// UserGroupReadMembers
    /// </summary>
    [DataContract(Name = "UserGroupReadMembers")]
    public partial class UserGroupReadMembers : IEquatable<UserGroupReadMembers>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserGroupReadMembers" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected UserGroupReadMembers() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="UserGroupReadMembers" /> class.
        /// </summary>
        /// <param name="roles">roles.</param>
        public UserGroupReadMembers(List<UserGroupReadRole>? roles = default(List<UserGroupReadRole>))
        {
            Roles = roles;
        }

        /// <summary>
        /// The ID of the member.
        /// </summary>
        /// <value>The ID of the member.</value>
        /// <example>5</example>
        [DataMember(Name = "user_id", EmitDefaultValue = true)]
        [JsonPropertyName("user_id")]
        [JsonInclude]
        public string UserId { get; private set; }

        /// <summary>
        /// Returns false as UserId should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeUserId()
        {
            return false;
        }
        /// <summary>
        /// The email address of the member
        /// </summary>
        /// <value>The email address of the member</value>
        /// <example>james@firefly-iii.org</example>
        [DataMember(Name = "user_email", EmitDefaultValue = true)]
        [JsonPropertyName("user_email")]
        [JsonInclude]
        public string UserEmail { get; private set; }

        /// <summary>
        /// Returns false as UserEmail should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeUserEmail()
        {
            return false;
        }
        /// <summary>
        /// Is this you? (the current user)
        /// </summary>
        /// <value>Is this you? (the current user)</value>
        /// <example>false</example>
        [DataMember(Name = "you", EmitDefaultValue = true)]
        [JsonPropertyName("you")]
        [JsonInclude]
        public bool You { get; private set; }

        /// <summary>
        /// Returns false as You should not be serialized given that it's read-only.
        /// </summary>
        /// <returns>false (boolean)</returns>
        public bool ShouldSerializeYou()
        {
            return false;
        }
        /// <summary>
        /// Gets or Sets Roles
        /// </summary>
        [DataMember(Name = "roles", EmitDefaultValue = false)]
        [JsonPropertyName("roles")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public List<UserGroupReadRole> Roles { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class UserGroupReadMembers {\n");
            sb.Append("  UserId: ").Append(UserId).Append("\n");
            sb.Append("  UserEmail: ").Append(UserEmail).Append("\n");
            sb.Append("  You: ").Append(You).Append("\n");
            sb.Append("  Roles: ").Append(Roles).Append("\n");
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
            return Equals(input as UserGroupReadMembers);
        }

        /// <summary>
        /// Returns true if UserGroupReadMembers instances are equal
        /// </summary>
        /// <param name="input">Instance of UserGroupReadMembers to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(UserGroupReadMembers input)
        {
            if (input == null)
            {
                return false;
            }
            return
                (
                    UserId == input.UserId ||
					UserId.Equals(input.UserId)
                ) &&
                (
                    UserEmail == input.UserEmail ||
					UserEmail.Equals(input.UserEmail)
                ) &&
                (
                    You == input.You ||
                    You.Equals(input.You)
                ) &&
                (
                    Roles == input.Roles ||
                    Roles != null &&
                    input.Roles != null &&
                    Roles.SequenceEqual(input.Roles)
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
				hashCode = (hashCode * 59) + (UserId?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (UserEmail?.GetHashCode() ?? 0);
                hashCode = (hashCode * 59) + You.GetHashCode();
                if (Roles != null)
                {
                    hashCode = (hashCode * 59) + (Roles?.GetHashCode() ?? 0);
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
