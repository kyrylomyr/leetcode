namespace BuildOrder;

public class Builder
{
    private readonly Project[] projects;
    private readonly Relation[] relations;

    private List<Project> buildOrder = new List<Project>();
    private HashSet<Project> processedProjects = new HashSet<Project>();

    public Builder(IEnumerable<Project> projects, params Relation[] relations)
    {
        this.projects = projects?.ToArray() ?? throw new ArgumentNullException(nameof(projects));
        this.relations = relations;
    }

    public IEnumerable<Project> OrderProjects()
    {
        var nodes = BuildGraph();
        
        buildOrder = new List<Project>();
        processedProjects = new HashSet<Project>();
        foreach (var node in nodes)
        {
            if (processedProjects.Contains(node.Value))
            {
                continue;
            }

            var visitedProjects = new HashSet<Project>();
            VisitDependencies(node, visitedProjects);
        }

        return buildOrder;
    }

    private void VisitDependencies(Node<Project> node, HashSet<Project> visitedProjects)
    {
        if (visitedProjects.Contains(node.Value))
        {
            throw new Exception("Circular dependency detected");
        }

        if (processedProjects.Contains(node.Value))
        {
            return;
        }

        visitedProjects.Add(node.Value);

        foreach (var dependency in node.Nodes)
        {
            VisitDependencies(dependency, visitedProjects);
        }

        processedProjects.Add(node.Value);
        buildOrder.Add(node.Value);
    }

    private IEnumerable<Node<Project>> BuildGraph()
    {
        var nodes = new Dictionary<Project, Node<Project>>();
        foreach (var project in projects)
        {
            nodes[project] = new Node<Project>(project);
        }

        foreach (var relation in relations)
        {
            var project = nodes[relation.Project];
            var dependency = nodes[relation.Dependency];
            project.Nodes.Add(dependency);
        }

        return nodes.Values;
    }
}
