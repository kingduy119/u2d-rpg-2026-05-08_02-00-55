
using System.Collections.Generic;
using System.Linq;
using Characters;
using Cysharp.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;
using VContainer;

[RequireComponent(typeof(Grid))]
public class GamePlayTilemapView : MonoBehaviour
{
    [SerializeField] private TileBase _blockTile;
    [SerializeField] private TileBase _activeTile;

    private Grid _TileGrid;
    [SerializeField] private Tilemap _activeTilemap;
    [SerializeField] private Tilemap _previewTilemap;
    [SerializeField] private Tilemap _enemyTilemap;

    [Inject] readonly GamePlayController _Gameplay;
    [Inject] readonly FactoryService _Factory;
    [Inject] readonly ProfileSerice _Profile;
    [Inject] readonly LevelService _LevelService;

    public List<GameObject> _enemies;
    public Grid TileGrid => _TileGrid;

    public readonly HashSet<Vector3Int> EnemyCells = new();
    public readonly HashSet<Vector3Int> ActiveCells = new();


    public Dictionary<Vector3Int, CharacterSO> EnemyMapSO = new();
    public Dictionary<Vector3Int, CharacterSO> PlayerMapSO = new();

    List<TargetController> Enemies => _Gameplay.Enemies;
    List<TargetController> Players => _Gameplay.Players;

    void Awake()
    {
        _TileGrid = GetComponent<Grid>();

        foreach (var cell in _activeTilemap.cellBounds.allPositionsWithin)
        {
            if (_activeTilemap.HasTile(cell))
                ActiveCells.Add(cell);
        }
        foreach (var cell in _enemyTilemap.cellBounds.allPositionsWithin)
        {
            if (_enemyTilemap.HasTile(cell))
                EnemyCells.Add(cell);
        }
        HideTilemaps();
    }

    void OnEnable()
    {
        GamePlayEvents.CterCardSelect += CterCardSelect;

        if (_Gameplay != null)
        {
            _Gameplay.OnIdleStateEnter += OnIdleStateEnter;
            _Gameplay.OnPlayStateEnter += OnPlayStateEnter;
            _Gameplay.OnMoveTarget += ShowPreviewTile;
            _Gameplay.OnChangeTargetPosition += ChangeTargetPosition;
        }
    }

    void OnDisable()
    {
        GamePlayEvents.CterCardSelect -= CterCardSelect;

        if (_Gameplay != null)
        {
            _Gameplay.OnIdleStateEnter -= OnIdleStateEnter;
            _Gameplay.OnPlayStateEnter -= OnPlayStateEnter;
            _Gameplay.OnMoveTarget -= ShowPreviewTile;
            _Gameplay.OnChangeTargetPosition -= ChangeTargetPosition;
        }

    }

    void OnPlayStateEnter()
    {
        foreach (var target in Enemies.Concat(Players))
        {
            if (target.gameObject.CompareTag("Enemy"))
                target.SetTargets(Players);
            else if (target.gameObject.CompareTag("Player"))
                target.SetTargets(Enemies);

            target.enabled = true;
        }
    }

    void OnIdleStateEnter() => OnIdleStateEnterAsync().Forget();

    async UniTask OnIdleStateEnterAsync()
    {
        await UniTask.WaitUntil(() => _LevelService != null);

        ClearMap();
        SpawnPlayers();
        SpawnEnemies();
    }

    void ClearMap()
    {
        foreach (var character in Enemies.Concat(Players))
        {
            if (character.TryGetComponent<TargetController>(out var target))
            {
                target.Deactive();
            }
        }

        _Gameplay.EnemyObjects.Clear();
        _Gameplay.PlayerObjects.Clear();
    }

    void SpawnEnemies()
    {
        var cells = EnemyCells.ToList();
        var occupied = _Gameplay.EnemyObjects;

        var slots = _LevelService.LevelSelected.CurrentWave.Slots
            .Where(s => s?.character != null && s.position >= 0 && s.position < cells.Count);

        foreach (var slot in slots)
        {
            // Ưu tiên ô mong muốn, nếu bị chiếm thì lấy ô trống đầu tiên
            Vector3Int? cell = occupied.ContainsKey(cells[slot.position])
                ? cells.Cast<Vector3Int?>().FirstOrDefault(c => !occupied.ContainsKey(c.Value))
                : cells[slot.position];

            if (cell == null) break;   // hết ô trống

            var target = SpawnCharacter(slot.character, cell.Value);
            if (target == null) continue;

            target.Init("Enemy", "Player");
            occupied[cell.Value] = target;
        }

        // foreach (var slot in _LevelService.LevelSelected.CurrentWave.Slots)
        // {
        //     if (slot != null && slot.position < EnemyCells.Count)
        //     {
        //         Vector3Int cell = EnemyCells.ElementAt(slot.position);
        //         var so = slot.character;

        //         bool ready = true;
        //         if (_Gameplay.EnemyObjects.TryGetValue(cell, out var _))
        //         {
        //             ready = false;
        //             foreach (var newCell in EnemyCells)
        //             {
        //                 if (!_Gameplay.EnemyObjects.TryGetValue(newCell, out var _))
        //                 {
        //                     cell = newCell;
        //                     ready = true;
        //                     return;
        //                 }
        //             }
        //         }

        //         if (!ready) return;

        //         var target = SpawnCharacter(so, cell);
        //         if (target != null)
        //         {
        //             target.Init("Enemy", "Player");
        //             _Gameplay.EnemyObjects[cell] = target;
        //         }
        //     }
        // }
    }

