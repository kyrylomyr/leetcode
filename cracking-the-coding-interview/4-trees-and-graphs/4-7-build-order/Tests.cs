using FluentAssertions;
using NUnit.Framework;

namespace BuildOrder;

[TestFixture]
public class Tests
{
    [Test]
    public void Constructor_When_null_projects_Should_throw_ArgumentNullException()
    {
        Action act = () => new Builder(null!);
        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void Build_When_projects_without_dependencies_Should_return_projects_in_order()
    {
        var projects = new[]
        {
            new Project("a"),
            new Project("b"),
            new Project("c")
        };

        var builder = new Builder(projects);

        var buildOrder = builder.OrderProjects();

        buildOrder.Should().BeEquivalentTo(projects);
    }

    [Test]
    public void Build_When_projects_with_dependencies_Should_return_projects_in_order()
    {
        var projectA = new Project("a");
        var projectB = new Project("b");
        var projectC = new Project("c");
        var projectD = new Project("d");
        var projectE = new Project("e");
        var projectF = new Project("f");

        var projects = new[]
        {
            projectA,
            projectB,
            projectC,
            projectD,
            projectE,
            projectF
        };

        var relations = new[]
        {
            new Relation(projectA, projectD),
            new Relation(projectF, projectB),
            new Relation(projectB, projectD),
            new Relation(projectF, projectA),
            new Relation(projectD, projectC)
        };

        var builder = new Builder(projects, relations);

        var buildOrder = builder.OrderProjects().ToList();

        buildOrder.Should().BeEquivalentTo(projects);
        foreach (var relation in relations)
        {
            buildOrder.IndexOf(relation.Dependency).Should().BeLessThan(
                buildOrder.IndexOf(relation.Project));
        }
    }

    [Test]
    public void Build_When_projects_with_circle_dependencies_Should_throw_exception()
    {
        var projectA = new Project("a");
        var projectB = new Project("b");
        var projectC = new Project("c");
        var projectD = new Project("d");
        var projectE = new Project("e");

        var projects = new[]
        {
            projectA,
            projectB,
            projectC,
            projectD,
            projectE
        };

        var relations = new[]
        {
            new Relation(projectB, projectA),
            new Relation(projectC, projectB),
            new Relation(projectD, projectC),
            new Relation(projectB, projectD)
        };

        var builder = new Builder(projects, relations);

        Action act = () => builder.OrderProjects();

        act.Should().Throw<Exception>();
    }
}