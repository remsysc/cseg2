using System.IO;
using Clearance.Core;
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

namespace Clearance.Editor
{
    public static class HouseGreyboxBuilder
    {
        private const string ArtDirectory = "Assets/_Project/Art";
        private const string GreyboxArtDirectory = "Assets/_Project/Art/Greybox";
        private const string GreyboxTilesDirectory = "Assets/_Project/Art/Greybox/Tiles";
        private const string ScenesDirectory = "Assets/_Project/Scenes";
        private const string InputActionsPath = "Assets/_Project/Data/ClearanceInputActions.inputactions";
        private const string HouseScenePath = "Assets/_Project/Scenes/House.unity";
        private const string TmpSettingsPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";
        private const string TmpPackagePath = "Packages/com.unity.ugui/Package Resources/TMP Essential Resources.unitypackage";
        private const float IsoPixelsPerUnit = 64f;

        private static readonly Color32 IndigoOutline = new Color32(27, 26, 36, 255);

        private struct IsoAssets
        {
            public Tile WoodTile;
            public Tile WoodHallTile;
            public Tile KitchenTile;
            public Tile BathroomTile;
            public Tile ConcreteTile;
            public Tile GrassTile;
            public Tile SteppingStoneTile;
            public Tile PuddleTile;
            public Tile RugTile;
            public Tile RugRunnerTile;
            public Tile HouseWallTile;
            public Tile KitchenWallTile;
            public Tile WindowWallTile;
            public Tile WindowWallNeTile;
            public Tile CutawayWallTile;
            public Tile RailingWallTile;
            public Tile FenceWallTile;
            public Sprite DoorSingleSprite;
            public Sprite DoorLockedSprite;
            public Sprite LunaSprite;
            public Sprite BedSprite;
            public Sprite NightstandSprite;
            public Sprite DeskSprite;
            public Sprite ChairSprite;
            public Sprite BookshelfSprite;
            public Sprite WardrobeSprite;
            public Sprite LaundryBasketSprite;
            public Sprite ElectricFanSprite;
            public Sprite BagSprite;
            public Sprite StairsDownSprite;
            public Sprite StairsUpSprite;
            public Sprite HallCabinetSprite;
            public Sprite ShoeRackSprite;
            public Sprite SofaSprite;
            public Sprite CoffeeTableSprite;
            public Sprite TvConsoleSprite;
            public Sprite FloorLampSprite;
            public Sprite KitchenCounterSprite;
            public Sprite KitchenSinkSprite;
            public Sprite KitchenStoveSprite;
            public Sprite DiningTableSprite;
            public Sprite FridgeSprite;
            public Sprite MedalsSprite;
            public Sprite RadioSprite;
            public Sprite FaucetTimbaSprite;
            public Sprite WashBasinSprite;
            public Sprite ClotheslineSprite;
            public Sprite PottedPlantSprite;
            public Sprite GardenCrateSprite;
            public Sprite ToiletSprite;
            public Sprite BathtubSprite;
            public Sprite BathroomSinkSprite;
        }

        [MenuItem("Tools/Clearance/Rebuild House Greybox")]
        public static void RebuildHouseGreyboxMenu()
        {
            RebuildHouse();
            Debug.Log("Rebuilt House.unity with Paper Lily-style 2.5D greybox layout.");
        }

        public static void RebuildHouse()
        {
            EnsureDirectories();
            EnsureTmpEssentials();
            CreateGreyboxAssets();
            BuildHouseScene();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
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
                new Color32(114, 90, 76, 255),
                new Color32(96, 74, 62, 255),
                new Color32(68, 52, 46, 255),
                FloorPattern.WoodPlanks);
            Sprite woodHallFloor = SaveFloorTileSprite(
                "IsoTileWoodHall",
                new Color32(94, 76, 68, 255),
                new Color32(78, 62, 56, 255),
                new Color32(56, 44, 42, 255),
                FloorPattern.WoodPlanks);
            Sprite kitchenFloor = SaveFloorTileSprite(
                "IsoTileKitchen",
                new Color32(148, 150, 144, 255),
                new Color32(124, 130, 128, 255),
                new Color32(82, 86, 92, 255),
                FloorPattern.CheckerTile);
            Sprite bathroomFloor = SaveFloorTileSprite(
                "IsoTileBathroom",
                new Color32(128, 146, 152, 255),
                new Color32(106, 124, 132, 255),
                new Color32(66, 80, 90, 255),
                FloorPattern.CheckerTile);
            Sprite concreteFloor = SaveFloorTileSprite(
                "IsoTileConcrete",
                new Color32(98, 102, 110, 255),
                new Color32(84, 88, 96, 255),
                new Color32(58, 62, 70, 255),
                FloorPattern.SubtleStone);
            Sprite grassFloor = SaveFloorTileSprite(
                "IsoTileGrass",
                new Color32(54, 78, 66, 255),
                new Color32(44, 66, 56, 255),
                new Color32(34, 52, 46, 255),
                FloorPattern.GrassTufts);
            Sprite steppingStoneFloor = SaveSteppingStoneTileSprite("IsoTileSteppingStone");
            Sprite puddleFloor = SavePuddleTileSprite("IsoTilePuddle");
            Sprite rugFloor = SaveRugTileSprite(
                "IsoTileRug",
                new Color32(112, 60, 68, 255),
                new Color32(138, 86, 78, 255),
                new Color32(68, 36, 44, 255));
            Sprite rugRunnerFloor = SaveRugTileSprite(
                "IsoTileRugRunner",
                new Color32(78, 64, 86, 255),
                new Color32(106, 88, 112, 255),
                new Color32(48, 40, 56, 255));

            Sprite houseWall = SaveTallWallBlockSprite(
                "IsoWallHouse",
                44,
                new Color32(132, 128, 122, 255),
                new Color32(174, 168, 156, 255),
                new Color32(146, 140, 130, 255),
                new Color32(84, 98, 98, 255),
                new Color32(62, 48, 44, 255),
                IndigoOutline);
            Sprite kitchenWall = SaveTallWallBlockSprite(
                "IsoWallKitchen",
                44,
                new Color32(130, 132, 128, 255),
                new Color32(168, 170, 164, 255),
                new Color32(142, 144, 140, 255),
                new Color32(116, 126, 124, 255),
                new Color32(72, 74, 78, 255),
                IndigoOutline);
            Sprite windowWall = SaveWindowWallSprite("IsoWallWindow", false);
            Sprite windowWallNe = SaveWindowWallSprite("IsoWallWindowNE", true);
            Sprite cutawayWall = SaveWallBlockSprite(
                "IsoWallCutaway",
                8,
                new Color32(84, 82, 92, 255),
                new Color32(66, 64, 74, 255),
                new Color32(52, 50, 60, 255),
                new Color32(42, 40, 50, 255),
                IndigoOutline);
            Sprite railingWall = SaveRailingWallSprite("IsoWallRailing");
            Sprite fenceWall = SaveFenceWallSprite("IsoWallFence");

            SaveWallBlockSprite(
                "IsoDoorSingle",
                12,
                new Color32(124, 92, 74, 255),
                new Color32(102, 74, 58, 255),
                new Color32(84, 60, 48, 255),
                new Color32(68, 48, 40, 255),
                IndigoOutline);
            SaveLockedDoorSprite("PropDoorLocked");

            SaveLunaSprite("CharLuna");
            SaveBedSprite("PropBed");
            SaveNightstandSprite("PropNightstand");
            SaveDeskSprite("PropDesk");
            SaveChairSprite("PropChair");
            SaveBookshelfSprite("PropBookshelf");
            SaveWardrobeSprite("PropWardrobe");
            SaveLaundryBasketSprite("PropLaundryBasket");
            SaveElectricFanSprite("PropElectricFan");
            SaveBagSprite("PropBag");
            SaveStairsSprite("PropStairsDown", true);
            SaveStairsSprite("PropStairsUp", false);
            SaveHallCabinetSprite("PropHallCabinet");
            SaveShoeRackSprite("PropShoeRack");
            SaveSofaSprite("PropSofa");
            SaveCoffeeTableSprite("PropCoffeeTable");
            SaveTvConsoleSprite("PropTvConsole");
            SaveFloorLampSprite("PropFloorLamp");
            SaveKitchenCounterSprite("PropKitchenCounter");
            SaveKitchenSinkSprite("PropKitchenSink");
            SaveKitchenStoveSprite("PropKitchenStove");
            SaveDiningTableSprite("PropDiningTable");
            SaveFridgeSprite("PropFridge");
            SaveMedalsSprite("PropMedals");
            SaveRadioSprite("PropRadio");
            SaveFaucetTimbaSprite("PropFaucetTimba");
            SaveWashBasinSprite("PropWashBasin");
            SaveClotheslineSprite("PropClothesline");
            SavePottedPlantSprite("PropPottedPlant");
            SaveGardenCrateSprite("PropGardenCrate");
            SaveToiletSprite("PropToilet");
            SaveBathtubSprite("PropBathtub");
            SaveBathroomSinkSprite("PropBathroomSink");

            CreateOrUpdateTile("Tile_Wood", woodFloor, Tile.ColliderType.None);
            CreateOrUpdateTile("Tile_WoodHall", woodHallFloor, Tile.ColliderType.None);
            CreateOrUpdateTile("Tile_Kitchen", kitchenFloor, Tile.ColliderType.None);
            CreateOrUpdateTile("Tile_Bathroom", bathroomFloor, Tile.ColliderType.None);
            CreateOrUpdateTile("Tile_Concrete", concreteFloor, Tile.ColliderType.None);
            CreateOrUpdateTile("Tile_Grass", grassFloor, Tile.ColliderType.None);
            CreateOrUpdateTile("Tile_SteppingStone", steppingStoneFloor, Tile.ColliderType.None);
            CreateOrUpdateTile("Tile_Puddle", puddleFloor, Tile.ColliderType.None);
            CreateOrUpdateTile("Tile_Rug", rugFloor, Tile.ColliderType.None);
            CreateOrUpdateTile("Tile_RugRunner", rugRunnerFloor, Tile.ColliderType.None);