    void SpawnPlayers()
    {
        foreach (var pair in PlayerMapSO)
        {
            var cell = pair.Key;
            var so = pair.Value;
            var target = SpawnCharacter(so, cell);

            if (target != null)
            {
                target.Init("Player", "Enemy");
                _Gameplay.PlayerObjects[cell] = target;
            }
        }
    }

    public TargetController SpawnCharacter(CharacterSO so, Vector3Int cell)
    {
        var character = _Factory.GetPrefab(so);
        if (character == null) return null;

        if (!character.TryGetComponent<TargetController>(out var target))
        {
            target = character.AddComponent<TargetController>();
        }

        target.SetPosition(CellToWorld(cell));
        target.Cell = cell;
        target.enabled = false;
        return target;
    }

    public void CterCardSelect(ButtonView button, CharacterSO cterSO, Resources resources)
    {
        if (!_Profile.gResources.Enough(resources)) return;

        foreach (var cell in ActiveCells)
        {
            if (!_Gameplay.PlayerObjects.TryGetValue(cell, out var _))
            {

                if (TileGrid == null) return;
                var target = SpawnCharacter(cterSO, cell);

                if (target != null)
                {
                    target.Init("Player", "Enemy");
                    _Gameplay.PlayerObjects[cell] = target;
                    PlayerMapSO[cell] = cterSO;

                    _Profile.gResources.Subtract(resources);
                    button.Hidden();
                }
                return;
            }
        }
    }

    void ShowPreviewTile(Vector3 position)
    {
        var cell = _TileGrid.WorldToCell(position);
        if (!_previewTilemap.HasTile(cell))
        {
            _previewTilemap.ClearAllTiles();
            _previewTilemap.SetTile(cell, _blockTile);
        }

        ShowTilemaps();
    }

    void ChangeTargetPosition(TargetController target)
    {
        var currentCell = WorldToCell(target.GetPosition());
        var prevCell = target.Cell;

        if (ActiveCells.Contains(currentCell) && currentCell != prevCell)
        {
            _Gameplay.PlayerObjects.TryGetValue(currentCell, out var other);

            if (other != null)
            {
                other.SetPosition(CellToWorld(prevCell));
                other.Cell = prevCell;
            }
            target.SetPosition(CellToWorld(currentCell));
            target.Cell = currentCell;

            _Gameplay.PlayerObjects[currentCell] = target;
            _Gameplay.PlayerObjects[prevCell] = other;

            PlayerMapSO.TryGetValue(currentCell, out var soCurrent);
            PlayerMapSO.TryGetValue(prevCell, out var soPrev);
            PlayerMapSO[currentCell] = soPrev;
            PlayerMapSO[prevCell] = soCurrent;
        }
        else target.SetPosition(CellToWorld(prevCell));

        HideTilemaps();
    }


    public Vector3 CellToWorld(Vector3Int cell) => CellToWorld(cell, new(1, 1));
    public Vector3 CellToWorld(Vector3Int cell, Vector2Int size)
    {
        Vector3 position = _TileGrid.CellToWorld(cell);
        position += new Vector3(
            size.x * _TileGrid.cellSize.x * 0.5f,
            size.y * _TileGrid.cellSize.y * 0.5f,
            0);
        return position;
    }
    public Vector3Int WorldToCell(Vector3 position) => _TileGrid.WorldToCell(position);

    public void ShowTilemaps()
    {
        _activeTilemap.gameObject.SetActive(true);
        _previewTilemap.gameObject.SetActive(true);
    }
    public void HideTilemaps()
    {
        _enemyTilemap.gameObject.SetActive(false);
        _activeTilemap.gameObject.SetActive(false);
        _previewTilemap.gameObject.SetActive(false);
    }

}
