/*
 * Contract tests: the Refit interfaces and the models against the vendored spec (OpenApiSpec),
 * offline. Each test collects every mismatch and fails once with the whole list, so one run
 * shows all the drift. A mismatch the SDK keeps on purpose (the server answers differently from
 * its spec, or an addition the spec lacks) goes into that test's allow-list with the reason; an
 * allow-list entry that no longer matches anything fails the test too, so the list cannot rot.
 */

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Refit;
using Xunit;
using YamlDotNet.RepresentationModel;

namespace FireflyIIINet.Test.Contract
{
    public class SpecContractTests
    {
        // ---------------------------------------------------------------- allow-lists

        // Operations the SDK has on purpose although the spec has no such operation.
        private static readonly Dictionary<string, string> AllowedOperationDrift = new Dictionary<string, string>
        {
            // The route makes {version} optional; GetCurrentReleaseNotes() asks for the server's
            // own version (README Notes).
            ["GET /v1/release-notes: IAboutApi.GetCurrentReleaseNotes has no spec operation"] = "optional {version}",

            // Removed from the API in Firefly III 6.7.0 and kept [Obsolete] so existing callers
            // still compile (comments in IAutocompleteApi); removing them would break the public API.
            ["GET /v1/autocomplete/currencies-with-code: IAutocompleteApi.GetCurrenciesCodeAC has no spec operation"] = "obsolete, removed in 6.7.0",
            ["GET /v1/autocomplete/piggy-banks-with-balance: IAutocompleteApi.GetPiggiesBalanceAC has no spec operation"] = "obsolete, removed in 6.7.0",
            ["GET /v1/autocomplete/transactions-with-id: IAutocompleteApi.GetTransactionsIDAC has no spec operation"] = "obsolete, removed in 6.7.0",

            // v2 routes, from the v2 spec (api/ holds it up to 6.2.21); this v1 spec has no /v2/.
            ["GET /v2/autocomplete/accounts: IAutocompleteApi.GetAccountsACV2 has no spec operation"] = "v2 spec",
            ["GET /v2/chart/balance/balance: IChartsApi.GetBalanceChartV2 has no spec operation"] = "v2 spec",
        };

        // Parameters the SDK has (or lacks) on purpose. None today.
        private static readonly Dictionary<string, string> AllowedParameterDrift = new Dictionary<string, string>
        {
        };

        // Model properties that differ from the spec on purpose (README Notes).
        private static readonly Dictionary<string, string> AllowedSchemaDrift = new Dictionary<string, string>
        {
            // Chart entries arrive as an object of label to value, which the spec mis-declares;
            // ChartEntriesConverter reads them into ChartDataPoint (Key, Value).
            ["ChartDataSet.entries: spec object, model List<ChartDataPoint>"] = "server shape",
            ["ChartDataSet.pc_entries: spec object, model List<ChartDataPoint>"] = "server shape",
            ["ChartDataPoint.value: ChartDataPoint.Value not in spec"] = "server shape",

            // Piggy banks follow the server: an account is sent as account_id, and a piggy bank
            // takes a currency on store and update.
            ["PiggyBankAccountStore.account_id: PiggyBankAccountStore.Id not in spec"] = "server shape",
            ["PiggyBankAccountStore.id: in spec, no model property on PiggyBankAccountStore"] = "server shape",
            ["PiggyBankStore.transaction_currency_code: PiggyBankStore.TransactionCurrencyCode not in spec"] = "server shape",
            ["PiggyBankStore.transaction_currency_id: PiggyBankStore.TransactionCurrencyId not in spec"] = "server shape",
            ["PiggyBankUpdate.transaction_currency_code: PiggyBankUpdate.TransactionCurrencyCode not in spec"] = "server shape",
            ["PiggyBankUpdate.transaction_currency_id: PiggyBankUpdate.TransactionCurrencyId not in spec"] = "server shape",

            // The "NOT" of a trigger is sent on update too; the spec lists it on RuleTriggerStore only.
            ["RuleTriggerUpdate.prohibited: RuleTriggerUpdate.Prohibited not in spec"] = "server shape",

            // Fields the spec dropped or renamed, kept because removing a public member breaks
            // callers: md5 (the spec now has only hash), and default (now primary, which the
            // models have as Primary).
            ["AttachmentProperties.md5: AttachmentProperties.Md5 not in spec"] = "kept for compatibility",
            ["CurrencyStore.default: CurrencyStore.VarDefault not in spec"] = "kept for compatibility",
            ["CurrencyUpdate.default: CurrencyUpdate.VarDefault not in spec"] = "kept for compatibility",

            // Models of the v2 routes (see AllowedOperationDrift), which this v1 spec does not have.
            ["AutocompleteFilter: model class matches no spec schema"] = "v2 spec",
            ["AutocompleteObject: model class matches no spec schema"] = "v2 spec",
            ["AutocompleteObjectMeta: model class matches no spec schema"] = "v2 spec",
            ["AutocompleteObjectMetaAccountBalancesInner: model class matches no spec schema"] = "v2 spec",
            ["ChartDataPointV2: model class matches no spec schema"] = "v2 spec",
            ["ChartDataSetV2: model class matches no spec schema"] = "v2 spec",
        };

