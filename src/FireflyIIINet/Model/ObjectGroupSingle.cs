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
    /// ObjectGroupSingle
    /// </summary>
    [DataContract(Name = "ObjectGroupSingle")]
    public partial class ObjectGroupSingle : IEquatable<ObjectGroupSingle>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ObjectGroupSingle" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected ObjectGroupSingle() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="ObjectGroupSingle" /> class.
        /// </summary>
        /// <param name="data">data (required).</param>
        public ObjectGroupSingle(ObjectGroupRead data = default(ObjectGroupRead))
        {
            // to ensure "data" is required (not null)
            if (data == null)
            {
                throw new ArgumentNullException("data is a required property for ObjectGroupSingle and cannot be null");
            }
            Data = data;
        }

        /// <summary>
        /// Gets or Sets Data
        /// </summary>
        [DataMember(Name = "data", IsRequired = true, EmitDefaultValue = true)]
        [JsonPropertyName("data")]
        public ObjectGroupRead Data { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ObjectGroupSingle {\n");
            sb.Append("  Data: ").Append(Data).Append("\n");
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
            return Equals(input as ObjectGroupSingle);
        }

        /// <summary>
        /// Returns true if ObjectGroupSingle instances are equal
        /// </summary>
        /// <param name="input">Instance of ObjectGroupSingle to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(ObjectGroupSingle input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    Data == input.Data ||
					Data.Equals(input.Data)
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
