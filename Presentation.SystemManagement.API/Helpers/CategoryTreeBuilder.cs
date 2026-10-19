namespace Presentation.SystemManagement.API.Helpers;

/// <summary>Assembles category navigation in expected O(n), without changing source parent IDs or ordering.</summary>
internal static class CategoryTreeBuilder
{
    internal static Dictionary<int, T> Build<T>(
        IReadOnlyList<T> nodes,
        Func<T, int> getId,
        Func<T, int?> getParentId,
        Func<T, T> createParentSummary,
        Action<T, T?> setParent,
        Action<T, List<T>?> setChildren,
        Action<int, int> onCycleEdgeRemoved) where T : class
    {
        var byId = nodes.ToDictionary(getId);
        var parentIds = nodes.ToDictionary(getId, getParentId);
        var removedEdges = FindCycleEdges(parentIds, onCycleEdgeRemoved);
        var childrenByParent = new Dictionary<int, List<T>>();

        foreach (var node in nodes)
        {
            setParent(node, null);
            setChildren(node, null);
            if (getParentId(node) is not int parentId || !byId.TryGetValue(parentId, out var parent))
                continue;

            // Summaries must be detached scalar copies, never nodes from byId.
            setParent(node, createParentSummary(parent));
            if (removedEdges.Contains(getId(node)))
                continue;

            if (!childrenByParent.TryGetValue(parentId, out var children))
                childrenByParent.Add(parentId, children = new List<T>());
            children.Add(node);
        }

        foreach (var (parentId, children) in childrenByParent)
            setChildren(byId[parentId], children);

        return byId;
    }

    private static HashSet<int> FindCycleEdges(
        IReadOnlyDictionary<int, int?> parentIds, Action<int, int> onCycleEdgeRemoved)
    {
        var states = new Dictionary<int, byte>(); // 1 = current path, 2 = completed
        var path = new List<int>();
        var removedEdges = new HashSet<int>();

        foreach (var start in parentIds.Keys)
        {
            if (states.ContainsKey(start))
                continue;

            int? current = start;
            while (current is int id && parentIds.TryGetValue(id, out var parentId))
            {
                if (states.TryGetValue(id, out var state))
                {
                    if (state == 1)
                    {
                        // Every node has at most one parent. Walk this cycle once,
                        // cutting the smallest ID's parent edge independently of input order.
                        var smallestId = id;
                        var cursor = parentIds[id]!.Value;
                        while (cursor != id)
                        {
                            smallestId = Math.Min(smallestId, cursor);
                            cursor = parentIds[cursor]!.Value;
                        }
                        removedEdges.Add(smallestId);
                        onCycleEdgeRemoved(smallestId, parentIds[smallestId]!.Value);
                    }
                    break;
                }

                states.Add(id, 1);
                path.Add(id);
                current = parentId;
            }

            foreach (var id in path)
                states[id] = 2;
            path.Clear();
        }

        return removedEdges;
    }
}
