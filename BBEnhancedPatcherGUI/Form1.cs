using DotNext.Collections.Generic;
using SoulsFormats;
using System.Diagnostics;
using System.Globalization;
using System.Numerics;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using static SoulsFormats.EMEVD;
using static SoulsFormats.EMEVD.Instruction;
using static SoulsFormats.PARAM;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BBEnhancedPatcherGUI
{
    public partial class MainForm : Form
    {
        private string appPath = "";
        private string patchPath = "";
        private string modsPath = "";
        private readonly string outputPath = @"GAME FILES\dvdroot_ps4";
        private bool completed = false;
        private List<int> fullIdList = [];
        private Dictionary<int, int> idReplacements = [];
        private bool errorsEncountered = false;
        private Dictionary<string, dynamic> patcherSettings = [];
        private bool gemsEnabled = false;
        private bool generateEnabled = false;

        private readonly JsonSerializerOptions opt = new() { WriteIndented = true };
        private readonly List<Event.RestBehaviorType> restBehaviorTypes = [
            Event.RestBehaviorType.Default,
            Event.RestBehaviorType.Restart,
            Event.RestBehaviorType.End
        ];

        private readonly Dictionary<ArgType, char> typeAbbrs = new()
        {
            {ArgType.SByte, 'b'},
            {ArgType.Byte, 'B'},
            {ArgType.Int16, 'i'},
            {ArgType.UInt16, 'u'},
            {ArgType.Int32, 'I'},
            {ArgType.UInt32, 'U'},
            {ArgType.Single, 'f'},
        };

        private readonly Dictionary<string, dynamic> typeStrings = new()
        {
            {"sbyte", ArgType.SByte},
            {"byte", ArgType.Byte},
            {"bool", ArgType.Byte},
            {"short", ArgType.Int16},
            {"ushort", ArgType.UInt16},
            {"int", ArgType.Int32},
            {"uint", ArgType.UInt32},
            {"float", ArgType.Single}
        };

        private readonly Dictionary<string, string> paramsMap = new()
        {
            {"AtkParam_Npc", "AtkParam"},
            {"AtkParam_Pc", "AtkParam"},
            {"BehaviorParam_PC", "BehaviorParam"},
            {"Bullet", "BulletParam"},
            {"default_AIStandardInfoBank", "AiStandardInfo"},
            {"default_EnemyBehaviorBank", "EnemyStandardInfo"},
            {"Magic", "MagicParam"},
            {"MenuColorTableParam", "MenuParamColorTable"},
            {"MenuValueTableParam", "MenuValueTableSpecParam"},
            {"NewMenuColorTableParam", "MenuParamColorTable"},
            {"QwcChange", "QwcChangeParam"},
            {"QwcJudge", "QwcJudgeParam"},
            {"SpEffectParam", "SpEffect"},
            {"SpEffectVfxParam", "SpEffectVfx"},
            {"Wind", "WindParam"},
        };

        private Dictionary<string, List<string>> paramCellsGeneral = [];
        private Dictionary<string, List<string>> argTypes = [];

        string? defaultPathOverride = null;

        public MainForm()
        {
            SetDefaultPathOverride();
            try
            {
                (string emevdFunctionsPath, bool _) = GetRelativeFilePath(true, "_data", "emevd_functions.json");
                GetRelativeFilePath(true, "_data", "emevd_patches.json");
                GetRelativeFilePath(true, "_data", "enhanced_params.json");
                GetRelativeFilePath(true, "_data", "script", "talk");
                (string paramCellsPath, bool _) = GetRelativeFilePath(true, "_data", "param_cells.json");
                string paramCellsText = File.ReadAllText(paramCellsPath);
                string emevdFunctionsText = File.ReadAllText(emevdFunctionsPath);
                paramCellsGeneral = JsonSerializer.Deserialize<Dictionary<string, List<string>>>(paramCellsText)!;
                argTypes = JsonSerializer.Deserialize<Dictionary<string, List<string>>>(emevdFunctionsText)!;
            }
            catch (Exception ex)
            {
                DisplayConsoleError($"{ex.Message}\n{ex.StackTrace}", "fatal");
                return;
            }
            InitializeComponent();
            string[] args = Environment.GetCommandLineArgs();
            if (args.Length > 1 && args[1] == "-gems")
            {
                gemsEnabled = true;
                includeGemsCheckbox.Visible = true;
                gemsInfoLink.Visible = true;
            }
        }
        void SetDefaultPathOverride()
        {
            string overrideName = "path_override.txt";
            if (File.Exists(overrideName))
            {
                string path = File.ReadAllText(overrideName).Trim();
                if (Directory.Exists(path))
                {
                    defaultPathOverride = path;
                }
            }
            Console.WriteLine(defaultPathOverride);
        }

        private void LoadSettings(object sender, EventArgs e)
        {
            (string patcherSettingsPath, bool exists) = GetRelativeFilePath("_data", "patcher.json");
            if (exists)
            {
                string text = File.ReadAllText(patcherSettingsPath);
                patcherSettings = JsonSerializer.Deserialize<Dictionary<string, dynamic>>(text)!;
                if (patcherSettings.ContainsKey("app_path"))
                {
                    appPathTextBox.Text = JsonSerializer.Deserialize<string>(patcherSettings["app_path"]);
                }
                if (patcherSettings.ContainsKey("patch_path"))
                {
                    patchPathTextBox.Text = JsonSerializer.Deserialize<string>(patcherSettings["patch_path"]);
                }
                if (patcherSettings.ContainsKey("mods_path"))
                {
                    externalModsPathTextBox.Text = JsonSerializer.Deserialize<string>(patcherSettings["mods_path"]);
                }
                if (patcherSettings.ContainsKey("skip_chalice"))
                {
                    skipChaliceDungeonsCheckbox.Checked = JsonSerializer.Deserialize<bool>(patcherSettings["skip_chalice"]);
                }
                if (patcherSettings.ContainsKey("skip_sfx"))
                {
                    skipSfxCheckbox.Checked = JsonSerializer.Deserialize<bool>(patcherSettings["skip_sfx"]);
                }
                if (patcherSettings.ContainsKey("include_gems"))
                {
                    includeGemsCheckbox.Checked = JsonSerializer.Deserialize<bool>(patcherSettings["include_gems"]);
                }
            }
        }

        private void SavePatcherSettings()
        {
            (string patcherSettingsPath, bool _) = GetRelativeFilePath("_data", "patcher.json");
            Dictionary<string, dynamic> patcherSettings = new Dictionary<string, dynamic> {
                {"app_path", appPath },
                {"skip_chalice", skipChaliceDungeonsCheckbox.Checked },
                {"skip_sfx", skipSfxCheckbox.Checked },
                {"include_gems", includeGemsCheckbox.Checked }
            };
            if (patchPath != "")
            {
                patcherSettings["patch_path"] = patchPath;
            }
            if (modsPath != "")
            {
                patcherSettings["mods_path"] = modsPath;
            }
            string settingsText = JsonSerializer.Serialize<Dictionary<string, dynamic>>(patcherSettings);
            File.WriteAllText(patcherSettingsPath, settingsText);
        }

        private void ValidatePaths(object sender, EventArgs e)
        {
            if (!Path.Exists(appPathTextBox.Text))
            {
                if (appPathTextBox.Text == "")
                {
                    DisplayText("Game app path cannot be blank");
                }
                else
                {
                    DisplayText("Invalid game app path");
                }
                generateEnabled = false;
            }
            else if (patchPathTextBox.Text != "" && !Path.Exists(patchPathTextBox.Text))
            {
                DisplayText("Invalid game patch path");
                generateEnabled = false;
            }
            else if (externalModsPathTextBox.Text != "" && !Path.Exists(externalModsPathTextBox.Text))
            {
                DisplayText("Invalid game mods path");
                generateEnabled = false;
            }
            else
            {
                DisplayText("");
                appPath = appPathTextBox.Text;
                patchPath = patchPathTextBox.Text;
                modsPath = externalModsPathTextBox.Text;
                generateEnabled = true;
                SavePatcherSettings();
            }
        }

        int NormalizeDegree(float degree)
        {
            degree = (int)Math.Round((double)(degree / 90)) * 90;
            if (degree < 0)
            {
                degree += (int)Math.Ceiling((double)Math.Abs(degree / 360)) * 360;
            }
            else if (degree >= 360)
            {
                degree -= (int)Math.Floor((double)(degree / 360)) * 360;
            }
            return (int)degree;
        }

        float ParseFloat(string numString)
        {
            return float.Parse(numString, CultureInfo.InvariantCulture);
        }

        (string path, bool exists) GetRelativeFilePath(bool shouldThrow, params string[] pathParts)
        {
            return GetRelativeFilePath(shouldThrow, false, pathParts);
        }

        (string path, bool exists) GetRelativeFilePath(params string[] pathParts)
        {
            return GetRelativeFilePath(false, false, pathParts);
        }

        (string path, bool exists) GetRelativeFilePath(string pathPart)
        {
            return GetRelativeFilePath(false, false, [pathPart]);
        }

        (string path, bool exists) GetRelativeFilePath(bool shouldThrow, bool shouldNotify = true, params string[] pathParts)
        {
            bool exists = false;
            string path = Path.Combine(new[] { defaultPathOverride ?? Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) }.Concat(pathParts).ToArray()!);
            exists = Path.Exists(path);
            if (!exists)
            {
                if (shouldThrow)
                {
                    throw new FileNotFoundException("Could not locate critical item: " + path);
                }
                else if (shouldNotify)
                {
                    errorsEncountered = true;
                    DisplayConsoleError("File not found: " + path, "warning");
                }
            }
            Console.WriteLine(path);
            return (path, exists);
        }

        static private void CopyDirectory(string source, string destination, string? pattern=null)
        {
            Console.WriteLine($"Copying {source} -> {destination}");
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(destination);

            if (!Directory.Exists(source))
            {
                throw new DirectoryNotFoundException($"Source directory does not exist: {source}");
            }

            var filePaths = Directory.GetFiles(source);
            if (pattern != null)
            {
                filePaths = filePaths.Where((fp => (new Regex(pattern)).IsMatch(fp))).ToArray();
            }
            foreach (var file in filePaths) {
                Console.WriteLine(file);
            }
            foreach (var filePath in filePaths)
            {

                var fileName = Path.GetFileName(filePath);
                var destFilePath = Path.Combine(destination, fileName);
                Directory.CreateDirectory(destination);
                File.Copy(filePath, destFilePath, true);
            }

            foreach (var subDir in Directory.GetDirectories(source))
            {
                var subDirName = Path.GetFileName(subDir);
                var destSubDir = Path.Combine(destination, subDirName);
                CopyDirectory(subDir, destSubDir, pattern);
            }
        }

        private string LocateResource(params string[] pathParts)
        {
            return LocateResource(Path.Combine(pathParts))!;
        }

        private string? LocateResource(string pathSuffix)
        {
            string filePath;
            if (modsPath != "")
            {
                filePath = Path.Combine(modsPath, pathSuffix);
                if (Path.Exists(filePath))
                {
                    return filePath;
                }
            }
            if (patchPath != "")
            {
                filePath = Path.Combine(patchPath, pathSuffix);
                if (Path.Exists(filePath))
                {
                    return filePath;
                }
            }
            filePath = Path.Combine(appPath, pathSuffix);
            if (Path.Exists(filePath))
            {
                return filePath;
            }
            DisplayConsoleError($"[{pathSuffix}] <- File could not be located within the provided directories");
            errorsEncountered = true;
            return null;
        }

        int EnsureIdNotDuplicated(int id)
        {
            if (id < 1000000)
            {
                return id;
            }
            int newId = id;
            if (fullIdList.Contains(id))
            {
                while (fullIdList.Contains(newId))
                {
                    newId++;
                }
                fullIdList.Add(newId);
                idReplacements.Add(id, newId);
            }
            return newId;
        }

        private void DisplayConsoleError(string message, string level = "error")
        {
            switch (level)
            {
                case "error":
                case "fatal":
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
                case "warning":
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    break;
            }

            Console.WriteLine($"{level.ToUpper()}: " + message);
            Console.ForegroundColor = ConsoleColor.White;
        }

        private void RunPatcher()
        {
            errorsEncountered = false;
            fullIdList = new List<int>();
            idReplacements = new Dictionary<int, int>();
            Console.Clear();
            SetInterfaceLock();
            if (Path.Exists(outputPath))
            {
                string backPath = @"GAME FILES\dvdroot_ps4-bak";
                if (!Path.Exists(backPath))
                {
                    Directory.Move(outputPath, backPath);
                }
                else
                {
                    Directory.Delete(outputPath, true);
                }
            }
            appPath = appPathTextBox.Text;
            patchPath = patchPathTextBox.Text;
            modsPath = externalModsPathTextBox.Text;

            int featureIndex = 0;

            try
            {
                Dictionary<string, MSBB>? msbDict = ScanStandardMapIds(featureIndex++);
                if (msbDict != null)
                {
                    ApplyStandardMapChanges(featureIndex++, msbDict);
                }
                else
                {
                    featureIndex++;
                    DisplayConsoleError("Unable to patch main map files");
                }
                if (!skipChaliceDungeonsCheckbox.Checked)
                {
                    ApplyChaliceMapChanges(featureIndex++);
                }
                ApplyEmevdPatches(featureIndex++);
                ApplySettingsToCommonEmevd();
                string? moddedPath;
                byte[]? bytes;
                (moddedPath, bytes) = ApplyParamChanges(featureIndex++, "enhanced_params.json");
                if (gemsEnabled && includeGemsCheckbox.Checked)
                {
                    (moddedPath, bytes) = ApplyParamChanges(featureIndex++, "gem_params.json", bytes);
                }
                if (moddedPath != null && bytes != null)
                {
                    File.WriteAllBytes(moddedPath, bytes);
                }
                ApplyMsgChanges(featureIndex++);
                if (!skipSfxCheckbox.Checked)
                {
                    ApplySfxChanges(featureIndex++);
                }
                ApplyAnimChanges(featureIndex++);
                ApplyMenuChanges(featureIndex++);
                CopyAI(featureIndex++);
                CopyBloodiedExecutionerSet();
                CopyLazy(featureIndex++);
                CombineFolders(featureIndex);

                DisplayText("Modded files output to " + GetRelativeFilePath(outputPath).Item1 +
                    (errorsEncountered ? "\nSome errors were encountered. Check the console window for details." : ""));
                if (!errorsEncountered)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\n\nNo errors");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                else
                {
                    DisplayConsoleError("Some issues occurred during patching. Scroll up for details.", "warning");
                }
                SetInterfaceLock(false);
            }
            catch (Exception ex)
            {
                DisplayConsoleError(ex.Message, "fatal");
                DisplayText("Fatal error encountered, unable to finish patching");
                UpdateProgressBars(0, 0);
                SetInterfaceLock(false, true);
            }
        }

        Dictionary<string, MSBB>? ScanStandardMapIds(int featureIndex)
        {
            (string mapModsPath, bool exists) = GetRelativeFilePath(false, "_data", "maps.json");
            if (!exists)
            {
                DisplayConsoleError("Maps could not be patched. Many features will not function correctly.");
                return null;
            }
            string mapsString = File.ReadAllText(mapModsPath);
            var maps = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, JsonElement>>>(mapsString)!;
            List<string> keys = maps.Keys.ToList();
            Dictionary<string, MSBB> msbDict = new Dictionary<string, MSBB>();
            for (int i = 0; i < keys.Count; i++)
            {
                string mapName = keys[i];
                DisplayText("Scanning map ids\n" + mapName, true);
                double progress = (double)i / keys.Count;
                UpdateProgressBars(progress, featureIndex);
                string mapFilePath = LocateResource("map", "mapstudio", mapName + ".msb.dcx");
                if (mapFilePath == null)
                {
                    continue;
                }
                byte[] mapBytes = File.ReadAllBytes(mapFilePath);
                MSBB msb = MSBB.Read(mapBytes);
                msbDict.Add(mapName, msb);
                foreach (MSBB.Region region in msb.Regions.Regions)
                {
                    fullIdList.Add(region.EntityID);
                }
                foreach (MSBB.Part.Object @object in msb.Parts.Objects)
                {
                    fullIdList.Add(@object.EntityID);
                }
                foreach (MSBB.Part.Enemy enemy in msb.Parts.Enemies)
                {
                    fullIdList.Add(enemy.EntityID);
                }
                foreach (MSBB.Event.SpawnPoint spawnPoint in msb.Events.SpawnPoints)
                {
                    fullIdList.Add(spawnPoint.EntityID);
                }
            }
            return msbDict;
        }

        void ApplyStandardMapChanges(int featureIndex, Dictionary<string, MSBB> msbDict)
        {
            string moddedDir = Path.Combine(outputPath, "map", "mapstudio");
            string mapsString = File.ReadAllText(GetRelativeFilePath("_data", "maps.json").Item1);
            var maps = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, JsonElement>>>(mapsString)!;
            Regex regex = new Regex(@"\d{3}595\d");
            List<string> keys = maps.Keys.ToList();
            for (int i = 0; i < keys.Count; i++)
            {
                string mapName = keys[i];
                if (!msbDict.ContainsKey(mapName))
                {
                    continue;
                }
                MSBB msb = msbDict[mapName];
                var mapAdditions = JsonSerializer.Deserialize<Dictionary<string, List<Dictionary<string, JsonElement>>>>(maps[mapName]["add"])!;
                DisplayText("Patching main maps\n" + mapName, true);
                double progress = (double)i / keys.Count;
                UpdateProgressBars(progress, featureIndex);
                string outputPath = Path.Combine(moddedDir, mapName + ".msb.dcx");
                foreach (KeyValuePair<string, List<Dictionary<string, JsonElement>>> obj in mapAdditions)
                {
                    try
                    {
                        string objType = obj.Key;
                        var items = obj.Value;
                        string warningAppend = "Enhanced mod likely already exists in one of the directories";
                        switch (objType)
                        {
                            case "SoulsFormats.MSBB+Event+SpawnPoint":
                                foreach (Dictionary<string, JsonElement> item in items)
                                {
                                    MSBB.Event.SpawnPoint spawnPoint = ConstructSpawnPoint(item);
                                    if (msb.Events.SpawnPoints.FirstOrDefault(sp => sp.Name == spawnPoint.Name) == null)
                                    {
                                        msb.Events.SpawnPoints.Add(spawnPoint);
                                    }
                                    else
                                    {
                                        DisplayConsoleError($"Duplicate spawn point [{spawnPoint.Name}] - {warningAppend}", "warning");
                                    }
                                }
                                break;
                            case "SoulsFormats.MSBB+Part+Enemy":
                                foreach (Dictionary<string, JsonElement> item in items)
                                {
                                    MSBB.Part.Enemy enemy = ConstructEnemy(item);
                                    if (msb.Parts.Enemies.FirstOrDefault(e => e.Name == enemy.Name) == null)
                                    {
                                        msb.Parts.Enemies.Add(enemy);
                                    }
                                    else
                                    {
                                        DisplayConsoleError($"Duplicate enemy [{enemy.Name}] - {warningAppend}", "warning");
                                    }
                                }
                                break;
                            case "SoulsFormats.MSBB+Part+Object":
                                foreach (Dictionary<string, JsonElement> item in items)
                                {
                                    MSBB.Part.Object @object = ConstructObject(item, msb);
                                    if (msb.Parts.Objects.FirstOrDefault(o => o.Name == @object.Name) == null)
                                    {
                                        msb.Parts.Objects.Add(@object);
                                    }
                                    else
                                    {
                                        DisplayConsoleError($"Duplicate object [{@object.Name}] - {warningAppend}", "warning");
                                    }
                                }
                                break;
                            case "SoulsFormats.MSBB+Region":
                                foreach (Dictionary<string, JsonElement> item in items)
                                {
                                    Match match = regex.Match(item["EntityID"].ToString());
                                    if (!match.Success || item["Name"].ToString().Contains("short_warp"))
                                    {
                                        MSBB.Region region = ConstructRegion(item);
                                        if (msb.Regions.Regions.FirstOrDefault(r => r.Name == region.Name) == null)
                                        {
                                            msb.Regions.Add(region);
                                        }
                                        else
                                        {
                                            DisplayConsoleError($"Duplicate region [{region.Name}] - {warningAppend}", "warning");
                                        }
                                    }
                                }
                                break;
                            case "SoulsFormats.MSBB+Event+SFX":
                                foreach (Dictionary<string, JsonElement> item in items)
                                {
                                    MSBB.Event.SFX newSfx = ConstructSFX(item);
                                    if (msb.Events.SFX.FirstOrDefault(sfx => sfx.Name == newSfx.Name) == null)
                                    {
                                        msb.Events.SFX.Add(newSfx);
                                    }
                                    else
                                    {
                                        DisplayConsoleError($"Duplicate sfx [{newSfx.Name}] - {warningAppend}", "warning");
                                    }
                                }
                                break;
                            case "SoulsFormats.MSBB+Event+Sound":
                                foreach (Dictionary<string, JsonElement> item in items)
                                {
                                    MSBB.Event.Sound newSound = ConstructSound(item);
                                    if (msb.Events.Sounds.FirstOrDefault(sound => sound.Name == newSound.Name) == null)
                                    {
                                        msb.Events.Sounds.Add(newSound);
                                    }
                                    else
                                    {
                                        DisplayConsoleError($"Duplicate sound [{newSound.Name}] - {warningAppend}", "warning");
                                    }
                                }
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        DisplayConsoleError($"{ex.Message}\n{ex.StackTrace}");
                    }
                }
                if (maps[mapName].ContainsKey("modify"))
                {
                    var mapModifications = JsonSerializer.Deserialize<Dictionary<string, int>>(maps[mapName]["modify"])!;
                    foreach (KeyValuePair<string, int> modification in mapModifications)
                    {
                        msb.Regions.Regions.First(r => r.Name == modification.Key).EntityID = modification.Value;
                    }
                }
                if (maps[mapName].ContainsKey("remove"))
                {
                    var mapRemovals = JsonSerializer.Deserialize<List<string>>(maps[mapName]["remove"])!;
                    foreach (string name in mapRemovals)
                    {
                        MSBB.Part.MapPiece piece = msb.Parts.MapPieces.FirstOrDefault(mp => mp.Name == name)!;
                        if (piece != null)
                        {
                            msb.Parts.MapPieces.Remove(piece);
                        }
                    }
                }
                msb.Write(outputPath);
            }
        }

        MSBB.Event.SpawnPoint ConstructSpawnPoint(Dictionary<string, JsonElement> item)
        {
            int eventId = item["EventID"].GetInt32();
            eventId = EnsureIdNotDuplicated(eventId);
            return new MSBB.Event.SpawnPoint
            {
                SpawnPointName = item["SpawnPointName"].ToString(),
                Name = item["Name"].ToString(),
                EventID = eventId,
                PartName = (item["PartName"].ToString() == null) ? null : item["PartName"].ToString(),
                RegionName = item["RegionName"].ToString(),
                EntityID = item["EntityID"].GetInt32(),
                UnkE0C = item["UnkE0C"].GetByte(),
                UnkE0D = item["UnkE0D"].GetByte(),
                UnkE0E = item["UnkE0E"].GetByte(),
                UnkE0F = item["UnkE0F"].GetByte()
            };
        }

        MSBB.Event.SFX ConstructSFX(Dictionary<string, JsonElement> item)
        {
            int eventId = item["EventID"].GetInt32();
            eventId = EnsureIdNotDuplicated(eventId);
            return new MSBB.Event.SFX
            {
                Name = item["Name"].ToString(),
                EventID = eventId,
                PartName = (item["PartName"].ToString() == null) ? null : item["PartName"].ToString(),
                RegionName = item["RegionName"].ToString(),
                EntityID = item["EntityID"].GetInt32(),
                UnkE0C = item["UnkE0C"].GetByte(),
                UnkE0D = item["UnkE0D"].GetByte(),
                UnkE0E = item["UnkE0E"].GetByte(),
                UnkE0F = item["UnkE0F"].GetByte(),
                EffectID = item["EffectID"].GetInt32(),
                StartDisabled = item["StartDisabled"].GetBoolean()
            };
        }

        MSBB.Event.Sound ConstructSound(Dictionary<string, JsonElement> item)
        {
            int eventId = item["EventID"].GetInt32( );
            eventId = EnsureIdNotDuplicated(eventId);
            return new MSBB.Event.Sound
            {
                Name = item["Name"].ToString(),
                EventID = eventId,
                PartName = (item["PartName"].ToString() == null) ? null : item["PartName"].ToString(),
                RegionName = item["RegionName"].ToString(),
                EntityID = item["EntityID"].GetInt32(),
                UnkE0C = item["UnkE0C"].GetByte(),
                UnkE0D = item["UnkE0D"].GetByte(),
                UnkE0E = item["UnkE0E"].GetByte(),
                UnkE0F = item["UnkE0F"].GetByte(),
                SoundType = item["SoundType"].GetInt32(),
                SoundID = item["SoundID"].GetInt32()
            };
        }

        MSBB.Part.Enemy ConstructEnemy(Dictionary<string, JsonElement> item)
        {
            Dictionary<string, int> gparamData = JsonSerializer.Deserialize<Dictionary<string, int>>(item["Gparam"])!;
            var gparam = new MSBB.Part.GparamConfig
            {
                LightSetID = gparamData["LightSetID"],
                FogParamID = gparamData["FogParamID"],
                LightScatteringID = gparamData["LightScatteringID"],
                EnvMapID = gparamData["EnvMapID"]
            };
            List<float> positionData = JsonSerializer.Deserialize<List<float>>(item["Position"])!;
            var position = new Vector3
            {
                X = positionData[0],
                Y = positionData[1],
                Z = positionData[2]
            };
            List<float> rotationData = JsonSerializer.Deserialize<List<float>>(item["Rotation"])!;
            var rotation = new Vector3
            {
                X = rotationData[0],
                Y = rotationData[1],
                Z = rotationData[2]
            };
            List<float> scaleData = JsonSerializer.Deserialize<List<float>>(item["Scale"])!;
            var scale = new Vector3
            {
                X = scaleData[0],
                Y = scaleData[1],
                Z = scaleData[2]
            };
            int entityId = item["EntityID"].GetInt32();
            entityId = EnsureIdNotDuplicated(entityId);
            return new MSBB.Part.Enemy
            {
                Gparam = gparam,
                ThinkParamID = item["ThinkParamID"].GetInt32(),
                NPCParamID = item["NPCParamID"].GetInt32(),
                TalkID = item["TalkID"].GetInt32(),
                CharaInitID = item["CharaInitID"].GetInt32(),
                CollisionName = item["CollisionName"].ToString(),
                InitAnimID = item["InitAnimID"].GetInt32(),
                DamageAnimID = item["DamageAnimID"].GetInt32(),
                Description = item["Description"].ToString(),
                Name = item["Name"].ToString(),
                InstanceID = item["InstanceID"].GetInt32(),
                ModelName = item["ModelName"].ToString(),
                SibPath = item["SibPath"].ToString(),
                Position = position,
                Rotation = rotation,
                Scale = scale,
                EntityID = entityId,
                ResidentFXParamID = item["ResidentFXParamID"].GetInt32(),
                LanternID = item["LanternID"].GetByte(),
                LodParamID = item["LodParamID"].GetByte(),
                PointLightShadowSource = item["PointLightShadowSource"].GetBoolean(),
                ShadowSource = item["ShadowSource"].GetBoolean(),
                ShadowDest = item["ShadowDest"].GetBoolean(),
                IsShadowOnly = item["IsShadowOnly"].GetBoolean(),
                DrawByReflectCam = item["DrawByReflectCam"].GetBoolean(),
                DrawOnlyReflectCam = item["DrawOnlyReflectCam"].GetBoolean(),
                UseDepthBiasFloat = item["UseDepthBiasFloat"].GetBoolean(),
                DisablePointLightEffect = item["DisablePointLightEffect"].GetBoolean(),
                UnkE0F = item["UnkE0F"].GetByte(),
                UnkT14 = item["UnkT14"].GetInt32(),
                UnkT20 = short.Parse(item["UnkT20"].ToString())
            };
        }

        MSBB.Part.Object ConstructObject(Dictionary<string, JsonElement> item, MSBB msb)
        {
            Dictionary<string, int> gparamData = JsonSerializer.Deserialize<Dictionary<string, int>>(item["Gparam"])!;
            var gparam = new MSBB.Part.GparamConfig
            {
                LightSetID = gparamData["LightSetID"],
                FogParamID = gparamData["FogParamID"],
                LightScatteringID = gparamData["LightScatteringID"],
                EnvMapID = gparamData["EnvMapID"]
            };
            List<float> positionData = JsonSerializer.Deserialize<List<float>>(item["Position"])!;
            var position = new Vector3
            {
                X = positionData[0],
                Y = positionData[1],
                Z = positionData[2]
            };
            List<float> rotationData = JsonSerializer.Deserialize<List<float>>(item["Rotation"])!;
            var rotation = new Vector3
            {
                X = rotationData[0],
                Y = rotationData[1],
                Z = rotationData[2]
            };
            List<float> scaleData = JsonSerializer.Deserialize<List<float>>(item["Scale"])!;
            var scale = new Vector3
            {
                X = scaleData[0],
                Y = scaleData[1],
                Z = scaleData[2]
            };
            if (msb.Models.GetEntries().Where(m => m.Name == item["ModelName"].ToString()).FirstOrDefault() == null)
            {
                string modelName = item["ModelName"].ToString();
                var model = new MSBB.Model.Object
                {
                    Name = modelName,
                    SibPath = @$"N:\SPRJ\data\Model\obj\{modelName.Substring(0, 3)}\{modelName}\sib\{modelName}.sib"
                };
                msb.Models.Add(model);
            }
            int entityId = item["EntityID"].GetInt32();
            entityId = EnsureIdNotDuplicated(entityId);
            return new MSBB.Part.Object
            {
                Gparam = gparam,
                CollisionName = (item["CollisionName"].ToString() == null) ? null : item["CollisionName"].ToString(),
                BreakTerm = item["BreakTerm"].GetSByte(),
                NetSyncType = item["NetSyncType"].GetSByte(),
                CollisionFilter = item["CollisionFilter"].GetBoolean(),
                SetMainObjStructureBooleans = item["SetMainObjStructureBooleans"].GetBoolean(),
                Description = item["Description"].ToString(),
                Name = item["Name"].ToString(),
                InstanceID = item["InstanceID"].GetInt32(),
                ModelName = item["ModelName"].ToString(),
                SibPath = item["SibPath"].ToString(),
                Position = position,
                Rotation = rotation,
                Scale = scale,
                EntityID = entityId,
                ResidentFXParamID = item["ResidentFXParamID"].GetInt32(),
                LanternID = item["LanternID"].GetByte(),
                LodParamID = item["LodParamID"].GetByte(),
                PointLightShadowSource = item["PointLightShadowSource"].GetBoolean(),
                ShadowSource = item["ShadowSource"].GetBoolean(),
                ShadowDest = item["ShadowDest"].GetBoolean(),
                IsShadowOnly = item["IsShadowOnly"].GetBoolean(),
                DrawByReflectCam = item["DrawByReflectCam"].GetBoolean(),
                DrawOnlyReflectCam = item["DrawOnlyReflectCam"].GetBoolean(),
                UseDepthBiasFloat = item["UseDepthBiasFloat"].GetBoolean(),
                DisablePointLightEffect = item["DisablePointLightEffect"].GetBoolean(),
                UnkE0F = item["UnkE0F"].GetByte()
            };
        }

        MSBB.Region ConstructRegion(Dictionary<string, JsonElement> item)
        {
            MSB.Shape shape = new MSB.Shape.Point();
            List<dynamic> shapeData = JsonSerializer.Deserialize<List<dynamic>>(item["Shape"])!;
            switch (shapeData[0].ToString())
            {
                case "Rectangle":
                    shape = new MSB.Shape.Rectangle
                    {
                        Width = ParseFloat(shapeData[1].ToString()),
                        Depth = ParseFloat(shapeData[2].ToString())
                    };
                    break;
                case "Box":
                    shape = new MSB.Shape.Box
                    {
                        Width = ParseFloat(shapeData[1].ToString()),
                        Depth = ParseFloat(shapeData[2].ToString()),
                        Height = ParseFloat(shapeData[3].ToString())
                    };
                    break;
                case "Circle":
                    shape = new MSB.Shape.Circle
                    {
                        Radius = ParseFloat(shapeData[1].ToString())
                    };
                    break;
                case "Cylinder":
                    shape = new MSB.Shape.Cylinder
                    {
                        Radius = ParseFloat(shapeData[1].ToString()),
                        Height = ParseFloat(shapeData[2].ToString()),
                    };
                    break;
                case "Sphere":
                    shape = new MSB.Shape.Sphere
                    {
                        Radius = ParseFloat(shapeData[1].ToString())
                    };
                    break;
            }
            List<float> positionData = JsonSerializer.Deserialize<List<float>>(item["Position"])!;
            Vector3 position = new Vector3
            {
                X = positionData[0],
                Y = positionData[1],
                Z = positionData[2]
            };
            List<float> rotationData = JsonSerializer.Deserialize<List<float>>(item["Rotation"])!;
            Vector3 rotation = new Vector3
            {
                X = rotationData[0],
                Y = rotationData[1],
                Z = rotationData[2]
            };
            int regionId = item["EntityID"].GetInt32();
            regionId = EnsureIdNotDuplicated(regionId);
            return new MSBB.Region
            {
                Name = item["Name"].ToString(),
                Shape = shape,
                Position = position,
                Rotation = rotation,
                EntityID = regionId
            };
        }

        void ApplyChaliceMapChanges(int featureIndex)
        {
            string modsMapPath = Path.Combine(modsPath, "map", "mapstudio");
            string patchMapPath = Path.Combine(patchPath, "map", "mapstudio");
            string appMapPath = Path.Combine(appPath, "map", "mapstudio");

            string moddedPath = Path.Combine(outputPath, "map", "mapstudio");

            var modFiles = new List<string>();
            var patchFiles = new List<string>();

            if (modsPath != null && modsPath != "" && Path.Exists(modsMapPath))
            {
                modFiles = Directory.GetFiles(modsMapPath, "*m29*.msb.dcx", SearchOption.AllDirectories).ToList();
            }
            if (patchPath != null && patchPath != "" && Path.Exists(patchMapPath))
            {
                patchFiles = Directory.GetFiles(patchMapPath, "*m29*.msb.dcx", SearchOption.AllDirectories).ToList();
            }

            string[] appFiles = [];

            if (Path.Exists(appMapPath))
            {
                appFiles = Directory.GetFiles(appMapPath, "*m29*.msb.dcx", SearchOption.AllDirectories);
            }

            List<string> filepaths = modFiles.ToList();
            foreach (string file in patchFiles.Concat(appFiles))
            {
                string filename = Path.GetFileName(file);
                if (!filepaths.Any(f => f.Contains(filename)))
                {
                    filepaths.Add(file);
                }
            }

            List<string> badFolders = new List<string>();
            (string skipChalicePath, bool exists) = GetRelativeFilePath(false, "_data", "bad_chalice.json");
            if (exists)
            {
                string text = File.ReadAllText(skipChalicePath);
                badFolders = JsonSerializer.Deserialize<List<string>>(text)!;
            }
            filepaths = filepaths.Where(f => !badFolders.Contains(Path.GetFileName(Path.GetDirectoryName(f))!)).ToList();

            int totalFileCount = filepaths.Count();
            List<string> errors = new List<string>();

            string idPrefix = $"290";
            int soundBaseId = 3960;
            int regionBaseId = 3930;
            int eventIdBase = 500;

            int iteration = 0;
            Parallel.For(0, filepaths.Count, fileIndex =>
            {
                iteration++;
                DisplayText($"Patching chalice dungeon maps\n{iteration} of {totalFileCount}", true);
                double progress = (double)iteration / totalFileCount;
                UpdateProgressBars(progress, featureIndex);
                int bossOffset = 0;
                string filepath = filepaths[fileIndex];
                string dirName = Path.GetFileName(Path.GetDirectoryName(filepath))!;

                string filename = Path.GetFileName(filepath);
                string filenameBase = filename.Split(".").First();
                byte[] bytes = File.ReadAllBytes(filepath);
                try
                {
                    MSBB msb = MSBB.Read(bytes);
                    List<MSBB.Part.Enemy> lamps = msb.Parts.Enemies.Where(e => e.EntityID.ToString().StartsWith("290095")).OrderBy(l => l.EntityID).ToList();
                    List<string> modelNames = ["o295700", "o295702", "o295704"]; // fog walls
                    List<MSBB.Part.Object> fogWalls = msb.Parts.Objects.Where(o => modelNames.Contains(o.ModelName)).ToList();
                    List<MSBB.Region> bossTriggerRegions = msb.Regions.Regions.Where(r => r.Name.StartsWith("Event_ボス戦闘開始領域")).ToList();
                    if (lamps.Count() == 0)
                    {
                        DisplayConsoleError("No warp objects found, skipping map");
                        return;
                    }

                    var firstLamp = msb.Parts.Enemies.Where(p => p.Name.StartsWith("c9010") && p.NPCParamID == 901000).First();
                    var newLamp = (MSBB.Part.Enemy)firstLamp.DeepCopy();
                    newLamp.Description = "【BBE】portable_lantern";
                    newLamp.Name = "【BBE】c9010_0077";
                    newLamp.InstanceID = 177;
                    newLamp.Position = new Vector3(0, 0, 0);
                    newLamp.Rotation = new Vector3(0, 0, 0);
                    newLamp.EntityID = 2990000;
                    newLamp.TalkID = 290129;
                    msb.Parts.Add(newLamp);

                    foreach (MSBB.Part.Enemy lamp in lamps)
                    {
                        int lampIndex = int.Parse(lamp.EntityID.ToString().Substring(6));
                        List<MSBB.Region> regions = msb.Regions.GetEntries();
                        List<MSBB.Event.Sound> sounds = msb.Events.Sounds;
                        if (lampIndex > 0 && lampIndex % 2 == 0) // boss lamp
                        {
                            do
                            {
                                MSBB.Region? bossTriggerRegion = bossTriggerRegions.OrderBy(r => GetDistanceBetween(lamp.Position, r.Position)).FirstOrDefault();
                                if (bossTriggerRegion == null)
                                {
                                    DisplayConsoleError($"Could not locate bossTriggerRegion [{filenameBase}]", "warning");
                                    break;
                                }
                                MSBB.Part.Object? entranceFogWall = fogWalls.OrderBy(fw => GetDistanceBetween(bossTriggerRegion.Position, fw.Position)).FirstOrDefault();
                                if (entranceFogWall == null)
                                {
                                    DisplayConsoleError($"Could not locate entraceFogwall [{filenameBase}]", "warning");
                                    break;
                                }
                                // if fogwall rotation is 0 or 180, set respawn z to same as fogwall, x same as trigger
                                // if fogwall rotation is 90 or 270, set respawn x to same as fogwall, z same as trigger
                                int fogWallRotation = NormalizeDegree(entranceFogWall.Rotation.Y);

                                float yOffset = 0.3f;

                                float rematchDist = 3.0f;
                                Vector3 rematchRegionPosition = new Vector3(
                                    fogWallRotation == 0 || fogWallRotation == 180 ? entranceFogWall.Position.X : entranceFogWall.Position.X + (entranceFogWall.Position.X > bossTriggerRegion.Position.X ? -rematchDist : rematchDist),
                                    entranceFogWall.Position.Y + yOffset,
                                    fogWallRotation == 0 || fogWallRotation == 180 ? entranceFogWall.Position.Z + (entranceFogWall.Position.Z > bossTriggerRegion.Position.Z ? -rematchDist : rematchDist) : entranceFogWall.Position.Z
                                );

                                float returnDist = 2.0f;
                                Vector3 bossReturnRegionPosition = new Vector3(
                                    fogWallRotation == 0 || fogWallRotation == 180 ? entranceFogWall.Position.X : entranceFogWall.Position.X + (entranceFogWall.Position.X > bossTriggerRegion.Position.X ? returnDist : -returnDist),
                                    entranceFogWall.Position.Y + yOffset,
                                    fogWallRotation == 0 || fogWallRotation == 180 ? entranceFogWall.Position.Z + (entranceFogWall.Position.Z > bossTriggerRegion.Position.Z ? returnDist : -returnDist) : entranceFogWall.Position.Z
                                );

                                Vector3 rematchRegionRotation = new Vector3(0, 0, 0);
                                if (rematchRegionPosition.X < entranceFogWall.Position.X)
                                {
                                    rematchRegionRotation[1] = 90F;
                                }
                                else if (rematchRegionPosition.X > entranceFogWall.Position.X)
                                {
                                    rematchRegionRotation[1] = 270F;
                                }
                                else if (rematchRegionPosition.Z > entranceFogWall.Position.Z)
                                {
                                    rematchRegionRotation[1] = 180F;
                                }

                                string spawnPointName = $"【BBE】boss_rematch {{{bossOffset}}}";

                                var bossRematchRegion = new MSBB.Region
                                {
                                    Name = spawnPointName,
                                    EntityID = -1,
                                    Shape = new MSB.Shape.Point(),
                                    Position = rematchRegionPosition,
                                    Rotation = rematchRegionRotation,
                                };

                                var rematchSpawnPoint = new MSBB.Event.SpawnPoint
                                {
                                    Name = $"【BBE】boss_rematch_spawn {{{bossOffset}}}",
                                    EntityID = 2906950 + lampIndex,
                                    EventID = 1000 + bossOffset,
                                    SpawnPointName = spawnPointName,
                                };

                                MSBB.Region bossReturnRegion = new MSBB.Region
                                {
                                    Name = $"【BBE】boss_return {{{bossOffset}}}",
                                    EntityID = 2902800 + (10 * lampIndex),
                                    Shape = new MSB.Shape.Point(),
                                    Position = bossReturnRegionPosition,
                                    Rotation = rematchRegionRotation,
                                };

                                regions.Add(bossRematchRegion);
                                regions.Add(bossReturnRegion);
                                msb.Events.SpawnPoints.Add(rematchSpawnPoint);

                                bossOffset++;
                            }
                            while (false);

                        }
                        List<MSBB.Event.SpawnPoint> spawnPoints = msb.Events.SpawnPoints;
                        // find spawn point for the lamp
                        int spawnPointIndex = spawnPoints.FindIndex(sp => sp.EntityID == 2902950 + lampIndex);
                        if (spawnPointIndex == -1)
                        {
                            DisplayConsoleError($"Could not locate spawnPointIndex, skipping lamp {lampIndex} [{filenameBase}]", "warning");
                            continue;
                        }

                        MSBB.Event.SpawnPoint spawnPoint = spawnPoints[spawnPointIndex];
                        // find the region for the spawn point
                        int spawnRegionIndex = regions.FindIndex(r => r.Name == spawnPoint.SpawnPointName || r.Name == spawnPoint.Name);
                        if (spawnRegionIndex == -1)
                        {
                            DisplayConsoleError($"Could not locate spawnRegionIndex, skipping lamp {lampIndex} [{filenameBase}]", "warning");
                            continue;
                        }

                        MSBB.Region spawnRegion = regions[spawnRegionIndex];
                        if (spawnRegion.Position == lamp.Position)
                        {
                            DisplayConsoleError($"Invalid spawnRegion, skipping map [{filenameBase}]");
                            continue;
                        }

                        // create region for spawn_checker
                        MSBB.Region spawnCheckerRegion = new MSBB.Region
                        {
                            Name = $"【BBE】spawn_checker {{{lampIndex}}}",
                            EntityID = 2903950 + lampIndex,
                            Shape = new MSB.Shape.Box(width: (float)0.1, depth: (float)0.1, height: 2),
                            Position = new Vector3(spawnRegion.Position.X, spawnRegion.Position.Y - 1, spawnRegion.Position.Z)
                        };
                        regions.Add(spawnCheckerRegion);

                        // create region for item_dump
                        MSBB.Region itemDumpRegion = new MSBB.Region
                        {
                            Name = $"【BBE】item_dump {{{lampIndex}}}",
                            EntityID = 2904950 + lampIndex,
                            Shape = new MSB.Shape.Box(width: 1, depth: 1, height: 1),
                            Position = new Vector3(lamp.Position.X, lamp.Position.Y - 2, lamp.Position.Z)
                        };

                        // create region2 for item_dump
                        MSBB.Region itemDumpRegion2 = new MSBB.Region
                        {
                            Name = $"【BBE】item_dump2 {{{lampIndex}}}",
                            EntityID = 2907950 + lampIndex,
                            Shape = new MSB.Shape.Box(width: 1, depth: 1, height: 1),
                            Position = new Vector3(lamp.Position.X, lamp.Position.Y - 5, lamp.Position.Z)
                        };
                        MSBB.Region musicRegion = new MSBB.Region
                        {
                            Name = $"【BBE】lamp{lampIndex + 1}_music",
                            EntityID = int.Parse($"{idPrefix}{regionBaseId + (lampIndex * 2)}"),
                            Shape = new MSB.Shape.Cylinder { Height = 2, Radius = 2 },
                            Position = new Vector3 { X = lamp.Position.X, Y = lamp.Position.Y - 1, Z = lamp.Position.Z },
                        };
                        regions.Add(itemDumpRegion);
                        regions.Add(itemDumpRegion2);
                        regions.Add(musicRegion);

                        MSBB.Event.Sound sound1 = new MSBB.Event.Sound
                        {
                            Name = $"【BBE】lamp{lampIndex + 1}_music1",
                            EntityID = int.Parse($"{idPrefix}{soundBaseId + (lampIndex * 2)}"),
                            EventID = int.Parse($"{idPrefix}{eventIdBase + (lampIndex * 2)}"),
                            RegionName = musicRegion.Name,
                            SoundID = 210000001,
                            SoundType = 6
                        };

                        MSBB.Event.Sound sound2 = new MSBB.Event.Sound
                        {
                            Name = $"【BBE】lamp{lampIndex + 1}_music2",
                            EntityID = int.Parse($"{idPrefix}{soundBaseId + (lampIndex * 2) + 1}"),
                            EventID = int.Parse($"{idPrefix}{eventIdBase + (lampIndex * 2) + 1}"),
                            RegionName = musicRegion.Name,
                            SoundID = 210000002,
                            SoundType = 6
                        };

                        sounds.Add(sound1);
                        sounds.Add(sound2);
                    }
                    string folderPath = Path.Join(moddedPath, dirName);
                    Directory.CreateDirectory(folderPath);
                    string msbPath = Path.Join(folderPath, filename);
                    msb.Write(msbPath);
                }
                catch (InvalidDataException) { }
            });
        }

        string ReplaceIdsInEventText(string emevdString)
        {
            foreach (KeyValuePair<int, int> idPair in idReplacements)
            {
                emevdString = emevdString.Replace(idPair.Key.ToString(), idPair.Value.ToString());
            }
            return emevdString;
        }

        bool ApplyEmevdPatches(int featureIndex)
        {
            int failedLength = 0;
            (string patchFilePath, bool exists) = GetRelativeFilePath(true, "_data", "emevd_patches.json");
            string patchFilestring = File.ReadAllText(patchFilePath);
            var patches = JsonSerializer.Deserialize<Dictionary<string, List<List<string>>>>(patchFilestring)!;
            var failed = new Dictionary<string, List<List<string>>>();
            string failedOutputPath = Path.Combine("_data", "failed.json");
            if (Path.Exists(failedOutputPath))
            {
                File.Delete(failedOutputPath);
            }
            string eventOutput = Path.Combine(outputPath, "event");
            if (!Directory.Exists(eventOutput))
            {
                Directory.CreateDirectory(eventOutput);
            }
            List<string> keys = patches.Keys.ToList();
            for (int fileIndex = 0; fileIndex < keys.Count; fileIndex++)
            {
                string filenameBase = keys[fileIndex];
                string filename = filenameBase + ".emevd.dcx";
                DisplayText("Patching event files\n" + filename, true);
                double progress = (double)fileIndex / keys.Count;
                UpdateProgressBars(progress, featureIndex);
                string emevdPath = LocateResource("event", filename);
                if (emevdPath == null)
                {
                    continue;
                }
                (string emevdString, EMEVD emevd) = Emevd2txt(emevdPath);
                emevdString = emevdString.Replace(',', '.');
                string newEmevdString = "";
                string remaining = emevdString;
                List<List<string>> filePatches = patches[filenameBase];
                foreach (List<string> patch in filePatches)
                {
                    string replacing = patch[0];
                    string replacement = patch[1];
                    replacement = ReplaceIdsInEventText(replacement);
                    int index = remaining.IndexOf(replacing);
                    int length = replacing.Length;
                    if (index == -1)
                    {
                        if (!failed.ContainsKey(filenameBase))
                        {
                            failed.Add(filenameBase, new List<List<string>>());
                            DisplayConsoleError($"Error(s) patching {filename}");
                        }
                        failed[filenameBase].Add(patch);
                        failedLength += patch[0].Length + patch[1].Length;
                        continue;
                    }

                    remaining = remaining.Remove(index, length);
                    remaining = remaining.Insert(index, replacement);
                    length = replacement.Length;
                    string newPart = remaining.Substring(0, index + length);
                    newEmevdString += newPart;
                    remaining = remaining.Substring(index + length);
                }
                newEmevdString += remaining;
                emevd = Txt2emevd(newEmevdString, emevd);
                emevd.Write(Path.Combine(eventOutput, filename));
            }
            if (failed.Count > 0)
            {
                errorsEncountered = true;
                DisplayConsoleError($"Some event patches were unsuccessful and will require manual editing to fully function. Proceed with caution. Merges with randomizer mod are usually fine with the only issue being some boss rematches not functioning correctly. '_data/failed.json' generated.");
                string failedString = JsonSerializer.Serialize(failed, opt);
                File.WriteAllText(GetRelativeFilePath(false, false, "_data", "failed.json").Item1, failedString);
            }
            return true;
        }

        void ApplySettingsToCommonEmevd()
        {
            string emevdPath = GetRelativeFilePath("GAME FILES", "dvdroot_ps4", "event", "common.emevd.dcx").path;
            string settingsString = File.ReadAllText(GetRelativeFilePath("_data", "settings.json").path);
            List<Setting> settings = [.. JsonSerializer.Deserialize<List<Setting>>(settingsString)!];
            EMEVD emevd = EMEVD.Read(emevdPath);
            List<EMEVD.Event> events = emevd.Events;
            List<EMEVD.Event> settingsEvents = [.. events.Where(e => (int)e.ID == 10008400)];
            if (settingsEvents.Count != 1)
            {
                Console.WriteLine("Events mismatch. Could not apply settings.");
                return;
            }

            List<List<int>> defaults = [];

            foreach (EMEVD.Event @event in settingsEvents)
            {
                List<EMEVD.Instruction> instructions = @event.Instructions;
                foreach (EMEVD.Instruction instruction in instructions)
                {
                    int length = instruction.ArgData.Length;
                    if (length != 8)
                    {
                        continue;
                    }
                    ArgType[] argTypes = new ArgType[2];
                    Array.Fill(argTypes, ArgType.Int32);
                    List<object> args = instruction.UnpackArgs(argTypes);
                    if (args[0].ToString()!.Length != 8)
                    {
                        continue;
                    }
                    int eventFlag = (int)args[0];
                    Setting setting = settings.FirstOrDefault(s => s.PossibleValues.ContainsValue(eventFlag))!;
                    if (setting == null)
                    {
                        continue;
                    }
                    if (setting.ActivateOnly == true)
                    {
                        if (setting.Value == "Enabled")
                        {
                            args[1] = 1;
                        }
                        else
                        {
                            args[1] = 0;
                        }
                    }
                    else if (setting.PossibleValues.Count > 2 || setting.ForceRotate == true)
                    {
                        if (setting.PossibleValues[setting.Value] == eventFlag)
                        {
                            args[1] = 1;
                        }
                        else
                        {
                            args[1] = 0;
                        }
                    }
                    else
                    {
                        int newDefault = setting.PossibleValues[setting.Value];
                        args[0] = newDefault;
                    }
                    instruction.PackArgs(args);
                }
            }

            foreach (Setting setting in settings)
            {
                if (setting.ActivateOnly == null)
                {
                    continue;
                }
            }

            emevd.Write(emevdPath);
        }

        (string, EMEVD) Emevd2txt(string emevdPath)
        {
            string filename = Path.GetFileName(emevdPath);
            byte[] bytes = File.ReadAllBytes(emevdPath);
            EMEVD emevd = EMEVD.Read(bytes);
            List<Event> events = emevd.Events;
            string emevdString = "";
            foreach (Event @event in events)
            {
                List<string> paramStrings = new List<string>();
                var argIndexByte = new Dictionary<long, Dictionary<long, List<dynamic>>>();
                Dictionary<long, int> sourceLengthPair = new Dictionary<long, int>();
                foreach (Parameter param in @event.Parameters)
                {
                    if (!sourceLengthPair.ContainsKey(param.SourceStartByte))
                    {
                        sourceLengthPair.Add(param.SourceStartByte, param.ByteCount);
                        paramStrings.Add($"{param.SourceStartByte}_{param.ByteCount}");
                    }
                    if (!argIndexByte.ContainsKey(param.InstructionIndex))
                    {
                        argIndexByte[param.InstructionIndex] = new Dictionary<long, List<dynamic>>();
                    }
                    argIndexByte[param.InstructionIndex].Add(param.TargetStartByte, new List<dynamic> { param.SourceStartByte, param.ByteCount });
                }
                paramStrings = paramStrings.OrderBy(s => int.Parse(s.Split('_')[0])).ToList();
                emevdString += $"{@event.ID}&{restBehaviorTypes.IndexOf(@event.RestBehavior)}={(paramStrings.Count > 0 ? string.Join(':', paramStrings) : "")}\n";
                for (int instructionIndex = 0; instructionIndex < @event.Instructions.Count; instructionIndex++)
                {
                    Instruction instruction = @event.Instructions[instructionIndex];
                    int length = instruction.ArgData.Length;
                    if (length == 0)
                    {
                        emevdString += $"{instruction.Bank}|{instruction.ID};;\n";
                        continue;
                    }
                    if (instruction.Bank == 2000 && instruction.ID == 0) // InitializeEvent
                    {
                        length /= 4;
                        ArgType[] tempArgsArray = new ArgType[length - 1];
                        IEnumerable<ArgType> unpackTypes = new ArgType[] { ArgType.Int32 }.Concat(tempArgsArray);
                        Array.Fill(tempArgsArray, ArgType.UInt32);
                        string[] tempTypesAbbr = new string[length - 1];
                        Array.Fill(tempTypesAbbr, "U");
                        IEnumerable<string> typesAbbr = new string[] { "I" }.Concat(tempTypesAbbr);
                        List<dynamic> args = instruction.UnpackArgs(unpackTypes);
                        emevdString += $"{instruction.Bank}|{instruction.ID};{string.Join("", typesAbbr)};{string.Join('&', args.ToArray())}\n";
                        continue;
                    }
                    string key = $"{instruction.Bank}|{instruction.ID}";
                    try
                    {
                        List<string> argsStrings = argTypes[key];
                        List<ArgType> argStruct = new List<ArgType>();
                        string typesAbbr = "";
                        foreach (string typestring in argsStrings)
                        {
                            var type = (ArgType)typeStrings[typestring];
                            argStruct.Add(type);
                            typesAbbr += typeAbbrs[type];
                        }
                        List<dynamic> args = instruction.UnpackArgs(argStruct);
                        int startByte = 0;
                        for (int argIndex = 0; argIndex < args.Count; argIndex++)
                        {
                            int add = 0;
                            switch (argStruct[argIndex])
                            {
                                case ArgType.SByte:
                                case ArgType.Byte:
                                    add = 1;
                                    break;
                                case ArgType.Int16:
                                case ArgType.UInt16:
                                    if (startByte % 4 == 3)
                                    {
                                        startByte = (int)Math.Ceiling((double)startByte / 4) * 4;
                                    }
                                    add = 2;
                                    break;
                                case ArgType.Int32:
                                case ArgType.UInt32:
                                case ArgType.Single:
                                    if (startByte % 4 != 0)
                                    {
                                        startByte = (int)Math.Ceiling((double)startByte / 4) * 4;
                                    }
                                    add = 4;
                                    break;
                            }
                            if (argIndexByte.ContainsKey(instructionIndex))
                            {
                                if (argIndexByte[instructionIndex].ContainsKey(startByte))
                                {
                                    List<dynamic> argData = argIndexByte[instructionIndex][startByte];
                                    args[argIndex] = $"{argData[0]}_{argData[1]}";
                                }
                            }
                            startByte += add;
                        }
                        emevdString += $"{instruction.Bank}|{instruction.ID};{typesAbbr};{string.Join('&', args.ToArray())}\n";
                    }
                    catch (Exception ex)
                    {
                        DisplayConsoleError($"Could not parse args: {filename} - {instruction.Bank}|{instruction.ID}\n{ex.Message}\n{ex.StackTrace}");
                    }
                }
            }
            return (emevdString, emevd);
        }

        EMEVD Txt2emevd(string txt, EMEVD emevd)
        {
            emevd.Events.Clear();
            string[] lines = txt.Trim().Split("\n");
            Event? @event = null;
            int instructionIndex = 0;
            Dictionary<string, List<List<int>>> paramData = new Dictionary<string, List<List<int>>>();
            List<Parameter> paramList = new List<Parameter>();
            foreach (string line in lines)
            {
                if (line.Contains("="))
                {
                    if (paramList.Count > 0)
                    {
                        paramList = paramList.OrderBy(p => p.SourceStartByte).ThenBy(p => p.InstructionIndex).ToList();
                        foreach (Parameter param in paramList)
                        {
                            @event!.Parameters.Add(param);
                        }
                        paramList = new List<Parameter>();
                    }
                    instructionIndex = 0;
                    @event = new Event();
                    emevd.Events.Add(@event);
                    var splits = line.Split('=');
                    var eventIdAndRestBehaviorSplits = splits[0].Split('&');
                    var id = long.Parse(eventIdAndRestBehaviorSplits[0]);
                    var restBehaviorType = restBehaviorTypes[int.Parse(eventIdAndRestBehaviorSplits[1])];
                    var paramsString = splits[1];
                    @event.ID = id;
                    @event.RestBehavior = restBehaviorType;
                    if (paramsString.Length > 0)
                    {
                        var @paramStrings = paramsString.Split(':');
                        foreach (var paramString in @paramStrings)
                        {
                            if (!paramData.ContainsKey(paramString))
                            {
                                paramData[paramString] = new List<List<int>>();
                            }
                            paramData[paramString].Add(new List<int>());
                        }
                    }
                }
                else
                {
                    string[] splits = line.Split(';');
                    string[] bankAndId = splits[0].Split('|');
                    int bank = int.Parse(bankAndId[0]);
                    int id = int.Parse(bankAndId[1]);
                    Instruction instruction = new Instruction
                    {
                        Bank = bank,
                        ID = id
                    };
                    if (@event == null)
                    {
                        continue;
                    }
                    var args = new List<dynamic>();
                    string typesString = splits[1];
                    string[] argStrings = splits[2].Split('&');
                    int startByte = 0;
                    int add = 0;
                    for (int i = 0; i < typesString.Length; i++)
                    {
                        add = 0;
                        string argString = argStrings[i];
                        char typeChar = typesString[i];
                        switch (typeChar)
                        {
                            case 'b':
                            case 'B':
                                add = 1;
                                break;
                            case 'i':
                            case 'u':
                                add = 2;
                                if (startByte % 4 == 3)
                                {
                                    startByte = (int)Math.Ceiling((double)startByte / 4) * 4;
                                }
                                break;
                            case 'I':
                            case 'U':
                            case 'f':
                                add = 4;
                                if (startByte % 4 != 0)
                                {
                                    startByte = (int)Math.Ceiling((double)startByte / 4) * 4;
                                }
                                break;
                        }
                        if (argString.Contains('_'))
                        {
                            paramData[argString].Add(new List<int> { instructionIndex, startByte });
                            string[] parts = argString.Split('_');
                            argString = "0";
                            var param = new Parameter
                            {
                                InstructionIndex = instructionIndex,
                                SourceStartByte = int.Parse(parts[0]),
                                TargetStartByte = startByte,
                                ByteCount = int.Parse(parts[1]),
                                UnkID = 0
                            };
                            paramList.Add(param);
                        }
                        startByte += add;
                        ArgType argType = typeAbbrs.FirstOrDefault(t => t.Value == typeChar).Key;
                        switch (argType)
                        {
                            case ArgType.UInt32:
                                args.Add(uint.Parse(argString));
                                break;
                            case ArgType.Int32:
                                args.Add(int.Parse(argString));
                                break;
                            case ArgType.UInt16:
                                args.Add(ushort.Parse(argString));
                                break;
                            case ArgType.Byte:
                                args.Add(byte.Parse(argString));
                                break;
                            case ArgType.SByte:
                                args.Add(sbyte.Parse(argString));
                                break;
                            case ArgType.Int16:
                                args.Add(short.Parse(argString));
                                break;
                            case ArgType.Single:
                                args.Add(ParseFloat(argString));
                                break;
                        }
                    }
                    instructionIndex++;
                    instruction.PackArgs(args);
                    @event.Instructions.Add(instruction);
                }
            }
            if (paramList.Count > 0)
            {
                paramList = paramList.OrderBy(p => p.SourceStartByte).ThenBy(p => p.InstructionIndex).ToList();
                foreach (Parameter param in paramList)
                {
                    @event!.Parameters.Add(param);
                }
                paramList = new List<Parameter>();
            }
            return emevd;
        }

        dynamic? ParseCellValue(dynamic cellValue, string cellName, string paramName)
        {
            string cellString = paramCellsGeneral[paramName].First(c => c.Split(':')[0] == cellName);
            string type = cellString.Split(':')[1].Split('[')[0];
            if (cellString.Contains('['))
            {
                type = "u8[]";
            }

            switch (type)
            {
                case "u8":
                case "dummy8":
                    return (byte)int.Parse(cellValue.ToString());
                case "u8[]":
                    return Convert.FromBase64String(cellValue.ToString());
                case "s8":
                    return (sbyte)int.Parse((string)cellValue.ToString());
                case "s16":
                    return short.Parse((string)cellValue.ToString());
                case "u16":
                    return ushort.Parse((string)cellValue.ToString());
                case "s32":
                    return int.Parse((string)cellValue.ToString());
                case "u32":
                    return uint.Parse((string)cellValue.ToString());
                case "f32":
                    return ParseFloat((string)cellValue.ToString());
            }
            return null;
        }

        (string? outputPath, byte[]? outBytes) ApplyParamChanges(int featureIndex, string paramPatchFilename, byte[]? bytes = null)
        {
            string unmoddedPath;
            unmoddedPath = LocateResource("param", "gameparam", "gameparam.parambnd.dcx");
            if (unmoddedPath == null)
            {
                return (null, null);
            }
            bytes ??= File.ReadAllBytes(unmoddedPath);
            BND4 bnd = BND4.Read(bytes);
            string moddedPath = Path.Combine(outputPath, "param", "gameparam", "gameparam.parambnd.dcx");
            string paramsFileString = File.ReadAllText(GetRelativeFilePath(true, "_data", paramPatchFilename).Item1);
            var paramChanges = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, List<Dictionary<string, Dictionary<string, dynamic>>>>>>(paramsFileString)!;
            var paramAdditions = paramChanges["added"];
            var paramModifications = paramChanges["modified"];
            BND4 outBnd = new BND4();

            for (int fileIndex = 0; fileIndex < bnd.Files.Count; fileIndex++)
            {
                BinderFile file = bnd.Files[fileIndex];
                string paramName = Path.GetFileNameWithoutExtension(file.Name);
                string mappedName = paramName;
                double progress = (double)fileIndex / bnd.Files.Count;
                UpdateProgressBars(progress, featureIndex);
                if (paramsMap.ContainsKey(paramName))
                {
                    mappedName = paramsMap[paramName];
                }
                string defPath = GetRelativeFilePath(true, "_data", "Defs", mappedName + ".xml").Item1;
                if (!paramAdditions.ContainsKey(paramName) && !paramModifications.ContainsKey(paramName))
                {
                    continue;
                }
                if (!paramCellsGeneral.ContainsKey(mappedName))
                {
                    DisplayConsoleError("Missing paramCellGeneral definition for " + paramName);
                    continue;
                }
                DisplayText($"Applying param changes [{paramPatchFilename.Replace(".json", "")}]\n{Path.GetFileName(file.Name)}", true);
                List<string> paramCells = paramCellsGeneral[mappedName];
                PARAM param = PARAM.Read(file.Bytes);
                PARAMDEF paramdef = PARAMDEF.XmlDeserialize(defPath, true);
                param.ApplyParamdef(paramdef);
                if (paramAdditions.ContainsKey(paramName))
                {
                    foreach (var addition in paramAdditions[paramName])
                    {
                        foreach (KeyValuePair<string, Dictionary<string, dynamic>> item in addition)
                        {
                            string[] keySplits = item.Key.Split(" || ");
                            int id = Int32.Parse(keySplits[0]);
                            string name = keySplits[1];
                            Row row = new Row(id, name, paramdef);
                            for (int cellIndex = 0; cellIndex < paramCells.Count; cellIndex++)
                            {
                                string cellName = paramCells[cellIndex].Split(':')[0];
                                var cellValue = item.Value[cellName];
                                row.Cells[cellIndex].Value = ParseCellValue(cellValue, cellName, mappedName);
                            }
                            param.Rows.Add(row);
                        }
                    }
                }
                if (paramModifications.ContainsKey(paramName))
                {
                    foreach (var modification in paramModifications[paramName])
                    {
                        foreach (KeyValuePair<string, Dictionary<string, dynamic>> item in modification)
                        {
                            string[] keySplits = item.Key.Split(" || ");
                            int id = Int32.Parse(keySplits[0]);
                            string name = keySplits[1];
                            var row = param.Rows.Where(p => p.ID == id && p.Name == name).FirstOrDefault();
                            if (row == null)
                            {
                                continue;
                            }
                            foreach (KeyValuePair<string, dynamic> cellData in item.Value)
                            {
                                var parsedValue = ParseCellValue(cellData.Value, cellData.Key, mappedName);
                                int index = paramCellsGeneral[mappedName].FindIndex(k => k.Split(':')[0] == cellData.Key);
                                row.Cells[index].Value = parsedValue;
                            }
                        }
                    }
                }
                file.Bytes = param.Write();
                bnd.Files[fileIndex] = file;
            }
            bytes = bnd.Write();
            string moddedDir = Path.GetDirectoryName(moddedPath)!;
            Directory.CreateDirectory(moddedDir);
            File.WriteAllBytes(moddedPath, bytes);
            UpdateProgressBars(1, featureIndex);
            return (moddedPath, bytes);
        }

        void ApplyMsgChanges(int featureIndex)
        {
            //Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            //Console.OutputEncoding = Encoding.GetEncoding(932);
            var languages = new List<string>
            {
                "dandk", "deude", "enggb", "engus", "finfi", "frafr", "itait",
                "jpnjp", "korkr", "nldnl", "norno", "polpl", "porbr", "porpt",
                "rusru", "spaar", "spaes", "swese", "turtr", "zhocn", "zhotw",
            };
            string moddedPath = Path.Combine(outputPath, "msg");
            (string msgChangesPath, bool msgJsonExists) = GetRelativeFilePath(false, "_data", "msg.json");
            if (!msgJsonExists)
            {
                DisplayConsoleError("'_data/msg.json' not found. Mod text will not be displayed correctly.");
                errorsEncountered = true;
                return;
            }
            string msgChangesString = File.ReadAllText(msgChangesPath);
            var msgChanges = JsonSerializer.Deserialize<Dictionary<string, List<Dictionary<string, dynamic>>>>(msgChangesString)!;
            List<string> msgFiles = new List<string> {
                "menu.msgbnd.dcx",
                "item.msgbnd.dcx"
            };
            for (int i = 0; i < languages.Count; i++)
            {
                string language = languages[i];
                (string languageFile, bool languageFileExists) = GetRelativeFilePath("_data", "languages", language + ".json");
                var languageDict = new Dictionary<string, List<Dictionary<string, dynamic>>>();
                if (languageFileExists)
                {
                    string languageFileString = File.ReadAllText(languageFile);
                    languageDict = JsonSerializer.Deserialize<Dictionary<string, List<Dictionary<string, dynamic>>>>(languageFileString)!;
                }
                DisplayText("Applying msg changes\n" + language, true);
                double progress = (double)i / languages.Count;
                UpdateProgressBars(progress, featureIndex);
                foreach (string msgFile in msgFiles)
                {
                    string unmoddedFilePath = LocateResource("msg", language, msgFile);
                    if (unmoddedFilePath == null)
                    {
                        DisplayConsoleError("Could not find file: " + unmoddedFilePath);
                        continue;
                    }
                    string outputFilePath = Path.Combine(moddedPath, language, msgFile);
                    byte[] unmoddedBytes = File.ReadAllBytes(unmoddedFilePath);
                    BND4 bnd = BND4.Read(unmoddedBytes);
                    for (int fileIndex = 0; fileIndex < bnd.Files.Count; fileIndex++)
                    {
                        BinderFile file = bnd.Files[fileIndex];
                        string filename = Path.GetFileName(file.Name);
                        if (!msgChanges.ContainsKey(filename))
                        {
                            continue;
                        }
                        FMG fmg = FMG.Read(file.Bytes);
                        foreach (Dictionary<string, dynamic> item in msgChanges[filename])
                        {
                            int id = int.Parse(item["ID"].ToString());
                            FMG.Entry? entry = fmg.Entries.Where(e => e.ID == id).FirstOrDefault();
                            string text = item["Text"].ToString();
                            if (languageDict.ContainsKey(filename))
                            {
                                foreach (Dictionary<string, dynamic> dictEntry in languageDict[filename])
                                {
                                    int entryId = JsonSerializer.Deserialize<int>(dictEntry["ID"]);
                                    if (entryId == id)
                                    {
                                        text = JsonSerializer.Deserialize<string>(dictEntry["Text"]);
                                    }
                                }
                            }
                            if (entry == null)
                            {
                                entry = new FMG.Entry(id, text);
                                fmg.Entries.Add(entry);
                            }
                            else
                            {
                                entry.Text = text;
                            }
                        }
                        file.Bytes = fmg.Write();
                        bnd.Files[fileIndex] = file;
                    }
                    bnd.Write(outputFilePath);
                }
            }
            UpdateProgressBars(1, featureIndex);
        }

        void ApplySfxChanges(int featureIndex)
        {
            DisplayText("Applying sfx changes", true);

            (string sfxDataPath, bool exists) = GetRelativeFilePath(false, "_data", "sfx.json");
            if (!exists)
            {
                DisplayConsoleError("Could not locate file");
                return;
            }
            string sfxDataText = File.ReadAllText(sfxDataPath);
            var sfxData = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, List<string>>>>(sfxDataText)!;
            List<string> keys = sfxData.Keys.ToList();
            List<int> newIds = new List<int>();
            for (int targetIndex = 0; targetIndex < keys.Count; targetIndex++)
            {
                UpdateProgressBars((double)targetIndex / keys.Count, featureIndex);
                string targetName = keys[targetIndex];
                Console.WriteLine("");
                DisplayText("target: " + targetName, true);
                string targetBndPath = LocateResource("sfx", targetName);
                if (targetBndPath == null)
                {
                    continue;
                }
                BND4 targetBnd = BND4.Read(targetBndPath);
                foreach (string sourceName in sfxData[targetName].Keys)
                {
                    DisplayText("source: " + sourceName, true);
                    string sourceBndPath = LocateResource("sfx", sourceName);
                    if (sourceBndPath == null)
                    {
                        continue;
                    }
                    BND4 sourceBnd = BND4.Read(sourceBndPath);
                    foreach (string filename in sfxData[targetName][sourceName])
                    {
                        BinderFile? sourceFile = sourceBnd.Files.Where(f => Path.GetFileName(f.Name) == filename).FirstOrDefault();
                        if (sourceFile == null)
                        {
                            DisplayConsoleError($"[{filename}] not found. Skipping.", "warning");
                            continue;
                        }
                        while (true)
                        {
                            BinderFile? checkFile = targetBnd.Files.Where(f => f.ID == sourceFile.ID).FirstOrDefault();
                            if (checkFile == null && !newIds.Contains(sourceFile.ID))
                            {
                                break;
                            }
                            sourceFile.ID++;
                        }
                        newIds.Add(sourceFile.ID);
                        targetBnd.Files.Add(sourceFile);
                    }
                    sourceBnd.Dispose();
                }
                string outputFilePath = Path.Combine(outputPath, "sfx", targetName);
                targetBnd.Write(outputFilePath);
                targetBnd.Dispose();
            }
        }

        void ApplyAnimChanges(int featureIndex)
        {
            bool MatchEvent(TAE.Event @event, JsonElement matchProperties)
            {
                foreach (var property in matchProperties.EnumerateObject())
                {
                    switch (property.Name)
                    {
                        case "Type":
                            if (@event.Type != property.Value.GetInt16())
                            {
                                return false;
                            }
                            break;
                        case "StartTime":
                        case "EndTime":
                            var propertyInfo = @event.GetType().GetField(property.Name)!;
                            if ((float)propertyInfo.GetValue(@event) != property.Value.GetSingle())
                            {
                                return false;
                            }
                            break;
                        case "ParameterBytes":
                            if (Convert.ToBase64String(@event.GetParameterBytes(false)) != property.Value.ToString())
                            {
                                return false;
                            }
                            break;
                    }
                }
                return true;
            }
            DisplayText("Applying animation changes", true);

            (string animDataPath, bool exists) = GetRelativeFilePath(false, "_data", "anim.json");
            if (!exists)
            {
                DisplayConsoleError("Could not locate file");
                return;
            }
            string animationText = File.ReadAllText(animDataPath);
            var animationData = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, Dictionary<string, List<Dictionary<string, JsonElement>>>>>>(animationText);

            List<string> externalFileNames = animationData!.Keys.ToList();
            foreach (string externalFileName in externalFileNames)
            {
                string moddedPath = Path.Combine(outputPath, "chr");
                string animSourcePath = LocateResource("chr", $"{externalFileName}.anibnd.dcx");
                BND4 bnd = BND4.Read(animSourcePath);
                var externalFileData = animationData[externalFileName];
                List<string> internalFileNames = externalFileData.Keys.ToList();
                for (int i = 0; i < internalFileNames.Count; i++)
                {
                    string internalFileName = internalFileNames[i];
                    int bndIndex = bnd.Files.FindIndex(bnd => bnd.Name.Contains($"{internalFileName}.tae"));
                    var internalFileData = externalFileData[internalFileName];
                    List<string> animationIdStrings = internalFileData.Keys.ToList();
                    BinderFile internalFile = bnd.Files[bndIndex];
                    TAE tae = TAE.Read(internalFile.Bytes);
                    foreach (string animationIdString in animationIdStrings)
                    {
                        int animationId = int.Parse(animationIdString.Split(" _ ")[0]);
                        int animIndex = tae.Animations.FindIndex(anim => anim.ID == animationId);
                        TAE.Animation animation = tae.Animations[animIndex];
                        var eventsData = internalFileData[animationIdString];
                        foreach (var eventItem in eventsData)
                        {
                            var matchProperties = eventItem["match"];
                            var replaceProperties = eventItem["replace"];
                            TAE.Event? @event = animation.Events.Where(e => MatchEvent(e, matchProperties)).FirstOrDefault();
                            if (@event == null)
                            {
                                continue;
                            }
                            foreach (var propertyItem in replaceProperties.EnumerateObject())
                            {
                                if (propertyItem.Name == "ParameterBytes")
                                {
                                    @event.SetParameterBytes(false, Convert.FromBase64String(propertyItem.Value.ToString()));
                                    continue;
                                }
                                var propertyInfo = @event.GetType().GetField(propertyItem.Name)!;
                                switch (propertyItem.Name)
                                {
                                    case "StartTime":
                                    case "EndTime":
                                        propertyInfo.SetValue(@event, propertyItem.Value.GetSingle());
                                        break;
                                    case "ParameterBytes":
                                        propertyInfo.SetValue(@event, Convert.FromBase64String(propertyItem.Value.ToString()));
                                        break;
                                }
                            }
                        }
                    }
                    internalFile.Bytes = tae.Write();
                }
                string animDestPath = Path.Combine(moddedPath, $"{externalFileName}.anibnd.dcx");
                bnd.Write(animDestPath);
                bnd.Dispose();
            }
        }

        void ApplyMenuChanges(int featureIndex)
        {
            DisplayText("Applying menu changes");
            string texturePath = LocateResource("menu", "common.tpf.dcx");
            Console.WriteLine("RESOURCE " + texturePath);
            (string texturesPath, bool texturePathExists) = GetRelativeFilePath("_data", "menu", "common");
            if (!texturePathExists) return;
            var files = Directory.GetFiles(texturesPath);
            var fileNames = files.Select(file => Path.GetFileName(file));
            TPF tpf = TPF.Read(texturePath);
            foreach (TPF.Texture texture in tpf.Textures)
            {
                if (!fileNames.Contains(texture.Name)) continue;
                string replacementTexturePath = Path.Combine(texturesPath, texture.Name);
                texture.Bytes = File.ReadAllBytes(replacementTexturePath);
            }
            string textureDestPath = Path.Combine(outputPath, "menu", "common.tpf.dcx");
            tpf.Write(textureDestPath);
            UpdateProgressBars(1, featureIndex);
        }

        void CopyBloodiedExecutionerSet()
        {
            DisplayText("Copying Bloodied Executioner Set");
            string[] parts = ["am", "bd", "hd", "lg"];
            foreach (var part in parts)
            {
                string partName = $"{part}_m_4510.partsbnd.dcx";
                string partNewName = $"{part}_a_4510.partsbnd.dcx";
                string srcPath = LocateResource("parts", partName);
                Console.WriteLine($"RESOURCE {srcPath}");
                string destFolder = Path.Combine(outputPath, "parts");
                if (!Directory.Exists(destFolder))
                {
                    Directory.CreateDirectory(destFolder);
                }
                string destPath = Path.Combine(destFolder, partNewName);
                Console.WriteLine($"DEST {destPath}");
                File.Copy(srcPath, destPath);
            }
        }

        void CopyAI(int featureIndex)
        {
            bool PatternsMatch(string global, List<string> patterns)
            {
                bool match;
                foreach (var pattern in patterns)
                {
                    if (Regex.IsMatch(global, pattern))
                    {
                        return true;
                    }
                }
                return false;
            }
            bool FileMatches(BinderFile file, List<string> prefixes, List<string> types)
            {
                bool match;
                foreach (var prefix in prefixes)
                {
                    foreach (var type in types)
                    {
                        if (file.Name.Contains($"{prefix}_{type}.lua"))
                        {
                            return true;
                        }
                    }
                }
                return false;
            }
            (string dataPath, bool _) = GetRelativeFilePath("_data", "script.json");
            string dataString = File.ReadAllText(dataPath);
            var scriptData = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, List<string>>>>(dataString);
            List<string> dataKeys = scriptData.Keys.ToList();
            foreach (string dataKey in dataKeys)
            {
                string srcMapName = dataKey.Split("-")[0];
                var fileData = scriptData[dataKey];
                string srcFilePath = LocateResource("script", $"{srcMapName}.luabnd.dcx");
                BND4 srcBnd = BND4.Read(srcFilePath);
                List<string> fileTypes = ["battle", "logic"];
                List<BinderFile> copyFiles = srcBnd.Files.Where(f => FileMatches(f, fileData["filePrefixes"], fileTypes)).ToList();
                LUAGNL srcLuagnl = LUAGNL.Read(srcBnd.Files.Where(f => f.Name.Contains($"{srcMapName}.luagnl")).First().Bytes);
                List<string> globals = srcLuagnl.Globals.Where(g => PatternsMatch(g, fileData["globalPatterns"])).ToList();
                LUAINFO srcLuainfo = LUAINFO.Read(srcBnd.Files.Where(f => f.Name.Contains($"{srcMapName}.luainfo")).First().Bytes);
                List<LUAINFO.Goal> goals = srcLuainfo.Goals.Where(g => PatternsMatch(g.Name, fileData["goalPatterns"])).ToList();
                foreach (string destMapName in fileData["destFiles"])
                {
                    string destFilePath = LocateResource("script", $"{destMapName}.luabnd.dcx");
                    BND4 destBnd = BND4.Read(destFilePath);
                    List<BinderFile> files = destBnd.Files.Where(f => f.Name.Contains(@"script\ai\out\bin")).ToList();
                    files.Sort((a, b) => a.ID.CompareTo(b.ID));
                    int startingId = files.Last().ID + 1;
                    for (int i = 0; i < copyFiles.Count(); i++)
                    {
                        int luagnlIndex = destBnd.Files.FindIndex(f => f.ID == 1000000);
                        BinderFile file = copyFiles[i];
                        file.ID = startingId + i;
                        destBnd.Files.Insert(luagnlIndex, file);
                        //destBnd.Files.Add(file);
                    }
                    BinderFile luagnlFile = destBnd.Files.Where(f => f.Name.Contains($"{destMapName}.luagnl")).First();
                    LUAGNL destLuagnl = LUAGNL.Read(luagnlFile.Bytes);
                    foreach (string global in globals)
                    {
                        destLuagnl.Globals.Add(global);
                    }
                    luagnlFile.Bytes = destLuagnl.Write();
                    BinderFile luainfoFile = destBnd.Files.Where(f => f.Name.Contains($"{destMapName}.luainfo")).First();
                    LUAINFO destLuainfo = LUAINFO.Read(luainfoFile.Bytes);
                    foreach (LUAINFO.Goal goal in goals)
                    {
                        destLuainfo.Goals.Add(goal);
                    }
                    luainfoFile.Bytes = destLuainfo.Write();
                    string destFolder = Path.Combine(outputPath, "script");
                    if (!Directory.Exists(destFolder))
                    {
                        Directory.CreateDirectory(destFolder);
                    }
                    destBnd.Write(Path.Combine(destFolder, $"{destMapName}.luabnd.dcx"));
                    destBnd.Dispose();
                }
            }
            UpdateProgressBars(1, featureIndex);
        }

        void CopyLazy(int featureIndex)
        {
            (string scriptReadDir, bool _) = GetRelativeFilePath(true, "_data", "script", "talk");
            (string scriptWriteDir, bool _) = GetRelativeFilePath(false, false, outputPath, "script", "talk");
            CopyDirectory(scriptReadDir, scriptWriteDir);

            (string mapReadDir, bool _) = GetRelativeFilePath(true, "_data", "map");
            (string mapWriteDir, bool _) = GetRelativeFilePath(false, false, outputPath, "map");
            CopyDirectory(mapReadDir, mapWriteDir);

            Console.WriteLine("\n\n\n\nCopying menu");
            (string menuReadDir, bool _) = GetRelativeFilePath(true, "_data", "menu");
            (string menuWriteDir, bool _) = GetRelativeFilePath(false, false, outputPath, "menu");
            CopyDirectory(menuReadDir, menuWriteDir, @"menu_knowledge_\d{5}.tpf.dcx");

            UpdateProgressBars(1, featureIndex);
        }

        void CombineFolders(int featureIndex)
        {
            DisplayText("Copying other mod files");
            (string tempPath, bool _) = GetRelativeFilePath("GAME FILES", "dvdroot_ps4-temp");
            if (modsPath == "")
            {
                UpdateProgressBars(1, featureIndex, true);
                return;
            }
            if (Directory.Exists(tempPath))
            {
                Directory.Delete(tempPath, true);
            }
            Directory.Move(outputPath, tempPath);
            CopyDirectory(modsPath, outputPath);
            CopyDirectory(tempPath, outputPath);
            Directory.Delete(tempPath, true);
            UpdateProgressBars(1, featureIndex, true);
        }

        private void DisplayText(string text, bool log = false)
        {
            Invoke(new Action(() => progressLabel.Text = text));
            if (log)
            {
                Console.WriteLine(text.Replace("\n", ": "));
            }
        }

        private void UpdateProgressBars(double value, int part, bool finished = false)
        {
            Invoke(new Action(() =>
            {
                //TaskbarManager.Instance.SetProgressState(TaskbarProgressBarState.Normal, Handle);
                int parts = 9;
                if (!skipChaliceDungeonsCheckbox.Checked)
                {
                    parts++;
                }
                if (!skipSfxCheckbox.Checked)
                {
                    parts++;
                }
                if (includeGemsCheckbox.Checked)
                {
                    parts++;
                }
                progressBar1.Value = (int)Math.Round(value * 100);
                if (finished)
                {
                    //TaskbarManager.Instance.SetProgressState(TaskbarProgressBarState.NoProgress, Handle);
                    progressBar2.Value = 100;
                }
                else
                {
                    int progress = (int)Math.Round(((double)part / parts * 100) + ((value * 100) / parts));
                    //TaskbarManager.Instance.SetProgressValue(progress, 100, Handle);
                    progressBar2.Value = progress;
                }
            }));
        }

        private void SetInterfaceLock(bool locked = true, bool fatal = false)
        {
            Invoke(new Action(() =>
            {
                if (locked && !fatal)
                {
                    toolTip1.SetToolTip(progressLabel, "");
                }
                else
                {
                    toolTip1.SetToolTip(progressLabel, $"Double click to goto: {GetRelativeFilePath(outputPath).Item1}");
                }
                appPathTextBox.Enabled = !locked;
                appPathBrowseButton.Enabled = !locked;
                clearAppPathTextboxButton.Enabled = !locked;

                patchPathTextBox.Enabled = !locked;
                patchPathBrowseButton.Enabled = !locked;
                clearPatchPathTextboxButton.Enabled = !locked;

                externalModsPathTextBox.Enabled = !locked;
                externalModsPathBrowseButton.Enabled = !locked;
                clearExternalModsPathTextboxButton.Enabled = !locked;

                skipChaliceDungeonsCheckbox.Enabled = !locked;
                skipSfxCheckbox.Enabled = !locked;
                includeGemsCheckbox.Enabled = !locked;
                proceedButton.Enabled = !locked;

                settingsToolButton.Enabled = !locked;
                outputFolderButton.Enabled = !locked;
                installAppPathButton.Enabled = !locked;
                installModsPathButton.Enabled = !locked;
                installerButton.Enabled = !locked;

                completed = !locked;
            }));
        }

        private void AppPathBrowseButton_Click(object sender, EventArgs e)
        {
            using (var folderBrowserDialog = new FolderBrowserDialog())
            {
                if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
                {
                    appPathTextBox.Text = folderBrowserDialog.SelectedPath;

                }
            }
        }

        private void PatchPathBrowseButton_Click(object sender, EventArgs e)
        {
            using (var folderBrowserDialog = new FolderBrowserDialog())
            {
                if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
                {
                    patchPathTextBox.Text = folderBrowserDialog.SelectedPath;

                }
            }
        }

        private void ExternalModsPathBrowseButton_Click(object sender, EventArgs e)
        {
            using (var folderBrowserDialog = new FolderBrowserDialog())
            {
                if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
                {
                    externalModsPathTextBox.Text = folderBrowserDialog.SelectedPath;

                }
            }
        }

        private void ProgressLabel_Click(object sender, EventArgs e)
        {
            if (!completed)
            {
                return;
            }
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
            {
                FileName = GetRelativeFilePath(outputPath).Item1 + "\\",
                UseShellExecute = true,
                Verb = "open"
            });
        }

        void ProceedButton_Click(object sender, EventArgs e)
        {
            if (generateEnabled)
            {
                Task.Run(RunPatcher);
            }
            else
            {
                MessageBox.Show("Game app path must be filled in.");
            }
        }

        float GetDistanceBetween(Vector3 firstPosition, Vector3 secondPosition)
        {
            return Math.Abs(firstPosition.X - secondPosition.X) + Math.Abs(firstPosition.Y - secondPosition.Y) + Math.Abs(firstPosition.Z - secondPosition.Z);
        }

        private void SkipChaliceDungeonsCheckbox_CheckedChanged(object sender, EventArgs e)
        {
            SavePatcherSettings();
        }

        private void SkipSfxCheckbox_CheckedChanged_1(object sender, EventArgs e)
        {
            SavePatcherSettings();
        }

        private void IncludeGemsCheckbox_CheckedChanged(object sender, EventArgs e)
        {
            SavePatcherSettings();
        }

        private void ClearGameAppPathTextboxButton_Click(object sender, EventArgs e)
        {
            appPathTextBox.Clear();
        }

        private void ClearGamePatchPathTextboxButton_Click(object sender, EventArgs e)
        {
            patchPathTextBox.Clear();
        }

        private void ClearExternalModsPathTextboxButton_Click(object sender, EventArgs e)
        {
            externalModsPathTextBox.Clear();
        }

        private void GemsInfoLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://www.nexusmods.com/bloodborne/mods/24") { UseShellExecute = true });
        }

        private void SettingsToolButton_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start("BBEnhancedSettingsGUI.exe");
            }
            catch (Exception)
            {
                MessageBox.Show("BBEnhancedSettings.exe not found");
            }
        }

        private void installAppPathButton_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start("BBEnhancedInstaller.exe", $"\"{appPath}\"");
            }
            catch (Exception)
            {
                MessageBox.Show("BBEnhancedInstaller.exe not found");
            }
        }

        private void installModsPathButton_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start("BBEnhancedInstaller.exe", $"\"{modsPath}\"");
            }
            catch (Exception)
            {
                MessageBox.Show("BBEnhancedInstaller.exe not found");
            }
        }

        private void installerButton_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start($"BBEnhancedInstaller.exe");
            }
            catch (Exception)
            {
                MessageBox.Show("BBEnhancedInstaller.exe not found");
            }
        }

        private void progressLabel_Click_1(object sender, EventArgs e)
        {

        }

        private void outputFolderButton_Click(object sender, EventArgs e)
        {
            (string path, bool exists) = GetRelativeFilePath("GAME FILES", "dvdroot_ps4");
            if (exists)
            {
                Process.Start("explorer.exe", path);
                return;
            }
            (path, exists) = GetRelativeFilePath("GAME FILES");
            if (exists)
            {
                Process.Start("explorer.exe", path);
                return;
            }
            (path, exists) = GetRelativeFilePath();
            Process.Start("explorer.exe", path);
        }
    }

    class Setting
    {
        required public string Name { get; set; }
        required public string Description { get; set; }
        required public string Value { get; set; }
        required public Dictionary<string, int> PossibleValues { get; set; }
        public bool? ActivateOnly { get; set; }
        public bool? Hidden { get; set; }
        public bool? ForceRotate { get; set; } // act like PossibleValues has more than 2 values
    }
}