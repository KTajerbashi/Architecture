namespace Architecture.SharedKernel.Extensions;

public static class TreeExtensions
{
    // ============================================================
    // 1. TRAVERSAL METHODS
    // ============================================================

    /// <summary>
    /// Depth-first pre-order traversal (node → children).
    /// </summary>
    public static IEnumerable<T> TraversePreOrder<T>(
        this T root,
        Func<T, IEnumerable<T>> childrenSelector)
    {
        if (root is null) yield break;

        var stack = new Stack<T>();
        stack.Push(root);

        while (stack.Count > 0)
        {
            var node = stack.Pop();
            yield return node;

            var children = childrenSelector(node);
            if (children is null) continue;

            // Push in reverse so enumeration order is preserved
            foreach (var child in children.Reverse())
                stack.Push(child);
        }
    }

    /// <summary>
    /// Depth-first post-order traversal (children → node).
    /// </summary>
    public static IEnumerable<T> TraversePostOrder<T>(
        this T root,
        Func<T, IEnumerable<T>> childrenSelector)
    {
        if (root is null) yield break;

        var stack = new Stack<(T node, bool visited)>();
        stack.Push((root, false));

        while (stack.Count > 0)
        {
            var (node, visited) = stack.Pop();

            if (visited)
            {
                yield return node;
                continue;
            }

            stack.Push((node, true));
            var children = childrenSelector(node);
            if (children is null) continue;

            foreach (var child in children.Reverse())
                stack.Push((child, false));
        }
    }

