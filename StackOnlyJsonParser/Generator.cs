using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using StackOnlyJsonParser.CodeAnalysis;
using StackOnlyJsonParser.CodeGeneration;
using StackOnlyJsonParser.CodeStructure;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace StackOnlyJsonParser
{
	[Generator]
	internal class Generator : ISourceGenerator
	{
		public void Initialize(GeneratorInitializationContext context)
		{
			context.RegisterForSyntaxNotifications(() => new MySyntaxReceiver());
		}

		public void Execute(GeneratorExecutionContext context)
		{
			var syntaxReceiver = (MySyntaxReceiver)context.SyntaxReceiver;
			var compilation = context.Compilation;
			var readerScope = ((CSharpParseOptions)context.ParseOptions).LanguageVersion >= (LanguageVersion)1100 ? "scoped " : "";

			foreach (var classSyntax in syntaxReceiver.Structs)
			{
				var semanticModel = compilation.GetSemanticModel(classSyntax.SyntaxTree);
				var type = semanticModel.GetDeclaredSymbol(classSyntax);

				if (type.HasAttribute(typeof(StackOnlyJsonTypeAttribute).FullName))
					GenerateType(context, new JsonType(type, readerScope));

				if (type.HasAttribute(typeof(StackOnlyJsonArrayAttribute).FullName))
					GenerateArray(context, new JsonArray(type, readerScope));

				if (type.HasAttribute(typeof(StackOnlyJsonDictionaryAttribute).FullName))
					GenerateDictionaty(context, new JsonDictionary(type, readerScope));

				if (type.HasAttribute(typeof(StackOnlyJsonLazyLoaderAttribute).FullName))
					GenerateLazyLoader(context, new JsonLazyLoader(type, readerScope));
			}
		}

		private void GenerateType(GeneratorExecutionContext context, JsonType type)
		{
			var code = TypeGenerator.Generate(type);

			context.AddSource($"{type.TypeName}.Generated.cs", SourceText.From(code, Encoding.UTF8));
		}

		private void GenerateArray(GeneratorExecutionContext context, JsonArray array)
		{
			var code = ArrayGenerator.Generate(array);

			context.AddSource($"{array.TypeName}.Generated.cs", SourceText.From(code, Encoding.UTF8));
		}

		private void GenerateDictionaty(GeneratorExecutionContext context, JsonDictionary dictionary)
		{
			var code = DictionaryGenerator.Generate(dictionary);

			context.AddSource($"{dictionary.TypeName}.Generated.cs", SourceText.From(code, Encoding.UTF8));
		}

		private void GenerateLazyLoader(GeneratorExecutionContext context, JsonLazyLoader lazyLoader)
		{
			var code = LazyLoaderGenerator.Generate(lazyLoader);

			context.AddSource($"{lazyLoader.TypeName}.Generated.cs", SourceText.From(code, Encoding.UTF8));
		}
	}

	internal class MySyntaxReceiver : ISyntaxReceiver
	{
		public List<StructDeclarationSyntax> Structs = new List<StructDeclarationSyntax>();

		public void OnVisitSyntaxNode(SyntaxNode syntaxNode)
		{
			if (syntaxNode is StructDeclarationSyntax structDeclarationSyntax && structDeclarationSyntax.AttributeLists.Count > 0)
			{
				Structs.Add(structDeclarationSyntax);
			}
		}
	}
}