        // ---------------------------------------------------------------- operations

        [Fact]
        public void Every_Spec_Operation_Has_A_Refit_Method_And_Back()
        {
            var spec = OpenApiSpec.Current.Operations().ToList();
            var specKeys = new HashSet<string>(spec.Select(o => OperationKey(o.Method, o.Path)), StringComparer.Ordinal);
            var code = RefitMethods().ToList();
            var codeKeys = new HashSet<string>(code.Select(m => OperationKey(m.Method, m.Path)), StringComparer.Ordinal);

            var drift = new List<string>();
            foreach (var op in spec.Where(o => !codeKeys.Contains(OperationKey(o.Method, o.Path))))
            {
                drift.Add($"{op.Method} {op.Path}: in spec, no Refit method");
            }
            foreach (var m in code.Where(m => !specKeys.Contains(OperationKey(m.Method, m.Path))))
            {
                drift.Add($"{m.Method} {m.Path}: {m.Id} has no spec operation");
            }

            AssertNoDrift("operations", drift, AllowedOperationDrift);
        }

        // ---------------------------------------------------------------- parameters

        [Fact]
        public void Every_Refit_Method_Has_The_Spec_Path_And_Query_Parameters()
        {
            var spec = OpenApiSpec.Current.Operations()
                .ToDictionary(o => OperationKey(o.Method, o.Path), StringComparer.Ordinal);

            var drift = new List<string>();
            foreach (var m in RefitMethods())
            {
                if (!spec.TryGetValue(OperationKey(m.Method, m.Path), out var op))
                {
                    continue; // reported by the operations test
                }

                var expected = new HashSet<string>(op.Parameters
                    .Where(p => p.In == "path" || p.In == "query")
                    .Select(p => $"{p.In} '{p.Name}'"), StringComparer.Ordinal);
                var actual = new HashSet<string>(m.WireParameters, StringComparer.Ordinal);

                foreach (var missing in expected.Where(e => !actual.Contains(e)).OrderBy(e => e, StringComparer.Ordinal))
                {
                    drift.Add($"{m.Id} ({m.Method} {op.Path}): {missing} in spec, no parameter");
                }
                foreach (var extra in actual.Where(a => !expected.Contains(a)).OrderBy(a => a, StringComparer.Ordinal))
                {
                    drift.Add($"{m.Id} ({m.Method} {op.Path}): {extra} not in spec");
                }
            }

            AssertNoDrift("parameters", drift, AllowedParameterDrift);
        }

        // ---------------------------------------------------------------- schemas

