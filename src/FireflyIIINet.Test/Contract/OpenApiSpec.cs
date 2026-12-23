/*
 * Loads the vendored OpenAPI spec the SDK is pinned to (api/ at the repo root) with YamlDotNet's
 * representation model, and resolves local '#/components/...' references. Only what the contract
 * tests need: paths with their operations and parameters, and components/schemas.
 */

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using YamlDotNet.RepresentationModel;

namespace FireflyIIINet.Test.Contract
{
    internal sealed class OpenApiSpec
    {
        /// <summary>The spec the SDK is built from: the highest vendored v1 version.</summary>
        public const string FileName = "firefly-iii-v6.7.8-v1.yaml";

        private static readonly Lazy<OpenApiSpec> current = new Lazy<OpenApiSpec>(() => Load(FileName));

        public static OpenApiSpec Current => current.Value;

        public YamlMappingNode Root { get; }

        private OpenApiSpec(YamlMappingNode root)
        {
            Root = root;
        }

        public static OpenApiSpec Load(string fileName)
        {
            var path = Path.Combine(FindRepoRoot(), "api", fileName);
            using (var reader = new StreamReader(path))
            {
                var stream = new YamlStream();
                stream.Load(reader);
                return new OpenApiSpec((YamlMappingNode)stream.Documents[0].RootNode);
            }
        }

        /// <summary>Walks up from the test's base directory to the folder holding FireflyIIINet.sln.</summary>
        public static string FindRepoRoot()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                if (File.Exists(Path.Combine(dir.FullName, "FireflyIIINet.sln")))
                {
                    return dir.FullName;
                }
                dir = dir.Parent;
            }
            throw new InvalidOperationException("FireflyIIINet.sln not found above " + AppContext.BaseDirectory);
        }

        public IEnumerable<SpecOperation> Operations()
        {
            var verbs = new[] { "get", "put", "post", "delete", "patch", "head", "options" };
            foreach (var path in Map(Root, "paths").Children)
            {
                var pathNode = (YamlMappingNode)path.Value;
                var shared = Seq(pathNode, "parameters");
                foreach (var op in pathNode.Children)
                {
                    var verb = ((YamlScalarNode)op.Key).Value;
                    if (!verbs.Contains(verb))
                    {
                        continue;
                    }
                    var parameters = shared.Concat(Seq((YamlMappingNode)op.Value, "parameters"))
                        .Select(p => Resolve(p))
                        .OfType<YamlMappingNode>()
                        .Select(p => new SpecParameter(Scalar(p, "name"), Scalar(p, "in")))
                        .ToList();
                    yield return new SpecOperation(verb.ToUpperInvariant(), ((YamlScalarNode)path.Key).Value, parameters, (YamlMappingNode)op.Value);
                }
            }
        }

        public IEnumerable<KeyValuePair<string, YamlMappingNode>> Schemas()
        {
            var schemas = Map(Map(Root, "components"), "schemas");
            return schemas.Children.Select(c => new KeyValuePair<string, YamlMappingNode>(
                ((YamlScalarNode)c.Key).Value, (YamlMappingNode)c.Value));
        }

        /// <summary>Follows a local $ref (once per hop) to the node it names.</summary>
        public YamlNode Resolve(YamlNode node)
        {
            var hops = 0;
            while (node is YamlMappingNode map && Scalar(map, "$ref") is string reference)
            {
                if (!reference.StartsWith("#/") || ++hops > 16)
                {
                    throw new InvalidOperationException("Unsupported $ref " + reference);
                }
                YamlNode target = Root;
                foreach (var segment in reference.Substring(2).Split('/'))
                {
                    target = ((YamlMappingNode)target).Children[new YamlScalarNode(segment)];
                }
                node = target;
            }
            return node;
        }

        /// <summary>The schema name a $ref points at ('#/components/schemas/X' gives X), or null.</summary>
        public static string RefName(YamlMappingNode node)
        {
            var reference = Scalar(node, "$ref");
            return reference?.Substring(reference.LastIndexOf('/') + 1);
        }

        public static string Scalar(YamlMappingNode node, string key)
        {
            return node.Children.TryGetValue(new YamlScalarNode(key), out var value) && value is YamlScalarNode s
                ? s.Value
                : null;
        }

        public static YamlMappingNode Map(YamlMappingNode node, string key)
        {
            return node.Children.TryGetValue(new YamlScalarNode(key), out var value) ? value as YamlMappingNode : null;
        }

        public static IEnumerable<YamlNode> Seq(YamlMappingNode node, string key)
        {
            return node.Children.TryGetValue(new YamlScalarNode(key), out var value) && value is YamlSequenceNode s
                ? s.Children
                : Enumerable.Empty<YamlNode>();
        }
    }

    internal sealed class SpecOperation
    {
        public SpecOperation(string method, string path, IReadOnlyList<SpecParameter> parameters, YamlMappingNode node)
        {
            Method = method;
            Path = path;
            Parameters = parameters;
            Node = node;
        }

        /// <summary>The operation object itself (requestBody, responses, ...).</summary>
        public YamlMappingNode Node { get; }

        public string Method { get; }
        public string Path { get; }
        public IReadOnlyList<SpecParameter> Parameters { get; }
    }

    internal sealed class SpecParameter
    {
        public SpecParameter(string name, string location)
        {
            Name = name;
            In = location;
        }

        public string Name { get; }
        public string In { get; }
    }
}