            CreateOrUpdateTile("Tile_WallHouse", houseWall, Tile.ColliderType.Grid);
            CreateOrUpdateTile("Tile_WallKitchen", kitchenWall, Tile.ColliderType.Grid);
            CreateOrUpdateTile("Tile_WallWindow", windowWall, Tile.ColliderType.Grid);
            CreateOrUpdateTile("Tile_WallWindowNE", windowWallNe, Tile.ColliderType.Grid);
            CreateOrUpdateTile("Tile_WallCutaway", cutawayWall, Tile.ColliderType.Grid);
            CreateOrUpdateTile("Tile_WallRailing", railingWall, Tile.ColliderType.Grid);
            CreateOrUpdateTile("Tile_WallFence", fenceWall, Tile.ColliderType.Grid);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static IsoAssets LoadAssets()
        {
            return new IsoAssets
            {
                WoodTile = LoadTile("Tile_Wood"),
                WoodHallTile = LoadTile("Tile_WoodHall"),
                KitchenTile = LoadTile("Tile_Kitchen"),
                BathroomTile = LoadTile("Tile_Bathroom"),
                ConcreteTile = LoadTile("Tile_Concrete"),
                GrassTile = LoadTile("Tile_Grass"),
                SteppingStoneTile = LoadTile("Tile_SteppingStone"),
                PuddleTile = LoadTile("Tile_Puddle"),
                RugTile = LoadTile("Tile_Rug"),
                RugRunnerTile = LoadTile("Tile_RugRunner"),
                HouseWallTile = LoadTile("Tile_WallHouse"),
                KitchenWallTile = LoadTile("Tile_WallKitchen"),
                WindowWallTile = LoadTile("Tile_WallWindow"),
                WindowWallNeTile = LoadTile("Tile_WallWindowNE"),
                CutawayWallTile = LoadTile("Tile_WallCutaway"),
                RailingWallTile = LoadTile("Tile_WallRailing"),
                FenceWallTile = LoadTile("Tile_WallFence"),
                DoorSingleSprite = LoadGreyboxSprite("IsoDoorSingle"),
                DoorLockedSprite = LoadGreyboxSprite("PropDoorLocked"),
                LunaSprite = LoadGreyboxSprite("CharLuna"),
                BedSprite = LoadGreyboxSprite("PropBed"),
                NightstandSprite = LoadGreyboxSprite("PropNightstand"),
                DeskSprite = LoadGreyboxSprite("PropDesk"),
                ChairSprite = LoadGreyboxSprite("PropChair"),
                BookshelfSprite = LoadGreyboxSprite("PropBookshelf"),
                WardrobeSprite = LoadGreyboxSprite("PropWardrobe"),
                LaundryBasketSprite = LoadGreyboxSprite("PropLaundryBasket"),
                ElectricFanSprite = LoadGreyboxSprite("PropElectricFan"),
                BagSprite = LoadGreyboxSprite("PropBag"),
                StairsDownSprite = LoadGreyboxSprite("PropStairsDown"),
                StairsUpSprite = LoadGreyboxSprite("PropStairsUp"),
                HallCabinetSprite = LoadGreyboxSprite("PropHallCabinet"),
                ShoeRackSprite = LoadGreyboxSprite("PropShoeRack"),
                SofaSprite = LoadGreyboxSprite("PropSofa"),
                CoffeeTableSprite = LoadGreyboxSprite("PropCoffeeTable"),
                TvConsoleSprite = LoadGreyboxSprite("PropTvConsole"),
                FloorLampSprite = LoadGreyboxSprite("PropFloorLamp"),
                KitchenCounterSprite = LoadGreyboxSprite("PropKitchenCounter"),
                KitchenSinkSprite = LoadGreyboxSprite("PropKitchenSink"),
                KitchenStoveSprite = LoadGreyboxSprite("PropKitchenStove"),
                DiningTableSprite = LoadGreyboxSprite("PropDiningTable"),
                FridgeSprite = LoadGreyboxSprite("PropFridge"),
                MedalsSprite = LoadGreyboxSprite("PropMedals"),
                RadioSprite = LoadGreyboxSprite("PropRadio"),
                FaucetTimbaSprite = LoadGreyboxSprite("PropFaucetTimba"),
                WashBasinSprite = LoadGreyboxSprite("PropWashBasin"),
                ClotheslineSprite = LoadGreyboxSprite("PropClothesline"),
                PottedPlantSprite = LoadGreyboxSprite("PropPottedPlant"),
                GardenCrateSprite = LoadGreyboxSprite("PropGardenCrate"),
                ToiletSprite = LoadGreyboxSprite("PropToilet"),
                BathtubSprite = LoadGreyboxSprite("PropBathtub"),
                BathroomSinkSprite = LoadGreyboxSprite("PropBathroomSink")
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

            CreateLighting2D(grid, session);

            var propsRoot = new GameObject("HouseProps");
            CreateSecondFloorProps(propsRoot.transform, grid, assets, litMaterial, session);
            CreateFirstFloorAndBackyardProps(propsRoot.transform, grid, assets, litMaterial, session);
            ValidateProloguePlacement(propsRoot.transform);

            Vector3 spawnPosition = grid.GetCellCenterWorld(new Vector3Int(5, 16, 0));
            GameObject playerObject = CreateIsometricPlayer(spawnPosition, assets.LunaSprite, litMaterial, session, inputActions, out PlayerInteractor interactor);
            CreateIsometricCamera(playerObject.transform, new Color(0.04f, 0.04f, 0.07f, 1f));
            FilipinoUiBuilder.AttachGameHudToCurrentScene(session, interactor, playerObject.GetComponent<PlayerMotor>());

            FinalizeTilemaps(scene, floorTilemap, wallTilemap, wallCollider, wallComposite);
            EditorSceneManager.SaveScene(scene, HouseScenePath);
        }

        private static void BuildSecondFloor(Tilemap floorTilemap, Tilemap wallTilemap, IsoAssets assets)
        {
            FillFloorRect(floorTilemap, 1, 9, 12, 21, assets.WoodTile);
            FillFloorRect(floorTilemap, 4, 6, 15, 18, assets.RugTile);

            FillFloorRect(floorTilemap, 1, 9, 2, 10, assets.WoodHallTile);
            FillFloorRect(floorTilemap, 4, 6, 5, 7, assets.RugRunnerTile);

            FillFloorRect(floorTilemap, 11, 21, 9, 18, assets.WoodHallTile);
            FillFloorRect(floorTilemap, 11, 15, 4, 8, assets.WoodHallTile);
            FillFloorRect(floorTilemap, 16, 21, 2, 8, assets.WoodHallTile);
            FillFloorRect(floorTilemap, 12, 20, 14, 16, assets.RugRunnerTile);
            FillFloorRect(floorTilemap, 14, 16, 10, 18, assets.RugRunnerTile);

            FillFloorRect(floorTilemap, 12, 19, 20, 25, assets.WoodTile);
            FillFloorRect(floorTilemap, 14, 17, 21, 23, assets.RugRunnerTile);

            FillFloorRect(floorTilemap, 23, 31, 11, 21, assets.WoodTile);
            FillFloorRect(floorTilemap, 26, 28, 15, 18, assets.RugTile);

            for (int y = 15; y <= 17; y++)
            {
                floorTilemap.SetTile(new Vector3Int(10, y, 0), assets.WoodHallTile);
            }

            for (int y = 5; y <= 7; y++)
            {
                floorTilemap.SetTile(new Vector3Int(10, y, 0), assets.WoodHallTile);
            }

            for (int x = 14; x <= 16; x++)
            {
                floorTilemap.SetTile(new Vector3Int(x, 19, 0), assets.WoodHallTile);
            }

            for (int y = 14; y <= 16; y++)
            {
                floorTilemap.SetTile(new Vector3Int(22, y, 0), assets.WoodHallTile);
            }

            for (int x = 0; x <= 10; x++)
            {
                Tile lunaBack = (x == 3 || x == 7) ? assets.WindowWallTile : assets.HouseWallTile;
                wallTilemap.SetTile(new Vector3Int(x, 22, 0), lunaBack);
            }

            for (int y = 1; y <= 21; y++)
            {
                wallTilemap.SetTile(new Vector3Int(0, y, 0), assets.CutawayWallTile);
            }

            for (int x = 1; x <= 10; x++)
            {
                wallTilemap.SetTile(new Vector3Int(x, 1, 0), assets.CutawayWallTile);
            }

            for (int x = 1; x <= 9; x++)
            {
                wallTilemap.SetTile(new Vector3Int(x, 11, 0), assets.CutawayWallTile);
            }

            for (int y = 2; y <= 4; y++)
            {
                wallTilemap.SetTile(new Vector3Int(10, y, 0), assets.CutawayWallTile);
            }

            for (int y = 8; y <= 14; y++)
            {
                wallTilemap.SetTile(new Vector3Int(10, y, 0), y <= 11 ? assets.HouseWallTile : assets.CutawayWallTile);
            }

            for (int y = 18; y <= 21; y++)
            {
                wallTilemap.SetTile(new Vector3Int(10, y, 0), assets.HouseWallTile);
            }

            for (int x = 11; x <= 22; x++)
            {
                if (x >= 14 && x <= 16)
                {
                    continue;
                }

                Tile hallBack = (x == 19) ? assets.WindowWallTile : assets.HouseWallTile;
                wallTilemap.SetTile(new Vector3Int(x, 19, 0), hallBack);
            }

            for (int x = 11; x <= 20; x++)
            {
                Tile dadRoomBack = (x == 15) ? assets.WindowWallTile : assets.HouseWallTile;
                wallTilemap.SetTile(new Vector3Int(x, 26, 0), dadRoomBack);
            }

            for (int y = 20; y <= 25; y++)
            {
                wallTilemap.SetTile(new Vector3Int(11, y, 0), assets.CutawayWallTile);
                Tile dadRoomEast = (y == 23) ? assets.WindowWallNeTile : assets.HouseWallTile;
                wallTilemap.SetTile(new Vector3Int(20, y, 0), dadRoomEast);
            }

            for (int x = 22; x <= 32; x++)
            {
                Tile mamaBack = (x == 25 || x == 29) ? assets.WindowWallTile : assets.HouseWallTile;
                wallTilemap.SetTile(new Vector3Int(x, 22, 0), mamaBack);
            }

            for (int y = 10; y <= 21; y++)
            {
                Tile mamaEast = (y == 14 || y == 18) ? assets.WindowWallNeTile : assets.HouseWallTile;
                wallTilemap.SetTile(new Vector3Int(32, y, 0), mamaEast);
            }

            for (int x = 22; x <= 31; x++)
            {
                wallTilemap.SetTile(new Vector3Int(x, 10, 0), assets.CutawayWallTile);
            }

            for (int y = 11; y <= 13; y++)
            {
                wallTilemap.SetTile(new Vector3Int(22, y, 0), assets.CutawayWallTile);
            }

            for (int y = 17; y <= 21; y++)
            {
                wallTilemap.SetTile(new Vector3Int(22, y, 0), assets.HouseWallTile);
            }

            for (int x = 11; x <= 15; x++)
            {
                wallTilemap.SetTile(new Vector3Int(x, 3, 0), assets.CutawayWallTile);
            }

            wallTilemap.SetTile(new Vector3Int(15, 2, 0), assets.CutawayWallTile);

            for (int x = 15; x <= 22; x++)
            {
                wallTilemap.SetTile(new Vector3Int(x, 1, 0), assets.CutawayWallTile);
            }

            for (int y = 2; y <= 10; y++)
            {
                Tile stairEast = (y == 6) ? assets.WindowWallNeTile : assets.HouseWallTile;
                wallTilemap.SetTile(new Vector3Int(22, y, 0), stairEast);
            }

            for (int y = 3; y <= 5; y++)
            {
                wallTilemap.SetTile(new Vector3Int(17, y, 0), assets.RailingWallTile);
            }
        }

        private static void BuildFirstFloorAndBackyard(Tilemap floorTilemap, Tilemap wallTilemap, IsoAssets assets)
        {
            const int x0 = 60;

            FillFloorRect(floorTilemap, x0 + 1, x0 + 8, 2, 9, assets.WoodHallTile);
            FillFloorRect(floorTilemap, x0 + 1, x0 + 3, 3, 5, assets.ConcreteTile);
            FillFloorRect(floorTilemap, x0 + 4, x0 + 7, 4, 6, assets.RugRunnerTile);

            FillFloorRect(floorTilemap, x0 + 1, x0 + 8, 11, 18, assets.WoodTile);
            FillFloorRect(floorTilemap, x0 + 3, x0 + 6, 13, 16, assets.RugTile);

            FillFloorRect(floorTilemap, x0 + 10, x0 + 20, 2, 15, assets.WoodTile);
            FillFloorRect(floorTilemap, x0 + 12, x0 + 16, 6, 10, assets.RugTile);

            FillFloorRect(floorTilemap, x0 + 10, x0 + 17, 17, 22, assets.BathroomTile);

            FillFloorRect(floorTilemap, x0 + 22, x0 + 30, 2, 11, assets.WoodHallTile);
            FillFloorRect(floorTilemap, x0 + 25, x0 + 27, 6, 8, assets.RugTile);

            FillFloorRect(floorTilemap, x0 + 22, x0 + 30, 13, 21, assets.KitchenTile);

            for (int x = x0 + 32; x <= x0 + 43; x++)
            {
                for (int y = 2; y <= 18; y++)
                {
                    bool isPatio = x <= x0 + 36 && y >= 4 && y <= 12;
                    floorTilemap.SetTile(new Vector3Int(x, y, 0), isPatio ? assets.ConcreteTile : assets.GrassTile);
                }
            }

            floorTilemap.SetTile(new Vector3Int(x0 + 34, 6, 0), assets.PuddleTile);
            floorTilemap.SetTile(new Vector3Int(x0 + 35, 11, 0), assets.PuddleTile);
            floorTilemap.SetTile(new Vector3Int(x0 + 37, 10, 0), assets.SteppingStoneTile);
            floorTilemap.SetTile(new Vector3Int(x0 + 38, 11, 0), assets.SteppingStoneTile);
            floorTilemap.SetTile(new Vector3Int(x0 + 39, 12, 0), assets.SteppingStoneTile);
            floorTilemap.SetTile(new Vector3Int(x0 + 40, 13, 0), assets.SteppingStoneTile);
            floorTilemap.SetTile(new Vector3Int(x0 + 40, 14, 0), assets.SteppingStoneTile);
            floorTilemap.SetTile(new Vector3Int(x0 + 37, 6, 0), assets.SteppingStoneTile);
            floorTilemap.SetTile(new Vector3Int(x0 + 38, 6, 0), assets.SteppingStoneTile);

            for (int x = x0 + 4; x <= x0 + 6; x++)
            {
                floorTilemap.SetTile(new Vector3Int(x, 10, 0), assets.WoodTile);
            }

            for (int y = 4; y <= 6; y++)
            {
                floorTilemap.SetTile(new Vector3Int(x0 + 9, y, 0), assets.WoodTile);
            }

            for (int x = x0 + 13; x <= x0 + 15; x++)
            {
                floorTilemap.SetTile(new Vector3Int(x, 16, 0), assets.BathroomTile);
            }

            for (int y = 7; y <= 9; y++)
            {
                floorTilemap.SetTile(new Vector3Int(x0 + 21, y, 0), assets.WoodHallTile);
            }

            for (int x = x0 + 25; x <= x0 + 27; x++)
            {
                floorTilemap.SetTile(new Vector3Int(x, 12, 0), assets.KitchenTile);
            }

            for (int y = 5; y <= 7; y++)
            {
                floorTilemap.SetTile(new Vector3Int(x0 + 31, y, 0), assets.ConcreteTile);
            }

            for (int y = 1; y <= 18; y++)
            {
                if (y != 4)
                {
                    wallTilemap.SetTile(new Vector3Int(x0, y, 0), assets.CutawayWallTile);
                }
            }

            for (int x = x0; x <= x0 + 9; x++)
            {
                Tile parlorBack = (x == x0 + 3 || x == x0 + 6) ? assets.WindowWallTile : assets.HouseWallTile;
                wallTilemap.SetTile(new Vector3Int(x, 19, 0), parlorBack);
            }

            for (int x = x0 + 1; x <= x0 + 8; x++)
            {
                if (x >= x0 + 4 && x <= x0 + 6)
                {
                    continue;
                }

                wallTilemap.SetTile(new Vector3Int(x, 10, 0), assets.CutawayWallTile);
            }

            for (int x = x0 + 1; x <= x0 + 43; x++)
            {
                wallTilemap.SetTile(new Vector3Int(x, 1, 0), assets.CutawayWallTile);
            }

            for (int y = 2; y <= 3; y++)
            {
                wallTilemap.SetTile(new Vector3Int(x0 + 9, y, 0), assets.CutawayWallTile);
            }

            for (int y = 7; y <= 18; y++)
            {
                wallTilemap.SetTile(new Vector3Int(x0 + 9, y, 0), assets.HouseWallTile);
            }

            for (int y = 19; y <= 22; y++)
            {
                wallTilemap.SetTile(new Vector3Int(x0 + 9, y, 0), assets.CutawayWallTile);
            }

            for (int x = x0 + 9; x <= x0 + 18; x++)
            {
                Tile crBack = (x == x0 + 13) ? assets.WindowWallTile : assets.KitchenWallTile;
                wallTilemap.SetTile(new Vector3Int(x, 23, 0), crBack);
            }

            for (int y = 17; y <= 22; y++)
            {
                Tile crEast = (y == 20) ? assets.WindowWallNeTile : assets.KitchenWallTile;
                wallTilemap.SetTile(new Vector3Int(x0 + 18, y, 0), crEast);
            }

            for (int x = x0 + 10; x <= x0 + 21; x++)
            {
                if (x >= x0 + 13 && x <= x0 + 15)
                {
                    continue;
                }

                Tile salaBack = (x == x0 + 18) ? assets.WindowWallTile : assets.HouseWallTile;
                wallTilemap.SetTile(new Vector3Int(x, 16, 0), salaBack);
            }

            wallTilemap.SetTile(new Vector3Int(x0 + 17, 14, 0), assets.RailingWallTile);
            wallTilemap.SetTile(new Vector3Int(x0 + 17, 15, 0), assets.RailingWallTile);

            for (int y = 2; y <= 6; y++)
            {
                wallTilemap.SetTile(new Vector3Int(x0 + 21, y, 0), assets.CutawayWallTile);
            }

            for (int y = 10; y <= 15; y++)
            {
                wallTilemap.SetTile(new Vector3Int(x0 + 21, y, 0), assets.HouseWallTile);
            }

            for (int y = 16; y <= 21; y++)
            {
                wallTilemap.SetTile(new Vector3Int(x0 + 21, y, 0), assets.CutawayWallTile);
            }

            for (int x = x0 + 21; x <= x0 + 31; x++)
            {
                Tile kitchenBack = (x == x0 + 24 || x == x0 + 28) ? assets.WindowWallTile : assets.KitchenWallTile;
                wallTilemap.SetTile(new Vector3Int(x, 22, 0), kitchenBack);
            }

            for (int x = x0 + 22; x <= x0 + 30; x++)
            {
                if (x >= x0 + 25 && x <= x0 + 27)
                {
                    continue;
                }

                wallTilemap.SetTile(new Vector3Int(x, 12, 0), assets.CutawayWallTile);
            }

            for (int y = 2; y <= 4; y++)
            {
                wallTilemap.SetTile(new Vector3Int(x0 + 31, y, 0), assets.CutawayWallTile);
            }

            for (int y = 8; y <= 11; y++)
            {
                wallTilemap.SetTile(new Vector3Int(x0 + 31, y, 0), assets.HouseWallTile);
            }

            for (int y = 12; y <= 21; y++)
            {
                Tile kitchenEast = (y == 15 || y == 19) ? assets.WindowWallNeTile : assets.KitchenWallTile;
                wallTilemap.SetTile(new Vector3Int(x0 + 31, y, 0), kitchenEast);
            }

            for (int x = x0 + 32; x <= x0 + 44; x++)
            {
                wallTilemap.SetTile(new Vector3Int(x, 19, 0), assets.FenceWallTile);
            }

            for (int y = 1; y <= 18; y++)
            {
                wallTilemap.SetTile(new Vector3Int(x0 + 44, y, 0), assets.FenceWallTile);
            }
        }

        private static void FillFloorRect(Tilemap tilemap, int minX, int maxX, int minY, int maxY, Tile tile)
        {
            for (int x = minX; x <= maxX; x++)
            {
                for (int y = minY; y <= maxY; y++)
                {
                    tilemap.SetTile(new Vector3Int(x, y, 0), tile);
                }
            }
        }

        private static void CreateSecondFloorProps(Transform root, Grid grid, IsoAssets assets, Material litMaterial, GameSession session)
        {
            string[] morningPrepIds = { ObjectiveIds.FindClearanceForm, ObjectiveIds.FindSchoolId };
            string[] morningPrepTexts = { "Find my Clearance Form", "Find my San Isidro ID" };
            const string morningPrepRealization = "Luna: I should probably get ready for school. I should find my San Isidro ID and my Clearance Form.";

            CreateIsoProp("Bed", root, grid, new Vector3Int(2, 20, 0), assets.BedSprite, litMaterial, new Vector2(0.56f, 0.28f), "Luna's Bed", "Inspect Bed", "Ruffled sheets. After two weeks of nabati fever, your head finally feels clear.");
            CreateIsoProp("BedsideNightstand", root, grid, new Vector3Int(4, 21, 0), assets.NightstandSprite, litMaterial, new Vector2(0.42f, 0.22f), "Bedside Table", "Inspect Nightstand", "Warm amber lamp, empty paracetamol blister pack, and a glass of water.");
            GameObject wardrobe = CreateIsoProp("Wardrobe", root, grid, new Vector3Int(1, 17, 0), assets.WardrobeSprite, litMaterial, new Vector2(0.46f, 0.24f), "Wooden Wardrobe", "Inspect Wardrobe", "Ironed white school blouse and navy skirt, ready for the last day of clearance.");
            wardrobe.GetComponent<InspectableProp>().ConfigureObjectiveAcknowledgment(morningPrepIds, morningPrepTexts, morningPrepRealization);
            CreateIsoProp("LaundryBasket", root, grid, new Vector3Int(1, 14, 0), assets.LaundryBasketSprite, litMaterial, new Vector2(0.40f, 0.20f), "Laundry Hamper", "Inspect Hamper", "Fever-damp shirts from the last two weeks, folded neatly by Mama.");
            CreateIsoProp("BedroomFan", root, grid, new Vector3Int(3, 13, 0), assets.ElectricFanSprite, litMaterial, new Vector2(0.36f, 0.20f), "Electric Stand Fan", "Check Electric Fan", "Set to number one. Its quiet hum barely drowns out the rain on the roof.");
            GameObject studyDesk = CreateIsoProp("StudyDesk", root, grid, new Vector3Int(7, 21, 0), assets.DeskSprite, litMaterial, new Vector2(0.56f, 0.28f), "Study Desk", "Inspect Study Desk", "Grade 12 reviewers and a dry ballpen. You left your Clearance Form on the spare study worktable and your ID downstairs by the foyer.");
            studyDesk.GetComponent<InspectableProp>().ConfigureObjectiveAcknowledgment(morningPrepIds, morningPrepTexts, morningPrepRealization);
            CreateIsoProp("StudyChair", root, grid, new Vector3Int(7, 19, 0), assets.ChairSprite, litMaterial, new Vector2(0.34f, 0.18f), "Study Chair", "Inspect Chair", "A worn wooden chair pushed back from the desk.");
            CreateIsoProp("BedroomBookshelf", root, grid, new Vector3Int(9, 21, 0), assets.BookshelfSprite, litMaterial, new Vector2(0.48f, 0.24f), "Bookshelf", "Inspect Bookshelf", "Grade 12 modules, Sampaguita notebooks, and a scholarship renewal folder.");
            GameObject schoolBag = CreateIsoProp("SchoolBag_Baon", root, grid, new Vector3Int(8, 13, 0), assets.BagSprite, litMaterial, new Vector2(0.44f, 0.22f), "School Bag", "Check School Bag", "Mama tucked a white handkerchief with rock salt inside. 'Ingat sa daan, anak.'");
            schoolBag.GetComponent<InspectableProp>().ConfigureObjectiveAcknowledgment(morningPrepIds, morningPrepTexts, morningPrepRealization);

            CreateIsoProp("StudyRoomBookshelf", root, grid, new Vector3Int(2, 10, 0), assets.BookshelfSprite, litMaterial, new Vector2(0.48f, 0.24f), "Archive Bookshelf", "Inspect Bookshelf", "Old Grade 10 and 11 textbooks, binders, and folded yellow pad paper.");
            CreateIsoProp("StudyRoomCrates", root, grid, new Vector3Int(4, 10, 0), assets.GardenCrateSprite, litMaterial, new Vector2(0.48f, 0.24f), "Storage Boxes", "Inspect Boxes", "Labeled plastic bins holding typhoon supplies and old school uniforms.");
            GameObject clearanceProp = CreateProloguePickupProp(
                "StudyRoomTable_Clearance",
                root,
                grid,
                new Vector3Int(7, 10, 0),
                assets.DeskSprite,
                litMaterial,
                new Vector2(0.54f, 0.26f),
                session,
                PrologueItemKind.ClearanceForm,
                "Spare Worktable",
                "Pick Up Clearance Form",
                "Picked up your tattered Clearance Form, yellowed and damp around the edges.",
                "Inspect Worktable",
                "Mama's sewing kit and neatly stacked household receipts. You already took your Clearance Form.");
            clearanceProp.GetComponent<PrologueItemPickup>().ConfigureFollowUpDialogue(
                "Luna: The power is unstable...",
                "Luna: I should fill the backyard water bucket before the pipes lose pressure.");
            CreateIsoProp("StudyRoomChair", root, grid, new Vector3Int(7, 8, 0), assets.ChairSprite, litMaterial, new Vector2(0.34f, 0.18f), "Spare Chair", "Inspect Chair", "A wooden stool tucked beside the worktable.");
            CreateIsoProp("StudyRoomCabinet", root, grid, new Vector3Int(1, 6, 0), assets.HallCabinetSprite, litMaterial, new Vector2(0.44f, 0.22f), "Linen Cabinet", "Inspect Cabinet", "Extra blankets, towels, and plastic raincoats for rainy season mornings.");
            CreateIsoProp("StudyRoomLamp", root, grid, new Vector3Int(2, 3, 0), assets.FloorLampSprite, litMaterial, new Vector2(0.36f, 0.18f), "Corner Lamp", "Inspect Lamp", "A quiet reading lamp casting a soft warm pool across the spare room.");
            CreateIsoProp("StudyRoomPlant", root, grid, new Vector3Int(8, 3, 0), assets.PottedPlantSprite, litMaterial, new Vector2(0.40f, 0.20f), "Potted Fern", "Inspect Plant", "A shade-loving fern kept away from the drafty hallway.");

            CreateIsoProp("HallwayPlant", root, grid, new Vector3Int(12, 18, 0), assets.PottedPlantSprite, litMaterial, new Vector2(0.40f, 0.20f), "Hallway Plant", "Inspect Plant", "A hardy snake plant keeping watch along the upstairs gallery.");
            CreateIsoProp("MedalsWall", root, grid, new Vector3Int(13, 18, 0), assets.MedalsSprite, litMaterial, new Vector2(0.46f, 0.24f), "Certificates & Medals", "Inspect Wall Display", "Honor certificates and gold medals. Scholarship renewal needs today's clearance.");
            CreateIsoProp("HallCabinet", root, grid, new Vector3Int(18, 18, 0), assets.HallCabinetSprite, litMaterial, new Vector2(0.44f, 0.22f), "Hallway Cabinet", "Inspect Cabinet", "Extra candles, matches, and a battery flashlight for Signal No. 1 brownouts.");
            CreateIsoProp("HallwayPhotoTable", root, grid, new Vector3Int(20, 18, 0), assets.NightstandSprite, litMaterial, new Vector2(0.42f, 0.22f), "Gallery Table", "Inspect Table", "A framed photo of Luna in her Sampaguita uniform beside a small rosary.");
            CreateIsoProp("StairwellLamp", root, grid, new Vector3Int(21, 7, 0), assets.FloorLampSprite, litMaterial, new Vector2(0.36f, 0.18f), "Landing Lamp", "Inspect Lamp", "Lights the upper stairwell landing against the dim pre-dawn sky.");
            CreateIsoProp("StairwellPlant", root, grid, new Vector3Int(16, 2, 0), assets.PottedPlantSprite, litMaterial, new Vector2(0.40f, 0.20f), "Landing Planter", "Inspect Planter", "A ceramic pot tucked beside the wooden stair rail.");

            CreateIsoProp("DadsWardrobe", root, grid, new Vector3Int(12, 25, 0), assets.WardrobeSprite, litMaterial, new Vector2(0.46f, 0.24f), "Empty Wardrobe", "Inspect Wardrobe", "Mostly bare wooden hangers. Only one old barong wrapped in plastic still hangs in the corner.");
            CreateIsoProp("DadsNightstand", root, grid, new Vector3Int(16, 25, 0), assets.NightstandSprite, litMaterial, new Vector2(0.42f, 0.22f), "Papa's Nightstand", "Inspect Nightstand", "A stopped wristwatch, a small framed photo turned toward the window, and a quiet layer of dust.");
            CreateIsoProp("DadsEmptyBed", root, grid, new Vector3Int(18, 24, 0), assets.BedSprite, litMaterial, new Vector2(0.56f, 0.28f), "Papa's Bed", "Inspect Empty Bed", "Stripped and covered with a folded white sheet. Nobody has slept here since he passed.");
            CreateIsoProp("DadsKeepsakeBox", root, grid, new Vector3Int(12, 21, 0), assets.GardenCrateSprite, litMaterial, new Vector2(0.48f, 0.24f), "Sealed Keepsake Box", "Inspect Box", "Taped shut with Mama's neat handwriting on the lid: 'Papa's Things'. The rest of the room sits empty.");

            CreateIsoProp("MamasBed", root, grid, new Vector3Int(29, 20, 0), assets.BedSprite, litMaterial, new Vector2(0.56f, 0.28f), "Mama's Bed", "Inspect Mama's Bed", "Made tightly before 5:00 AM. Mama always leaves early for her morning shift.");
            CreateNotePickupProp("MamasNightstand", root, grid, new Vector3Int(27, 21, 0), assets.NightstandSprite, litMaterial, new Vector2(0.42f, 0.22f), session, InventoryNoteId.MamasNote, "Mama's Nightstand", "Pick Up Mama's Note", "A folded note beside her alarm clock: 'Sinangag sa mesa, anak. Uwi ka agad.' Tucked into Inventory.", "Inspect Nightstand", "Her alarm clock ticks quietly. You already tucked Mama's note into your inventory.");
            CreateIsoProp("MamasWardrobe", root, grid, new Vector3Int(24, 21, 0), assets.WardrobeSprite, litMaterial, new Vector2(0.46f, 0.24f), "Mama's Wardrobe", "Inspect Wardrobe", "Work blouses and a spare umbrella hanging neatly behind the door.");
            CreateIsoProp("MamasDesk", root, grid, new Vector3Int(30, 15, 0), assets.DeskSprite, litMaterial, new Vector2(0.54f, 0.26f), "Dresser & Vanity", "Inspect Vanity", "Comb, loose change for jeepney fare, and a small bottle of white flower oil.");
            CreateIsoProp("MamasChair", root, grid, new Vector3Int(28, 15, 0), assets.ChairSprite, litMaterial, new Vector2(0.34f, 0.18f), "Vanity Chair", "Inspect Chair", "Pushed neatly under Mama's dresser.");
            CreateIsoProp("MamasFan", root, grid, new Vector3Int(24, 12, 0), assets.ElectricFanSprite, litMaterial, new Vector2(0.36f, 0.20f), "Stand Fan", "Inspect Fan", "Switched off. The east window already lets in cold typhoon air.");
            CreateIsoProp("MamasPlant", root, grid, new Vector3Int(31, 12, 0), assets.PottedPlantSprite, litMaterial, new Vector2(0.40f, 0.20f), "Bedroom Plant", "Inspect Plant", "A small potted peace lily sitting in the corner.");

            Vector3 firstFloorLanding = grid.GetCellCenterWorld(new Vector3Int(79, 12, 0));
            CreateStairProp("StairsDown", root, grid, new Vector3Int(20, 4, 0), assets.StairsDownSprite, litMaterial, "Go Downstairs (1st Floor)", "Heading downstairs to the 1st floor.", firstFloorLanding);
        }

        private static void CreateFirstFloorAndBackyardProps(Transform root, Grid grid, IsoAssets assets, Material litMaterial, GameSession session)
        {
            const int x0 = 60;

            Vector3 secondFloorLanding = grid.GetCellCenterWorld(new Vector3Int(19, 6, 0));
            CreateStairProp("StairsUp", root, grid, new Vector3Int(x0 + 19, 14, 0), assets.StairsUpSprite, litMaterial, "Go Upstairs (2nd Floor)", "Heading upstairs to the 2nd floor.", secondFloorLanding);

            GameObject frontDoor = CreateIsoProp("FrontDoor", root, grid, new Vector3Int(x0, 4, 0), assets.DoorSingleSprite, litMaterial, new Vector2(0.85f, 0.45f), "Front Door", "Leave for San Isidro High", "Make sure you have your Clearance Form, San Isidro ID, and water saved in the backyard bucket before leaving.");
            frontDoor.GetComponent<InspectableProp>().ConfigureObjectiveAcknowledgment(new[] { ObjectiveIds.FindClearanceForm, ObjectiveIds.FindSchoolId }, new[] { "Find my Clearance Form", "Find my San Isidro ID" }, "Luna: I cannot leave yet. I should find my San Isidro ID and my Clearance Form first.");
            CreateIsoProp("ShoeRack", root, grid, new Vector3Int(x0 + 2, 2, 0), assets.ShoeRackSprite, litMaterial, new Vector2(0.48f, 0.24f), "Shoe Rack", "Inspect Shoe Rack", "Polished black school shoes beside Mama's worn rubber slippers.");
            CreateProloguePickupProp(
                "FoyerCabinet_SchoolId",
                root,
                grid,
                new Vector3Int(x0 + 5, 2, 0),
                assets.HallCabinetSprite,
                litMaterial,
                new Vector2(0.44f, 0.22f),
                session,
                PrologueItemKind.SchoolId,
                "Entry Console",
                "Pick Up San Isidro ID",
                "Picked up your San Isidro High School ID lanyard from the coin tray.",
                "Inspect Console",
                "Spare house keys, an umbrella stand, and the coin tray where your ID was.");
            CreateIsoProp("FoyerPlant", root, grid, new Vector3Int(x0 + 1, 8, 0), assets.PottedPlantSprite, litMaterial, new Vector2(0.40f, 0.20f), "Entry Fern", "Inspect Plant", "A leafy fern welcoming visitors by the foyer archway.");
            CreateIsoProp("FoyerLamp", root, grid, new Vector3Int(x0 + 2, 9, 0), assets.FloorLampSprite, litMaterial, new Vector2(0.36f, 0.18f), "Foyer Lamp", "Inspect Lamp", "A warm entry light Mama left on before locking up.");

            CreateIsoProp("ParlorSofa", root, grid, new Vector3Int(x0 + 2, 17, 0), assets.SofaSprite, litMaterial, new Vector2(0.62f, 0.30f), "Parlor Settee", "Inspect Settee", "A quiet sitting room where guests wait out afternoon rainstorms.");
            CreateIsoProp("ParlorBookshelf", root, grid, new Vector3Int(x0 + 5, 18, 0), assets.BookshelfSprite, litMaterial, new Vector2(0.48f, 0.24f), "Family Bookshelf", "Inspect Bookshelf", "Encyclopedias, photo albums, and Luna's elementary school ribbons.");
            CreateIsoProp("ParlorPhotoTable", root, grid, new Vector3Int(x0 + 7, 18, 0), assets.MedalsSprite, litMaterial, new Vector2(0.46f, 0.24f), "Display Console", "Inspect Portraits", "Old family portraits dusted spotless despite Mama's long shifts.");
            CreateIsoProp("ParlorCoffeeTable", root, grid, new Vector3Int(x0 + 4, 14, 0), assets.CoffeeTableSprite, litMaterial, new Vector2(0.48f, 0.24f), "Parlor Table", "Inspect Table", "A lace doily and a small dish of wrapped candies for visitors.");
            CreateIsoProp("ParlorFan", root, grid, new Vector3Int(x0 + 2, 12, 0), assets.ElectricFanSprite, litMaterial, new Vector2(0.36f, 0.20f), "Parlor Fan", "Inspect Fan", "Unplugged and angled toward the quiet settee.");

            CreateIsoProp("SalaFloorLamp", root, grid, new Vector3Int(x0 + 11, 12, 0), assets.FloorLampSprite, litMaterial, new Vector2(0.36f, 0.18f), "Standing Lamp", "Inspect Floor Lamp", "Casts a warm amber circle over the sala sofa. Flickers slightly in the wind.");
            CreateIsoProp("Sofa", root, grid, new Vector3Int(x0 + 13, 10, 0), assets.SofaSprite, litMaterial, new Vector2(0.62f, 0.30f), "Living Room Sofa", "Inspect Sofa", "Worn cushions facing a quiet room. Rain patters faintly against the window.");
            CreateIsoProp("CoffeeTable", root, grid, new Vector3Int(x0 + 14, 8, 0), assets.CoffeeTableSprite, litMaterial, new Vector2(0.48f, 0.24f), "Coffee Table", "Inspect Coffee Table", "A folded newspaper and an empty coffee mug Mama left before dawn.");
            CreateIsoProp("TvConsole", root, grid, new Vector3Int(x0 + 16, 5, 0), assets.TvConsoleSprite, litMaterial, new Vector2(0.56f, 0.28f), "Old CRT Television", "Inspect Television", "Dark curved screen reflecting the sala lamp. Unplugged for the storm.");
            CreateIsoProp("FamilyPhotoTable", root, grid, new Vector3Int(x0 + 12, 15, 0), assets.MedalsSprite, litMaterial, new Vector2(0.46f, 0.24f), "Side Table & Photos", "Inspect Family Photos", "Framed photos of Luna and Mama at graduation. Everything looks neat and careful.");
            CreateIsoProp("SalaFan", root, grid, new Vector3Int(x0 + 11, 4, 0), assets.ElectricFanSprite, litMaterial, new Vector2(0.36f, 0.20f), "Living Room Fan", "Inspect Stand Fan", "Switched off for the chilly rainy morning.");
            CreateIsoProp("SalaPlant", root, grid, new Vector3Int(x0 + 19, 3, 0), assets.PottedPlantSprite, litMaterial, new Vector2(0.40f, 0.20f), "Corner Plant", "Inspect Plant", "A tall potted palm standing by the dining archway.");

            CreateIsoProp("DownstairsCRSink", root, grid, new Vector3Int(x0 + 11, 22, 0), assets.BathroomSinkSprite, litMaterial, new Vector2(0.46f, 0.24f), "Powder Room Sink", "Inspect Sink", "Bar soap and a clean hand towel hanging beside the small mirror.");
            CreateIsoProp("DownstairsCRToilet", root, grid, new Vector3Int(x0 + 14, 22, 0), assets.ToiletSprite, litMaterial, new Vector2(0.42f, 0.22f), "Downstairs Toilet", "Inspect Toilet", "A tidy downstairs bathroom kept ready for guests.");
            CreateIsoProp("DownstairsCRBasin", root, grid, new Vector3Int(x0 + 16, 20, 0), assets.WashBasinSprite, litMaterial, new Vector2(0.46f, 0.22f), "Reserve Pail", "Inspect Basin", "Half-filled with reserve water in case the typhoon cuts the pipes.");
            CreateIsoProp("DownstairsCRCabinet", root, grid, new Vector3Int(x0 + 11, 18, 0), assets.HallCabinetSprite, litMaterial, new Vector2(0.44f, 0.22f), "Cleaning Cabinet", "Inspect Cabinet", "Bleach, rags, and spare rolls of tissue stacked on the lower shelf.");

            CreateNotePickupProp("DiningTable_Bill", root, grid, new Vector3Int(x0 + 26, 7, 0), assets.DiningTableSprite, litMaterial, new Vector2(0.60f, 0.30f), session, InventoryNoteId.ElectricBillNotice, "Dining Table", "Pick Up Electric Bill Notice", "Covered plate of sinangag and egg beside a red-stamped Electric Bill Disconnection Notice. Tucked the notice into Inventory.", "Inspect Dining Table", "A covered plate of sinangag and egg sits on the table. You already kept the disconnection notice.");
            CreateIsoProp("DiningChairWest", root, grid, new Vector3Int(x0 + 24, 7, 0), assets.ChairSprite, litMaterial, new Vector2(0.32f, 0.16f), "Dining Chair", "Inspect Chair", "Luna's usual seat at the dining table.");
            CreateIsoProp("DiningChairEast", root, grid, new Vector3Int(x0 + 28, 7, 0), assets.ChairSprite, litMaterial, new Vector2(0.32f, 0.16f), "Dining Chair", "Inspect Chair", "Mama's chair, tucked neatly under the table before she left.");
            CreateIsoProp("DiningChairSouth", root, grid, new Vector3Int(x0 + 26, 5, 0), assets.ChairSprite, litMaterial, new Vector2(0.32f, 0.16f), "Spare Dining Chair", "Inspect Chair", "An extra wooden dining chair facing the kitchen archway.");
            CreateIsoProp("DiningCabinet", root, grid, new Vector3Int(x0 + 23, 11, 0), assets.HallCabinetSprite, litMaterial, new Vector2(0.44f, 0.22f), "China Cabinet", "Inspect Cabinet", "Good ceramic plates saved for fiestas and graduation dinners.");
            CreateIsoProp("Radio", root, grid, new Vector3Int(x0 + 29, 10, 0), assets.RadioSprite, litMaterial, new Vector2(0.46f, 0.24f), "Tabletop Radio", "Listen to Radio", "Signal No. 1 bulletin: heavy rains and possible low-lying flooding across San Isidro.");
            CreateIsoProp("DiningPlant", root, grid, new Vector3Int(x0 + 23, 3, 0), assets.PottedPlantSprite, litMaterial, new Vector2(0.40f, 0.20f), "Dining Herb Pot", "Inspect Herbs", "A small pot of calamansi seedlings catching light near the archway.");

            CreateIsoProp("KitchenCounterWest", root, grid, new Vector3Int(x0 + 23, 21, 0), assets.KitchenCounterSprite, litMaterial, new Vector2(0.54f, 0.28f), "Kitchen Counter", "Inspect Counter", "Clean kettle and mugs stacked beside a small dish rack.");
            CreateIsoProp("KitchenStove", root, grid, new Vector3Int(x0 + 25, 21, 0), assets.KitchenStoveSprite, litMaterial, new Vector2(0.54f, 0.28f), "Gas Stove", "Inspect Stove", "A still-warm frying pan from Mama's early morning sinangag.");
            CreateIsoProp("KitchenSink", root, grid, new Vector3Int(x0 + 27, 21, 0), assets.KitchenSinkSprite, litMaterial, new Vector2(0.54f, 0.28f), "Kitchen Sink", "Inspect Kitchen Sink", "Low water pressure from the typhoon. Better fill the backyard timba just in case.");
            CreateIsoProp("Fridge", root, grid, new Vector3Int(x0 + 29, 21, 0), assets.FridgeSprite, litMaterial, new Vector2(0.50f, 0.26f), "Refrigerator", "Check Fridge", "Almost empty—just leftover rice, water bottles, and Mama's reminder magnet.");
            CreateIsoProp("KitchenCounterEast", root, grid, new Vector3Int(x0 + 30, 17, 0), assets.KitchenCounterSprite, litMaterial, new Vector2(0.54f, 0.28f), "Prep Counter", "Inspect Prep Counter", "Cutting board, garlic skins, and a thermos of hot water.");
            CreateIsoProp("PantryCrates", root, grid, new Vector3Int(x0 + 23, 16, 0), assets.GardenCrateSprite, litMaterial, new Vector2(0.48f, 0.24f), "Pantry Supplies", "Inspect Pantry", "Sack of rice, canned sardines, and instant noodles for typhoon season.");

            CreateIsoProp("GardenCrate", root, grid, new Vector3Int(x0 + 33, 17, 0), assets.GardenCrateSprite, litMaterial, new Vector2(0.48f, 0.24f), "Utility Crates", "Inspect Crates", "Empty detergent bottles and folded rags stacked under the eaves.");
            CreateIsoProp("BackyardPlantA", root, grid, new Vector3Int(x0 + 35, 18, 0), assets.PottedPlantSprite, litMaterial, new Vector2(0.42f, 0.22f), "Potted Sansevieria", "Inspect Plant", "Raindrops bead on the leaves along the backyard fence.");
            CreateIsoProp("PatioChair", root, grid, new Vector3Int(x0 + 34, 11, 0), assets.ChairSprite, litMaterial, new Vector2(0.36f, 0.18f), "Patio Chair", "Inspect Chair", "A plastic monobloc chair damp from the wind-blown drizzle.");
            CreateIsoProp("WashBasin", root, grid, new Vector3Int(x0 + 39, 16, 0), assets.WashBasinSprite, litMaterial, new Vector2(0.48f, 0.24f), "Wash Basin", "Inspect Wash Basin", "An overturned plastic batya waiting beside the outdoor faucet.");
            CreateWaterSavingProp(
                "BackyardFaucet_Timba",
                root,
                grid,
                new Vector3Int(x0 + 41, 15, 0),
                assets.FaucetTimbaSprite,
                litMaterial,
                new Vector2(0.50f, 0.26f),
                session,
                "Faucet & Bucket",
                "Check Faucet & Bucket",
                "Fill Water Bucket",
                "Inspect Full Bucket",
                "Mama's blue timba sits beside the faucet. The water pressure is steady for now.",
                "You fill the blue timba with water before another brownout hits. Cold rain drips from the eaves.",
                "The blue timba is already filled to the brim.");
            CreateIsoProp("BackyardPlantB", root, grid, new Vector3Int(x0 + 42, 18, 0), assets.PottedPlantSprite, litMaterial, new Vector2(0.42f, 0.22f), "Fence Planter", "Inspect Plant", "Wet clay pot darkened by steady morning drizzle.");
            CreateIsoProp("Clothesline", root, grid, new Vector3Int(x0 + 40, 6, 0), assets.ClotheslineSprite, litMaterial, new Vector2(0.56f, 0.26f), "Backyard Clothesline", "Inspect Clothesline", "Damp clothes sway under grey skies. Mama left early before dawn.");
            CreateIsoProp("BackyardPlantC", root, grid, new Vector3Int(x0 + 35, 3, 0), assets.PottedPlantSprite, litMaterial, new Vector2(0.42f, 0.22f), "Yard Shrub", "Inspect Shrub", "Damp leaves trembling in the typhoon breeze.");
            CreateIsoProp("BackyardPlantD", root, grid, new Vector3Int(x0 + 42, 3, 0), assets.PottedPlantSprite, litMaterial, new Vector2(0.42f, 0.22f), "Corner Gumamela", "Inspect Bush", "Closed hibiscus buds heavy with pre-dawn rain.");
        }

        private static void CreateLighting2D(Grid grid, GameSession session)
        {
            var lightsRoot = new GameObject("Lighting2D");
            var electricLights = new System.Collections.Generic.List<Light2D>();
            var ambientLights = new System.Collections.Generic.List<Light2D>();

            var globalObject = new GameObject("Global Light 2D");
            globalObject.transform.SetParent(lightsRoot.transform);
            var globalLight = globalObject.AddComponent<Light2D>();
            globalLight.lightType = Light2D.LightType.Global;
            globalLight.intensity = 0.46f;
            globalLight.color = new Color(0.50f, 0.56f, 0.72f, 1f);
            ambientLights.Add(globalLight);

            electricLights.Add(CreatePointLight("BedroomBedsideLampLight", lightsRoot.transform, grid.GetCellCenterWorld(new Vector3Int(4, 20, 0)), new Color(1.0f, 0.78f, 0.52f, 1f), 1.05f, 0.5f, 4.4f));
            electricLights.Add(CreatePointLight("BedroomDeskLampLight", lightsRoot.transform, grid.GetCellCenterWorld(new Vector3Int(7, 20, 0)), new Color(1.0f, 0.84f, 0.58f, 1f), 0.90f, 0.4f, 3.8f));
            ambientLights.Add(CreatePointLight("BedroomWindowSpillLight", lightsRoot.transform, grid.GetCellCenterWorld(new Vector3Int(3, 21, 0)), new Color(0.54f, 0.68f, 0.88f, 1f), 0.45f, 0.3f, 2.8f));
            electricLights.Add(CreatePointLight("StudyRoomLampLight", lightsRoot.transform, grid.GetCellCenterWorld(new Vector3Int(4, 6, 0)), new Color(0.98f, 0.80f, 0.56f, 1f), 0.85f, 0.45f, 4.4f));
            electricLights.Add(CreatePointLight("HallwayGalleryLight", lightsRoot.transform, grid.GetCellCenterWorld(new Vector3Int(15, 15, 0)), new Color(0.92f, 0.80f, 0.64f, 1f), 0.78f, 0.55f, 5.4f));
            ambientLights.Add(CreatePointLight("DadsRoomWindowLight", lightsRoot.transform, grid.GetCellCenterWorld(new Vector3Int(15, 23, 0)), new Color(0.56f, 0.64f, 0.80f, 1f), 0.58f, 0.45f, 4.4f));
            electricLights.Add(CreatePointLight("MamasBedroomLight", lightsRoot.transform, grid.GetCellCenterWorld(new Vector3Int(27, 17, 0)), new Color(1.0f, 0.80f, 0.56f, 1f), 0.92f, 0.55f, 5.2f));
            electricLights.Add(CreatePointLight("StairwellLandingLight", lightsRoot.transform, grid.GetCellCenterWorld(new Vector3Int(19, 6, 0)), new Color(0.90f, 0.80f, 0.66f, 1f), 0.72f, 0.45f, 4.2f));

            electricLights.Add(CreatePointLight("FoyerLampLight", lightsRoot.transform, grid.GetCellCenterWorld(new Vector3Int(64, 6, 0)), new Color(0.96f, 0.80f, 0.58f, 1f), 0.88f, 0.45f, 4.5f));
            electricLights.Add(CreatePointLight("ParlorLampLight", lightsRoot.transform, grid.GetCellCenterWorld(new Vector3Int(64, 15, 0)), new Color(0.98f, 0.82f, 0.58f, 1f), 0.85f, 0.45f, 4.5f));
            electricLights.Add(CreatePointLight("SalaFloorLampLight", lightsRoot.transform, grid.GetCellCenterWorld(new Vector3Int(74, 9, 0)), new Color(1.0f, 0.79f, 0.54f, 1f), 1.05f, 0.65f, 6.0f));
            electricLights.Add(CreatePointLight("DownstairsCRLight", lightsRoot.transform, grid.GetCellCenterWorld(new Vector3Int(74, 20, 0)), new Color(0.76f, 0.88f, 0.96f, 1f), 0.82f, 0.45f, 4.2f));
            electricLights.Add(CreatePointLight("DiningOverheadLight", lightsRoot.transform, grid.GetCellCenterWorld(new Vector3Int(86, 7, 0)), new Color(1.0f, 0.84f, 0.62f, 1f), 1.05f, 0.6f, 5.4f));
            electricLights.Add(CreatePointLight("KitchenOverheadLight", lightsRoot.transform, grid.GetCellCenterWorld(new Vector3Int(86, 17, 0)), new Color(0.94f, 0.92f, 0.84f, 1f), 0.92f, 0.55f, 5.2f));
            ambientLights.Add(CreatePointLight("KitchenSinkWindowLight", lightsRoot.transform, grid.GetCellCenterWorld(new Vector3Int(88, 20, 0)), new Color(0.56f, 0.70f, 0.88f, 1f), 0.52f, 0.35f, 3.4f));
            electricLights.Add(CreatePointLight("BackyardEaveLight", lightsRoot.transform, grid.GetCellCenterWorld(new Vector3Int(93, 7, 0)), new Color(0.95f, 0.78f, 0.55f, 1f), 0.62f, 0.35f, 3.6f));
            ambientLights.Add(CreatePointLight("BackyardDawnLight", lightsRoot.transform, grid.GetCellCenterWorld(new Vector3Int(99, 11, 0)), new Color(0.54f, 0.66f, 0.84f, 1f), 0.72f, 1.2f, 9.5f));

            var brownoutController = lightsRoot.AddComponent<HouseBrownoutController>();
            brownoutController.Configure(session, electricLights.ToArray(), ambientLights.ToArray());
        }

        private static Light2D CreatePointLight(string objectName, Transform parent, Vector3 position, Color color, float intensity, float innerRadius, float outerRadius)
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
            return light;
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

        private static void FinalizeTilemaps(Scene scene, Tilemap floorTilemap, Tilemap wallTilemap, TilemapCollider2D wallCollider, CompositeCollider2D wallComposite)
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

        private static GameObject CreateIsoPropBase(
            string objectName,
            Transform parent,
            Grid grid,
            Vector3Int cell,
            Sprite sprite,
            Material litMaterial,
            Vector2 colliderSize)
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
            return prop;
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
            GameObject prop = CreateIsoPropBase(objectName, parent, grid, cell, sprite, litMaterial, colliderSize);
            var inspectable = prop.AddComponent<InspectableProp>();
            inspectable.Configure(displayName, prompt, description);
            return prop;
        }

