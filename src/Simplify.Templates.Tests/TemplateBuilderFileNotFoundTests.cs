using System;
using System.IO;
using System.Reflection;
using NUnit.Framework;

namespace Simplify.Templates.Tests;

[TestFixture]
public class TemplateBuilderFileNotFoundTests
{
	private const string FilePath = "NotFoundFile.txt";

	private static readonly object[] TestCases =
	[
		(Action) (() => TemplateBuilder.FromFile(FilePath)),
		(Action) (() => TemplateBuilder.FromLocalFile(FilePath)),
		(Action) (() => TemplateBuilder.FromAssembly(FilePath, Assembly.GetExecutingAssembly())),
		(Action) (() => TemplateBuilder.FromCurrentAssembly(FilePath))
	];

	[TestCaseSource(nameof(TestCases))]
	public void FileNotExist_FileNotFoundException(Action templateBuilder)
	{
		// Act
		var ex = Assert.Throws<FileNotFoundException>(templateBuilder);

		// Assert

		Assert.That(ex.Message, Does.StartWith("Template file not found"));
		Assert.That(ex.Message, Does.EndWith("NotFoundFile.txt"));
	}
}