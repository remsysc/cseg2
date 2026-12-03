using System.IO;
using Clearance.Runtime;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public static class BuildFoundations
{
    private const string ArtDirectory = "Assets/_Project/Art";
    private const string GreyboxArtDirectory = "Assets/_Project/Art/Greybox";
    private const string GreyboxTilesDirectory = "Assets/_Project/Art/Greybox/Tiles";
    private const string ScenesDirectory = "Assets/_Project/Scenes";
    private const string InputActionsPath = "Assets/_Project/Data/ClearanceInputActions.inputactions";
    private const string TitleScenePath = "Assets/_Project/Scenes/Title.unity";
    private const string HouseScenePath = "Assets/_Project/Scenes/House.unity";
    private const string EndingScenePath = "Assets/_Project/Scenes/Ending.unity";
    private const string TmpSettingsPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";
    private const string TmpPackagePath = "Packages/com.unity.ugui/Package Resources/TMP Essential Resources.unitypackage";
    private const float IsoPixelsPerUnit = 64f;

    private static readonly Color32 IndigoOutline = new Color32(27, 26, 36, 255);

    private struct IsoAssets
    {
        public Tile WoodTile;
        public Tile KitchenTile;
        public Tile ConcreteTile;
        public Tile GrassTile;
        public Tile RugTile;
        public Tile HouseWallTile;
        public Tile WindowWallTile;
        public Tile CutawayWallTile;
        public Tile FenceWallTile;
        public Sprite DoorSingleSprite;
        public Sprite DoorLockedSprite;
        public Sprite LunaSprite;
        public Sprite BedSprite;
        public Sprite DeskSprite;
        public Sprite WardrobeSprite;
        public Sprite BagSprite;
        public Sprite StairsDownSprite;
        public Sprite StairsUpSprite;
        public Sprite SofaSprite;
        public Sprite KitchenCounterSprite;
        public Sprite DiningTableSprite;
        public Sprite FridgeSprite;
        public Sprite MedalsSprite;
        public Sprite RadioSprite;
        public Sprite FaucetTimbaSprite;
        public Sprite ClotheslineSprite;
        public Sprite PottedPlantSprite;
    }

    public static int BuildAll()
    {
        EnsureDirectories();
        EnsureTmpEssentials();
        CreateGreyboxAssets();

        BuildPlaceholderScene(TitleScenePath, "LAST DAY CLEARANCE\n(Title Scene Placeholder)");
        BuildPlaceholderScene(EndingScenePath, "ENDING\n(Ending Scene Placeholder)");
        BuildHouseScene();

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(TitleScenePath, true),
            new EditorBuildSettingsScene(HouseScenePath, true),
            new EditorBuildSettingsScene("Assets/_Project/Scenes/Campus.unity", true),
            new EditorBuildSettingsScene(EndingScenePath, true)
        };

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        return 0;
    }

    private static void EnsureDirectories()
    {
        Directory.CreateDirectory(ArtDirectory);
        Directory.CreateDirectory(GreyboxArtDirectory);
        Directory.CreateDirectory(GreyboxTilesDirectory);
        Directory.CreateDirectory(ScenesDirectory);
    }

    private static void EnsureTmpEssentials()
    {
        if (File.Exists(TmpSettingsPath))
        {
            return;
        }

        string fullPackagePath = Path.GetFullPath(TmpPackagePath);
        if (File.Exists(fullPackagePath))
        {
            AssetDatabase.ImportPackage(fullPackagePath, false);
            AssetDatabase.Refresh();
        }
    }

    private static void CreateGreyboxAssets()
    {
        Sprite woodFloor = SaveFloorTileSprite(
            "IsoTileWood",
            new Color32(108, 86, 74, 255),
            new Color32(92, 72, 62, 255),
            new Color32(64, 50, 48, 255),
            true);
        Sprite kitchenFloor = SaveFloorTileSprite(
            "IsoTileKitchen",
            new Color32(144, 148, 146, 255),
            new Color32(126, 132, 132, 255),
            new Color32(84, 88, 94, 255),
            false);
        Sprite concreteFloor = SaveFloorTileSprite(
            "IsoTileConcrete",
            new Color32(98, 102, 110, 255),
            new Color32(86, 90, 98, 255),
            new Color32(58, 62, 70, 255),
            false);
        Sprite grassFloor = SaveFloorTileSprite(
            "IsoTileGrass",
            new Color32(56, 82, 68, 255),
            new Color32(46, 70, 58, 255),
            new Color32(34, 52, 46, 255),
            false);
        Sprite rugFloor = SaveFloorTileSprite(
            "IsoTileRug",
            new Color32(106, 58, 66, 255),
            new Color32(88, 46, 54, 255),
            new Color32(62, 34, 42, 255),
            false);

        Sprite houseWall = SaveWallBlockSprite(
            "IsoWallHouse",
            34,
            new Color32(146, 142, 134, 255),
            new Color32(174, 170, 158, 255),
            new Color32(144, 140, 132, 255),
            new Color32(84, 98, 96, 255),
            IndigoOutline);
        Sprite windowWall = SaveWindowWallSprite("IsoWallWindow");
        Sprite cutawayWall = SaveWallBlockSprite(
            "IsoWallCutaway",
            7,
            new Color32(92, 90, 96, 255),
            new Color32(72, 70, 78, 255),
            new Color32(56, 54, 62, 255),
            new Color32(56, 54, 62, 255),
            IndigoOutline);
        Sprite fenceWall = SaveWallBlockSprite(
            "IsoWallFence",
            24,
            new Color32(114, 118, 126, 255),
            new Color32(96, 100, 108, 255),
            new Color32(76, 80, 88, 255),
            new Color32(64, 68, 76, 255),
            IndigoOutline);

        SaveWallBlockSprite(
            "IsoDoorSingle",
            10,
            new Color32(124, 92, 74, 255),
            new Color32(102, 74, 58, 255),
            new Color32(84, 60, 48, 255),
            new Color32(68, 48, 40, 255),
            IndigoOutline);
        SaveWallBlockSprite(
            "PropDoorLocked",
            34,
            new Color32(138, 104, 82, 255),
            new Color32(112, 82, 64, 255),
            new Color32(92, 66, 52, 255),
            new Color32(74, 52, 42, 255),
            IndigoOutline);

        SaveLunaSprite("CharLuna");
        SaveBedSprite("PropBed");
        SaveDeskSprite("PropDesk");
        SaveWardrobeSprite("PropWardrobe");
        SaveBagSprite("PropBag");
        SaveStairsSprite("PropStairsDown", true);
        SaveStairsSprite("PropStairsUp", false);
        SaveSofaSprite("PropSofa");
        SaveKitchenCounterSprite("PropKitchenCounter");
        SaveDiningTableSprite("PropDiningTable");
        SaveFridgeSprite("PropFridge");
        SaveMedalsSprite("PropMedals");
        SaveRadioSprite("PropRadio");
        SaveFaucetTimbaSprite("PropFaucetTimba");
        SaveClotheslineSprite("PropClothesline");
        SavePottedPlantSprite("PropPottedPlant");

        CreateOrUpdateTile("Tile_Wood", woodFloor, Tile.ColliderType.None);
        CreateOrUpdateTile("Tile_Kitchen", kitchenFloor, Tile.ColliderType.None);
        CreateOrUpdateTile("Tile_Concrete", concreteFloor, Tile.ColliderType.None);
        CreateOrUpdateTile("Tile_Grass", grassFloor, Tile.ColliderType.None);
        CreateOrUpdateTile("Tile_Rug", rugFloor, Tile.ColliderType.None);

        CreateOrUpdateTile("Tile_WallHouse", houseWall, Tile.ColliderType.Grid);
        CreateOrUpdateTile("Tile_WallWindow", windowWall, Tile.ColliderType.Grid);
        CreateOrUpdateTile("Tile_WallCutaway", cutawayWall, Tile.ColliderType.Grid);
        CreateOrUpdateTile("Tile_WallFence", fenceWall, Tile.ColliderType.Grid);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private static IsoAssets LoadAssets()
    {
        return new IsoAssets
        {
            WoodTile = LoadTile("Tile_Wood"),
            KitchenTile = LoadTile("Tile_Kitchen"),
            ConcreteTile = LoadTile("Tile_Concrete"),
            GrassTile = LoadTile("Tile_Grass"),
            RugTile = LoadTile("Tile_Rug"),
            HouseWallTile = LoadTile("Tile_WallHouse"),
            WindowWallTile = LoadTile("Tile_WallWindow"),
            CutawayWallTile = LoadTile("Tile_WallCutaway"),
            FenceWallTile = LoadTile("Tile_WallFence"),
            DoorSingleSprite = LoadGreyboxSprite("IsoDoorSingle"),
            DoorLockedSprite = LoadGreyboxSprite("PropDoorLocked"),
            LunaSprite = LoadGreyboxSprite("CharLuna"),
            BedSprite = LoadGreyboxSprite("PropBed"),
            DeskSprite = LoadGreyboxSprite("PropDesk"),
            WardrobeSprite = LoadGreyboxSprite("PropWardrobe"),
            BagSprite = LoadGreyboxSprite("PropBag"),
            StairsDownSprite = LoadGreyboxSprite("PropStairsDown"),
            StairsUpSprite = LoadGreyboxSprite("PropStairsUp"),
            SofaSprite = LoadGreyboxSprite("PropSofa"),
            KitchenCounterSprite = LoadGreyboxSprite("PropKitchenCounter"),
            DiningTableSprite = LoadGreyboxSprite("PropDiningTable"),
            FridgeSprite = LoadGreyboxSprite("PropFridge"),
            MedalsSprite = LoadGreyboxSprite("PropMedals"),
            RadioSprite = LoadGreyboxSprite("PropRadio"),
            FaucetTimbaSprite = LoadGreyboxSprite("PropFaucetTimba"),
            ClotheslineSprite = LoadGreyboxSprite("PropClothesline"),
            PottedPlantSprite = LoadGreyboxSprite("PropPottedPlant")
        };
    }

    private static Tile LoadTile(string tileName)
    {
        string path = $"{GreyboxTilesDirectory}/{tileName}.asset";
        Tile tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
        if (tile == null)
        {
            throw new System.InvalidOperationException($"Missing tile asset at {path}");
        }

        return tile;
    }

    private static Sprite LoadGreyboxSprite(string spriteName)
    {
        string path = $"{GreyboxArtDirectory}/{spriteName}.png";
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite == null)
        {
            throw new System.InvalidOperationException($"Missing sprite asset at {path}");
        }

        return sprite;
    }

    private static Tile CreateOrUpdateTile(string tileName, Sprite sprite, Tile.ColliderType colliderType)
    {
        string path = $"{GreyboxTilesDirectory}/{tileName}.asset";
        Tile tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
        if (tile == null)
        {
            tile = ScriptableObject.CreateInstance<Tile>();
            tile.sprite = sprite;
            tile.colliderType = colliderType;
            tile.color = Color.white;
            AssetDatabase.CreateAsset(tile, path);
        }
        else
        {
            tile.sprite = sprite;
            tile.colliderType = colliderType;
            tile.color = Color.white;
            EditorUtility.SetDirty(tile);
        }

        return tile;
    }

    private static void BuildPlaceholderScene(string scenePath, string titleText)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 0f, -10f);
        var camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 5.625f;
        camera.backgroundColor = new Color(0.05f, 0.05f, 0.08f, 1f);
        camera.clearFlags = CameraClearFlags.SolidColor;
        cameraObject.AddComponent<AudioListener>();

        CreateEventSystem();

        Canvas canvas = CreateOverlayCanvas("PlaceholderCanvas");
        TMP_Text label = CreateTmpText(
            canvas.transform,
            "TitleLabel",
            titleText,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            Vector2.zero,
            new Vector2(500f, 120f),
            20f,
            TextAlignmentOptions.Center);
        label.color = Color.white;

        EditorSceneManager.SaveScene(scene, scenePath);
    }

    private static void BuildHouseScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        IsoAssets assets = LoadAssets();
        InputActionAsset inputActions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputActionsPath);

        var sessionObject = new GameObject("GameSession");
        var session = sessionObject.AddComponent<GameSession>();

        CreateEventSystem();

        CreateIsometricGrid(
            out Grid grid,
            out Tilemap floorTilemap,
            out Tilemap wallTilemap,
            out TilemapCollider2D wallCollider,
            out CompositeCollider2D wallComposite,
            out Material litMaterial);

        BuildSecondFloor(floorTilemap, wallTilemap, assets);
        BuildFirstFloorAndBackyard(floorTilemap, wallTilemap, assets);

        CreateLighting2D(grid);

        var propsRoot = new GameObject("HouseProps");
        CreateSecondFloorProps(propsRoot.transform, grid, assets, litMaterial);
        CreateFirstFloorAndBackyardProps(propsRoot.transform, grid, assets, litMaterial);

        Vector3 spawnPosition = grid.GetCellCenterWorld(new Vector3Int(4, 7, 0));
        GameObject playerObject = CreateIsometricPlayer(spawnPosition, assets.LunaSprite, litMaterial, session, inputActions, out PlayerInteractor interactor);
        CreateIsometricCamera(playerObject.transform, new Color(0.05f, 0.05f, 0.08f, 1f));
        CreateDebugHud(session, interactor);

        FinalizeTilemaps(scene, floorTilemap, wallTilemap, wallCollider, wallComposite);
        EditorSceneManager.SaveScene(scene, HouseScenePath);
    }

    private static void BuildSecondFloor(Tilemap floorTilemap, Tilemap wallTilemap, IsoAssets assets)
    {
        for (int x = 1; x <= 16; x++)
        {
            for (int y = 1; y <= 12; y++)
            {
                floorTilemap.SetTile(new Vector3Int(x, y, 0), assets.WoodTile);
            }
        }

        for (int x = 3; x <= 6; x++)
        {
            for (int y = 5; y <= 8; y++)
            {
                floorTilemap.SetTile(new Vector3Int(x, y, 0), assets.RugTile);
            }
        }

        for (int x = 11; x <= 14; x++)
        {
            for (int y = 4; y <= 8; y++)
            {
                floorTilemap.SetTile(new Vector3Int(x, y, 0), assets.RugTile);
            }
        }

        for (int x = 0; x <= 17; x++)
        {
            Tile backTile = (x == 4 || x == 12) ? assets.WindowWallTile : assets.HouseWallTile;
            wallTilemap.SetTile(new Vector3Int(x, 13, 0), backTile);
            wallTilemap.SetTile(new Vector3Int(x, 0, 0), assets.CutawayWallTile);
        }

        for (int y = 1; y <= 12; y++)
        {
            wallTilemap.SetTile(new Vector3Int(0, y, 0), assets.CutawayWallTile);
            wallTilemap.SetTile(new Vector3Int(17, y, 0), assets.HouseWallTile);
        }

        for (int y = 1; y <= 4; y++)
        {
            wallTilemap.SetTile(new Vector3Int(9, y, 0), assets.CutawayWallTile);
        }

        for (int y = 9; y <= 12; y++)
        {
            wallTilemap.SetTile(new Vector3Int(9, y, 0), assets.HouseWallTile);
        }
    }

    private static void BuildFirstFloorAndBackyard(Tilemap floorTilemap, Tilemap wallTilemap, IsoAssets assets)
    {
        const int x0 = 40;

        for (int x = x0 + 1; x <= x0 + 10; x++)
        {
            for (int y = 1; y <= 11; y++)
            {
                floorTilemap.SetTile(new Vector3Int(x, y, 0), assets.WoodTile);
            }
        }

        for (int x = x0 + 4; x <= x0 + 7; x++)
        {
            for (int y = 4; y <= 7; y++)
            {
                floorTilemap.SetTile(new Vector3Int(x, y, 0), assets.RugTile);
            }
        }

        for (int x = x0 + 11; x <= x0 + 20; x++)
        {
            for (int y = 1; y <= 11; y++)
            {
                if (x == x0 + 11 && (y <= 3 || y >= 8))
                {
                    floorTilemap.SetTile(new Vector3Int(x, y, 0), assets.WoodTile);
                    continue;
                }

                floorTilemap.SetTile(new Vector3Int(x, y, 0), assets.KitchenTile);
            }
        }

        for (int y = 5; y <= 7; y++)
        {
            floorTilemap.SetTile(new Vector3Int(x0 + 21, y, 0), assets.ConcreteTile);
        }

        for (int x = x0 + 22; x <= x0 + 30; x++)
        {
            for (int y = 1; y <= 11; y++)
            {
                bool isPatio = x <= x0 + 28 && y >= 3 && y <= 9;
                floorTilemap.SetTile(new Vector3Int(x, y, 0), isPatio ? assets.ConcreteTile : assets.GrassTile);
            }
        }

        for (int x = x0; x <= x0 + 21; x++)
        {
            Tile backTile = (x == x0 + 6 || x == x0 + 16) ? assets.WindowWallTile : assets.HouseWallTile;
            wallTilemap.SetTile(new Vector3Int(x, 12, 0), backTile);
            wallTilemap.SetTile(new Vector3Int(x, 0, 0), assets.CutawayWallTile);
        }

        for (int y = 1; y <= 11; y++)
        {
            if (y != 5)
            {
                wallTilemap.SetTile(new Vector3Int(x0, y, 0), assets.CutawayWallTile);
            }
        }

        for (int y = 1; y <= 3; y++)
        {
            wallTilemap.SetTile(new Vector3Int(x0 + 11, y, 0), assets.CutawayWallTile);
        }

        for (int y = 8; y <= 11; y++)
        {
            wallTilemap.SetTile(new Vector3Int(x0 + 11, y, 0), assets.HouseWallTile);
        }

        for (int y = 1; y <= 4; y++)
        {
            wallTilemap.SetTile(new Vector3Int(x0 + 21, y, 0), assets.CutawayWallTile);
        }

        for (int y = 8; y <= 11; y++)
        {
            wallTilemap.SetTile(new Vector3Int(x0 + 21, y, 0), assets.HouseWallTile);
        }

        for (int x = x0 + 22; x <= x0 + 31; x++)
        {
            wallTilemap.SetTile(new Vector3Int(x, 12, 0), assets.FenceWallTile);
            if (x <= x0 + 30)
            {
                wallTilemap.SetTile(new Vector3Int(x, 0, 0), assets.CutawayWallTile);
            }
        }

        for (int y = 0; y <= 11; y++)
        {
            wallTilemap.SetTile(new Vector3Int(x0 + 31, y, 0), assets.FenceWallTile);
        }
    }

    private static void CreateSecondFloorProps(Transform root, Grid grid, IsoAssets assets, Material litMaterial)
    {
        CreateIsoProp(
            "Bed",
            root,
            grid,
            new Vector3Int(2, 11, 0),
            assets.BedSprite,
            litMaterial,
            new Vector2(0.56f, 0.28f),
            "Luna's Bed",
            "Inspect Bed",
            "Ruffled sheets. After two weeks of nabati fever, your head finally feels clear.");

        CreateIsoProp(
            "Wardrobe",
            root,
            grid,
            new Vector3Int(1, 9, 0),
            assets.WardrobeSprite,
            litMaterial,
            new Vector2(0.46f, 0.24f),
            "Wooden Wardrobe",
            "Inspect Wardrobe",
            "Ironed white school blouse and navy skirt, ready for the last day of clearance.");

        CreateIsoProp(
            "StudyDesk_Clearance",
            root,
            grid,
            new Vector3Int(7, 11, 0),
            assets.DeskSprite,
            litMaterial,
            new Vector2(0.56f, 0.28f),
            "Study Desk",
            "Pick Up ID & Clearance Form",
            "San Isidro ID and tattered Clearance Form. Yellowed and damp around the edges.");

        CreateIsoProp(
            "SchoolBag_Baon",
            root,
            grid,
            new Vector3Int(6, 5, 0),
            assets.BagSprite,
            litMaterial,
            new Vector2(0.44f, 0.22f),
            "School Bag",
            "Check Bag & Mama's Baon",
            "Mama tucked a white handkerchief with rock salt inside. 'Ingat sa daan, anak.'");

        CreateIsoProp(
            "MedalsWall",
            root,
            grid,
            new Vector3Int(11, 12, 0),
            assets.MedalsSprite,
            litMaterial,
            new Vector2(0.46f, 0.24f),
            "Certificates & Medals",
            "Inspect Wall Display",
            "Honor certificates and gold medals. Scholarship renewal needs today's clearance.");

        CreateIsoProp(
            "MamasRoomDoor",
            root,
            grid,
            new Vector3Int(14, 12, 0),
            assets.DoorLockedSprite,
            litMaterial,
            new Vector2(0.50f, 0.26f),
            "Mama's Bedroom",
            "Check Mama's Door",
            "Mama left early for her shift. A folded note on the knob says 'Uwi ka agad.'");

        Vector3 firstFloorLanding = grid.GetCellCenterWorld(new Vector3Int(48, 9, 0));
        CreateStairProp(
            "StairsDown",
            root,
            grid,
            new Vector3Int(15, 5, 0),
            assets.StairsDownSprite,
            litMaterial,
            "Go Downstairs (1st Floor)",
            "Heading downstairs to the 1st floor.",
            firstFloorLanding);
    }

    private static void CreateFirstFloorAndBackyardProps(Transform root, Grid grid, IsoAssets assets, Material litMaterial)
    {
        const int x0 = 40;

        Vector3 secondFloorLanding = grid.GetCellCenterWorld(new Vector3Int(14, 6, 0));
        CreateStairProp(
            "StairsUp",
            root,
            grid,
            new Vector3Int(x0 + 9, 10, 0),
            assets.StairsUpSprite,
            litMaterial,
            "Go Upstairs (2nd Floor)",
            "Heading upstairs to the 2nd floor.",
            secondFloorLanding);

        CreateIsoProp(
            "Sofa",
            root,
            grid,
            new Vector3Int(x0 + 3, 6, 0),
            assets.SofaSprite,
            litMaterial,
            new Vector2(0.62f, 0.30f),
            "Living Room Sofa",
            "Inspect Sofa",
            "Worn cushions facing a quiet room. Rain patters faintly against the window.");

        CreateIsoProp(
            "FamilyPhotoTable",
            root,
            grid,
            new Vector3Int(x0 + 4, 11, 0),
            assets.MedalsSprite,
            litMaterial,
            new Vector2(0.46f, 0.24f),
            "Side Table & Photos",
            "Inspect Family Photos",
            "Framed photos of Luna and Mama at graduation. Everything looks neat and careful.");

        CreateIsoProp(
            "FrontDoor",
            root,
            grid,
            new Vector3Int(x0, 5, 0),
            assets.DoorSingleSprite,
            litMaterial,
            new Vector2(0.50f, 0.26f),
            "Front Door",
            "Leave for San Isidro High",
            "Check your Clearance Form and fill the backyard timba before heading to school.");

        CreateIsoProp(
            "KitchenCounterWest",
            root,
            grid,
            new Vector3Int(x0 + 13, 11, 0),
            assets.KitchenCounterSprite,
            litMaterial,
            new Vector2(0.54f, 0.28f),
            "Kitchen Counter",
            "Inspect Counter",
            "Clean kettle and mugs stacked beside a small dish rack.");

        CreateIsoProp(
            "KitchenCounterEast",
            root,
            grid,
            new Vector3Int(x0 + 15, 11, 0),
            assets.KitchenCounterSprite,
            litMaterial,
            new Vector2(0.54f, 0.28f),
            "Kitchen Sink",
            "Inspect Kitchen Sink",
            "Low water pressure from the typhoon. Better fill the backyard timba just in case.");

        CreateIsoProp(
            "DiningTable_Bill",
            root,
            grid,
            new Vector3Int(x0 + 15, 6, 0),
            assets.DiningTableSprite,
            litMaterial,
            new Vector2(0.60f, 0.30f),
            "Dining Table",
            "Inspect Breakfast & Notice",
            "Covered plate of sinangag and egg beside a red-stamped Electric Bill Disconnection Notice.");

        CreateIsoProp(
            "Fridge",
            root,
            grid,
            new Vector3Int(x0 + 18, 11, 0),
            assets.FridgeSprite,
            litMaterial,
            new Vector2(0.50f, 0.26f),
            "Refrigerator",
            "Check Fridge",
            "Almost empty—just leftover rice, water bottles, and Mama's reminder magnet.");

        CreateIsoProp(
            "Radio",
            root,
            grid,
            new Vector3Int(x0 + 19, 8, 0),
            assets.RadioSprite,
            litMaterial,
            new Vector2(0.46f, 0.24f),
            "Tabletop Radio",
            "Listen to Radio",
            "Signal No. 1 bulletin: heavy rains and possible low-lying flooding across San Isidro.");

        CreateIsoProp(
            "BackyardPlant",
            root,
            grid,
            new Vector3Int(x0 + 24, 10, 0),
            assets.PottedPlantSprite,
            litMaterial,
            new Vector2(0.44f, 0.22f),
            "Potted Sansevieria",
            "Inspect Plant",
            "Raindrops bead on the leaves along the backyard fence.");

        CreateIsoProp(
            "BackyardFaucet_Timba",
            root,
            grid,
            new Vector3Int(x0 + 28, 9, 0),
            assets.FaucetTimbaSprite,
            litMaterial,
            new Vector2(0.50f, 0.26f),
            "Faucet & Timba",
            "Fill Timba with Water",
            "The blue timba fills quickly before another brownout hits. Cold rain drips from the eaves.");

        CreateIsoProp(
            "Clothesline",
            root,
            grid,
            new Vector3Int(x0 + 28, 3, 0),
            assets.ClotheslineSprite,
            litMaterial,
            new Vector2(0.56f, 0.26f),
            "Backyard Clothesline",
            "Inspect Clothesline",
            "Damp clothes sway under grey skies. Mama left early before dawn.");
    }

    private static void CreateLighting2D(Grid grid)
    {
        var lightsRoot = new GameObject("Lighting2D");

        var globalObject = new GameObject("Global Light 2D");
        globalObject.transform.SetParent(lightsRoot.transform);
        var globalLight = globalObject.AddComponent<Light2D>();
        globalLight.lightType = Light2D.LightType.Global;
        globalLight.intensity = 0.68f;
        globalLight.color = new Color(0.62f, 0.67f, 0.80f, 1f);

        CreatePointLight("BedroomLampLight", lightsRoot.transform, grid.GetCellCenterWorld(new Vector3Int(5, 9, 0)), new Color(1f, 0.82f, 0.62f, 1f), 0.95f, 0.5f, 4.4f);
        CreatePointLight("HallwayLandingLight", lightsRoot.transform, grid.GetCellCenterWorld(new Vector3Int(13, 7, 0)), new Color(0.90f, 0.83f, 0.72f, 1f), 0.60f, 0.4f, 4.0f);
        CreatePointLight("LivingRoomLight", lightsRoot.transform, grid.GetCellCenterWorld(new Vector3Int(45, 6, 0)), new Color(0.96f, 0.81f, 0.63f, 1f), 0.85f, 0.6f, 5.2f);
        CreatePointLight("DiningKitchenLight", lightsRoot.transform, grid.GetCellCenterWorld(new Vector3Int(56, 7, 0)), new Color(1f, 0.85f, 0.66f, 1f), 0.90f, 0.6f, 5.4f);
        CreatePointLight("BackyardDawnLight", lightsRoot.transform, grid.GetCellCenterWorld(new Vector3Int(66, 6, 0)), new Color(0.56f, 0.66f, 0.80f, 1f), 0.45f, 1.0f, 6.2f);
    }

    private static void CreatePointLight(
        string objectName,
        Transform parent,
        Vector3 position,
        Color color,
        float intensity,
        float innerRadius,
        float outerRadius)
    {
        var lightObject = new GameObject(objectName);
        lightObject.transform.SetParent(parent);
        lightObject.transform.position = new Vector3(position.x, position.y, 0f);
        var light = lightObject.AddComponent<Light2D>();
        light.lightType = Light2D.LightType.Point;
        light.color = color;
        light.intensity = intensity;
        light.pointLightInnerRadius = innerRadius;
        light.pointLightOuterRadius = outerRadius;
        light.falloffIntensity = 0.65f;
    }

    private static void CreateIsometricGrid(
        out Grid grid,
        out Tilemap floorTilemap,
        out Tilemap wallTilemap,
        out TilemapCollider2D tilemapCollider,
        out CompositeCollider2D compositeCollider,
        out Material litMaterial)
    {
        var gridObject = new GameObject("IsometricGrid");
        grid = gridObject.AddComponent<Grid>();
        grid.cellLayout = GridLayout.CellLayout.Isometric;
        grid.cellSize = new Vector3(1f, 0.5f, 1f);

        var floorObject = new GameObject("FloorTilemap");
        floorObject.transform.SetParent(gridObject.transform);
        floorTilemap = floorObject.AddComponent<Tilemap>();
        var floorRenderer = floorObject.AddComponent<TilemapRenderer>();
        floorRenderer.mode = TilemapRenderer.Mode.Chunk;
        floorRenderer.sortingOrder = -100;
        litMaterial = floorRenderer.sharedMaterial;

        var wallObject = new GameObject("WallTilemap");
        wallObject.transform.SetParent(gridObject.transform);
        wallTilemap = wallObject.AddComponent<Tilemap>();
        var wallRenderer = wallObject.AddComponent<TilemapRenderer>();
        wallRenderer.mode = TilemapRenderer.Mode.Individual;
        wallRenderer.sortOrder = TilemapRenderer.SortOrder.TopRight;
        wallRenderer.sortingOrder = 0;

        var wallBody = wallObject.AddComponent<Rigidbody2D>();
        wallBody.bodyType = RigidbodyType2D.Static;
        tilemapCollider = wallObject.AddComponent<TilemapCollider2D>();
        tilemapCollider.compositeOperation = Collider2D.CompositeOperation.Merge;
        compositeCollider = wallObject.AddComponent<CompositeCollider2D>();
        compositeCollider.generationType = CompositeCollider2D.GenerationType.Manual;
    }

    private static void FinalizeTilemaps(
        Scene scene,
        Tilemap floorTilemap,
        Tilemap wallTilemap,
        TilemapCollider2D wallCollider,
        CompositeCollider2D wallComposite)
    {
        floorTilemap.CompressBounds();
        wallTilemap.CompressBounds();
        wallCollider.ProcessTilemapChanges();
        wallComposite.GenerateGeometry();

        if (floorTilemap.GetUsedTilesCount() == 0 || wallTilemap.GetUsedTilesCount() == 0)
        {
            throw new System.InvalidOperationException($"Expected populated tilemaps, got floor={floorTilemap.GetUsedTilesCount()}, wall={wallTilemap.GetUsedTilesCount()}.");
        }

        if (wallComposite.pathCount == 0)
        {
            throw new System.InvalidOperationException("WallTilemap CompositeCollider2D generated 0 paths.");
        }

        EditorUtility.SetDirty(floorTilemap);
        EditorUtility.SetDirty(wallTilemap);
        EditorUtility.SetDirty(wallCollider);
        EditorUtility.SetDirty(wallComposite);
        EditorSceneManager.MarkSceneDirty(scene);
    }

    private static GameObject CreateIsoProp(
        string objectName,
        Transform parent,
        Grid grid,
        Vector3Int cell,
        Sprite sprite,
        Material litMaterial,
        Vector2 colliderSize,
        string displayName,
        string prompt,
        string description)
    {
        var prop = new GameObject(objectName);
        prop.transform.SetParent(parent);
        prop.transform.position = grid.GetCellCenterWorld(cell);

        var renderer = prop.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        if (litMaterial != null)
        {
            renderer.sharedMaterial = litMaterial;
        }

        renderer.spriteSortPoint = SpriteSortPoint.Pivot;
        renderer.sortingOrder = 0;

        var collider = prop.AddComponent<BoxCollider2D>();
        collider.size = colliderSize;

        var inspectable = prop.AddComponent<InspectableProp>();
        inspectable.Configure(displayName, prompt, description);
        return prop;
    }

    private static GameObject CreateStairProp(
        string objectName,
        Transform parent,
        Grid grid,
        Vector3Int cell,
        Sprite sprite,
        Material litMaterial,
        string prompt,
        string transitionMessage,
        Vector3 destinationPosition)
    {
        var stairObject = new GameObject(objectName);
        stairObject.transform.SetParent(parent);
        stairObject.transform.position = grid.GetCellCenterWorld(cell);

        var renderer = stairObject.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        if (litMaterial != null)
        {
            renderer.sharedMaterial = litMaterial;
        }

        renderer.spriteSortPoint = SpriteSortPoint.Pivot;
        renderer.sortingOrder = 0;

        var collider = stairObject.AddComponent<BoxCollider2D>();
        collider.size = new Vector2(0.56f, 0.28f);

        var stair = stairObject.AddComponent<StairInteractable>();
        stair.Configure(prompt, transitionMessage, destinationPosition);
        return stairObject;
    }

    private static GameObject CreateIsometricPlayer(
        Vector3 spawnPosition,
        Sprite lunaSprite,
        Material litMaterial,
        GameSession session,
        InputActionAsset inputActions,
        out PlayerInteractor playerInteractor)
    {
        var playerObject = new GameObject("Player");
        playerObject.transform.position = spawnPosition;
        var playerCollider = playerObject.AddComponent<BoxCollider2D>();
        playerCollider.size = new Vector2(0.36f, 0.18f);

        var playerVisual = new GameObject("Visual");
        playerVisual.transform.SetParent(playerObject.transform);
        playerVisual.transform.localPosition = Vector3.zero;
        var playerRenderer = playerVisual.AddComponent<SpriteRenderer>();
        playerRenderer.sprite = lunaSprite;
        if (litMaterial != null)
        {
            playerRenderer.sharedMaterial = litMaterial;
        }

        playerRenderer.spriteSortPoint = SpriteSortPoint.Pivot;
        playerRenderer.sortingOrder = 0;

        var playerMotor = playerObject.AddComponent<PlayerMotor>();
        playerMotor.Configure(session, inputActions, playerRenderer);

        var sensorObject = new GameObject("InteractionSensor");
        sensorObject.transform.SetParent(playerObject.transform);
        sensorObject.transform.localPosition = new Vector3(0f, -0.225f, 0f);
        var sensorCollider = sensorObject.AddComponent<CircleCollider2D>();
        sensorCollider.isTrigger = true;
        sensorCollider.radius = 0.45f;
        playerInteractor = sensorObject.AddComponent<PlayerInteractor>();
        playerInteractor.Configure(session, playerMotor, inputActions);

        return playerObject;
    }

    private static Camera CreateIsometricCamera(Transform followTarget, Color backgroundColor)
    {
        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(followTarget.position.x, followTarget.position.y, -10f);
        var camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 2.8125f;
        camera.backgroundColor = backgroundColor;
        camera.clearFlags = CameraClearFlags.SolidColor;
        cameraObject.AddComponent<AudioListener>();
        cameraObject.AddComponent<UniversalAdditionalCameraData>();
        var pixelPerfect = cameraObject.AddComponent<PixelPerfectCamera>();
        pixelPerfect.assetsPPU = 64;
        pixelPerfect.refResolutionX = 640;
        pixelPerfect.refResolutionY = 360;
        pixelPerfect.upscaleRT = true;
        var cameraFollow = cameraObject.AddComponent<CameraFollow2D>();
        cameraFollow.Configure(followTarget);
        return camera;
    }

    private static void CreateDebugHud(GameSession session, PlayerInteractor playerInteractor)
    {
        Canvas hudCanvas = CreateOverlayCanvas("DebugHudCanvas");
        TMP_Text statusText = CreateTmpText(
            hudCanvas.transform,
            "StatusText",
            string.Empty,
            new Vector2(0f, 1f),
            new Vector2(0f, 1f),
            new Vector2(0f, 1f),
            new Vector2(12f, -10f),
            new Vector2(616f, 64f),
            12f,
            TextAlignmentOptions.TopLeft);
        statusText.color = Color.white;

        TMP_Text feedbackText = CreateTmpText(
            hudCanvas.transform,
            "FeedbackText",
            string.Empty,
            new Vector2(0.5f, 0f),
            new Vector2(0.5f, 0f),
            new Vector2(0.5f, 0f),
            new Vector2(0f, 38f),
            new Vector2(560f, 44f),
            11f,
            TextAlignmentOptions.Bottom);
        feedbackText.color = new Color(0.95f, 0.89f, 0.65f, 1f);

        TMP_Text promptText = CreateTmpText(
            hudCanvas.transform,
            "PromptText",
            string.Empty,
            new Vector2(0.5f, 0f),
            new Vector2(0.5f, 0f),
            new Vector2(0.5f, 0f),
            new Vector2(0f, 12f),
            new Vector2(560f, 22f),
            12f,
            TextAlignmentOptions.Bottom);
        promptText.color = new Color(0.65f, 0.86f, 0.74f, 1f);

        var hudView = hudCanvas.gameObject.AddComponent<DebugHudView>();
        hudView.Configure(session, playerInteractor, statusText, promptText, feedbackText);
    }

    private static void CreateEventSystem()
    {
        var eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<EventSystem>();
        eventSystem.AddComponent<InputSystemUIInputModule>();
    }

    private static Canvas CreateOverlayCanvas(string canvasName)
    {
        var canvasObject = new GameObject(canvasName);
        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(640f, 360f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        canvasObject.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    private static TMP_Text CreateTmpText(
        Transform parent,
        string objectName,
        string initialText,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 pivot,
        Vector2 anchoredPosition,
        Vector2 sizeDelta,
        float fontSize,
        TextAlignmentOptions alignment)
    {
        var textObject = new GameObject(objectName);
        textObject.transform.SetParent(parent, false);
        var rect = textObject.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = sizeDelta;

        var label = textObject.AddComponent<TextMeshProUGUI>();
        label.text = initialText;
        label.fontSize = fontSize;
        label.alignment = alignment;
        label.textWrappingMode = TextWrappingModes.Normal;
        return label;
    }

    private static Sprite SaveFloorTileSprite(string name, Color32 mainColor, Color32 altColor, Color32 edgeColor, bool woodPlanks)
    {
        Color32[] pixels = CreateBlank(64, 32);
        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 64; x++)
            {
                if (!IsInDiamond(x, y, 31.5f, 15.5f, 31.5f, 15.5f))
                {
                    continue;
                }

                float edgeDist = DiamondEdgeDistance(x, y, 31.5f, 15.5f, 31.5f, 15.5f);
                if (edgeDist > 0.92f)
                {
                    SetPixel(pixels, 64, 32, x, y, edgeColor);
                    continue;
                }

                Color32 color = mainColor;
                if (woodPlanks && ((x + y * 2) % 12 == 0))
                {
                    color = altColor;
                }
                else if (!woodPlanks && ((x + y) % 16 == 0))
                {
                    color = altColor;
                }

                SetPixel(pixels, 64, 32, x, y, color);
            }
        }

        return SaveSpritePng(name, pixels, 64, 32, new Vector2(0.5f, 0.5f));
    }

    private static Sprite SaveWallBlockSprite(
        string name,
        int heightPx,
        Color32 topColor,
        Color32 leftColor,
        Color32 rightColor,
        Color32 bandColor,
        Color32 outlineColor)
    {
        Color32[] pixels = CreateBlank(64, 64);
        DrawIsoPrism(pixels, 64, 64, 31.5f, 15.5f, 31.5f, 15.5f, heightPx, topColor, leftColor, rightColor, outlineColor, bandColor, Mathf.Min(8, heightPx / 3));
        return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
    }

    private static Sprite SaveWindowWallSprite(string name)
    {
        Color32[] pixels = CreateBlank(64, 64);
        DrawIsoPrism(
            pixels,
            64,
            64,
            31.5f,
            15.5f,
            31.5f,
            15.5f,
            34,
            new Color32(146, 142, 134, 255),
            new Color32(174, 170, 158, 255),
            new Color32(144, 140, 132, 255),
            IndigoOutline,
            new Color32(84, 98, 96, 255),
            8);
        var frame = new Color32(76, 62, 54, 255);
        var glass = new Color32(94, 122, 152, 255);
        var pane = new Color32(138, 168, 198, 255);
        DrawRect(pixels, 64, 64, 14, 26, 12, 14, frame);
        DrawRect(pixels, 64, 64, 15, 27, 10, 12, glass);
        DrawRect(pixels, 64, 64, 16, 33, 3, 5, pane);
        DrawRect(pixels, 64, 64, 20, 27, 1, 12, frame);
        DrawRect(pixels, 64, 64, 15, 32, 10, 1, frame);
        return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
    }

    private static Sprite SaveLunaSprite(string name)
    {
        const int w = 48;
        const int h = 72;
        Color32[] pixels = CreateBlank(w, h);
        var shadow = new Color32(18, 18, 26, 135);
        var hair = new Color32(36, 30, 44, 255);
        var hairHighlight = new Color32(58, 50, 72, 255);
        var skin = new Color32(232, 196, 172, 255);
        var blush = new Color32(214, 164, 152, 255);
        var blouse = new Color32(226, 224, 232, 255);
        var skirt = new Color32(48, 60, 96, 255);
        var lanyard = new Color32(66, 136, 194, 255);
        var shoes = new Color32(38, 34, 44, 255);

        DrawEllipse(pixels, w, h, 24, 7, 9, 3, shadow);
        DrawRect(pixels, w, h, 20, 7, 3, 6, shoes);
        DrawRect(pixels, w, h, 25, 7, 3, 6, shoes);
        DrawRect(pixels, w, h, 20, 12, 3, 9, skin);
        DrawRect(pixels, w, h, 25, 12, 3, 9, skin);
        DrawRect(pixels, w, h, 17, 20, 14, 11, skirt);
        DrawRect(pixels, w, h, 17, 31, 14, 15, blouse);
        DrawRect(pixels, w, h, 22, 33, 4, 9, lanyard);
        DrawRect(pixels, w, h, 14, 32, 3, 12, blouse);
        DrawRect(pixels, w, h, 31, 32, 3, 12, blouse);
        DrawRect(pixels, w, h, 14, 29, 3, 3, skin);
        DrawRect(pixels, w, h, 31, 29, 3, 3, skin);
        DrawRect(pixels, w, h, 18, 46, 12, 13, skin);
        DrawRect(pixels, w, h, 19, 48, 2, 2, blush);
        DrawRect(pixels, w, h, 27, 48, 2, 2, blush);
        DrawRect(pixels, w, h, 20, 50, 2, 3, IndigoOutline);
        DrawRect(pixels, w, h, 26, 50, 2, 3, IndigoOutline);
        DrawRect(pixels, w, h, 16, 55, 16, 10, hair);
        DrawRect(pixels, w, h, 19, 61, 10, 2, hairHighlight);
        DrawRect(pixels, w, h, 15, 41, 3, 17, hair);
        DrawRect(pixels, w, h, 30, 41, 3, 17, hair);
        AddOutline(pixels, w, h, IndigoOutline, shadow);

        return SaveSpritePng(name, pixels, w, h, new Vector2(0.5f, 0.10f));
    }

    private static Sprite SaveBedSprite(string name)
    {
        Color32[] pixels = CreateBlank(64, 64);
        DrawIsoPrism(
            pixels,
            64,
            64,
            31.5f,
            15.5f,
            26f,
            13f,
            12,
            new Color32(94, 110, 138, 255),
            new Color32(76, 90, 114, 255),
            new Color32(62, 74, 96, 255),
            IndigoOutline,
            new Color32(92, 64, 52, 255),
            4);
        DrawIsoPrism(
            pixels,
            64,
            64,
            38f,
            22f,
            10f,
            5f,
            5,
            new Color32(214, 210, 204, 255),
            new Color32(182, 178, 174, 255),
            new Color32(160, 156, 154, 255),
            IndigoOutline,
            new Color32(182, 178, 174, 255),
            0);
        return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
    }

    private static Sprite SaveDeskSprite(string name)
    {
        Color32[] pixels = CreateBlank(64, 64);
        DrawIsoPrism(
            pixels,
            64,
            64,
            31.5f,
            15.5f,
            24f,
            12f,
            18,
            new Color32(138, 102, 76, 255),
            new Color32(114, 82, 60, 255),
            new Color32(92, 66, 48, 255),
            IndigoOutline,
            new Color32(92, 66, 48, 255),
            0);
        DrawIsoPrism(
            pixels,
            64,
            64,
            29f,
            34f,
            8f,
            4f,
            2,
            new Color32(214, 198, 154, 255),
            new Color32(184, 168, 128, 255),
            new Color32(164, 148, 114, 255),
            IndigoOutline,
            new Color32(184, 168, 128, 255),
            0);
        DrawRect(pixels, 64, 64, 41, 36, 2, 7, IndigoOutline);
        DrawRect(pixels, 64, 64, 38, 43, 8, 5, new Color32(236, 198, 116, 255));
        return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
    }

    private static Sprite SaveWardrobeSprite(string name)
    {
        Color32[] pixels = CreateBlank(64, 64);
        DrawIsoPrism(
            pixels,
            64,
            64,
            31.5f,
            15.5f,
            18f,
            9f,
            36,
            new Color32(116, 86, 66, 255),
            new Color32(96, 70, 52, 255),
            new Color32(78, 56, 42, 255),
            IndigoOutline,
            new Color32(62, 44, 36, 255),
            3);
        DrawRect(pixels, 64, 64, 21, 20, 1, 24, IndigoOutline);
        DrawRect(pixels, 64, 64, 24, 31, 2, 4, new Color32(186, 164, 112, 255));
        return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
    }

    private static Sprite SaveBagSprite(string name)
    {
        Color32[] pixels = CreateBlank(64, 64);
        DrawIsoPrism(
            pixels,
            64,
            64,
            31.5f,
            14f,
            14f,
            7f,
            17,
            new Color32(56, 76, 114, 255),
            new Color32(44, 60, 94, 255),
            new Color32(34, 48, 76, 255),
            IndigoOutline,
            new Color32(210, 210, 218, 255),
            4);
        return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
    }

    private static Sprite SaveStairsSprite(string name, bool goingDown)
    {
        Color32[] pixels = CreateBlank(64, 64);
        var stepTop = new Color32(146, 110, 82, 255);
        var stepLeft = new Color32(118, 86, 64, 255);
        var stepRight = new Color32(94, 68, 50, 255);
        var rail = new Color32(72, 52, 42, 255);
        for (int i = 0; i < 4; i++)
        {
            int h = goingDown ? (22 - i * 4) : (10 + i * 4);
            float cy = 12f + i * 3.5f;
            DrawIsoPrism(pixels, 64, 64, 31.5f, cy, 22f, 10f, h, stepTop, stepLeft, stepRight, IndigoOutline, rail, 2);
        }

        return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
    }

    private static Sprite SaveSofaSprite(string name)
    {
        Color32[] pixels = CreateBlank(64, 64);
        DrawIsoPrism(
            pixels,
            64,
            64,
            31.5f,
            15.5f,
            26f,
            13f,
            12,
            new Color32(102, 84, 98, 255),
            new Color32(84, 68, 82, 255),
            new Color32(68, 54, 68, 255),
            IndigoOutline,
            new Color32(74, 54, 46, 255),
            3);
        DrawIsoPrism(
            pixels,
            64,
            64,
            37f,
            22f,
            18f,
            8f,
            10,
            new Color32(114, 96, 110, 255),
            new Color32(92, 76, 90, 255),
            new Color32(74, 60, 74, 255),
            IndigoOutline,
            new Color32(74, 60, 74, 255),
            0);
        return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
    }

    private static Sprite SaveKitchenCounterSprite(string name)
    {
        Color32[] pixels = CreateBlank(64, 64);
        DrawIsoPrism(
            pixels,
            64,
            64,
            31.5f,
            15.5f,
            24f,
            12f,
            20,
            new Color32(164, 166, 162, 255),
            new Color32(124, 98, 76, 255),
            new Color32(98, 76, 60, 255),
            IndigoOutline,
            new Color32(78, 60, 48, 255),
            3);
        DrawEllipse(pixels, 64, 64, 31, 37, 6, 3, new Color32(112, 120, 128, 255));
        return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
    }

    private static Sprite SaveDiningTableSprite(string name)
    {
        Color32[] pixels = CreateBlank(64, 64);
        DrawIsoPrism(
            pixels,
            64,
            64,
            31.5f,
            15.5f,
            26f,
            13f,
            16,
            new Color32(142, 106, 78, 255),
            new Color32(116, 84, 60, 255),
            new Color32(92, 66, 48, 255),
            IndigoOutline,
            new Color32(92, 66, 48, 255),
            0);
        DrawEllipse(pixels, 64, 64, 26, 33, 5, 3, new Color32(216, 214, 208, 255));
        DrawEllipse(pixels, 64, 64, 26, 33, 3, 2, new Color32(214, 182, 82, 255));
        DrawRect(pixels, 64, 64, 35, 30, 8, 5, new Color32(214, 208, 196, 255));
        DrawRect(pixels, 64, 64, 37, 32, 4, 2, new Color32(182, 54, 56, 255));
        return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
    }

    private static Sprite SaveFridgeSprite(string name)
    {
        Color32[] pixels = CreateBlank(64, 64);
        DrawIsoPrism(
            pixels,
            64,
            64,
            31.5f,
            15.5f,
            18f,
            9f,
            38,
            new Color32(188, 194, 202, 255),
            new Color32(164, 172, 180, 255),
            new Color32(138, 146, 156, 255),
            IndigoOutline,
            new Color32(112, 120, 130, 255),
            2);
        DrawRect(pixels, 64, 64, 20, 28, 10, 1, IndigoOutline);
        DrawRect(pixels, 64, 64, 22, 34, 2, 5, IndigoOutline);
        return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
    }

    private static Sprite SaveMedalsSprite(string name)
    {
        Color32[] pixels = CreateBlank(64, 64);
        DrawIsoPrism(
            pixels,
            64,
            64,
            31.5f,
            15.5f,
            18f,
            9f,
            22,
            new Color32(132, 96, 70, 255),
            new Color32(108, 76, 56, 255),
            new Color32(84, 58, 44, 255),
            IndigoOutline,
            new Color32(84, 58, 44, 255),
            0);
        DrawRect(pixels, 64, 64, 25, 36, 14, 14, new Color32(214, 206, 186, 255));
        DrawEllipse(pixels, 64, 64, 29, 43, 3, 3, new Color32(204, 164, 56, 255));
        DrawEllipse(pixels, 64, 64, 35, 43, 3, 3, new Color32(204, 164, 56, 255));
        return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
    }

    private static Sprite SaveRadioSprite(string name)
    {
        Color32[] pixels = CreateBlank(64, 64);
        DrawIsoPrism(
            pixels,
            64,
            64,
            31.5f,
            15.5f,
            18f,
            9f,
            15,
            new Color32(118, 86, 64, 255),
            new Color32(96, 68, 50, 255),
            new Color32(74, 52, 40, 255),
            IndigoOutline,
            new Color32(74, 52, 40, 255),
            0);
        DrawIsoPrism(
            pixels,
            64,
            64,
            31.5f,
            30f,
            11f,
            5.5f,
            10,
            new Color32(66, 72, 84, 255),
            new Color32(52, 56, 66, 255),
            new Color32(40, 44, 52, 255),
            IndigoOutline,
            new Color32(178, 134, 68, 255),
            3);
        DrawRect(pixels, 64, 64, 36, 44, 1, 10, IndigoOutline);
        return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
    }

    private static Sprite SaveFaucetTimbaSprite(string name)
    {
        Color32[] pixels = CreateBlank(64, 64);
        DrawIsoPrism(
            pixels,
            64,
            64,
            35f,
            20f,
            7f,
            3.5f,
            24,
            new Color32(116, 122, 130, 255),
            new Color32(94, 100, 108, 255),
            new Color32(76, 80, 88, 255),
            IndigoOutline,
            new Color32(76, 80, 88, 255),
            0);
        DrawIsoPrism(
            pixels,
            64,
            64,
            27f,
            12f,
            11f,
            5.5f,
            14,
            new Color32(78, 136, 180, 255),
            new Color32(46, 98, 148, 255),
            new Color32(36, 76, 120, 255),
            IndigoOutline,
            new Color32(30, 62, 100, 255),
            3);
        return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
    }

    private static Sprite SaveClotheslineSprite(string name)
    {
        Color32[] pixels = CreateBlank(64, 64);
        var wood = new Color32(106, 76, 54, 255);
        var clothA = new Color32(188, 194, 204, 255);
        var clothB = new Color32(114, 138, 166, 255);
        DrawRect(pixels, 64, 64, 14, 14, 3, 34, wood);
        DrawRect(pixels, 64, 64, 46, 20, 3, 34, wood);
        for (int x = 16; x <= 46; x++)
        {
            int y = 44 + (x - 16) / 6;
            SetPixel(pixels, 64, 64, x, y, IndigoOutline);
        }

        DrawRect(pixels, 64, 64, 21, 30, 9, 14, clothA);
        DrawRect(pixels, 64, 64, 33, 32, 9, 14, clothB);
        AddOutline(pixels, 64, 64, IndigoOutline, new Color32(0, 0, 0, 0));
        return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
    }

    private static Sprite SavePottedPlantSprite(string name)
    {
        Color32[] pixels = CreateBlank(64, 64);
        DrawIsoPrism(
            pixels,
            64,
            64,
            31.5f,
            14f,
            10f,
            5f,
            12,
            new Color32(138, 86, 64, 255),
            new Color32(114, 68, 50, 255),
            new Color32(92, 54, 40, 255),
            IndigoOutline,
            new Color32(74, 42, 32, 255),
            3);
        var leafA = new Color32(58, 102, 74, 255);
        var leafB = new Color32(74, 122, 90, 255);
        DrawRect(pixels, 64, 64, 26, 26, 3, 14, leafA);
        DrawRect(pixels, 64, 64, 30, 28, 4, 18, leafB);
        DrawRect(pixels, 64, 64, 35, 26, 3, 12, leafA);
        AddOutline(pixels, 64, 64, IndigoOutline, new Color32(0, 0, 0, 0));
        return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
    }

    private static void DrawIsoPrism(
        Color32[] pixels,
        int width,
        int height,
        float cx,
        float cy,
        float rx,
        float ry,
        int extrudeHeight,
        Color32 topColor,
        Color32 leftColor,
        Color32 rightColor,
        Color32 outlineColor,
        Color32 bandColor,
        int bandHeight)
    {
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (IsInDiamond(x, y, cx, cy + extrudeHeight, rx, ry))
                {
                    float edge = DiamondEdgeDistance(x, y, cx, cy + extrudeHeight, rx, ry);
                    SetPixel(pixels, width, height, x, y, edge > 0.88f ? outlineColor : topColor);
                }
            }
        }

        int xStart = Mathf.CeilToInt(cx - rx);
        int xEnd = Mathf.FloorToInt(cx + rx);
        for (int x = xStart; x <= xEnd; x++)
        {
            float t = Mathf.Abs(x - cx) / rx;
            int baseY = Mathf.RoundToInt(cy - ry * (1f - t));
            int topY = baseY + extrudeHeight;
            for (int y = baseY; y <= topY; y++)
            {
                bool isBorder = y == baseY || y == topY || x == xStart || x == xEnd || Mathf.Abs(x - cx) < 0.7f;
                if (isBorder)
                {
                    SetPixel(pixels, width, height, x, y, outlineColor);
                }
                else if (bandHeight > 0 && (y - baseY) <= bandHeight)
                {
                    SetPixel(pixels, width, height, x, y, bandColor);
                }
                else
                {
                    SetPixel(pixels, width, height, x, y, x < cx ? leftColor : rightColor);
                }
            }
        }
    }

    private static bool IsInDiamond(float x, float y, float cx, float cy, float rx, float ry)
    {
        return DiamondEdgeDistance(x, y, cx, cy, rx, ry) <= 1f;
    }

    private static float DiamondEdgeDistance(float x, float y, float cx, float cy, float rx, float ry)
    {
        return Mathf.Abs(x - cx) / rx + Mathf.Abs(y - cy) / ry;
    }

    private static Color32[] CreateBlank(int width, int height)
    {
        return new Color32[width * height];
    }

    private static void SetPixel(Color32[] pixels, int width, int height, int x, int y, Color32 color)
    {
        if (x < 0 || x >= width || y < 0 || y >= height)
        {
            return;
        }

        pixels[y * width + x] = color;
    }

    private static void DrawRect(Color32[] pixels, int width, int height, int x0, int y0, int rw, int rh, Color32 color)
    {
        for (int y = y0; y < y0 + rh; y++)
        {
            for (int x = x0; x < x0 + rw; x++)
            {
                SetPixel(pixels, width, height, x, y, color);
            }
        }
    }

    private static void DrawEllipse(Color32[] pixels, int width, int height, int cx, int cy, int rx, int ry, Color32 color)
    {
        for (int y = cy - ry; y <= cy + ry; y++)
        {
            for (int x = cx - rx; x <= cx + rx; x++)
            {
                float nx = (x - cx) / (float)rx;
                float ny = (y - cy) / (float)ry;
                if (nx * nx + ny * ny <= 1f)
                {
                    SetPixel(pixels, width, height, x, y, color);
                }
            }
        }
    }

    private static void AddOutline(Color32[] pixels, int width, int height, Color32 outlineColor, Color32 ignoreColor)
    {
        var copy = (Color32[])pixels.Clone();
        for (int y = 1; y < height - 1; y++)
        {
            for (int x = 1; x < width - 1; x++)
            {
                Color32 current = copy[y * width + x];
                if (current.a != 0)
                {
                    continue;
                }

                bool touchesOpaque =
                    IsSolidBody(copy[y * width + (x - 1)], ignoreColor) ||
                    IsSolidBody(copy[y * width + (x + 1)], ignoreColor) ||
                    IsSolidBody(copy[(y - 1) * width + x], ignoreColor) ||
                    IsSolidBody(copy[(y + 1) * width + x], ignoreColor);

                if (touchesOpaque)
                {
                    pixels[y * width + x] = outlineColor;
                }
            }
        }
    }

    private static bool IsSolidBody(Color32 pixel, Color32 ignoreColor)
    {
        if (pixel.a == 0)
        {
            return false;
        }

        return pixel.r != ignoreColor.r || pixel.g != ignoreColor.g || pixel.b != ignoreColor.b || pixel.a != ignoreColor.a;
    }

    private static Sprite SaveSpritePng(string name, Color32[] pixels, int width, int height, Vector2 pivot)
    {
        string path = $"{GreyboxArtDirectory}/{name}.png";
        var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        texture.SetPixels32(pixels);
        texture.Apply();
        File.WriteAllBytes(path, texture.EncodeToPNG());
        Object.DestroyImmediate(texture);

        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = IsoPixelsPerUnit;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;

            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)SpriteAlignment.Custom;
            settings.spritePivot = pivot;
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);

            importer.SaveAndReimport();
        }

        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