        private static GameObject CreateProloguePickupProp(
            string objectName,
            Transform parent,
            Grid grid,
            Vector3Int cell,
            Sprite sprite,
            Material litMaterial,
            Vector2 colliderSize,
            GameSession session,
            PrologueItemKind itemKind,
            string displayName,
            string pickupPrompt,
            string pickupMessage,
            string afterPickupPrompt,
            string afterPickupMessage)
        {
            GameObject prop = CreateIsoPropBase(objectName, parent, grid, cell, sprite, litMaterial, colliderSize);
            var pickup = prop.AddComponent<PrologueItemPickup>();
            pickup.Configure(session, itemKind, displayName, pickupPrompt, pickupMessage, afterPickupPrompt, afterPickupMessage);
            return prop;
        }

        private static GameObject CreateWaterSavingProp(
            string objectName,
            Transform parent,
            Grid grid,
            Vector3Int cell,
            Sprite sprite,
            Material litMaterial,
            Vector2 colliderSize,
            GameSession session,
            string displayName,
            string lockedPrompt,
            string readyPrompt,
            string completedPrompt,
            string blockedMessage,
            string savedMessage,
            string alreadySavedMessage)
        {
            GameObject prop = CreateIsoPropBase(objectName, parent, grid, cell, sprite, litMaterial, colliderSize);
            var waterInteractable = prop.AddComponent<WaterSavingInteractable>();
            waterInteractable.Configure(session, displayName, lockedPrompt, readyPrompt, completedPrompt, blockedMessage, savedMessage, alreadySavedMessage);
            return prop;
        }