        [Fact]
        public void Every_Spec_Schema_Property_Has_A_Model_Property_And_Back()
        {
            var spec = OpenApiSpec.Current;
            var models = ModelTypes().ToDictionary(t => t.Name, StringComparer.Ordinal);
            var visited = new HashSet<Type>();
            var drift = new List<string>();

            foreach (var schema in spec.Schemas())
            {
                var found = models.TryGetValue(ModelName(schema.Key), out var model);
                if (OpenApiSpec.Map(schema.Value, "properties") == null)
                {
                    if (found)
                    {
                        visited.Add(model); // a oneOf wrapper: nothing to compare property by property
                    }
                    continue; // enums, maps (additionalProperties), oneOf and scalar aliases
                }
                if (!found)
                {
                    drift.Add($"{schema.Key}: schema has no model class");
                    continue;
                }
                CompareObject(spec, schema.Key, schema.Value, model, visited, drift);
            }

            // Request and response bodies the spec declares inline, against the Refit method's
            // [Body] parameter and Task<T> result.
            var operations = spec.Operations().ToDictionary(o => OperationKey(o.Method, o.Path), StringComparer.Ordinal);
            foreach (var m in RefitMethods())
            {
                if (!operations.TryGetValue(OperationKey(m.Method, m.Path), out var op))
                {
                    continue;
                }
                var label = $"{m.Id} ({m.Method} {op.Path})";
                if (m.BodyType != null && OpenApiSpec.Map(op.Node, "requestBody") is YamlMappingNode body)
                {
                    foreach (var schema in ContentSchemas(body))
                    {
                        CompareInline(spec, label + " body", schema, m.BodyType, visited, drift);
                    }
                }
                if (m.ResultType != null && OpenApiSpec.Map(op.Node, "responses") is YamlMappingNode responses)
                {
                    foreach (var response in responses.Children.Where(r => ((YamlScalarNode)r.Key).Value.StartsWith("2")))
                    {
                        foreach (var schema in ContentSchemas((YamlMappingNode)spec.Resolve(response.Value)))
                        {
                            CompareInline(spec, label + " response", schema, m.ResultType, visited, drift);
                        }
                    }
                }
            }

            foreach (var model in models.Values.Where(t => !visited.Contains(t) && !t.IsAbstract
                && !typeof(JsonConverter).IsAssignableFrom(t) && JsonProperties(t).Any()))
            {
                drift.Add($"{model.Name}: model class matches no spec schema");
            }

            AssertNoDrift("schemas", drift, AllowedSchemaDrift);
        }

        private static IEnumerable<YamlMappingNode> ContentSchemas(YamlMappingNode bodyOrResponse)
        {
            var content = OpenApiSpec.Map(bodyOrResponse, "content");
            if (content == null)
            {
                yield break;
            }
            foreach (var media in content.Children)
            {
                if (OpenApiSpec.Map((YamlMappingNode)media.Value, "schema") is YamlMappingNode schema)
                {
                    yield return schema;
                }
            }
        }

        /// <summary>Compares a body schema only when the spec declares it inline; a $ref is the schema loop's job.</summary>
        private static void CompareInline(OpenApiSpec spec, string label, YamlMappingNode schema, Type clr,
            HashSet<Type> visited, List<string> drift)
        {
            if (OpenApiSpec.RefName(schema) != null)
            {
                return;
            }
            if (OpenApiSpec.Map(schema, "properties") != null && IsModel(clr))
            {
                CompareObject(spec, label, schema, clr, visited, drift);
            }
            else if (OpenApiSpec.Map(schema, "items") is YamlMappingNode items && ElementType(clr) is Type element)
            {
                CompareInline(spec, label + "[]", items, element, visited, drift);
            }
        }

        private static void CompareObject(OpenApiSpec spec, string label, YamlMappingNode schema, Type model,
            HashSet<Type> visited, List<string> drift)
        {
            if (!visited.Add(model))
            {
                return;
            }

            var properties = OpenApiSpec.Map(schema, "properties");
            var specProps = properties.Children.ToDictionary(
                c => ((YamlScalarNode)c.Key).Value, c => (YamlMappingNode)c.Value, StringComparer.Ordinal);
            var modelProps = JsonProperties(model).ToDictionary(p => p.Key, p => p.Value, StringComparer.Ordinal);

            foreach (var name in specProps.Keys.Where(k => !modelProps.ContainsKey(k)))
            {
                drift.Add($"{label}.{name}: in spec, no model property on {model.Name}");
            }
            foreach (var name in modelProps.Keys.Where(k => !specProps.ContainsKey(k)))
            {
                drift.Add($"{label}.{name}: {model.Name}.{modelProps[name].Name} not in spec");
            }

            foreach (var name in specProps.Keys.Where(modelProps.ContainsKey))
            {
                CompareProperty(spec, $"{label}.{name}", specProps[name], modelProps[name].PropertyType, visited, drift);
            }
        }

