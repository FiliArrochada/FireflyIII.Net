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
    /// PageLink
    /// </summary>
    [DataContract(Name = "PageLink")]
    public partial class PageLink : IEquatable<PageLink>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PageLink" /> class.
        /// </summary>
        /// <param name="self">self.</param>
        /// <param name="first">first.</param>
        /// <param name="last">last.</param>
        /// <param name="next">next.</param>
        /// <param name="prev">prev.</param>
        public PageLink(string? self = default(string), string? first = default(string), string? last = default(string), string? next = default(string), string? prev = default(string))
        {
            Self = self;
            First = first;
            Last = last;
            Next = next;
            Prev = prev;
        }

        /// <summary>
        /// Gets or Sets Self
        /// </summary>
        /// <example>https://demo.firefly-iii.org/api/v1/OBJECT?&amp;page&#x3D;4</example>
        [DataMember(Name = "self", EmitDefaultValue = true)]
        [JsonPropertyName("self")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Self { get; set; }

        /// <summary>
        /// Gets or Sets First
        /// </summary>
        /// <example>https://demo.firefly-iii.org/api/v1/OBJECT?&amp;page&#x3D;1</example>
        [DataMember(Name = "first", EmitDefaultValue = true)]
        [JsonPropertyName("first")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string First { get; set; }

        /// <summary>
        /// Gets or Sets Next
        /// </summary>
        /// <example>https://demo.firefly-iii.org/api/v1/OBJECT?&amp;page&#x3D;3</example>
        [DataMember(Name = "next", EmitDefaultValue = true)]
        [JsonPropertyName("next")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Next { get; set; }

        /// <summary>
        /// Gets or Sets Prev
        /// </summary>
        /// <example>https://demo.firefly-iii.org/api/v1/OBJECT?&amp;page&#x3D;2</example>
        [DataMember(Name = "prev", EmitDefaultValue = true)]
        [JsonPropertyName("prev")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Prev { get; set; }

        /// <summary>
        /// Gets or Sets Last
        /// </summary>
        /// <example>https://demo.firefly-iii.org/api/v1/OBJECT?&amp;page&#x3D;12</example>
        [DataMember(Name = "last", EmitDefaultValue = true)]
        [JsonPropertyName("last")]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public string Last { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class PageLink {\n");
            sb.Append("  Self: ").Append(Self).Append("\n");
            sb.Append("  First: ").Append(First).Append("\n");
            sb.Append("  Next: ").Append(Next).Append("\n");
            sb.Append("  Prev: ").Append(Prev).Append("\n");
            sb.Append("  Last: ").Append(Last).Append("\n");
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
            return Equals(input as PageLink);
        }

        /// <summary>
        /// Returns true if PageLink instances are equal
        /// </summary>
        /// <param name="input">Instance of PageLink to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(PageLink input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    Self == input.Self ||
					Self.Equals(input.Self)
                ) && 
                (
                    First == input.First ||
					First.Equals(input.First)
                ) && 
                (
                    Next == input.Next ||
                    (Next != null &&
                    Next.Equals(input.Next))
                ) &&
                (
                    Prev == input.Prev ||
                    (Prev != null &&
                    Prev.Equals(input.Prev))
                ) &&
                (
                    Last == input.Last ||
					Last.Equals(input.Last)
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
				hashCode = (hashCode * 59) + (Self?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (First?.GetHashCode() ?? 0);
				hashCode = (hashCode * 59) + (Last?.GetHashCode() ?? 0);
                if (Next != null)
                {
                    hashCode = (hashCode * 59) + (Next?.GetHashCode() ?? 0);
                }
                if (Prev != null)
                {
                    hashCode = (hashCode * 59) + (Prev?.GetHashCode() ?? 0);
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
