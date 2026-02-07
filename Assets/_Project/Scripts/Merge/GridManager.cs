// ============================================================================
// ANIMAL MERGE: GRID MANAGER
// Grid creation, management, and spatial queries
// AAA-Quality Production Code
// ============================================================================

using System.Collections.Generic;
using UnityEngine;
using AnimalMerge.Core;

namespace AnimalMerge.Merge
{
    /// <summary>
    /// Manages the game grid - creation, cell access, and spatial queries.
    /// </summary>
    public class GridManager : MonoBehaviour
    {
        #region Singleton
        
        private static GridManager _instance;
        public static GridManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<GridManager>();
                }
                return _instance;
            }
        }
        
        #endregion
        
        #region Configuration
        
        [Header("Grid Configuration")]
        [SerializeField] private int _width = Constants.DEFAULT_GRID_WIDTH;
        [SerializeField] private int _height = Constants.DEFAULT_GRID_HEIGHT;
        [SerializeField] private float _cellSize = Constants.GRID_CELL_SIZE;
        [SerializeField] private float _spacing = Constants.GRID_SPACING;
        
        [Header("Prefabs")]
        [SerializeField] private GameObject _cellPrefab;
        
        [Header("Transform")]
        [SerializeField] private Transform _gridContainer;
        
        #endregion
        
        #region Properties
        
        public int Width => _width;
        public int Height => _height;
        public int TotalCells => _width * _height;
        
        public Vector3 GridOrigin => _gridContainer != null ? _gridContainer.position : transform.position;
        public Vector3 GridCenter => GridOrigin + new Vector3(
            (_width - 1) * (_cellSize + _spacing) * 0.5f,
            (_height - 1) * (_cellSize + _spacing) * 0.5f,
            0f
        );
        
        #endregion
        
        #region Internal Data
        
        private GridCell[,] _cells;
        private Dictionary<Vector2Int, GridCell> _cellLookup = new Dictionary<Vector2Int, GridCell>();
        private bool _isInitialized;
        
        #endregion
        
        #region Unity Lifecycle
        
        private void Awake()
        {
            _instance = this;
            
            if (_gridContainer == null)
            {
                _gridContainer = transform;
            }
        }
        
        #endregion
        
        #region Initialization
        
        /// <summary>
        /// Creates the grid with the specified dimensions.
        /// </summary>
        public void CreateGrid(int width, int height)
        {
            // Clear existing grid
            ClearGrid();
            
            _width = width;
            _height = height;
            _cells = new GridCell[width, height];
            _cellLookup.Clear();
            
            float totalWidth = width * (_cellSize + _spacing) - _spacing;
            float totalHeight = height * (_cellSize + _spacing) - _spacing;
            Vector3 startOffset = new Vector3(-totalWidth * 0.5f, -totalHeight * 0.5f, 0f);
            
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    Vector2Int gridPos = new Vector2Int(x, y);
                    Vector3 worldPos = GridOrigin + startOffset + new Vector3(
                        x * (_cellSize + _spacing) + _cellSize * 0.5f,
                        y * (_cellSize + _spacing) + _cellSize * 0.5f,
                        0f
                    );
                    
                    GridCell cell = CreateCell(gridPos, worldPos);
                    _cells[x, y] = cell;
                    _cellLookup[gridPos] = cell;
                }
            }
            
            _isInitialized = true;
            Debug.Log($"[GridManager] Created {width}x{height} grid ({TotalCells} cells).");
        }
        
        /// <summary>
        /// Creates a single cell.
        /// </summary>
        private GridCell CreateCell(Vector2Int gridPos, Vector3 worldPos)
        {
            GameObject cellObj;
            
            if (_cellPrefab != null)
            {
                cellObj = Instantiate(_cellPrefab, worldPos, Quaternion.identity, _gridContainer);
            }
            else
            {
                cellObj = new GameObject($"Cell_{gridPos.x}_{gridPos.y}");
                cellObj.transform.position = worldPos;
                cellObj.transform.SetParent(_gridContainer);
                
                // Add basic components
                var sr = cellObj.AddComponent<SpriteRenderer>();
                sr.color = new Color(0.9f, 0.9f, 0.9f, 0.3f);
                
                cellObj.AddComponent<BoxCollider2D>();
            }
            
            cellObj.name = $"Cell_{gridPos.x}_{gridPos.y}";
            
            var cell = cellObj.GetComponent<GridCell>();
            if (cell == null)
            {
                cell = cellObj.AddComponent<GridCell>();
            }
            
            cell.Initialize(gridPos);
            
            return cell;
        }
        
        /// <summary>
        /// Clears the entire grid.
        /// </summary>
        public void ClearGrid()
        {
            if (_cells != null)
            {
                for (int x = 0; x < _width; x++)
                {
                    for (int y = 0; y < _height; y++)
                    {
                        if (_cells[x, y] != null)
                        {
                            // Return animal to pool
                            var animal = _cells[x, y].CurrentAnimal;
                            if (animal != null)
                            {
                                ObjectPooler.Instance?.Despawn(animal.gameObject);
                            }
                            
                            Destroy(_cells[x, y].gameObject);
                        }
                    }
                }
            }
            
            _cells = null;
            _cellLookup.Clear();
            _isInitialized = false;
        }
        
        /// <summary>
        /// Plays the grid build animation as per GDD Section 5.3.
        /// </summary>
        public void PlayBuildAnimation()
        {
            if (!_isInitialized) return;
            
            for (int x = 0; x < _width; x++)
            {
                for (int y = 0; y < _height; y++)
                {
                    float delay = x * Constants.LEVEL_START_COLUMN_DELAY + y * 0.02f;
                    _cells[x, y]?.PlayBounceAnimation(delay);
                }
            }
        }
        
        #endregion
        
        #region Cell Access
        
        /// <summary>
        /// Gets a cell at the specified grid position.
        /// </summary>
        public GridCell GetCell(Vector2Int position)
        {
            if (!IsValidPosition(position)) return null;
            
            if (_cellLookup.TryGetValue(position, out GridCell cell))
            {
                return cell;
            }
            
            return null;
        }
        
        /// <summary>
        /// Gets a cell at the specified x, y coordinates.
        /// </summary>
        public GridCell GetCell(int x, int y)
        {
            return GetCell(new Vector2Int(x, y));
        }
        
        /// <summary>
        /// Gets the cell at a world position.
        /// </summary>
        public GridCell GetCellAtWorldPosition(Vector3 worldPos)
        {
            Vector2Int gridPos = WorldToGridPosition(worldPos);
            return GetCell(gridPos);
        }
        
        /// <summary>
        /// Checks if a grid position is valid.
        /// </summary>
        public bool IsValidPosition(Vector2Int position)
        {
            return position.x >= 0 && position.x < _width &&
                   position.y >= 0 && position.y < _height;
        }
        
        /// <summary>
        /// Converts world position to grid position.
        /// </summary>
        public Vector2Int WorldToGridPosition(Vector3 worldPos)
        {
            if (!_isInitialized) return new Vector2Int(-1, -1);
            
            float totalWidth = _width * (_cellSize + _spacing) - _spacing;
            float totalHeight = _height * (_cellSize + _spacing) - _spacing;
            Vector3 startOffset = new Vector3(-totalWidth * 0.5f, -totalHeight * 0.5f, 0f);
            
            Vector3 localPos = worldPos - GridOrigin - startOffset;
            
            int x = Mathf.RoundToInt(localPos.x / (_cellSize + _spacing));
            int y = Mathf.RoundToInt(localPos.y / (_cellSize + _spacing));
            
            return new Vector2Int(
                Mathf.Clamp(x, 0, _width - 1),
                Mathf.Clamp(y, 0, _height - 1)
            );
        }
        
        /// <summary>
        /// Converts grid position to world position.
        /// </summary>
        public Vector3 GridToWorldPosition(Vector2Int gridPos)
        {
            var cell = GetCell(gridPos);
            return cell != null ? cell.WorldPosition : Vector3.zero;
        }
        
        #endregion
        
        #region Cell Queries
        
        /// <summary>
        /// Gets all cells in the grid.
        /// </summary>
        public List<GridCell> GetAllCells()
        {
            var result = new List<GridCell>();
            
            foreach (var cell in _cellLookup.Values)
            {
                result.Add(cell);
            }
            
            return result;
        }
        
        /// <summary>
        /// Gets all occupied cells.
        /// </summary>
        public List<GridCell> GetAllOccupiedCells()
        {
            var result = new List<GridCell>();
            
            foreach (var cell in _cellLookup.Values)
            {
                if (cell.HasAnimal)
                {
                    result.Add(cell);
                }
            }
            
            return result;
        }
        
        /// <summary>
        /// Gets all empty cells.
        /// </summary>
        public List<GridCell> GetAllEmptyCells()
        {
            var result = new List<GridCell>();
            
            foreach (var cell in _cellLookup.Values)
            {
                if (cell.CanAcceptAnimal)
                {
                    result.Add(cell);
                }
            }
            
            return result;
        }
        
        /// <summary>
        /// Gets adjacent cells to a position.
        /// </summary>
        public List<GridCell> GetAdjacentCells(Vector2Int position, bool includeDiagonal = true)
        {
            var result = new List<GridCell>();
            
            // Orthogonal directions
            Vector2Int[] orthogonal = {
                new Vector2Int(1, 0),
                new Vector2Int(-1, 0),
                new Vector2Int(0, 1),
                new Vector2Int(0, -1)
            };
            
            // Diagonal directions
            Vector2Int[] diagonal = {
                new Vector2Int(1, 1),
                new Vector2Int(1, -1),
                new Vector2Int(-1, 1),
                new Vector2Int(-1, -1)
            };
            
            foreach (var dir in orthogonal)
            {
                var cell = GetCell(position + dir);
                if (cell != null)
                {
                    result.Add(cell);
                }
            }
            
            if (includeDiagonal)
            {
                foreach (var dir in diagonal)
                {
                    var cell = GetCell(position + dir);
                    if (cell != null)
                    {
                        result.Add(cell);
                    }
                }
            }
            
            return result;
        }
        
        /// <summary>
        /// Gets a random empty cell.
        /// </summary>
        public GridCell GetRandomEmptyCell()
        {
            var emptyCells = GetAllEmptyCells();
            
            if (emptyCells.Count == 0) return null;
            
            return emptyCells[Random.Range(0, emptyCells.Count)];
        }
        
        /// <summary>
        /// Counts animals of a specific type on the grid.
        /// </summary>
        public int CountAnimalsOfType(int animalID, int tier)
        {
            int count = 0;
            
            foreach (var cell in _cellLookup.Values)
            {
                if (cell.CurrentAnimal != null &&
                    cell.CurrentAnimal.GetID() == animalID &&
                    cell.CurrentAnimal.GetTier() == tier)
                {
                    count++;
                }
            }
            
            return count;
        }
        
        #endregion
        
        #region Blocker Management
        
        /// <summary>
        /// Sets blockers at specified positions.
        /// </summary>
        public void SetBlockers(List<Vector2Int> positions)
        {
            foreach (var pos in positions)
            {
                var cell = GetCell(pos);
                cell?.SetBlocked(true);
            }
        }
        
        /// <summary>
        /// Clears all blockers.
        /// </summary>
        public void ClearAllBlockers()
        {
            foreach (var cell in _cellLookup.Values)
            {
                cell.SetBlocked(false);
            }
        }
        
        /// <summary>
        /// Gets all blocked cells.
        /// </summary>
        public List<GridCell> GetBlockedCells()
        {
            var result = new List<GridCell>();
            
            foreach (var cell in _cellLookup.Values)
            {
                if (cell.IsBlocked)
                {
                    result.Add(cell);
                }
            }
            
            return result;
        }
        
        #endregion
        
        #region Highlighting
        
        /// <summary>
        /// Highlights cells that can accept an animal.
        /// </summary>
        public void HighlightValidDropTargets(Animal dragging)
        {
            foreach (var cell in _cellLookup.Values)
            {
                if (cell.CanAcceptAnimal)
                {
                    cell.SetHighlight(HighlightType.Valid);
                }
                else if (cell.HasAnimal && cell.CurrentAnimal.CanMergeWith(dragging))
                {
                    cell.SetHighlight(HighlightType.MergeReady);
                }
            }
        }
        
        /// <summary>
        /// Clears all cell highlights.
        /// </summary>
        public void ClearAllHighlights()
        {
            foreach (var cell in _cellLookup.Values)
            {
                cell.ClearHighlight();
            }
        }
        
        #endregion
    }
}
