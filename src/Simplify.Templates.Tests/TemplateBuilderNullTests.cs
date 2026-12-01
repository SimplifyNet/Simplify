using System;
using System.Reflection;
using NUnit.Framework;

namespace Simplify.Templates.Tests;

[TestFixture]
public class TemplateBuilderNullTests
{
	private static readonly object[] TestCases =
	[
		(Action) (() => TemplateBuilder.FromFile(null!)),
		(Action) (() => TemplateBuilder.FromLocalFile(null!)),
		(Action) (() => TemplateBuilder.FromAssembly(null!, Assembly.GetExecutingAssembly())),
		(Action) (() => TemplateBuilder.FromCurrentAssembly(null!))
	];

	[TestCaseSource(nameof(TestCases))]
	public void NullPath_ArgumentNullException(Action templateBuilder)
	{
		// Act
		var ex = Assert.Throws<ArgumentException>(templateBuilder);

		// Assert
		Assert.That(ex!.Message, Does.Contain("Value cannot be null or empty."));
	}
}