    /// <summary>
    /// Breadth-first level-order traversal.
    /// </summary>
    public static IEnumerable<T> TraverseBreadthFirst<T>(
        this T root,
        Func<T, IEnumerable<T>> childrenSelector)
    {
        if (root is null) yield break;

        var queue = new Queue<T>();
        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            var node = queue.Dequeue();
            yield return node;

            var children = childrenSelector(node);
            if (children is null) continue;

            foreach (var child in children)
                queue.Enqueue(child);
        }
    }

    /// <summary>
    /// Breadth-first traversal grouped by level.
    /// </summary>
    public static IEnumerable<IReadOnlyList<T>> TraverseByLevel<T>(
        this T root,
        Func<T, IEnumerable<T>> childrenSelector)
    {
        if (root is null) yield break;

        var currentLevel = new List<T> { root };

        while (currentLevel.Count > 0)
        {
            yield return currentLevel;

            var nextLevel = new List<T>();
            foreach (var node in currentLevel)
            {
                var children = childrenSelector(node);
                if (children is null) continue;
                nextLevel.AddRange(children);
            }
            currentLevel = nextLevel;
        }
    }

    // ============================================================
    // 2. SEARCH METHODS
    // ============================================================

    /// <summary>
    /// Finds the first node matching a predicate (pre-order).
    /// </summary>
    public static T FindNode<T>(
        this T root,
        Func<T, IEnumerable<T>> childrenSelector,
        Func<T, bool> predicate)
        where T : class
    {
        return root.TraversePreOrder(childrenSelector).FirstOrDefault(predicate);
    }

    /// <summary>
    /// Finds all nodes matching a predicate.
    /// </summary>
    public static IEnumerable<T> FindAllNodes<T>(
        this T root,
        Func<T, IEnumerable<T>> childrenSelector,
        Func<T, bool> predicate)
    {
        return root.TraversePreOrder(childrenSelector).Where(predicate);
    }

    /// <summary>
    /// Finds the path from root to the first matching node (inclusive).
    /// Returns null if no match found.
    /// </summary>
    public static IReadOnlyList<T>? FindPath<T>(
        this T root,
        Func<T, IEnumerable<T>> childrenSelector,
        Func<T, bool> predicate)
        where T : class
    {
        var path = new List<T>();

        bool Dfs(T node)
        {
            path.Add(node);

            if (predicate(node)) return true;

            var children = childrenSelector(node);
            if (children != null)
            {
                foreach (var child in children)
                    if (Dfs(child)) return true;
            }

            path.RemoveAt(path.Count - 1);
            return false;
        }

        return Dfs(root) ? path : null;
    }

    // ============================================================
    // 3. METRICS
    // ============================================================

    /// <summary>
    /// Counts all nodes in the tree (including root).
    /// </summary>
    public static int CountNodes<T>(
        this T root,
        Func<T, IEnumerable<T>> childrenSelector)
    {
        return root.TraversePreOrder(childrenSelector).Count();
    }

    /// <summary>
    /// Gets the maximum depth (root = 1). Empty tree (null) = 0.
    /// </summary>
    public static int GetDepth<T>(
        this T root,
        Func<T, IEnumerable<T>> childrenSelector)
    {
        if (root is null) return 0;

        int maxDepth = 0;
        var stack = new Stack<(T node, int depth)>();
        stack.Push((root, 1));

        while (stack.Count > 0)
        {
            var (node, depth) = stack.Pop();
            if (depth > maxDepth) maxDepth = depth;

            var children = childrenSelector(node);
            if (children is null) continue;

            foreach (var child in children)
                stack.Push((child, depth + 1));
        }

        return maxDepth;
    }

    /// <summary>
    /// Gets all leaf nodes.
    /// </summary>
    public static IEnumerable<T> GetLeaves<T>(
        this T root,
        Func<T, IEnumerable<T>> childrenSelector)
    {
        return root.TraversePreOrder(childrenSelector)
            .Where(n =>
            {
                var c = childrenSelector(n);
                return c is null || !c.Any();
            });
    }

    // ============================================================
    // 4. TRANSFORMATION
    // ============================================================

    /// <summary>
    /// Projects a tree into a new tree structure using a selector.
    /// </summary>
    public static TResult? Project<T, TResult>(
        this T root,
        Func<T, IEnumerable<T>> childrenSelector,
        Func<T, TResult> selector,
        Func<TResult, TResult, TResult> attachChild)
        where T : class
    {
        if (root is null) return default;

        var newRoot = selector(root);
        var children = childrenSelector(root);
        if (children is null) return newRoot;

        foreach (var child in children)
        {
            var newChild = child.Project(childrenSelector, selector, attachChild);
            if (newChild is not null)
                newRoot = attachChild(newRoot, newChild);
        }

        return newRoot;
    }

    /// <summary>
    /// Flattens the tree into a list.
    /// </summary>
    public static IReadOnlyList<T> Flatten<T>(
        this T root,
        Func<T, IEnumerable<T>> childrenSelector)
    {
        return root.TraversePreOrder(childrenSelector).ToList();
    }

    // ============================================================
    // 5. VALIDATION
    // ============================================================

    /// <summary>
    /// Checks whether the tree contains any cycles reachable from root.
    /// Requires a key selector to identify nodes.
    /// </summary>
    public static bool HasCycle<T, TKey>(
        this T root,
        Func<T, IEnumerable<T>> childrenSelector,
        Func<T, TKey> keySelector,
        IEqualityComparer<TKey>? comparer = null)
    {
        if (root is null) return false;

        var visited = new HashSet<TKey>(comparer ?? EqualityComparer<TKey>.Default);
        var inStack = new HashSet<TKey>(comparer ?? EqualityComparer<TKey>.Default);
        var stack = new Stack<(T node, IEnumerator<T>? children)>();

        stack.Push((root, null));
        visited.Add(keySelector(root));
        inStack.Add(keySelector(root));

        while (stack.Count > 0)
        {
            var (node, children) = stack.Peek();

            if (children is null)
            {
                var c = childrenSelector(node)?.GetEnumerator();
                stack.Pop();
                stack.Push((node, c));
                children = c;
            }

            if (children is null || !children.MoveNext())
            {
                inStack.Remove(keySelector(node));
                stack.Pop();
                continue;
            }

            var child = children.Current;
            var key = keySelector(child);

            if (inStack.Contains(key)) return true;

            if (visited.Add(key))
            {
                inStack.Add(key);
                stack.Push((child, null));
            }
        }

        return false;
    }

    /// <summary>
    /// Ensures the tree is a valid tree (no cycles, single path to each node).
    /// </summary>
    public static bool IsValidTree<T, TKey>(
        this T root,
        Func<T, IEnumerable<T>> childrenSelector,
        Func<T, TKey> keySelector,
        IEqualityComparer<TKey>? comparer = null)
    {
        if (root is null) return true;

        var seen = new HashSet<TKey>(comparer ?? EqualityComparer<TKey>.Default);

        foreach (var node in root.TraversePreOrder(childrenSelector))
        {
            if (!seen.Add(keySelector(node)))
                return false; // duplicate node / diamond / cycle
        }

        return true;
    }
}
