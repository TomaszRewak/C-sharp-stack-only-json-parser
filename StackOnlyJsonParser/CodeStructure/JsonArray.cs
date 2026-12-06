using Microsoft.CodeAnalysis;
using StackOnlyJsonParser.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Text;

namespace StackOnlyJsonParser.CodeStructure
{
	internal sealed class JsonArray
	{
		public string Accesibility { get; set; }
		public string Namespace { get; }
		public string TypeName { get; }
		public string ReaderScope { get; }
		public JsonDataType ElementType { get; }

		public JsonArray(INamedTypeSymbol type, string readerScope)
		{
			var attributeData = type.GetAttribute(typeof(StackOnlyJsonArrayAttribute).FullName);

			Accesibility = type.DeclaredAccessibility.ToString().ToLower();
			Namespace = type.GetNamespace();
			TypeName = type.Name;
			ReaderScope = readerScope;
			ElementType = new JsonDataType((INamedTypeSymbol)attributeData.ConstructorArguments[0].Value);
		}
	}
}