        private static void CompareProperty(OpenApiSpec spec, string label, YamlMappingNode node, Type clr,
            HashSet<Type> visited, List<string> drift)
        {
            var resolved = (YamlMappingNode)spec.Resolve(node);
            var kind = SpecKind(resolved);
            if (kind == null)
            {
                return; // oneOf and untyped: nothing cheap to compare
            }

            var nullable = OpenApiSpec.Scalar(node, "nullable") == "true" || OpenApiSpec.Scalar(resolved, "nullable") == "true";
            var underlying = Nullable.GetUnderlyingType(clr);
            if (nullable && clr.IsValueType && underlying == null)
            {
                drift.Add($"{label}: nullable in spec, model {Describe(clr)} cannot hold null");
            }

            var clrKind = ClrKind(underlying ?? clr);
            if (!Compatible(kind, clrKind, underlying ?? clr))
            {
                drift.Add($"{label}: spec {kind}, model {Describe(clr)}");
                return;
            }

            // Inline or referenced objects: recurse into the class the property holds.
            if (kind == "object" && OpenApiSpec.Map(resolved, "properties") != null && IsModel(clr))
            {
                var refName = OpenApiSpec.RefName(node);
                if (refName != null && ModelName(refName) != clr.Name)
                {
                    drift.Add($"{label}: spec {refName}, model {Describe(clr)}");
                    return;
                }
                CompareObject(spec, refName ?? label, resolved, clr, visited, drift);
            }
            else if (kind == "array" && OpenApiSpec.Map(resolved, "items") is YamlMappingNode items)
            {
                var element = ElementType(clr);
                if (element != null)
                {
                    CompareProperty(spec, label + "[]", items, element, visited, drift);
                }
            }
        }

        private static string SpecKind(YamlMappingNode schema)
        {
            var type = OpenApiSpec.Scalar(schema, "type");
            if (type != null)
            {
                return type;
            }
            if (OpenApiSpec.Map(schema, "properties") != null || OpenApiSpec.Map(schema, "additionalProperties") != null)
            {
                return "object";
            }
            return OpenApiSpec.Map(schema, "items") != null ? "array" : null;
        }

        private static string ClrKind(Type t)
        {
            if (t == typeof(string) || t == typeof(DateTime) || t == typeof(DateTimeOffset) || t == typeof(Guid))
            {
                return "string";
            }
            if (t.IsEnum)
            {
                return "enum";
            }
            if (t == typeof(bool))
            {
                return "boolean";
            }
            if (t == typeof(int) || t == typeof(long) || t == typeof(short) || t == typeof(byte))
            {
                return "integer";
            }
            if (t == typeof(double) || t == typeof(decimal) || t == typeof(float))
            {
                return "number";
            }
            if (typeof(IDictionary).IsAssignableFrom(t) || t == typeof(object) || t == typeof(JsonElement))
            {
                return "object";
            }
            if (typeof(IEnumerable).IsAssignableFrom(t))
            {
                return "array";
            }
            return "object";
        }

        private static bool Compatible(string specKind, string clrKind, Type clr)
        {
            if (clr == typeof(object) || clr == typeof(JsonElement))
            {
                return true;
            }
            switch (specKind)
            {
                case "string": return clrKind == "string" || clrKind == "enum";
                case "integer": return clrKind == "integer" || clrKind == "enum";
                case "number": return clrKind == "number";
                case "boolean": return clrKind == "boolean";
                case "array": return clrKind == "array";
                case "object": return clrKind == "object";
                default: return true;
            }
        }

