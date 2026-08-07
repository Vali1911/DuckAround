using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class GridPathfinding : MonoBehaviour
{
    // Tilemaps
    public Tilemap waterTilemap;

    // Waterlily obstacles
    public LayerMask waterlilyLayer;
    public float obstacleCheckRadius = 0.3f;

    private static readonly Vector3Int[] Directions =
    {
        Vector3Int.up,
        Vector3Int.down,
        Vector3Int.left,
        Vector3Int.right
    };

    public List<Vector3> FindPath(Vector3 startPosition, Vector3 targetPosition)
    {
        Vector3Int startCell = waterTilemap.WorldToCell(startPosition);
        Vector3Int targetCell = waterTilemap.WorldToCell(targetPosition);

        // Falls das Ziel selbst kein Wasser ist,
        // auf die nächste begehbare Zelle ausweichen. Eine Waterlily auf dem
        // Zielfeld blockiert das Ziel selbst NICHT mehr - der Fox kollidiert
        // physisch nicht mehr mit Waterlilies und soll die Duck immer erreichen.
        if (!IsWaterTile(targetCell))
        {
            targetCell = FindNearestWaterCell(targetCell, startCell);
        }

        List<Vector3Int> openSet = new List<Vector3Int> { startCell };
        Dictionary<Vector3Int, Vector3Int> cameFrom = new Dictionary<Vector3Int, Vector3Int>();
        Dictionary<Vector3Int, float> gScore = new Dictionary<Vector3Int, float> { [startCell] = 0f };
        Dictionary<Vector3Int, float> fScore = new Dictionary<Vector3Int, float>
        {
            [startCell] = Heuristic(startCell, targetCell)
        };

        while (openSet.Count > 0)
        {
            Vector3Int currentCell = GetLowestFScoreCell(openSet, fScore);

            if (currentCell == targetCell)
            {
                List<Vector3> rawPath = CreatePath(cameFrom, startCell, targetCell);
                return SimplifyPath(rawPath, startPosition, targetCell);
            }

            openSet.Remove(currentCell);

            foreach (Vector3Int direction in Directions)
            {
                Vector3Int neighborCell = currentCell + direction;

                // Die Zielzelle selbst ist immer passierbar,
                // alle anderen Zellen müssen weiterhin frei von Waterlilies sein.
                bool isFinalTarget = neighborCell == targetCell;
                if (!isFinalTarget && !IsWalkable(neighborCell))
                {
                    continue;
                }
                if (isFinalTarget && !IsWaterTile(neighborCell))
                {
                    continue;
                }

                float tentativeGScore = gScore[currentCell] + 1f;
                if (gScore.TryGetValue(neighborCell, out float existingGScore) &&
                    tentativeGScore >= existingGScore)
                {
                    continue;
                }

                cameFrom[neighborCell] = currentCell;
                gScore[neighborCell] = tentativeGScore;
                fScore[neighborCell] = tentativeGScore + Heuristic(neighborCell, targetCell);

                if (!openSet.Contains(neighborCell))
                {
                    openSet.Add(neighborCell);
                }
            }
        }

        return new List<Vector3>();
    }

    private float Heuristic(Vector3Int a, Vector3Int b)
    {
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
    }

    private Vector3Int GetLowestFScoreCell(
        List<Vector3Int> openSet,
        Dictionary<Vector3Int, float> fScore)
    {
        Vector3Int bestCell = openSet[0];
        float bestScore = fScore[bestCell];

        for (int i = 1; i < openSet.Count; i++)
        {
            float score = fScore[openSet[i]];
            if (score < bestScore)
            {
                bestCell = openSet[i];
                bestScore = score;
            }
        }

        return bestCell;
    }

    private bool IsWaterTile(Vector3Int cellPosition)
    {
        return waterTilemap.HasTile(cellPosition);
    }

    private bool IsBlockedByWaterlily(Vector3Int cellPosition)
    {
        Vector3 worldPosition = waterTilemap.GetCellCenterWorld(cellPosition);
        Vector2 cellSize = waterTilemap.cellSize;
        return Physics2D.OverlapBox(worldPosition, cellSize, 0f, waterlilyLayer);
    }

    private bool IsWalkable(Vector3Int cellPosition)
    {
        return IsWaterTile(cellPosition) && !IsBlockedByWaterlily(cellPosition);
    }

    private Vector3Int FindNearestWaterCell(Vector3Int targetCell, Vector3Int startCell)
    {
        Queue<Vector3Int> frontier = new Queue<Vector3Int>();
        HashSet<Vector3Int> visited = new HashSet<Vector3Int> { targetCell };
        frontier.Enqueue(targetCell);

        List<Vector3Int> candidates = new List<Vector3Int>();

        while (frontier.Count > 0 && candidates.Count == 0)
        {
            int ringSize = frontier.Count;
            for (int i = 0; i < ringSize; i++)
            {
                Vector3Int currentCell = frontier.Dequeue();

                if (IsWaterTile(currentCell))
                {
                    candidates.Add(currentCell);
                }

                foreach (Vector3Int direction in Directions)
                {
                    Vector3Int neighborCell = currentCell + direction;
                    if (visited.Contains(neighborCell))
                    {
                        continue;
                    }
                    visited.Add(neighborCell);
                    frontier.Enqueue(neighborCell);
                }
            }
        }

        if (candidates.Count == 0)
        {
            return targetCell;
        }

        Vector3Int bestCell = candidates[0];
        float bestDistance = Heuristic(bestCell, startCell);

        for (int i = 1; i < candidates.Count; i++)
        {
            float distance = Heuristic(candidates[i], startCell);
            if (distance < bestDistance)
            {
                bestCell = candidates[i];
                bestDistance = distance;
            }
        }

        return bestCell;
    }

    private List<Vector3> CreatePath(
        Dictionary<Vector3Int, Vector3Int> cameFrom,
        Vector3Int startCell,
        Vector3Int targetCell)
    {
        List<Vector3> path = new List<Vector3>();
        Vector3Int currentCell = targetCell;

        while (currentCell != startCell)
        {
            path.Add(waterTilemap.GetCellCenterWorld(currentCell));
            currentCell = cameFrom[currentCell];
        }

        path.Reverse();
        return path;
    }

    private List<Vector3> SimplifyPath(List<Vector3> path, Vector3 startPosition, Vector3Int targetCell)
    {
        if (path.Count <= 1)
        {
            return path;
        }

        List<Vector3> simplifiedPath = new List<Vector3>();
        Vector3 anchor = startPosition;
        int index = 0;

        while (index < path.Count)
        {
            int furthestVisible = index;
            for (int lookahead = index; lookahead < path.Count; lookahead++)
            {
                // Die letzte Wegstrecke zur Zielzelle darf auch dann als frei gelten,
                // wenn dort eine Waterlily liegt - der Fox erreicht die Duck immer.
                bool segmentEndsAtTarget = waterTilemap.WorldToCell(path[lookahead]) == targetCell;
                if (HasLineOfSight(anchor, path[lookahead], segmentEndsAtTarget))
                {
                    furthestVisible = lookahead;
                }
            }

            simplifiedPath.Add(path[furthestVisible]);
            anchor = path[furthestVisible];
            index = furthestVisible + 1;
        }

        return simplifiedPath;
    }

    private bool HasLineOfSight(Vector3 from, Vector3 to, bool ignoreWaterlilyAtEnd = false)
    {
        Vector2 direction = to - from;
        float distance = direction.magnitude;

        if (distance > 0f && !ignoreWaterlilyAtEnd)
        {
            RaycastHit2D hit = Physics2D.CircleCast(
                from,
                obstacleCheckRadius,
                direction.normalized,
                distance,
                waterlilyLayer
            );
            if (hit.collider != null)
            {
                return false;
            }
        }

        int steps = Mathf.Max(1, Mathf.CeilToInt(distance / (waterTilemap.cellSize.x * 0.5f)));

        for (int i = 1; i < steps; i++)
        {
            Vector3 point = Vector3.Lerp(from, to, (float)i / steps);
            if (!waterTilemap.HasTile(waterTilemap.WorldToCell(point)))
            {
                return false;
            }
        }

        return true;
    }
}