        private static GameObject CreateNotePickupProp(
            string objectName,
            Transform parent,
            Grid grid,
            Vector3Int cell,
            Sprite sprite,
            Material litMaterial,
            Vector2 colliderSize,
            GameSession session,
            InventoryNoteId noteId,
            string displayName,
            string pickupPrompt,
            string pickupMessage,
            string afterPickupPrompt,
            string afterPickupMessage)
        {
            GameObject prop = CreateIsoPropBase(objectName, parent, grid, cell, sprite, litMaterial, colliderSize);
            var pickup = prop.AddComponent<NotePickupInteractable>();
            pickup.Configure(session, noteId, displayName, pickupPrompt, pickupMessage, afterPickupPrompt, afterPickupMessage);
            return prop;
        }

        private static void ValidateProloguePlacement(Transform propsRoot)
        {
            PrologueItemPickup[] pickups = propsRoot.GetComponentsInChildren<PrologueItemPickup>(true);
            PrologueItemPickup clearancePickup = null;
            PrologueItemPickup schoolIdPickup = null;

            for (int i = 0; i < pickups.Length; i++)
            {
                if (pickups[i].ItemKind == PrologueItemKind.ClearanceForm)
                {
                    if (clearancePickup != null)
                    {
                        throw new System.InvalidOperationException("Duplicate ClearanceForm pickup placed in House scene.");
                    }

                    clearancePickup = pickups[i];
                }
                else if (pickups[i].ItemKind == PrologueItemKind.SchoolId)
                {
                    if (schoolIdPickup != null)
                    {
                        throw new System.InvalidOperationException("Duplicate SchoolId pickup placed in House scene.");
                    }

                    schoolIdPickup = pickups[i];
                }
            }

            if (clearancePickup == null || schoolIdPickup == null)
            {
                throw new System.InvalidOperationException("House scene must place both ClearanceForm and SchoolId pickups.");
            }

            if (clearancePickup.gameObject == schoolIdPickup.gameObject)
            {
                throw new System.InvalidOperationException("ClearanceForm and SchoolId must never be on the same prop.");
            }

            float separation = Vector3.Distance(clearancePickup.transform.position, schoolIdPickup.transform.position);
            if (separation < 2f)
            {
                throw new System.InvalidOperationException($"ClearanceForm and SchoolId must be placed in separate locations (distance={separation:0.00}).");
            }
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
            TMP_Text statusText = CreateTmpText(hudCanvas.transform, "StatusText", string.Empty, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(12f, -10f), new Vector2(616f, 64f), 12f, TextAlignmentOptions.TopLeft);
            statusText.color = Color.white;

            TMP_Text feedbackText = CreateTmpText(hudCanvas.transform, "FeedbackText", string.Empty, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 38f), new Vector2(560f, 44f), 11f, TextAlignmentOptions.Bottom);
            feedbackText.color = new Color(0.95f, 0.89f, 0.65f, 1f);