        private static Type ElementType(Type t)
        {
            if (t.IsArray)
            {
                return t.GetElementType();
            }
            var enumerable = t.IsGenericType && t.GetGenericTypeDefinition() == typeof(IEnumerable<>)
                ? t
                : t.GetInterfaces().FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEnumerable<>));
            return enumerable?.GetGenericArguments()[0];
        }

        private static bool IsModel(Type t)
        {
            return t.IsClass && t.Namespace == "FireflyIIINet.Model";
        }

        private static string Describe(Type t)
        {
            var underlying = Nullable.GetUnderlyingType(t);
            if (underlying != null)
            {
                return Describe(underlying) + "?";
            }
            if (t.IsGenericType)
            {
                var name = t.Name.Substring(0, t.Name.IndexOf('`'));
                return name + "<" + string.Join(", ", t.GetGenericArguments().Select(Describe)) + ">";
            }
            return t.Name;
        }

        private static IEnumerable<Type> ModelTypes()
        {
            return typeof(FireflyIIINet.Model.TagModelStore).Assembly.GetTypes()
                .Where(t => t.IsClass && t.IsPublic && t.Namespace == "FireflyIIINet.Model");
        }

        // Schemas whose model class has another name (the name is public API now).
        private static readonly Dictionary<string, string> ModelNames = new Dictionary<string, string>
        {
            // The SDK's class has always been ModelConfiguration; renaming it would break callers.
            ["Configuration"] = "ModelConfiguration",
        };

        private static string ModelName(string schemaName)
        {
            return ModelNames.TryGetValue(schemaName, out var name) ? name : schemaName;
        }

        /// <summary>The JSON name of every serialized property: public ones and [JsonInclude] non-public ones ([JsonPropertyName], else the CLR name).</summary>
        private static IEnumerable<KeyValuePair<string, PropertyInfo>> JsonProperties(Type model)
        {
            foreach (var p in model.GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
            {
                var isPublic = p.GetGetMethod() != null;
                if (p.GetIndexParameters().Length > 0 || (!isPublic && p.GetCustomAttribute<JsonIncludeAttribute>() == null))
                {
                    continue; // indexers, and non-public members System.Text.Json does not see
                }
                var ignore = p.GetCustomAttribute<JsonIgnoreAttribute>();
                if ((ignore != null && ignore.Condition == JsonIgnoreCondition.Always)
                    || p.GetCustomAttribute<JsonExtensionDataAttribute>() != null)
                {
                    continue;
                }
                var name = p.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name ?? p.Name;
                yield return new KeyValuePair<string, PropertyInfo>(name, p);
            }
        }

        // ---------------------------------------------------------------- Refit side

        private sealed class RefitMethod
        {
            public string Id;
            public string Method;
            public string Path;
            public List<string> WireParameters;
            public Type BodyType;
            public Type ResultType;
        }

        private static IEnumerable<RefitMethod> RefitMethods()
        {
            var interfaces = typeof(FireflyIIINet.Api.IAboutApi).Assembly.GetTypes()
                .Where(t => t.IsInterface && t.Namespace == "FireflyIIINet.Api");
            foreach (var api in interfaces)
            {
                foreach (var method in api.GetMethods())
                {
                    var http = method.GetCustomAttribute<HttpMethodAttribute>(inherit: true);
                    if (http == null)
                    {
                        continue; // RefitInterfaceConformanceTests requires one on every method
                    }
                    var path = http.Path;
                    var q = path.IndexOf('?');
                    if (q >= 0)
                    {
                        path = path.Substring(0, q);
                    }
                    var placeholders = new HashSet<string>(
                        Regex.Matches(path, @"\{(\w+)\}").Cast<Match>().Select(m => m.Groups[1].Value), StringComparer.Ordinal);

                    var wire = new List<string>();
                    Type body = null;
                    foreach (var p in method.GetParameters())
                    {
                        if (p.GetCustomAttribute<BodyAttribute>() != null)
                        {
                            body = p.ParameterType;
                            continue;
                        }
                        if (p.GetCustomAttribute<HeaderAttribute>() != null)
                        {
                            continue;
                        }
                        var name = p.GetCustomAttribute<AliasAsAttribute>()?.Name ?? p.Name;
                        wire.Add(placeholders.Contains(name) ? $"path '{name}'" : $"query '{name}'");
                    }

                    yield return new RefitMethod
                    {
                        Id = $"{api.Name}.{method.Name}",
                        Method = http.Method.Method.ToUpperInvariant(),
                        Path = path,
                        WireParameters = wire,
                        BodyType = body,
                        ResultType = method.ReturnType.IsGenericType ? method.ReturnType.GetGenericArguments()[0] : null,
                    };
                }
            }
        }

        /// <summary>Method and path with placeholder names erased, so {id} and {account} line up.</summary>
        private static string OperationKey(string method, string path)
        {
            return method + " " + Regex.Replace(path.TrimEnd('/'), @"\{[^}]+\}", "{}");
        }

        // ---------------------------------------------------------------- reporting

        private static void AssertNoDrift(string what, List<string> drift, Dictionary<string, string> allowed)
        {
            var unexpected = drift.Where(d => !allowed.ContainsKey(d)).Distinct().OrderBy(d => d, StringComparer.Ordinal).ToList();
            var stale = allowed.Keys.Where(a => !drift.Contains(a)).OrderBy(a => a, StringComparer.Ordinal).ToList();
            if (unexpected.Count == 0 && stale.Count == 0)
            {
                return;
            }

            var report = new StringBuilder();
            if (unexpected.Count > 0)
            {
                report.AppendLine($"{unexpected.Count} {what} drift item(s) against {OpenApiSpec.FileName}:");
                foreach (var d in unexpected)
                {
                    report.AppendLine("  - " + d);
                }
            }
            if (stale.Count > 0)
            {
                report.AppendLine($"{stale.Count} allow-list entr(y/ies) no longer match anything; remove them:");
                foreach (var s in stale)
                {
                    report.AppendLine("  - " + s);
                }
            }
            Assert.Fail(report.ToString());
        }
    }
}