            TMP_Text promptText = CreateTmpText(hudCanvas.transform, "PromptText", string.Empty, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 12f), new Vector2(560f, 22f), 12f, TextAlignmentOptions.Bottom);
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

        private static TMP_Text CreateTmpText(Transform parent, string objectName, string initialText, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPosition, Vector2 sizeDelta, float fontSize, TextAlignmentOptions alignment)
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

        private enum FloorPattern
        {
            WoodPlanks,
            CheckerTile,
            SubtleStone,
            GrassTufts
        }

        private static Sprite SaveFloorTileSprite(string name, Color32 mainColor, Color32 altColor, Color32 edgeColor, FloorPattern pattern)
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
                    if (edgeDist > 0.93f)
                    {
                        SetPixel(pixels, 64, 32, x, y, edgeColor);
                        continue;
                    }

                    Color32 color = mainColor;
                    switch (pattern)
                    {
                        case FloorPattern.WoodPlanks:
                            if ((x + y * 2) % 10 == 0 || ((x - y * 2 + 64) % 24 == 0 && ((x + y * 2) / 10) % 2 == 0))
                            {
                                color = altColor;
                            }
                            break;
                        case FloorPattern.CheckerTile:
                            bool isAlt = (((x + y * 2) / 16) + ((x - y * 2 + 64) / 16)) % 2 == 0;
                            color = isAlt ? mainColor : altColor;
                            if ((x + y * 2) % 16 == 0 || (x - y * 2 + 64) % 16 == 0)
                            {
                                color = edgeColor;
                            }
                            break;
                        case FloorPattern.SubtleStone:
                            if ((x * 3 + y * 7) % 19 == 0)
                            {
                                color = altColor;
                            }
                            break;
                        case FloorPattern.GrassTufts:
                            if ((x * 5 + y * 11) % 13 == 0 || (x * 7 + y * 3) % 17 == 0)
                            {
                                color = altColor;
                            }
                            break;
                    }

                    SetPixel(pixels, 64, 32, x, y, color);
                }
            }

            return SaveSpritePng(name, pixels, 64, 32, new Vector2(0.5f, 0.5f));
        }

        private static Sprite SaveSteppingStoneTileSprite(string name)
        {
            Color32[] pixels = CreateBlank(64, 32);
            var grassA = new Color32(54, 78, 66, 255);
            var grassB = new Color32(44, 66, 56, 255);
            var grassEdge = new Color32(34, 52, 46, 255);
            var stoneMain = new Color32(118, 122, 130, 255);
            var stoneEdge = new Color32(70, 74, 82, 255);

            for (int y = 0; y < 32; y++)
            {
                for (int x = 0; x < 64; x++)
                {
                    if (!IsInDiamond(x, y, 31.5f, 15.5f, 31.5f, 15.5f))
                    {
                        continue;
                    }

                    float edgeDist = DiamondEdgeDistance(x, y, 31.5f, 15.5f, 31.5f, 15.5f);
                    Color32 color = edgeDist > 0.93f ? grassEdge : (((x * 5 + y * 11) % 13 == 0) ? grassB : grassA);

                    float stoneDist = DiamondEdgeDistance(x, y, 31.5f, 15.5f, 18f, 9f);
                    if (stoneDist <= 1f)
                    {
                        color = stoneDist > 0.82f ? stoneEdge : stoneMain;
                    }

                    SetPixel(pixels, 64, 32, x, y, color);
                }
            }

            return SaveSpritePng(name, pixels, 64, 32, new Vector2(0.5f, 0.5f));
        }

        private static Sprite SavePuddleTileSprite(string name)
        {
            Color32[] pixels = CreateBlank(64, 32);
            var concA = new Color32(98, 102, 110, 255);
            var concB = new Color32(84, 88, 96, 255);
            var concEdge = new Color32(58, 62, 70, 255);
            var waterDark = new Color32(62, 82, 108, 255);
            var waterLight = new Color32(92, 118, 148, 255);

            for (int y = 0; y < 32; y++)
            {
                for (int x = 0; x < 64; x++)
                {
                    if (!IsInDiamond(x, y, 31.5f, 15.5f, 31.5f, 15.5f))
                    {
                        continue;
                    }

                    float edgeDist = DiamondEdgeDistance(x, y, 31.5f, 15.5f, 31.5f, 15.5f);
                    Color32 color = edgeDist > 0.93f ? concEdge : (((x * 3 + y * 7) % 19 == 0) ? concB : concA);

                    float nx = (x - 31.5f) / 16f;
                    float ny = (y - 15.5f) / 7f;
                    float r2 = nx * nx + ny * ny;
                    if (r2 <= 1f)
                    {
                        color = (r2 < 0.45f && x > 28 && y > 14) ? waterLight : waterDark;
                    }

                    SetPixel(pixels, 64, 32, x, y, color);
                }
            }

            return SaveSpritePng(name, pixels, 64, 32, new Vector2(0.5f, 0.5f));
        }

        private static Sprite SaveRugTileSprite(string name, Color32 mainColor, Color32 borderColor, Color32 edgeColor)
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
                    Color32 color = mainColor;
                    if (edgeDist > 0.92f)
                    {
                        color = edgeColor;
                    }
                    else if (edgeDist > 0.78f && edgeDist < 0.88f)
                    {
                        color = borderColor;
                    }
                    else if ((x + y) % 6 == 0)
                    {
                        color = edgeColor;
                    }

                    SetPixel(pixels, 64, 32, x, y, color);
                }
            }

            return SaveSpritePng(name, pixels, 64, 32, new Vector2(0.5f, 0.5f));
        }

        private static Sprite SaveWallBlockSprite(string name, int heightPx, Color32 topColor, Color32 leftColor, Color32 rightColor, Color32 bandColor, Color32 outlineColor)
        {
            Color32[] pixels = CreateBlank(64, 64);
            DrawIsoPrism(pixels, 64, 64, 31.5f, 15.5f, 31.5f, 15.5f, heightPx, topColor, leftColor, rightColor, outlineColor, bandColor, Mathf.Min(8, heightPx / 3));
            return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
        }

        private static Sprite SaveTallWallBlockSprite(string name, int heightPx, Color32 topColor, Color32 leftColor, Color32 rightColor, Color32 bandColor, Color32 baseboardColor, Color32 outlineColor)
        {
            const int h = 80;
            Color32[] pixels = CreateBlank(64, h);
            DrawIsoPrismWithBaseboard(pixels, 64, h, 31.5f, 15.5f, 31.5f, 15.5f, heightPx, topColor, leftColor, rightColor, outlineColor, bandColor, 13, baseboardColor, 4);
            return SaveSpritePng(name, pixels, 64, h, new Vector2(0.5f, 16f / h));
        }

        private static Sprite SaveWindowWallSprite(string name, bool eastFace)
        {
            const int h = 80;
            Color32[] pixels = CreateBlank(64, h);
            DrawIsoPrismWithBaseboard(
                pixels,
                64,
                h,
                31.5f,
                15.5f,
                31.5f,
                15.5f,
                44,
                new Color32(132, 128, 122, 255),
                new Color32(174, 168, 156, 255),
                new Color32(146, 140, 130, 255),
                IndigoOutline,
                new Color32(84, 98, 98, 255),
                13,
                new Color32(62, 48, 44, 255),
                4);

            var frame = new Color32(72, 56, 48, 255);
            var glass = new Color32(90, 118, 150, 255);
            var louver = new Color32(126, 156, 188, 255);

            int xStart = eastFace ? 38 : 9;
            int xEnd = eastFace ? 54 : 25;
            for (int x = xStart; x <= xEnd; x++)
            {
                float t = Mathf.Abs(x - 31.5f) / 31.5f;
                int baseY = Mathf.RoundToInt(15.5f - 15.5f * (1f - t));
                int winBottom = baseY + 18;
                int winTop = baseY + 38;
                for (int y = winBottom; y <= winTop; y++)
                {
                    bool border = x == xStart || x == xEnd || y == winBottom || y == winTop;
                    if (border)
                    {
                        SetPixel(pixels, 64, h, x, y, frame);
                    }
                    else if ((y - winBottom) % 4 == 0)
                    {
                        SetPixel(pixels, 64, h, x, y, louver);
                    }
                    else
                    {
                        SetPixel(pixels, 64, h, x, y, glass);
                    }
                }
            }

            return SaveSpritePng(name, pixels, 64, h, new Vector2(0.5f, 16f / h));
        }

        private static Sprite SaveRailingWallSprite(string name)
        {
            Color32[] pixels = CreateBlank(64, 64);
            var railTop = new Color32(138, 102, 74, 255);
            var railLeft = new Color32(110, 78, 56, 255);
            var railRight = new Color32(86, 60, 44, 255);
            var postColor = new Color32(72, 50, 38, 255);

            DrawIsoPrism(pixels, 64, 64, 31.5f, 15.5f, 30f, 14.5f, 4, railTop, railLeft, railRight, IndigoOutline, postColor, 0);
            DrawIsoPrism(pixels, 64, 64, 31.5f, 31.5f, 30f, 14.5f, 4, railTop, railLeft, railRight, IndigoOutline, postColor, 0);
            DrawRect(pixels, 64, 64, 10, 12, 3, 18, postColor);
            DrawRect(pixels, 64, 64, 30, 4, 4, 20, postColor);
            DrawRect(pixels, 64, 64, 51, 12, 3, 18, postColor);
            return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
        }

        private static Sprite SaveFenceWallSprite(string name)
        {
            const int h = 80;
            Color32[] pixels = CreateBlank(64, h);
            DrawIsoPrismWithBaseboard(
                pixels,
                64,
                h,
                31.5f,
                15.5f,
                31.5f,
                15.5f,
                30,
                new Color32(114, 118, 126, 255),
                new Color32(98, 102, 110, 255),
                new Color32(78, 82, 90, 255),
                IndigoOutline,
                new Color32(62, 70, 74, 255),
                7,
                new Color32(48, 58, 56, 255),
                3);
            return SaveSpritePng(name, pixels, 64, h, new Vector2(0.5f, 16f / h));
        }

        private static Sprite SaveLockedDoorSprite(string name)
        {
            const int h = 80;
            Color32[] pixels = CreateBlank(64, h);
            DrawIsoPrism(
                pixels,
                64,
                h,
                31.5f,
                15.5f,
                22f,
                11f,
                40,
                new Color32(138, 104, 82, 255),
                new Color32(114, 84, 64, 255),
                new Color32(92, 66, 50, 255),
                IndigoOutline,
                new Color32(72, 50, 40, 255),
                4);
            DrawRect(pixels, 64, h, 18, 28, 3, 4, new Color32(204, 174, 96, 255));
            DrawRect(pixels, 64, h, 21, 34, 6, 7, new Color32(224, 216, 198, 255));
            return SaveSpritePng(name, pixels, 64, h, new Vector2(0.5f, 16f / h));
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
            DrawIsoPrism(pixels, 64, 64, 31.5f, 15.5f, 26f, 13f, 12, new Color32(94, 110, 138, 255), new Color32(76, 90, 114, 255), new Color32(62, 74, 96, 255), IndigoOutline, new Color32(92, 64, 52, 255), 4);
            DrawIsoPrism(pixels, 64, 64, 38f, 22f, 10f, 5f, 5, new Color32(214, 210, 204, 255), new Color32(182, 178, 174, 255), new Color32(160, 156, 154, 255), IndigoOutline, new Color32(182, 178, 174, 255), 0);
            return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
        }

        private static Sprite SaveNightstandSprite(string name)
        {
            Color32[] pixels = CreateBlank(64, 64);
            DrawIsoPrism(pixels, 64, 64, 31.5f, 15.5f, 16f, 8f, 16, new Color32(126, 92, 68, 255), new Color32(102, 74, 54, 255), new Color32(82, 58, 44, 255), IndigoOutline, new Color32(66, 46, 36, 255), 2);
            DrawRect(pixels, 64, 64, 30, 34, 3, 7, new Color32(78, 60, 48, 255));
            DrawRect(pixels, 64, 64, 25, 40, 13, 9, new Color32(236, 198, 118, 255));
            AddOutline(pixels, 64, 64, IndigoOutline, new Color32(0, 0, 0, 0));
            return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
        }

        private static Sprite SaveDeskSprite(string name)
        {
            Color32[] pixels = CreateBlank(64, 64);
            DrawIsoPrism(pixels, 64, 64, 31.5f, 15.5f, 24f, 12f, 18, new Color32(138, 102, 76, 255), new Color32(114, 82, 60, 255), new Color32(92, 66, 48, 255), IndigoOutline, new Color32(92, 66, 48, 255), 0);
            DrawIsoPrism(pixels, 64, 64, 29f, 34f, 8f, 4f, 2, new Color32(214, 198, 154, 255), new Color32(184, 168, 128, 255), new Color32(164, 148, 114, 255), IndigoOutline, new Color32(184, 168, 128, 255), 0);
            DrawRect(pixels, 64, 64, 41, 36, 2, 7, IndigoOutline);
            DrawRect(pixels, 64, 64, 38, 43, 8, 5, new Color32(236, 198, 116, 255));
            return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
        }

        private static Sprite SaveChairSprite(string name)
        {
            Color32[] pixels = CreateBlank(64, 64);
            DrawIsoPrism(pixels, 64, 64, 31.5f, 15.5f, 13f, 6.5f, 10, new Color32(134, 98, 72, 255), new Color32(108, 78, 56, 255), new Color32(86, 62, 46, 255), IndigoOutline, new Color32(86, 62, 46, 255), 0);
            DrawRect(pixels, 64, 64, 24, 26, 3, 14, new Color32(96, 68, 50, 255));
            DrawRect(pixels, 64, 64, 36, 26, 3, 14, new Color32(96, 68, 50, 255));
            DrawRect(pixels, 64, 64, 24, 35, 15, 5, new Color32(124, 90, 66, 255));
            AddOutline(pixels, 64, 64, IndigoOutline, new Color32(0, 0, 0, 0));
            return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
        }

        private static Sprite SaveBookshelfSprite(string name)
        {
            Color32[] pixels = CreateBlank(64, 64);
            DrawIsoPrism(pixels, 64, 64, 31.5f, 15.5f, 20f, 10f, 34, new Color32(118, 86, 64, 255), new Color32(96, 68, 50, 255), new Color32(76, 54, 40, 255), IndigoOutline, new Color32(62, 44, 34, 255), 3);
            DrawRect(pixels, 64, 64, 16, 24, 4, 8, new Color32(154, 72, 74, 255));
            DrawRect(pixels, 64, 64, 20, 23, 3, 8, new Color32(76, 108, 138, 255));
            DrawRect(pixels, 64, 64, 23, 22, 4, 8, new Color32(174, 146, 86, 255));
            DrawRect(pixels, 64, 64, 16, 36, 4, 8, new Color32(84, 118, 96, 255));
            DrawRect(pixels, 64, 64, 20, 35, 5, 8, new Color32(142, 92, 118, 255));
            return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
        }

        private static Sprite SaveWardrobeSprite(string name)
        {
            Color32[] pixels = CreateBlank(64, 64);
            DrawIsoPrism(pixels, 64, 64, 31.5f, 15.5f, 18f, 9f, 36, new Color32(116, 86, 66, 255), new Color32(96, 70, 52, 255), new Color32(78, 56, 42, 255), IndigoOutline, new Color32(62, 44, 36, 255), 3);
            DrawRect(pixels, 64, 64, 21, 20, 1, 24, IndigoOutline);
            DrawRect(pixels, 64, 64, 24, 31, 2, 4, new Color32(186, 164, 112, 255));
            return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
        }

        private static Sprite SaveLaundryBasketSprite(string name)
        {
            Color32[] pixels = CreateBlank(64, 64);
            DrawIsoPrism(pixels, 64, 64, 31.5f, 15f, 13f, 6.5f, 14, new Color32(176, 152, 116, 255), new Color32(148, 124, 92, 255), new Color32(124, 102, 74, 255), IndigoOutline, new Color32(102, 82, 60, 255), 3);
            DrawEllipse(pixels, 64, 64, 31, 30, 8, 4, new Color32(204, 206, 212, 255));
            return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
        }

        private static Sprite SaveElectricFanSprite(string name)
        {
            Color32[] pixels = CreateBlank(64, 64);
            DrawEllipse(pixels, 64, 64, 31, 15, 9, 4, new Color32(78, 86, 98, 255));
            DrawRect(pixels, 64, 64, 30, 16, 3, 22, new Color32(138, 146, 158, 255));
            DrawEllipse(pixels, 64, 64, 31, 41, 10, 10, new Color32(168, 178, 188, 255));
            DrawEllipse(pixels, 64, 64, 31, 41, 7, 7, new Color32(82, 126, 152, 255));
            DrawEllipse(pixels, 64, 64, 31, 41, 2, 2, new Color32(214, 218, 224, 255));
            AddOutline(pixels, 64, 64, IndigoOutline, new Color32(0, 0, 0, 0));
            return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
        }

        private static Sprite SaveBagSprite(string name)
        {
            Color32[] pixels = CreateBlank(64, 64);
            DrawIsoPrism(pixels, 64, 64, 31.5f, 14f, 14f, 7f, 17, new Color32(56, 76, 114, 255), new Color32(44, 60, 94, 255), new Color32(34, 48, 76, 255), IndigoOutline, new Color32(210, 210, 218, 255), 4);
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

        private static Sprite SaveHallCabinetSprite(string name)
        {
            Color32[] pixels = CreateBlank(64, 64);
            DrawIsoPrism(pixels, 64, 64, 31.5f, 15.5f, 18f, 9f, 24, new Color32(124, 92, 70, 255), new Color32(100, 72, 54, 255), new Color32(80, 56, 42, 255), IndigoOutline, new Color32(64, 46, 36, 255), 3);
            DrawRect(pixels, 64, 64, 28, 41, 3, 7, new Color32(226, 220, 206, 255));
            DrawRect(pixels, 64, 64, 29, 48, 2, 2, new Color32(244, 198, 92, 255));
            return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
        }

        private static Sprite SaveShoeRackSprite(string name)
        {
            Color32[] pixels = CreateBlank(64, 64);
            DrawIsoPrism(pixels, 64, 64, 31.5f, 15.5f, 20f, 10f, 11, new Color32(122, 90, 66, 255), new Color32(98, 70, 52, 255), new Color32(78, 56, 42, 255), IndigoOutline, new Color32(58, 42, 34, 255), 2);
            DrawRect(pixels, 64, 64, 22, 28, 6, 4, new Color32(36, 34, 42, 255));
            DrawRect(pixels, 64, 64, 34, 28, 6, 4, new Color32(68, 98, 124, 255));
            return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
        }

        private static Sprite SaveSofaSprite(string name)
        {
            Color32[] pixels = CreateBlank(64, 64);
            DrawIsoPrism(pixels, 64, 64, 31.5f, 15.5f, 26f, 13f, 12, new Color32(102, 84, 98, 255), new Color32(84, 68, 82, 255), new Color32(68, 54, 68, 255), IndigoOutline, new Color32(74, 54, 46, 255), 3);
            DrawIsoPrism(pixels, 64, 64, 37f, 22f, 18f, 8f, 10, new Color32(114, 96, 110, 255), new Color32(92, 76, 90, 255), new Color32(74, 60, 74, 255), IndigoOutline, new Color32(74, 60, 74, 255), 0);
            return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
        }

        private static Sprite SaveCoffeeTableSprite(string name)
        {
            Color32[] pixels = CreateBlank(64, 64);
            DrawIsoPrism(pixels, 64, 64, 31.5f, 15.5f, 20f, 10f, 9, new Color32(132, 96, 72, 255), new Color32(106, 76, 56, 255), new Color32(84, 60, 44, 255), IndigoOutline, new Color32(64, 46, 36, 255), 2);
            DrawRect(pixels, 64, 64, 24, 26, 8, 5, new Color32(204, 200, 190, 255));
            DrawRect(pixels, 64, 64, 36, 27, 4, 4, new Color32(168, 174, 182, 255));
            return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
        }

        private static Sprite SaveTvConsoleSprite(string name)
        {
            Color32[] pixels = CreateBlank(64, 64);
            DrawIsoPrism(pixels, 64, 64, 31.5f, 15.5f, 22f, 11f, 14, new Color32(108, 78, 58, 255), new Color32(88, 62, 46, 255), new Color32(70, 50, 38, 255), IndigoOutline, new Color32(54, 38, 30, 255), 2);
            DrawIsoPrism(pixels, 64, 64, 31.5f, 28f, 14f, 7f, 14, new Color32(66, 70, 80, 255), new Color32(50, 54, 64, 255), new Color32(40, 44, 52, 255), IndigoOutline, new Color32(36, 40, 48, 255), 0);
            DrawRect(pixels, 64, 64, 20, 32, 9, 8, new Color32(58, 78, 92, 255));
            return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
        }

        private static Sprite SaveFloorLampSprite(string name)
        {
            Color32[] pixels = CreateBlank(64, 64);
            DrawEllipse(pixels, 64, 64, 31, 15, 8, 4, new Color32(78, 60, 48, 255));
            DrawRect(pixels, 64, 64, 30, 16, 3, 28, new Color32(96, 74, 58, 255));
            DrawRect(pixels, 64, 64, 23, 42, 17, 11, new Color32(236, 198, 118, 255));
            DrawRect(pixels, 64, 64, 25, 44, 13, 7, new Color32(248, 220, 148, 255));
            AddOutline(pixels, 64, 64, IndigoOutline, new Color32(0, 0, 0, 0));
            return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
        }

        private static Sprite SaveKitchenCounterSprite(string name)
        {
            Color32[] pixels = CreateBlank(64, 64);
            DrawIsoPrism(pixels, 64, 64, 31.5f, 15.5f, 24f, 12f, 20, new Color32(164, 166, 162, 255), new Color32(124, 98, 76, 255), new Color32(98, 76, 60, 255), IndigoOutline, new Color32(78, 60, 48, 255), 3);
            DrawEllipse(pixels, 64, 64, 28, 38, 5, 3, new Color32(182, 188, 194, 255));
            DrawRect(pixels, 64, 64, 36, 35, 6, 5, new Color32(198, 194, 184, 255));
            return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
        }

        private static Sprite SaveKitchenSinkSprite(string name)
        {
            Color32[] pixels = CreateBlank(64, 64);
            DrawIsoPrism(pixels, 64, 64, 31.5f, 15.5f, 24f, 12f, 20, new Color32(164, 166, 162, 255), new Color32(124, 98, 76, 255), new Color32(98, 76, 60, 255), IndigoOutline, new Color32(78, 60, 48, 255), 3);
            DrawEllipse(pixels, 64, 64, 31, 36, 8, 4, new Color32(94, 104, 114, 255));
            DrawRect(pixels, 64, 64, 35, 39, 2, 7, new Color32(174, 182, 190, 255));
            return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
        }

        private static Sprite SaveKitchenStoveSprite(string name)
        {
            Color32[] pixels = CreateBlank(64, 64);
            DrawIsoPrism(pixels, 64, 64, 31.5f, 15.5f, 24f, 12f, 20, new Color32(178, 182, 186, 255), new Color32(146, 150, 156, 255), new Color32(122, 126, 134, 255), IndigoOutline, new Color32(84, 88, 96, 255), 3);
            DrawEllipse(pixels, 64, 64, 26, 36, 5, 3, new Color32(48, 50, 58, 255));
            DrawEllipse(pixels, 64, 64, 37, 36, 5, 3, new Color32(48, 50, 58, 255));
            DrawEllipse(pixels, 64, 64, 26, 38, 4, 2, new Color32(146, 152, 160, 255));
            return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
        }

        private static Sprite SaveDiningTableSprite(string name)
        {
            Color32[] pixels = CreateBlank(64, 64);
            DrawIsoPrism(pixels, 64, 64, 31.5f, 15.5f, 26f, 13f, 16, new Color32(142, 106, 78, 255), new Color32(116, 84, 60, 255), new Color32(92, 66, 48, 255), IndigoOutline, new Color32(92, 66, 48, 255), 0);
            DrawEllipse(pixels, 64, 64, 26, 33, 5, 3, new Color32(216, 214, 208, 255));
            DrawEllipse(pixels, 64, 64, 26, 33, 3, 2, new Color32(214, 182, 82, 255));
            DrawRect(pixels, 64, 64, 35, 30, 8, 5, new Color32(214, 208, 196, 255));
            DrawRect(pixels, 64, 64, 37, 32, 4, 2, new Color32(182, 54, 56, 255));
            return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
        }

        private static Sprite SaveFridgeSprite(string name)
        {
            Color32[] pixels = CreateBlank(64, 64);
            DrawIsoPrism(pixels, 64, 64, 31.5f, 15.5f, 18f, 9f, 38, new Color32(188, 194, 202, 255), new Color32(164, 172, 180, 255), new Color32(138, 146, 156, 255), IndigoOutline, new Color32(112, 120, 130, 255), 2);
            DrawRect(pixels, 64, 64, 20, 28, 10, 1, IndigoOutline);
            DrawRect(pixels, 64, 64, 22, 34, 2, 5, IndigoOutline);
            return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
        }

        private static Sprite SaveMedalsSprite(string name)
        {
            Color32[] pixels = CreateBlank(64, 64);
            DrawIsoPrism(pixels, 64, 64, 31.5f, 15.5f, 18f, 9f, 22, new Color32(132, 96, 70, 255), new Color32(108, 76, 56, 255), new Color32(84, 58, 44, 255), IndigoOutline, new Color32(84, 58, 44, 255), 0);
            DrawRect(pixels, 64, 64, 25, 36, 14, 14, new Color32(214, 206, 186, 255));
            DrawEllipse(pixels, 64, 64, 29, 43, 3, 3, new Color32(204, 164, 56, 255));
            DrawEllipse(pixels, 64, 64, 35, 43, 3, 3, new Color32(204, 164, 56, 255));
            return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
        }

        private static Sprite SaveRadioSprite(string name)
        {
            Color32[] pixels = CreateBlank(64, 64);
            DrawIsoPrism(pixels, 64, 64, 31.5f, 15.5f, 18f, 9f, 15, new Color32(118, 86, 64, 255), new Color32(96, 68, 50, 255), new Color32(74, 52, 40, 255), IndigoOutline, new Color32(74, 52, 40, 255), 0);
            DrawIsoPrism(pixels, 64, 64, 31.5f, 30f, 11f, 5.5f, 10, new Color32(66, 72, 84, 255), new Color32(52, 56, 66, 255), new Color32(40, 44, 52, 255), IndigoOutline, new Color32(178, 134, 68, 255), 3);
            DrawRect(pixels, 64, 64, 36, 44, 1, 10, IndigoOutline);
            return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
        }

        private static Sprite SaveFaucetTimbaSprite(string name)
        {
            Color32[] pixels = CreateBlank(64, 64);
            DrawIsoPrism(pixels, 64, 64, 35f, 20f, 7f, 3.5f, 24, new Color32(116, 122, 130, 255), new Color32(94, 100, 108, 255), new Color32(76, 80, 88, 255), IndigoOutline, new Color32(76, 80, 88, 255), 0);
            DrawIsoPrism(pixels, 64, 64, 27f, 12f, 11f, 5.5f, 14, new Color32(78, 136, 180, 255), new Color32(46, 98, 148, 255), new Color32(36, 76, 120, 255), IndigoOutline, new Color32(30, 62, 100, 255), 3);
            return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
        }

        private static Sprite SaveWashBasinSprite(string name)
        {
            Color32[] pixels = CreateBlank(64, 64);
            DrawEllipse(pixels, 64, 64, 31, 16, 14, 7, new Color32(146, 86, 92, 255));
            DrawEllipse(pixels, 64, 64, 31, 19, 13, 6, new Color32(174, 106, 112, 255));
            DrawEllipse(pixels, 64, 64, 31, 20, 10, 4, new Color32(126, 72, 78, 255));
            AddOutline(pixels, 64, 64, IndigoOutline, new Color32(0, 0, 0, 0));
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
            DrawIsoPrism(pixels, 64, 64, 31.5f, 14f, 10f, 5f, 12, new Color32(138, 86, 64, 255), new Color32(114, 68, 50, 255), new Color32(92, 54, 40, 255), IndigoOutline, new Color32(74, 42, 32, 255), 3);
            var leafA = new Color32(58, 102, 74, 255);
            var leafB = new Color32(74, 122, 90, 255);
            DrawRect(pixels, 64, 64, 26, 26, 3, 14, leafA);
            DrawRect(pixels, 64, 64, 30, 28, 4, 18, leafB);
            DrawRect(pixels, 64, 64, 35, 26, 3, 12, leafA);
            AddOutline(pixels, 64, 64, IndigoOutline, new Color32(0, 0, 0, 0));
            return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
        }

        private static Sprite SaveGardenCrateSprite(string name)
        {
            Color32[] pixels = CreateBlank(64, 64);
            DrawIsoPrism(pixels, 64, 64, 31.5f, 15f, 16f, 8f, 14, new Color32(118, 100, 78, 255), new Color32(96, 80, 62, 255), new Color32(78, 64, 50, 255), IndigoOutline, new Color32(62, 50, 40, 255), 3);
            DrawIsoPrism(pixels, 64, 64, 30f, 29f, 11f, 5.5f, 10, new Color32(82, 104, 122, 255), new Color32(66, 84, 102, 255), new Color32(52, 68, 84, 255), IndigoOutline, new Color32(42, 54, 68, 255), 2);
            return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
        }

        private static Sprite SaveToiletSprite(string name)
        {
            Color32[] pixels = CreateBlank(64, 64);
            var porcelainTop = new Color32(216, 222, 226, 255);
            var porcelainLeft = new Color32(188, 196, 204, 255);
            var porcelainRight = new Color32(162, 172, 182, 255);
            var shade = new Color32(132, 144, 156, 255);
            DrawIsoPrism(pixels, 64, 64, 33f, 20f, 10f, 5f, 22, porcelainTop, porcelainLeft, porcelainRight, IndigoOutline, shade, 4);
            DrawIsoPrism(pixels, 64, 64, 28f, 14f, 10f, 5f, 11, porcelainTop, porcelainLeft, porcelainRight, IndigoOutline, shade, 3);
            DrawEllipse(pixels, 64, 64, 28, 25, 7, 3, new Color32(118, 134, 148, 255));
            return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
        }

        private static Sprite SaveBathtubSprite(string name)
        {
            Color32[] pixels = CreateBlank(64, 64);
            var rimTop = new Color32(214, 222, 226, 255);
            var sideLeft = new Color32(174, 188, 198, 255);
            var sideRight = new Color32(146, 162, 174, 255);
            var baseBand = new Color32(114, 130, 144, 255);
            DrawIsoPrism(pixels, 64, 64, 31.5f, 15f, 24f, 12f, 16, rimTop, sideLeft, sideRight, IndigoOutline, baseBand, 4);
            DrawEllipse(pixels, 64, 64, 31, 31, 16, 7, new Color32(108, 144, 168, 255));
            DrawRect(pixels, 64, 64, 42, 34, 3, 12, new Color32(150, 160, 172, 255));
            return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
        }

        private static Sprite SaveBathroomSinkSprite(string name)
        {
            Color32[] pixels = CreateBlank(64, 64);
            var porcelainTop = new Color32(216, 222, 226, 255);
            var porcelainLeft = new Color32(182, 192, 200, 255);
            var porcelainRight = new Color32(154, 166, 176, 255);
            var shade = new Color32(124, 138, 150, 255);
            DrawIsoPrism(pixels, 64, 64, 31.5f, 14f, 6f, 3f, 16, porcelainTop, porcelainLeft, porcelainRight, IndigoOutline, shade, 3);
            DrawIsoPrism(pixels, 64, 64, 31.5f, 28f, 13f, 6.5f, 6, porcelainTop, porcelainLeft, porcelainRight, IndigoOutline, shade, 2);
            DrawEllipse(pixels, 64, 64, 31, 34, 8, 3, new Color32(112, 142, 162, 255));
            DrawRect(pixels, 64, 64, 24, 41, 15, 16, new Color32(142, 172, 196, 255));
            DrawRect(pixels, 64, 64, 24, 41, 15, 2, IndigoOutline);
            DrawRect(pixels, 64, 64, 24, 55, 15, 2, IndigoOutline);
            return SaveSpritePng(name, pixels, 64, 64, new Vector2(0.5f, 0.25f));
        }

        private static void DrawIsoPrismWithBaseboard(Color32[] pixels, int width, int height, float cx, float cy, float rx, float ry, int extrudeHeight, Color32 topColor, Color32 leftColor, Color32 rightColor, Color32 outlineColor, Color32 bandColor, int bandHeight, Color32 baseboardColor, int baseboardHeight)
        {
            DrawIsoPrism(pixels, width, height, cx, cy, rx, ry, extrudeHeight, topColor, leftColor, rightColor, outlineColor, bandColor, bandHeight);
            int xStart = Mathf.CeilToInt(cx - rx);
            int xEnd = Mathf.FloorToInt(cx + rx);
            for (int x = xStart + 1; x < xEnd; x++)
            {
                if (Mathf.Abs(x - cx) < 0.7f)
                {
                    continue;
                }

                float t = Mathf.Abs(x - cx) / rx;
                int baseY = Mathf.RoundToInt(cy - ry * (1f - t));
                for (int y = baseY + 1; y <= baseY + baseboardHeight; y++)
                {
                    SetPixel(pixels, width, height, x, y, baseboardColor);
                }
            }
        }

        private static void DrawIsoPrism(Color32[] pixels, int width, int height, float cx, float cy, float rx, float ry, int extrudeHeight, Color32 topColor, Color32 leftColor, Color32 rightColor, Color32 outlineColor, Color32 bandColor, int bandHeight)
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
}
