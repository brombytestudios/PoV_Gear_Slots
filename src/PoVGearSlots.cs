// PoV Gear Slots: entwirrt Rucksack, Umhang und Koecher unter Path of Valheiman 6.0.16 mit SeneaL UI 1.2.10.
//
// Teil K (Koecher), nur oeffentliche Schnittstellen:
// - Die 9 Koecher aus Hunter_Legacy (Armor...Quiver_DO) werden bei PoV ueber
//   PassiveTree.Gear.EquipmentApi.RegisterQuiver(prefab, 3, equip, unequip, isEquipped) angemeldet, wie PoV es selbst
//   fuer BetterArchery tut. PoVs Koecher-Zelle nimmt sie damit an, holt den angelegten Koecher von selbst in die Zelle
//   (EquipRows.Tick folgt isEquipped) und gibt 3 Pfeilzellen. Anlegen und Ablegen laufen ueber Humanoid.EquipItem und
//   UnequipItem, die Hunter_Legacys CustomSlotSystem abfaengt: Werte, Status-Effekt, Modell und Technik bleiben.
// - Hunters eigenes Feld (AzuEPI-Stub "$quiver_DO", von SeneaL API als "AzuEPI.emulated" gezeigt) wird ueber die
//   oeffentliche SeneaL-API nur ausgeblendet (SlotDef.Visible = false), nicht geloescht.
// - Es ist immer nur ein Koecher angelegt: Wird einer angelegt, legt das Plugin andere angelegte Koecher ab.
//   Nach dem Einloggen bleibt der Koecher in PoVs Koecher-Zelle.
//
// Teil R (Rucksack), interne Stellen von PoV und SeneaL, per Reflection und Harmony:
// - Neue PoV-Zelle 63 "Backpack" (letzte Position der 8 PoV-Ausruestungsreihen, wie frueher Valorshines
//   PoV_AdventureBackpacks_CompabilitySlot). Der Rucksack bleibt das echte Schulter-Item (AdventureBackpacks laeuft
//   unveraendert), den Umhang haelt SeneaL UIs CapeSlot daneben (Ruestung, Resistenzen, Effekt, Haltbarkeit).
// - PoV: Zelle 63 kommt in EquipRows.WornCells (vor die Umhang-Zelle) und Death.wornCells. Postfixe auf State.Accepts,
//   State.Item, State.Enabled, EquipRows.Wanted und EquipRows.IsEquipCell; Words.Get liefert den Titel; Death.Tag
//   merkt sich die Zelle beim Tod. Umhang-Zelle: nur Schulter-Items, die kein Rucksack sind.
// - SeneaL: Zeichnen wie die Bridge fuer Koecher und Guertellaterne (SeneaLUI.PovSkills.NewCells): Postfix auf
//   SeneaLUI.Mods.PovGear.Read, Prefixe auf HasCell/Routed/IsOpen/TakeOut/Cell/Accepts/Assign nur fuer Slot 63.
//   Der Name "Backpack" landet auf SeneaLs eigenem Rucksack-Platz der Puppe (AzuModel.Map).
// - Aus (Config, SeneaL zeichnet PoV nicht, SeneaL [Slots] Backpack aus): Zelle 63 ruht, die Umhang-Zelle nimmt wieder
//   Rucksaecke, und was auf Position 63 liegt (ausser dem getragenen Rucksack, den PoV selbst in die Umhang-Zelle holt),
//   kommt in den Beutel. Vor dem Entfernen des Plugins deshalb Teil R ausschalten und einmal einloggen.
//
// 1.0.4 (06.12.2026):
// - SeneaL PoV Bridge 4.9.0 bringt den Umhang-Schutz (Teil K) und die Satz-Boni (Teil S) selbst mit (Teil "CapeSlotFixes":
//   Prefix auf CapeSlot.IsCape, Postfix auf Humanoid.GetSetCount, per IL verglichen). Beide Fassungen zusammen zaehlten den
//   gehaltenen Umhang doppelt (Satz 5/4). Hat die Bridge ihre Fassung schon eingehaengt (sie laedt vor uns, SoftDependency),
//   bleibt unsere an dieser Stelle aus. Ist der Bridge-Teil aus oder fehlt die Bridge, arbeitet unsere wie in 1.0.3.
//
// 1.0.3 (04.12.2026):
// - Teil S, Satz-Boni: Der Umhang, den SeneaL UI neben einem getragenen Rucksack haelt, zaehlt jetzt fuer Saetze
//   (Postfix auf Humanoid.GetSetCount). Vorher kam ein 4er-Satz mit Umhang nur auf 3/4. Config [Sets] Count held cape.
//
// 1.0.2:
// - Teil K, Umhang-Schutz: Die Hunter-Koecher sind Schulter-Items (Typ 17). SeneaL UIs CapeSlot.IsCape (Typ 17, kein Rucksack)
//   hielt einen angelegten Koecher deshalb als "Umhang" neben dem Rucksack und warf den echten Umhang hinaus (Spieltest
//   03.12., Trace "Umhang gehalten Umhang -> Koecher"). Ein Prefix auf CapeSlot.IsCape sagt fuer Koecher jetzt "kein Umhang";
//   ein gehaltener Koecher zaehlt fuer die Umhang-Zelle nie als Umhang.
// - Nachzug nur, solange PoVs EquipRows.Tick wirklich arbeitet (EquipRows.Wanted wird gerufen). In 1.0.1 griff er nach dem
//   Einloggen schon in PoVs Wartezeit.
// - Pruefung "Umhang und Koecher zusammen angelegt" im Log.
//
// 1.0.1:
// - Teil R: Zelle 63 kommt in WornCells und Death.wornCells, BEVOR gepatcht wird. Harmony uebersetzt gepatchte Methoden
//   beim Patchen, und Monos JIT friert dabei static readonly-Felder als Konstante ein. In 1.0.0 lief EquipRows.Tick deshalb
//   mit der alten Liste ohne 63: der Rucksack kam nie in seine Zelle (nur aus der Umhang-Zelle heraus).
// - Nachzug und Pruefung (Klasse Follow): nach PoVs EquipRows.Tick muessen der angelegte Hunter-Koecher in Zelle 7 und der
//   getragene Rucksack in Zelle 63 liegen. Holt PoV sie 1 s lang nicht, legt das Plugin sie selbst hinein (hoechstens 4-mal
//   je Minute) und schreibt "Nachzug" ins Log. "Pruefung ok/FEHLER" zeigt, ob PoVs Tick Zelle 63 abfragt und ob die Teile
//   in ihren Zellen liegen.
// - Diagnose (Config [Debug] Trace, Klasse Trace): Anlegen und Ablegen, das Schulter, gehaltenen Umhang oder Koecher
//   betrifft, steht mit Aufrufer als "Diag:" im Log, dazu eine Zustandszeile bei jeder Aenderung (hoechstens 200 Zeilen).
//
// Nur fuer Spieler (Inventar und Ausruestung leben im Charakter). Gebaut mit csc (.NET Framework 4, C# 5):
// Tools\PoVGearSlots\Build-PoVGearSlots.ps1
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace Senfdeckel.PoVGearSlots
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    [BepInDependency(PovGuid, BepInDependency.DependencyFlags.HardDependency)]
    [BepInDependency(SeneaLUiGuid, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(BridgeGuid, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(AbGuid, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(HunterGuid, BepInDependency.DependencyFlags.SoftDependency)]
    public class PoVGearSlotsPlugin : BaseUnityPlugin
    {
        public const string PluginGuid = "senfdeckel.povgearslots";
        public const string PluginName = "PoV Gear Slots";
        public const string PluginVersion = "1.0.4";
        internal const string PovGuid = "treextr.pathofvalheiman";
        internal const string SeneaLUiGuid = "seneaL.valheim.ui";
        internal const string BridgeGuid = "avesatanas.senealui.povskills";
        internal const string AbGuid = "vapok.mods.adventurebackpacks";
        internal const string HunterGuid = "Dreanegade.Hunter_Legacy";

        internal static ManualLogSource Log;
        internal static ConfigEntry<bool> CfgQuiver;
        internal static ConfigEntry<bool> CfgBackpack;
        internal static ConfigEntry<bool> CfgTrace;
        internal static ConfigEntry<bool> CfgSets;

        void Awake()
        {
            Log = Logger;
            CfgQuiver = Config.Bind("Quiver", "Enabled", true,
                "On: the 9 Hunter_Legacy quivers go into Path of Valheiman's quiver cell (3 arrow cells each), Hunter_Legacy's own " +
                "quiver slot is hidden in SeneaL UI, and only one quiver is worn at a time. Off: as without this mod. " +
                "Takes effect at the next game start.");
            CfgBackpack = Config.Bind("Backpack", "Enabled", true,
                "On: backpacks get their own cell next to the cape cell, and the cape cell takes capes only (the cape is held beside " +
                "the worn backpack by SeneaL UI). Off: backpack and cape share the cape cell again, and whatever lies in the backpack " +
                "cell goes back into the bag. Before removing this mod, switch this off and log in once.");
            CfgTrace = Config.Bind("Debug", "Trace", true,
                "On: every equip and unequip that touches the shoulder item, the held cape or a quiver is written to the BepInEx log " +
                "with its caller (lines starting with 'Diag:', at most 200 per game start). For troubleshooting; harmless otherwise. " +
                "Takes effect at the next game start.");
            CfgSets = Config.Bind("Sets", "Count held cape", true,
                "On: the cape that SeneaL UI holds beside a worn backpack counts for set bonuses (a 4-piece set with a cape " +
                "works while you wear a backpack). Off: as without this mod. Takes effect at the next game start.");

            var harmony = new Harmony(PluginGuid);
            try { QuiverPart.Setup(harmony); }
            catch (Exception e) { Log.LogWarning("Teil K (Koecher) nicht eingerichtet: " + Inner(e)); }
            try { BackpackPart.Setup(); }
            catch (Exception e) { Log.LogWarning("Teil R (Rucksack) nicht eingerichtet: " + Inner(e)); }
            // Nach Teil R: patcht EquipRows.Tick erneut, also erst wenn Zelle 63 in WornCells steht.
            try { Follow.Setup(harmony); }
            catch (Exception e) { Log.LogWarning("Nachzug und Pruefung nicht eingerichtet: " + Inner(e)); }
            try { SetPart.Setup(harmony); }
            catch (Exception e) { Log.LogWarning("Teil S (Satz-Boni) nicht eingerichtet: " + Inner(e)); }
            if (CfgTrace.Value)
            {
                try { Trace.Setup(harmony); }
                catch (Exception e) { Log.LogWarning("Diagnose nicht eingerichtet: " + Inner(e)); }
            }
#if TESTBUILD
            try { SelfTest.Hook(harmony, this); }
            catch (Exception e) { Log.LogWarning("GEARTEST nicht eingerichtet: " + Inner(e)); }
#endif
        }

        void Update()
        {
            QuiverPart.Tick();
            BackpackPart.Tick();
            SetPart.Tick();
            Trace.Tick();
        }

        // 1.0.4: Hat SeneaL PoV Bridge (ab 4.9.0, Teil CapeSlotFixes) an dieser Methode schon ihre Fassung eingehaengt?
        internal const string BridgeCapeFixes = "SeneaLUI.PovSkills.CapeSlotFixes";
        internal static bool BridgeHas(MethodBase m, bool prefix)
        {
            if (m == null) return false;
            Patches info = Harmony.GetPatchInfo(m);
            if (info == null) return false;
            foreach (Patch x in (prefix ? info.Prefixes : info.Postfixes))
            {
                if (x.PatchMethod != null && x.PatchMethod.DeclaringType != null && x.PatchMethod.DeclaringType.FullName == BridgeCapeFixes) return true;
            }
            return false;
        }

        internal static string Inner(Exception e)
        {
            Exception x = e is TargetInvocationException && e.InnerException != null ? e.InnerException : e;
            return x.GetType().Name + ": " + x.Message;
        }

        internal static string NameOf(ItemDrop.ItemData item)
        {
            if (item == null) return "-";
            if (item.m_dropPrefab != null) return item.m_dropPrefab.name;
            return item.m_shared != null ? item.m_shared.m_name : "?";
        }
    }

    // ---------------------------------------------------------------------------------------------------------------
    // Teil K: ein Koecher-Feld fuer alle Koecher.
    // ---------------------------------------------------------------------------------------------------------------
    static class QuiverPart
    {
        internal static readonly string[] HunterQuivers =
        {
            "ArmorForestSentinelQuiver_DO", "ArmorFrostpeakHarrierQuiver_DO", "ArmorGoldenStriderQuiver_DO",
            "ArmorNocturneArrowQuiver_DO", "ArmorSapphireFalconQuiver_DO", "ArmorAshenExileQuiver_DO",
            "ArmorGraveMercenaryQuiver_DO", "ArmorDreadRenegadeQuiver_DO", "ArmorDemonHunterQuiver_DO"
        };
        static readonly HashSet<string> hunterSet = new HashSet<string>(HunterQuivers);
        const int ArrowSlots = 3;
        const string HunterSlotOwner = "AzuEPI.emulated";
        const string HunterSlotId = "$quiver_DO";

        static bool on;
        static Func<ItemDrop.ItemData, bool, int> capacity;
        static FieldInfo isLoading;
        static MethodInfo findSlot;
        static PropertyInfo visibleProp;
        static MethodInfo gridPosition;
        static readonly Func<bool> hidden = Hidden;
        static bool hiddenLogged;
        static float nextHideCheck;
        static float resolveAt = -1f;
        static bool busy;
        static FieldInfo heldF;
        static bool guardOn, warnedHeld, bothOk;

        internal static void Setup(Harmony h)
        {
            ManualLogSource log = PoVGearSlotsPlugin.Log;
            if (!PoVGearSlotsPlugin.CfgQuiver.Value) { log.LogInfo("Teil K (Koecher) ist per Config aus."); return; }
            if (!Chainloader.PluginInfos.ContainsKey(PoVGearSlotsPlugin.HunterGuid))
            {
                log.LogInfo("Hunter_Legacy ist nicht geladen: Teil K (Koecher) hat nichts zu tun.");
                return;
            }
            // Eigener Versuch: der Umhang-Schutz braucht PoVs Koecher-API nicht.
            try { GuardCape(h); }
            catch (Exception e) { log.LogWarning("Teil K: Umhang-Schutz nicht eingerichtet: " + PoVGearSlotsPlugin.Inner(e)); }

            Type api = AccessTools.TypeByName("PassiveTree.Gear.EquipmentApi");
            MethodInfo reg = api == null ? null : AccessTools.Method(api, "RegisterQuiver", new[]
            {
                typeof(string), typeof(int), typeof(Func<Player, ItemDrop.ItemData, bool>),
                typeof(Action<Player, ItemDrop.ItemData>), typeof(Func<Player, ItemDrop.ItemData, bool>)
            });
            MethodInfo cap = api == null ? null : AccessTools.Method(api, "Capacity", new[] { typeof(ItemDrop.ItemData), typeof(bool) });
            MethodInfo equipItem = AccessTools.Method(typeof(Humanoid), "EquipItem", new[] { typeof(ItemDrop.ItemData), typeof(bool) });
            MethodInfo onSpawned = AccessTools.Method(typeof(Player), "OnSpawned", new[] { typeof(bool) });
            if (reg == null || !reg.IsStatic || cap == null || !cap.IsStatic || cap.ReturnType != typeof(int) ||
                equipItem == null || onSpawned == null)
            {
                log.LogWarning("Path of Valheiman hat EquipmentApi.RegisterQuiver/Capacity nicht mehr (anderes Update?). " +
                               "Teil K (Koecher) bleibt aus, alles wie ohne dieses Plugin.");
                return;
            }
            capacity = (Func<ItemDrop.ItemData, bool, int>)Delegate.CreateDelegate(typeof(Func<ItemDrop.ItemData, bool, int>), cap);
            isLoading = AccessTools.Field(typeof(Player), "m_isLoading");

            Type slots = AccessTools.TypeByName("SeneaL.API.CustomSlots");
            if (slots != null) findSlot = AccessTools.Method(slots, "Find", new[] { typeof(string), typeof(string) });
            Type equipment = AccessTools.TypeByName("Valheiman.Api.Equipment");
            if (equipment != null) gridPosition = AccessTools.Method(equipment, "GridPosition", new[] { typeof(Player), typeof(string) });

            var equip = new Func<Player, ItemDrop.ItemData, bool>(Equip);
            var unequip = new Action<Player, ItemDrop.ItemData>(Unequip);
            var isEquipped = new Func<Player, ItemDrop.ItemData, bool>(IsEquipped);
            for (int n = 0; n < HunterQuivers.Length; n++)
                reg.Invoke(null, new object[] { HunterQuivers[n], ArrowSlots, equip, unequip, isEquipped });

            h.Patch(equipItem, null, new HarmonyMethod(typeof(QuiverPart), "EquipPostfix"));
            h.Patch(onSpawned, null, new HarmonyMethod(typeof(QuiverPart), "SpawnedPostfix"));
            on = true;
            log.LogInfo("Teil K: " + HunterQuivers.Length + " Hunter_Legacy-Koecher in PoVs Koecher-Zelle angemeldet (je " +
                        ArrowSlots + " Pfeilzellen).");
            if (findSlot == null)
                log.LogWarning("SeneaL API (CustomSlots.Find) nicht gefunden: Hunters eigenes Koecher-Feld bleibt sichtbar.");
        }

        static bool Equip(Player p, ItemDrop.ItemData item)
        {
            if (p == null || item == null) return false;
            if (p.IsItemEquiped(item)) return true;
            return p.EquipItem(item, true);
        }

        static void Unequip(Player p, ItemDrop.ItemData item)
        {
            if (p != null && item != null && p.IsItemEquiped(item)) p.UnequipItem(item, true);
        }

        static bool IsEquipped(Player p, ItemDrop.ItemData item)
        {
            return p != null && item != null && p.IsItemEquiped(item);
        }

        static bool Hidden() { return false; }

        internal static bool On { get { return on; } }

        // SeneaL UIs CapeSlot haelt neben einem getragenen Rucksack jedes Schulter-Item (Typ 17), das kein Rucksack ist, als
        // Umhang. Die Hunter-Koecher sind Typ 17: ohne diesen Schutz verdraengt ein angelegter Koecher den gehaltenen Umhang.
        static void GuardCape(Harmony h)
        {
            ManualLogSource log = PoVGearSlotsPlugin.Log;
            Type capeSlot = AccessTools.TypeByName("SeneaLUI.Mods.CapeSlot");
            if (capeSlot == null) return;
            MethodInfo isCape = AccessTools.Method(capeSlot, "IsCape", new[] { typeof(ItemDrop.ItemData) });
            if (isCape == null || !isCape.IsStatic || isCape.ReturnType != typeof(bool))
            {
                log.LogWarning("Teil K: SeneaL UI hat CapeSlot.IsCape nicht mehr (anderes Update?). Umhang-Schutz aus: ein Koecher kann " +
                               "den Umhang neben dem Rucksack verdraengen.");
                return;
            }
            heldF = AccessTools.Field(capeSlot, "Item");
            if (PoVGearSlotsPlugin.BridgeHas(isCape, true))
            {
                guardOn = true; // die Pruefung im Log bleibt
                log.LogInfo("Teil K: Umhang-Schutz kommt von SeneaL PoV Bridge (CapeSlotFixes), die eigene Fassung bleibt aus.");
                return;
            }
            h.Patch(isCape, new HarmonyMethod(typeof(QuiverPart), "IsCapePrefix"));
            guardOn = true;
            log.LogInfo("Teil K: Umhang-Schutz an: SeneaL UI haelt keinen Koecher mehr als Umhang neben dem Rucksack.");
        }

        static bool IsCapePrefix(ItemDrop.ItemData item, ref bool __result)
        {
            if (!IsQuiverItem(item)) return true;
            __result = false;
            return false;
        }

        // Hunter-Koecher nach Prefab-Namen (auch ohne PoV-Anmeldung) oder alles, was bei PoV Pfeilzellen hat.
        internal static bool IsQuiverItem(ItemDrop.ItemData item)
        {
            if (item == null) return false;
            if (item.m_dropPrefab != null && hunterSet.Contains(item.m_dropPrefab.name)) return true;
            return IsQuiver(item);
        }

        // Pruefung fuer das Log: haelt SeneaL einen Koecher als Umhang (Fehler), oder sind Umhang und Koecher zusammen an (ok)?
        internal static void CheckCape(Player p)
        {
            if (!guardOn || heldF == null || p == null) return;
            ItemDrop.ItemData held = heldF.GetValue(null) as ItemDrop.ItemData;
            if (held != null && IsQuiverItem(held))
            {
                if (!warnedHeld)
                {
                    warnedHeld = true;
                    PoVGearSlotsPlugin.Log.LogWarning("Teil K: Pruefung FEHLER: SeneaL UI haelt den Koecher " + Follow.At(held) + " als Umhang.");
                }
                return;
            }
            if (bothOk) return;
            ItemDrop.ItemData cape = held != null && p.IsItemEquiped(held) ? held : BackpackPart.WornCape(p);
            ItemDrop.ItemData q = cape == null ? null : WornHunterQuiver(p);
            if (q == null) return;
            bothOk = true;
            PoVGearSlotsPlugin.Log.LogInfo("Teil K: Pruefung ok: Umhang " + Follow.At(cape) + " und Koecher " + Follow.At(q) + " sind zusammen angelegt.");
        }

        // Der angelegte Hunter-Koecher (es ist immer nur einer angelegt), sonst null.
        internal static ItemDrop.ItemData WornHunterQuiver(Player p)
        {
            Inventory inv = p == null ? null : p.GetInventory();
            if (inv == null) return null;
            List<ItemDrop.ItemData> all = inv.GetAllItems();
            for (int n = 0; n < all.Count; n++)
            {
                ItemDrop.ItemData it = all[n];
                if (it != null && it.m_dropPrefab != null && hunterSet.Contains(it.m_dropPrefab.name) && p.IsItemEquiped(it)) return it;
            }
            return null;
        }

        internal static bool IsQuiver(ItemDrop.ItemData item)
        {
            if (item == null || capacity == null) return false;
            try { return capacity(item, false) > 0; }
            catch (Exception) { return false; }
        }

        static bool Loading(Player p)
        {
            if (isLoading == null) return false;
            try { return (bool)isLoading.GetValue(p); }
            catch (Exception) { return false; }
        }

        static void EquipPostfix(Humanoid __instance, ItemDrop.ItemData item, bool __result)
        {
            if (!on || busy || !__result || item == null) return;
            Player p = __instance as Player;
            if (p == null || p != Player.m_localPlayer || Loading(p)) return;
            if (!IsQuiver(item) || !p.IsItemEquiped(item)) return;
            KeepOnly(p, item, "zuletzt angelegt");
        }

        static void SpawnedPostfix(Player __instance)
        {
            if (on && __instance != null && __instance == Player.m_localPlayer) resolveAt = Time.time + 3f;
        }

        internal static void Tick()
        {
            if (!on) return;
            float now = Time.time;
            if (findSlot != null && now >= nextHideCheck)
            {
                nextHideCheck = now + (hiddenLogged ? 10f : 2f);
                TryHide();
            }
            if (resolveAt >= 0f && now >= resolveAt)
            {
                resolveAt = -1f;
                Player p = Player.m_localPlayer;
                if (p != null) ResolveAfterLogin(p);
            }
        }

        static List<ItemDrop.ItemData> WornQuivers(Player p, ItemDrop.ItemData except)
        {
            List<ItemDrop.ItemData> worn = new List<ItemDrop.ItemData>();
            Inventory inv = p.GetInventory();
            if (inv == null) return worn;
            List<ItemDrop.ItemData> all = inv.GetAllItems();
            for (int n = 0; n < all.Count; n++)
            {
                ItemDrop.ItemData it = all[n];
                if (it != null && it != except && IsQuiver(it) && p.IsItemEquiped(it)) worn.Add(it);
            }
            return worn;
        }

        static void KeepOnly(Player p, ItemDrop.ItemData keep, string why)
        {
            busy = true;
            try
            {
                List<ItemDrop.ItemData> off = WornQuivers(p, keep);
                for (int n = 0; n < off.Count; n++)
                {
                    p.UnequipItem(off[n], false);
                    PoVGearSlotsPlugin.Log.LogInfo("Teil K: zweiter Koecher abgelegt (" + PoVGearSlotsPlugin.NameOf(off[n]) + "), " +
                                                  PoVGearSlotsPlugin.NameOf(keep) + " bleibt (" + why + ").");
                }
            }
            catch (Exception e) { PoVGearSlotsPlugin.Log.LogWarning("Teil K: Koecher ablegen fehlgeschlagen: " + PoVGearSlotsPlugin.Inner(e)); }
            finally { busy = false; }
        }

        static void ResolveAfterLogin(Player p)
        {
            List<ItemDrop.ItemData> worn = WornQuivers(p, null);
            if (worn.Count < 2) return;
            ItemDrop.ItemData keep = null;
            if (gridPosition != null)
            {
                try
                {
                    Vector2i cell = (Vector2i)gridPosition.Invoke(null, new object[] { p, "quiver" });
                    for (int n = 0; n < worn.Count && keep == null; n++)
                        if (worn[n].m_gridPos.x == cell.x && worn[n].m_gridPos.y == cell.y) keep = worn[n];
                }
                catch (Exception) { keep = null; }
            }
            if (keep == null) keep = worn[0];
            KeepOnly(p, keep, "lag nach dem Einloggen in der Koecher-Zelle");
        }

        static void TryHide()
        {
            try
            {
                object def = findSlot.Invoke(null, new object[] { HunterSlotOwner, HunterSlotId });
                if (def == null) return;
                if (visibleProp == null) visibleProp = def.GetType().GetProperty("Visible");
                if (visibleProp == null || !visibleProp.CanWrite || !visibleProp.CanRead)
                {
                    findSlot = null;
                    PoVGearSlotsPlugin.Log.LogWarning("SeneaL API: SlotDef.Visible fehlt, Hunters eigenes Koecher-Feld bleibt sichtbar.");
                    return;
                }
                if (ReferenceEquals(visibleProp.GetValue(def, null), hidden)) return;
                visibleProp.SetValue(def, hidden, null);
                if (!hiddenLogged)
                {
                    hiddenLogged = true;
                    PoVGearSlotsPlugin.Log.LogInfo("Teil K: Hunters eigenes Koecher-Feld (" + HunterSlotId + ") in SeneaL ausgeblendet.");
                }
            }
            catch (Exception e)
            {
                findSlot = null;
                PoVGearSlotsPlugin.Log.LogWarning("SeneaL API: Hunters Koecher-Feld nicht ausgeblendet: " + PoVGearSlotsPlugin.Inner(e));
            }
        }
    }

    // ---------------------------------------------------------------------------------------------------------------
    // Teil R: eigene Rucksack-Zelle, Umhang-Zelle nur fuer Umhaenge.
    // ---------------------------------------------------------------------------------------------------------------
    static class BackpackPart
    {
        const int Backpack = 63;
        const int Cape = 3;
        const int LastPovSlot = 62;
        const string CellTag = "valheiman.equipment.v1.cell";

        static bool ok;
        static object slot63;
        static MethodInfo assignM, clearM, markM, changedM;
        static Func<Inventory, bool> owns;
        static Func<Inventory, int> visible;
        static Func<Inventory, Vector2i> freeCell;
        static Func<bool> povGearOwns, seneaLBackpackSlot;
        static Func<ItemDrop.ItemData, bool> abIsBackpack;
        static FieldInfo capeItemF, capeOwnerF, cellAtDeathF;
        static FieldInfo shoulderF;
        static Type azuSlotType;
        static FieldInfo fIndex, fName, fOriginal, fQuick, fEquip, fCustom, fGrid, fLinear, fItem, fOccupied, fKind, fPov,
                         fKindIndex, fOur, fQuickIndex, fClosed;
        static readonly object[] noArgs = new object[0];
        static float nextCleanup, nextState;
        static string lastState;
        static bool warnedFull;
        static bool seen63, checkDone;
        static float activeSince = -1f;

        internal static bool Ok { get { return ok; } }
        internal static bool Seen63 { get { return seen63; } }

        internal static void Setup()
        {
            ManualLogSource log = PoVGearSlotsPlugin.Log;
            if (!Chainloader.PluginInfos.ContainsKey(PoVGearSlotsPlugin.AbGuid))
            {
                log.LogInfo("AdventureBackpacks ist nicht geladen: Teil R (Rucksack) hat nichts zu tun.");
                return;
            }
            if (!Chainloader.PluginInfos.ContainsKey(PoVGearSlotsPlugin.SeneaLUiGuid))
            {
                log.LogInfo("SeneaL UI ist nicht geladen: Teil R (Rucksack) bleibt aus, die Zelle braeuchte SeneaLs Puppe.");
                return;
            }

            var missing = new List<string>();
            Type slotType = Need("PassiveTree.Gear.Slot", missing);
            Type state = Need("PassiveTree.Gear.State", missing);
            Type rows = Need("PassiveTree.Gear.EquipRows", missing);
            Type death = Need("PassiveTree.Gear.Death", missing);
            Type words = Need("PassiveTree.Gear.Words", missing);
            Type povGear = Need("SeneaLUI.Mods.PovGear", missing);
            Type backpacks = Need("SeneaLUI.Mods.Backpacks", missing);
            Type capeSlot = Need("SeneaLUI.Mods.CapeSlot", missing);
            azuSlotType = Need("SeneaLUI.Mods.AzuSlot", missing);
            Type abapi = Need("AdventureBackpacks.API.ABAPI", missing);
            if (missing.Count > 0) { Off("Typen fehlen: " + string.Join(", ", missing.ToArray())); return; }

            int max = 0;
            foreach (object v in Enum.GetValues(slotType)) max = Math.Max(max, Convert.ToInt32(v));
            if (max != LastPovSlot) { Off("PoVs Zellen reichen jetzt bis " + max + " statt " + LastPovSlot + ", Zelle 63 waere nicht mehr frei"); return; }
            slot63 = Enum.ToObject(slotType, Backpack);

            MethodInfo accepts = M(state, "Accepts", missing, slotType, typeof(ItemDrop.ItemData));
            MethodInfo item = M(state, "Item", missing, typeof(Player), slotType);
            MethodInfo enabled = M(state, "Enabled", missing, typeof(Player), slotType);
            assignM = M(state, "Assign", missing, typeof(Player), slotType, typeof(ItemDrop.ItemData));
            clearM = M(state, "Clear", missing, typeof(Player), slotType);
            MethodInfo wanted = M(rows, "Wanted", missing, typeof(Player), slotType);
            MethodInfo isEquipCell = M(rows, "IsEquipCell", missing, slotType);
            MethodInfo tick = M(rows, "Tick", missing, typeof(Player));
            MethodInfo ownsM = M(rows, "Owns", missing, typeof(Inventory));
            MethodInfo visibleM = M(rows, "Visible", missing, typeof(Inventory));
            MethodInfo freeCellM = M(rows, "FreeCell", missing, typeof(Inventory));
            MethodInfo tag = M(death, "Tag", missing, typeof(Player));
            MethodInfo wordsGet = M(words, "Get", missing, typeof(string));
            MethodInfo read = Named(povGear, "Read", 3, missing);
            MethodInfo hasCell = M(povGear, "HasCell", missing, typeof(int));
            MethodInfo routed = M(povGear, "Routed", missing, typeof(int));
            MethodInfo isOpen = M(povGear, "IsOpen", missing, typeof(Player), typeof(int));
            MethodInfo takeOut = M(povGear, "TakeOut", missing, typeof(Player), typeof(int));
            MethodInfo cell = M(povGear, "Cell", missing, typeof(Inventory), typeof(int));
            MethodInfo sAccepts = M(povGear, "Accepts", missing, typeof(Player), typeof(int), typeof(ItemDrop.ItemData));
            MethodInfo sAssign = M(povGear, "Assign", missing, typeof(Player), typeof(int), typeof(ItemDrop.ItemData));
            MethodInfo ownsGet = Getter(povGear, "Owns", missing);
            MethodInfo slotGet = Getter(backpacks, "Slot", missing);
            MethodInfo isBackpack = M(abapi, "IsBackpack", missing, typeof(ItemDrop.ItemData));
            changedM = M(typeof(Inventory), "Changed", missing, typeof(bool), typeof(bool));
            capeItemF = F(capeSlot, "Item", missing);
            capeOwnerF = F(capeSlot, "_owner", missing);
            cellAtDeathF = F(death, "cellAtDeath", missing);
            FieldInfo wornCells = F(rows, "WornCells", missing);
            FieldInfo deathCells = F(death, "wornCells", missing);
            fIndex = F(azuSlotType, "Index", missing); fName = F(azuSlotType, "Name", missing);
            fOriginal = F(azuSlotType, "Original", missing); fQuick = F(azuSlotType, "Quick", missing);
            fEquip = F(azuSlotType, "Equip", missing); fCustom = F(azuSlotType, "Custom", missing);
            fGrid = F(azuSlotType, "Grid", missing); fLinear = F(azuSlotType, "Linear", missing);
            fItem = F(azuSlotType, "Item", missing); fOccupied = F(azuSlotType, "Occupied", missing);
            fKind = F(azuSlotType, "Kind", missing); fPov = F(azuSlotType, "Pov", missing);
            fKindIndex = F(azuSlotType, "KindIndex", missing); fOur = F(azuSlotType, "Our", missing);
            fQuickIndex = F(azuSlotType, "QuickIndex", missing); fClosed = F(azuSlotType, "Closed", missing);
            shoulderF = F(typeof(Humanoid), "m_shoulderItem", missing);
            if (missing.Count > 0) { Off("Stellen fehlen: " + string.Join(", ", missing.ToArray())); return; }

            Type pov = AccessTools.TypeByName("Valheiman.Api.Pov");
            if (pov != null) markM = AccessTools.Method(pov, "Mark", new[] { typeof(string) });

            try
            {
                owns = (Func<Inventory, bool>)Delegate.CreateDelegate(typeof(Func<Inventory, bool>), ownsM);
                visible = (Func<Inventory, int>)Delegate.CreateDelegate(typeof(Func<Inventory, int>), visibleM);
                freeCell = (Func<Inventory, Vector2i>)Delegate.CreateDelegate(typeof(Func<Inventory, Vector2i>), freeCellM);
                povGearOwns = (Func<bool>)Delegate.CreateDelegate(typeof(Func<bool>), ownsGet);
                seneaLBackpackSlot = (Func<bool>)Delegate.CreateDelegate(typeof(Func<bool>), slotGet);
                abIsBackpack = (Func<ItemDrop.ItemData, bool>)Delegate.CreateDelegate(typeof(Func<ItemDrop.ItemData, bool>), isBackpack);
            }
            catch (Exception e) { Off("Signaturen passen nicht: " + PoVGearSlotsPlugin.Inner(e)); return; }

            // Erst Zelle 63 in die Listen, dann patchen: Harmony uebersetzt eine gepatchte Methode beim Patchen, und Monos JIT
            // friert dabei static readonly-Felder wie EquipRows.WornCells als Konstante ein (1.0.0: Tick sah Zelle 63 nie).
            Array oldWorn = (Array)wornCells.GetValue(null);
            Array oldDeath = (Array)deathCells.GetValue(null);
            Insert(wornCells, slotType, Cape);
            Insert(deathCells, slotType, -1);
            // Eigene Harmony-Kennung, damit ein Fehler mitten im Patchen nur Teil R zuruecknimmt.
            var h = new Harmony(PoVGearSlotsPlugin.PluginGuid + ".backpack");
            try
            {
                Type me = typeof(BackpackPart);
                h.Patch(accepts, null, new HarmonyMethod(me, "AcceptsPostfix"));
                h.Patch(item, null, new HarmonyMethod(me, "ItemPostfix"));
                h.Patch(enabled, null, new HarmonyMethod(me, "EnabledPostfix"));
                h.Patch(wanted, null, new HarmonyMethod(me, "WantedPostfix"));
                h.Patch(isEquipCell, null, new HarmonyMethod(me, "IsEquipCellPostfix"));
                h.Patch(tick, new HarmonyMethod(me, "TickPrefix"));
                h.Patch(wordsGet, new HarmonyMethod(me, "WordsPrefix"));
                h.Patch(tag, null, new HarmonyMethod(me, "TagPostfix"));
                h.Patch(read, null, new HarmonyMethod(me, "ReadPostfix"));
                h.Patch(hasCell, new HarmonyMethod(me, "HasCellPrefix"));
                h.Patch(routed, new HarmonyMethod(me, "HasCellPrefix"));
                h.Patch(isOpen, new HarmonyMethod(me, "IsOpenPrefix"));
                h.Patch(takeOut, new HarmonyMethod(me, "TakeOutPrefix"));
                h.Patch(cell, new HarmonyMethod(me, "CellPrefix"));
                h.Patch(sAccepts, new HarmonyMethod(me, "SAcceptsPrefix"));
                h.Patch(sAssign, new HarmonyMethod(me, "SAssignPrefix"));
            }
            catch (Exception e)
            {
                try { h.UnpatchSelf(); }
                catch (Exception) { }
                wornCells.SetValue(null, oldWorn);
                deathCells.SetValue(null, oldDeath);
                Off("Patchen fehlgeschlagen (" + PoVGearSlotsPlugin.Inner(e) + "), zurueckgenommen");
                return;
            }
            ok = true;
            log.LogInfo("Teil R: Rucksack-Zelle 63 eingerichtet (PoV-Zellen 0-62 unveraendert, Umhang-Zelle nur fuer Umhaenge, " +
                        "wenn aktiv). WornCells = " + List(wornCells) + ". Config [Backpack] Enabled = " +
                        PoVGearSlotsPlugin.CfgBackpack.Value + ".");
        }

        static string List(FieldInfo field)
        {
            Array a = field.GetValue(null) as Array;
            if (a == null) return "?";
            var parts = new List<string>();
            foreach (object v in a) parts.Add(Convert.ToInt32(v).ToString());
            return string.Join(",", parts.ToArray());
        }

        // -- Einrichtung ---------------------------------------------------------------------------------------------

        static void Off(string why)
        {
            PoVGearSlotsPlugin.Log.LogWarning("Teil R (Rucksack) bleibt aus, " + why + ". Rucksack und Umhang teilen sich die Umhang-Zelle wie bisher.");
        }

        static Type Need(string name, List<string> missing)
        {
            Type t = AccessTools.TypeByName(name);
            if (t == null) missing.Add(name);
            return t;
        }

        static MethodInfo M(Type t, string name, List<string> missing, params Type[] args)
        {
            MethodInfo m = t == null ? null : AccessTools.Method(t, name, args);
            if (m == null) missing.Add((t == null ? "?" : t.Name) + "." + name);
            return m;
        }

        static MethodInfo Named(Type t, string name, int parameters, List<string> missing)
        {
            MethodInfo found = null;
            if (t != null)
                foreach (MethodInfo m in t.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
                    if (m.Name == name && m.GetParameters().Length == parameters && m.ReturnType == typeof(int)) found = m;
            if (found == null) missing.Add((t == null ? "?" : t.Name) + "." + name);
            return found;
        }

        static MethodInfo Getter(Type t, string name, List<string> missing)
        {
            MethodInfo m = t == null ? null : AccessTools.PropertyGetter(t, name);
            if (m == null || !m.IsStatic || m.ReturnType != typeof(bool)) { missing.Add((t == null ? "?" : t.Name) + "." + name); return null; }
            return m;
        }

        static FieldInfo F(Type t, string name, List<string> missing)
        {
            FieldInfo f = t == null ? null : AccessTools.Field(t, name);
            if (f == null) missing.Add((t == null ? "?" : t.Name) + "." + name);
            return f;
        }

        // Haengt Zelle 63 an ein statisches Slot[]-Feld an (vor "before", sonst ans Ende).
        static void Insert(FieldInfo field, Type slotType, int before)
        {
            Array old = (Array)field.GetValue(null);
            foreach (object v in old) if (Convert.ToInt32(v) == Backpack) return;
            Array neu = Array.CreateInstance(slotType, old.Length + 1);
            int at = old.Length;
            if (before >= 0)
                for (int n = 0; n < old.Length; n++)
                    if (Convert.ToInt32(old.GetValue(n)) == before) { at = n; break; }
            int k = 0;
            for (int n = 0; n <= old.Length; n++)
            {
                if (n == at) neu.SetValue(slot63, n);
                else neu.SetValue(old.GetValue(k++), n);
            }
            field.SetValue(null, neu);
        }

        // -- Zustand -------------------------------------------------------------------------------------------------

        static bool Global()
        {
            if (!ok || !PoVGearSlotsPlugin.CfgBackpack.Value) return false;
            try { return povGearOwns() && seneaLBackpackSlot(); }
            catch (Exception) { return false; }
        }

        static bool Active(Player p)
        {
            if (p == null || !Global()) return false;
            Inventory inv = p.GetInventory();
            if (inv == null) return false;
            try
            {
                if (!owns(inv)) return false;
                return Pos63(inv).y < inv.GetHeight();
            }
            catch (Exception) { return false; }
        }

        static Vector2i Pos63(Inventory inv)
        {
            int w = Math.Max(1, inv.GetWidth());
            return new Vector2i(Backpack % w, visible(inv) + Backpack / w);
        }

        static bool IsPack(ItemDrop.ItemData item)
        {
            if (item == null) return false;
            try { return abIsBackpack(item); }
            catch (Exception) { return false; }
        }

        static ItemDrop.ItemData Shoulder(Player p)
        {
            return shoulderF.GetValue(p) as ItemDrop.ItemData;
        }

        static ItemDrop.ItemData WornPack(Player p)
        {
            ItemDrop.ItemData s = Shoulder(p);
            return s != null && IsPack(s) && p.GetInventory().ContainsItem(s) ? s : null;
        }

        // Fuer die Pruefung in Teil K: der Umhang als Schulter-Item (ohne Rucksack), sonst null.
        internal static ItemDrop.ItemData WornCape(Player p)
        {
            if (!ok || p == null) return null;
            ItemDrop.ItemData s = Shoulder(p);
            if (s == null || s.m_shared == null || s.m_shared.m_itemType != ItemDrop.ItemData.ItemType.Shoulder) return null;
            return IsPack(s) || QuiverPart.IsQuiverItem(s) ? null : s;
        }

        static ItemDrop.ItemData HeldCape(Player p)
        {
            ItemDrop.ItemData it = capeItemF.GetValue(null) as ItemDrop.ItemData;
            if (it == null || !ReferenceEquals(capeOwnerF.GetValue(null), p)) return null;
            // Ein gehaltener Koecher ist kein Umhang: die Umhang-Zelle holt ihn nie (sonst zerren Zelle 3 und 7 an ihm).
            if (QuiverPart.IsQuiverItem(it)) return null;
            return p.GetInventory().ContainsItem(it) ? it : null;
        }

        static string Word()
        {
            string lang = Localization.instance != null ? Localization.instance.GetSelectedLanguage() : "English";
            return lang == "German" ? "Rucksack" : "Backpack";
        }

        static void Mark()
        {
            if (markM == null) return;
            try { markM.Invoke(null, new object[] { "equipment" }); }
            catch (Exception) { markM = null; }
        }

        internal static void Tick()
        {
            if (!ok) return;
            float now = Time.time;
            if (now < nextState) return;
            nextState = now + 2f;
            Player p = Player.m_localPlayer;
            if (p == null) return;
            string s;
            if (!PoVGearSlotsPlugin.CfgBackpack.Value) s = "aus (Config [Backpack] Enabled = false)";
            else if (!SafeCall(povGearOwns)) s = "aus (SeneaL UI zeichnet PoVs Zellen gerade nicht)";
            else if (!SafeCall(seneaLBackpackSlot)) s = "aus (SeneaL UI [Slots] Backpack ist aus)";
            else if (!Active(p)) s = "aus (PoVs Ausruestungsreihen haengen nicht am Inventar)";
            else s = "aktiv";
            if (s == lastState) return;
            lastState = s;
            PoVGearSlotsPlugin.Log.LogInfo("Teil R: Rucksack-Zelle " + s + ".");
        }

        static bool SafeCall(Func<bool> f)
        {
            try { return f(); }
            catch (Exception) { return false; }
        }

        // -- PoV -----------------------------------------------------------------------------------------------------

        static void AcceptsPostfix(int slot, ItemDrop.ItemData item, ref bool __result)
        {
            if (slot == Backpack) { __result = item != null && Global() && IsPack(item); return; }
            if (slot == Cape && __result && item != null && IsPack(item) && Global()) __result = false;
        }

        static void ItemPostfix(Player p, int slot, ref ItemDrop.ItemData __result)
        {
            Route(p, slot, ref __result);
        }

        static void WantedPostfix(Player p, int slot, ref ItemDrop.ItemData __result)
        {
            if (slot == Backpack && Follow.InTick) seen63 = true;
            Route(p, slot, ref __result);
        }

        internal static ItemDrop.ItemData ActivePack(Player p)
        {
            return Active(p) ? WornPack(p) : null;
        }

        // Pruefung nach jedem Tick bis zum ersten Ergebnis: fragt PoVs EquipRows.Tick Zelle 63 ab (EquipRows.Wanted(63))?
        internal static void AfterTick(Player p)
        {
            if (!ok || checkDone) return;
            if (!Active(p)) { activeSince = -1f; return; }
            float now = Time.time;
            if (activeSince < 0f) activeSince = now;
            if (seen63)
            {
                checkDone = true;
                PoVGearSlotsPlugin.Log.LogInfo("Teil R: Pruefung ok: PoVs EquipRows.Tick bearbeitet die Rucksack-Zelle 63.");
            }
            else if (now - activeSince > 20f)
            {
                checkDone = true;
                PoVGearSlotsPlugin.Log.LogWarning("Teil R: Pruefung FEHLER: PoVs EquipRows.Tick fragt die Rucksack-Zelle 63 seit 20 s nicht ab. " +
                                                  "Der Nachzug legt den Rucksack trotzdem hinein (Zeilen 'Nachzug').");
            }
        }

        static void Route(Player p, int slot, ref ItemDrop.ItemData result)
        {
            if (slot == Backpack) { result = Active(p) ? WornPack(p) : null; return; }
            if (slot == Cape && result != null && IsPack(result) && Active(p)) result = HeldCape(p);
        }

        static void EnabledPostfix(Player p, int slot, ref bool __result)
        {
            if (slot == Backpack) __result = Active(p);
        }

        static void IsEquipCellPostfix(int slot, ref bool __result)
        {
            if (slot == Backpack) __result = Global();
        }

        static bool WordsPrefix(string key, ref string __result)
        {
            if (key != "63") return true;
            __result = Word();
            return false;
        }

        static void TagPostfix(Player p)
        {
            try
            {
                if (!Active(p)) return;
                Inventory inv = p.GetInventory();
                Vector2i at = Pos63(inv);
                ItemDrop.ItemData it = inv.GetItemAt(at.x, at.y);
                if (it == null) return;
                it.m_customData[CellTag] = Backpack.ToString();
                IDictionary d = cellAtDeathF.GetValue(null) as IDictionary;
                if (d != null) d[it] = slot63;
            }
            catch (Exception e) { PoVGearSlotsPlugin.Log.LogWarning("Teil R: Rucksack-Zelle beim Tod nicht gemerkt: " + PoVGearSlotsPlugin.Inner(e)); }
        }

        // Aus: Was auf Position 63 liegt, kommt in den Beutel. Den getragenen Rucksack holt PoVs Tick selbst in die
        // Umhang-Zelle (die tauscht dabei den Umhang hierher; der kommt im naechsten Durchgang in den Beutel).
        static void TickPrefix(Player p)
        {
            if (!ok || p == null || p != Player.m_localPlayer || Global()) return;
            float now = Time.time;
            if (now < nextCleanup) return;
            nextCleanup = now + 1f;
            try
            {
                Inventory inv = p.GetInventory();
                if (inv == null || !owns(inv)) return;
                Vector2i at = Pos63(inv);
                if (at.y >= inv.GetHeight()) return;
                ItemDrop.ItemData it = inv.GetItemAt(at.x, at.y);
                if (it == null || it == Shoulder(p)) return;
                Vector2i free = freeCell(inv);
                if (free.x < 0)
                {
                    if (!warnedFull)
                    {
                        warnedFull = true;
                        PoVGearSlotsPlugin.Log.LogWarning("Teil R aus: " + PoVGearSlotsPlugin.NameOf(it) +
                            " liegt noch in der Rucksack-Zelle, der Beutel ist voll. Bitte Platz schaffen.");
                    }
                    return;
                }
                warnedFull = false;
                it.m_gridPos = free;
                changedM.Invoke(inv, new object[] { false, false });
                PoVGearSlotsPlugin.Log.LogInfo("Teil R aus: " + PoVGearSlotsPlugin.NameOf(it) + " aus der Rucksack-Zelle in den Beutel gelegt.");
            }
            catch (Exception e) { PoVGearSlotsPlugin.Log.LogWarning("Teil R: Aufraeumen fehlgeschlagen: " + PoVGearSlotsPlugin.Inner(e)); }
        }

        // -- SeneaL UI (wie SeneaLUI.PovSkills.NewCells) -------------------------------------------------------------

        static void ReadPostfix(Player player, object into, object pool, ref int __result)
        {
            if (__result == 0 || player == null || !Active(player)) return;
            try
            {
                IList list = into as IList;
                IList slots = pool as IList;
                if (list == null || slots == null) return;
                for (int n = 0; n < list.Count; n++)
                    if (list[n] != null && Convert.ToInt32(fPov.GetValue(list[n])) == Backpack) return;
                Inventory inv = player.GetInventory();
                Vector2i at = Pos63(inv);
                int used = __result;
                if (slots.Count <= used) slots.Add(Activator.CreateInstance(azuSlotType));
                object s = slots[used];
                ItemDrop.ItemData it = inv.GetItemAt(at.x, at.y);
                fIndex.SetValue(s, Backpack);
                fName.SetValue(s, Word());
                fOriginal.SetValue(s, "Backpack");
                fQuick.SetValue(s, false);
                fEquip.SetValue(s, true);
                fCustom.SetValue(s, false);
                fGrid.SetValue(s, at);
                fLinear.SetValue(s, at.y * inv.GetWidth() + at.x);
                fItem.SetValue(s, it);
                fOccupied.SetValue(s, it != null);
                fKind.SetValue(s, 0);
                fPov.SetValue(s, Backpack);
                fKindIndex.SetValue(s, 0);
                fOur.SetValue(s, 0);
                fQuickIndex.SetValue(s, -1);
                fClosed.SetValue(s, false);
                list.Add(s);
                __result = used + 1;
            }
            catch (Exception e)
            {
                ok = false;
                PoVGearSlotsPlugin.Log.LogWarning("Teil R abgeschaltet, SeneaL UI antwortet anders als erwartet: " + PoVGearSlotsPlugin.Inner(e));
            }
        }

        static bool HasCellPrefix(int slot, ref bool __result)
        {
            if (slot != Backpack || !Active(Player.m_localPlayer)) return true;
            __result = true;
            return false;
        }

        static bool IsOpenPrefix(Player p, int slot, ref bool __result)
        {
            if (slot != Backpack) return true;
            __result = Active(p);
            return false;
        }

        static bool TakeOutPrefix(Player p, int slot, ref bool __result)
        {
            if (slot != Backpack) return true;
            if (Active(p))
            {
                try { clearM.Invoke(null, new object[] { p, slot63 }); Mark(); }
                catch (Exception e) { PoVGearSlotsPlugin.Log.LogWarning("Teil R: Rucksack ablegen fehlgeschlagen: " + PoVGearSlotsPlugin.Inner(e)); }
            }
            __result = p != null;
            return false;
        }

        static bool CellPrefix(Inventory inv, int slot, ref Vector2i __result)
        {
            if (slot != Backpack) return true;
            Player p = Player.m_localPlayer;
            if (p != null && inv != null && p.GetInventory() == inv && Active(p)) __result = Pos63(inv);
            else __result = new Vector2i(-1, -1);
            return false;
        }

        static bool SAcceptsPrefix(Player p, int slot, ItemDrop.ItemData item, ref bool __result)
        {
            if (slot != Backpack) return true;
            __result = item != null && IsPack(item) && Active(p);
            return false;
        }

        static bool SAssignPrefix(Player p, int slot, ItemDrop.ItemData item, ref bool __result)
        {
            if (slot != Backpack) return true;
            __result = false;
            if (item == null || !IsPack(item) || !Active(p)) return false;
            try
            {
                __result = (bool)assignM.Invoke(null, new object[] { p, slot63, item });
                if (__result) Mark();
            }
            catch (Exception e) { PoVGearSlotsPlugin.Log.LogWarning("Teil R: Rucksack anlegen fehlgeschlagen: " + PoVGearSlotsPlugin.Inner(e)); }
            return false;
        }
    }

    // ---------------------------------------------------------------------------------------------------------------
    // Teil S (1.0.3): Satz-Boni mit gehaltenem Umhang. Valheims Humanoid.GetSetCount zaehlt nur die festen Plaetze
    // (Haende, Brust, Beine, Helm, Schulter, Utility, Trinket). Mit getragenem Rucksack ist der Rucksack das Schulter-Item;
    // den Umhang haelt SeneaL UIs CapeSlot (statisch: Item, Besitzer _owner) daneben und zaehlt ihn fuer Saetze nicht. Ein
    // 4er-Satz mit Umhang kam so nur auf 3/4 (Meldung des Nutzers 04.12.2026). Postfix auf GetSetCount: gehoert der
    // gehaltene Umhang diesem Spieler, ist er nicht schon das Schulter-Item und hat er denselben Satznamen, zaehlt er mit.
    // UpdateEquipmentStatusEffects fragt GetSetCount fuer jedes angelegte Satzteil (HaveSetEffect), der Tooltip ebenso.
    // Wechselt der gehaltene Umhang, ruft Tick einmal UpdateEquipmentStatusEffects, damit der Satz-Effekt sofort stimmt.
    // ---------------------------------------------------------------------------------------------------------------
    static class SetPart
    {
        static bool on, warned;
        static FieldInfo itemF, ownerF;
        static FieldInfo shoulderF;
        static MethodInfo updateSe;
        static ItemDrop.ItemData lastHeld;
        static float nextCheck;

        internal static void Setup(Harmony h)
        {
            ManualLogSource log = PoVGearSlotsPlugin.Log;
            if (!PoVGearSlotsPlugin.CfgSets.Value) { log.LogInfo("Teil S (Satz-Boni mit gehaltenem Umhang) ist per Config aus."); return; }
            Type capeSlot = AccessTools.TypeByName("SeneaLUI.Mods.CapeSlot");
            if (capeSlot == null) { log.LogInfo("SeneaL UI ohne CapeSlot: Teil S hat nichts zu tun."); return; }
            itemF = AccessTools.Field(capeSlot, "Item");
            ownerF = AccessTools.Field(capeSlot, "_owner");
            if (itemF == null || !itemF.IsStatic || itemF.FieldType != typeof(ItemDrop.ItemData))
            {
                log.LogWarning("Teil S: SeneaL UI hat CapeSlot.Item nicht mehr (anderes Update?). Satz-Boni zaehlen den gehaltenen Umhang nicht.");
                return;
            }
            if (ownerF != null && (!ownerF.IsStatic || !typeof(Humanoid).IsAssignableFrom(ownerF.FieldType))) ownerF = null;
            shoulderF = AccessTools.Field(typeof(Humanoid), "m_shoulderItem");
            if (shoulderF == null) { log.LogWarning("Teil S: Humanoid.m_shoulderItem fehlt (Valheim-Update?)."); return; }
            updateSe = AccessTools.Method(typeof(Humanoid), "UpdateEquipmentStatusEffects");
            MethodInfo target = AccessTools.Method(typeof(Humanoid), "GetSetCount", new[] { typeof(string) });
            if (target == null) { log.LogWarning("Teil S: Humanoid.GetSetCount fehlt (Valheim-Update?)."); return; }
            if (PoVGearSlotsPlugin.BridgeHas(target, false))
            {
                log.LogInfo("Teil S: Satz-Boni mit gehaltenem Umhang kommen von SeneaL PoV Bridge (CapeSlotFixes), die eigene Fassung bleibt aus.");
                return;
            }
            h.Patch(target, postfix: new HarmonyMethod(typeof(SetPart), "GetSetCountPostfix"));
            on = true;
            log.LogInfo("Teil S: Satz-Boni zaehlen den Umhang, den SeneaL UI neben dem Rucksack haelt" +
                        (ownerF == null ? " (Besitzer: lokaler Spieler)." : "."));
        }

        static ItemDrop.ItemData Held(Humanoid who)
        {
            var held = itemF.GetValue(null) as ItemDrop.ItemData;
            if (held == null) return null;
            Humanoid owner = ownerF != null ? ownerF.GetValue(null) as Humanoid : Player.m_localPlayer;
            if (owner == null || owner != who) return null;
            if (shoulderF.GetValue(who) == held) return null;
            return held;
        }

        static void GetSetCountPostfix(Humanoid __instance, string setName, ref int __result)
        {
            if (!on || string.IsNullOrEmpty(setName)) return;
            try
            {
                ItemDrop.ItemData held = Held(__instance);
                if (held != null && held.m_shared != null && held.m_shared.m_setName == setName) __result++;
            }
            catch (Exception e)
            {
                if (!warned) { warned = true; PoVGearSlotsPlugin.Log.LogWarning("Teil S: " + PoVGearSlotsPlugin.Inner(e)); }
            }
        }

        internal static void Tick()
        {
            if (!on || Time.time < nextCheck) return;
            nextCheck = Time.time + 0.5f;
            Player p = Player.m_localPlayer;
            if (p == null) { lastHeld = null; return; }
            ItemDrop.ItemData held;
            try { held = Held(p); }
            catch { return; }
            if (held == lastHeld) return;
            lastHeld = held;
            // Nur noetig, wenn der Umhang zu einem Satz gehoert (oder gerade einer weg ist): dann Effekte neu bestimmen.
            try { if (updateSe != null) updateSe.Invoke(p, null); }
            catch (Exception e)
            {
                if (!warned) { warned = true; PoVGearSlotsPlugin.Log.LogWarning("Teil S: Effekte nicht aufgefrischt: " + PoVGearSlotsPlugin.Inner(e)); }
            }
        }
    }

    // ---------------------------------------------------------------------------------------------------------------
    // Nachzug und Pruefung: Nach PoVs EquipRows.Tick muessen der angelegte Hunter-Koecher in Zelle 7 und der getragene
    // Rucksack in Zelle 63 liegen (PoV holt angelegte Teile dort selbst hin). Liegt eines 1 s lang woanders, legt das Plugin
    // es hinein (der Inhaber der Zelle kommt an seinen Platz oder in eine freie Beutelzelle) und schreibt "Nachzug" ins Log;
    // hoechstens 4-mal je Minute und Teil, dann "Nachzug gestoppt". Liegt es in der Zelle: einmal "Pruefung ok".
    // ---------------------------------------------------------------------------------------------------------------
    static class Follow
    {
        const int QuiverCell = 7;
        const int PackCell = 63;
        internal static bool InTick;
        internal static int Moves;
        static bool on;
        static Func<Inventory, bool> owns;
        static Func<Inventory, int> visible;
        static Func<Inventory, Vector2i> freeCell;
        static MethodInfo changedM, stateItem;
        static FieldInfo lastSlotF;
        static object slot7;
        static float next;
        static int errors;
        static ItemDrop.ItemData mismatchLogged;
        static bool loopRan;
        static float lastLoop = -10f;
        static readonly Mover pack = new Mover("Teil R", PackCell);
        static readonly Mover quiver = new Mover("Teil K", QuiverCell);

        internal static void Setup(Harmony h)
        {
            if (!QuiverPart.On && !BackpackPart.Ok) return;
            Type slotType = AccessTools.TypeByName("PassiveTree.Gear.Slot");
            Type rows = AccessTools.TypeByName("PassiveTree.Gear.EquipRows");
            Type state = AccessTools.TypeByName("PassiveTree.Gear.State");
            MethodInfo tick = rows == null ? null : AccessTools.Method(rows, "Tick", new[] { typeof(Player) });
            MethodInfo ownsM = rows == null ? null : AccessTools.Method(rows, "Owns", new[] { typeof(Inventory) });
            MethodInfo visibleM = rows == null ? null : AccessTools.Method(rows, "Visible", new[] { typeof(Inventory) });
            MethodInfo freeM = rows == null ? null : AccessTools.Method(rows, "FreeCell", new[] { typeof(Inventory) });
            MethodInfo wanted = rows == null || slotType == null ? null : AccessTools.Method(rows, "Wanted", new[] { typeof(Player), slotType });
            stateItem = state == null || slotType == null ? null : AccessTools.Method(state, "Item", new[] { typeof(Player), slotType });
            changedM = AccessTools.Method(typeof(Inventory), "Changed", new[] { typeof(bool), typeof(bool) });
            lastSlotF = rows == null ? null : AccessTools.Field(rows, "lastSlot");
            if (tick == null || ownsM == null || visibleM == null || freeM == null || wanted == null || stateItem == null || changedM == null)
            {
                PoVGearSlotsPlugin.Log.LogWarning("Nachzug und Pruefung aus: PoVs EquipRows/State sehen anders aus als erwartet.");
                return;
            }
            owns = (Func<Inventory, bool>)Delegate.CreateDelegate(typeof(Func<Inventory, bool>), ownsM);
            visible = (Func<Inventory, int>)Delegate.CreateDelegate(typeof(Func<Inventory, int>), visibleM);
            freeCell = (Func<Inventory, Vector2i>)Delegate.CreateDelegate(typeof(Func<Inventory, Vector2i>), freeM);
            slot7 = Enum.ToObject(slotType, QuiverCell);
            Type me = typeof(Follow);
            // Wanted ruft Tick nur in seiner Zellen-Schleife: so sieht der Nachzug, ob PoV gerade arbeitet oder noch wartet.
            h.Patch(wanted, null, new HarmonyMethod(me, "LoopPostfix"));
            h.Patch(tick, new HarmonyMethod(me, "TickPrefix"), new HarmonyMethod(me, "TickPostfix"), null, new HarmonyMethod(me, "TickFinalizer"), null);
            on = true;
            PoVGearSlotsPlugin.Log.LogInfo("Nachzug und Pruefung eingerichtet (" + (QuiverPart.On ? "Koecher-Zelle 7" : "") +
                                           (QuiverPart.On && BackpackPart.Ok ? ", " : "") + (BackpackPart.Ok ? "Rucksack-Zelle 63" : "") + ").");
        }

        static void TickPrefix(Player p)
        {
            InTick = p != null && p == Player.m_localPlayer;
        }

        static void LoopPostfix()
        {
            if (InTick) loopRan = true;
        }

        static void TickPostfix(Player p)
        {
            if (!on || p == null || p != Player.m_localPlayer) return;
            float now = Time.time;
            if (loopRan) { loopRan = false; lastLoop = now; }
            if (BackpackPart.Ok) BackpackPart.AfterTick(p);
            if (now < next) return;
            next = now + 0.25f;
            try
            {
                QuiverPart.CheckCape(p);
                Inventory inv = p.GetInventory();
                if (inv == null || !owns(inv)) return;
                bool working = now - lastLoop < 0.5f;
                pack.Pull(inv, BackpackPart.Ok ? BackpackPart.ActivePack(p) : null, Cell(inv, PackCell), now, working);
                quiver.Pull(inv, QuiverPart.On ? WantedQuiver(p, inv) : null, Cell(inv, QuiverCell), now, working);
            }
            catch (Exception e)
            {
                if (errors++ < 3) PoVGearSlotsPlugin.Log.LogWarning("Nachzug fehlgeschlagen: " + PoVGearSlotsPlugin.Inner(e));
            }
        }

        static Exception TickFinalizer(Exception __exception)
        {
            InTick = false;
            if (__exception != null && errors++ < 3)
                PoVGearSlotsPlugin.Log.LogWarning("Pruefung: PoVs EquipRows.Tick bricht mit " + PoVGearSlotsPlugin.Inner(__exception) +
                                                  " ab, die Zellen danach werden in diesem Bild nicht bearbeitet.");
            return __exception;
        }

        // Der angelegte Hunter-Koecher, wenn PoV ihn auch als Inhalt der Koecher-Zelle sieht (State.Item(7)).
        static ItemDrop.ItemData WantedQuiver(Player p, Inventory inv)
        {
            ItemDrop.ItemData q = QuiverPart.WornHunterQuiver(p);
            if (q == null) { mismatchLogged = null; return null; }
            ItemDrop.ItemData want = stateItem.Invoke(null, new object[] { p, slot7 }) as ItemDrop.ItemData;
            if (want == q) return q;
            if (mismatchLogged != q)
            {
                mismatchLogged = q;
                PoVGearSlotsPlugin.Log.LogWarning("Teil K: Pruefung FEHLER: " + At(q) + " ist angelegt, PoV sieht als Koecher aber " + At(want) +
                                                  ". Kein Nachzug.");
            }
            return null;
        }

        internal static Vector2i Cell(Inventory inv, int slot)
        {
            int w = Math.Max(1, inv.GetWidth());
            return new Vector2i(slot % w, visible(inv) + slot / w);
        }

        // Fuer die Diagnose: was liegt in einer PoV-Zelle.
        internal static string Describe(Inventory inv, int slot)
        {
            if (!on || inv == null || !owns(inv)) return "-";
            Vector2i c = Cell(inv, slot);
            if (c.y >= inv.GetHeight()) return "ausserhalb";
            ItemDrop.ItemData it = inv.GetItemAt(c.x, c.y);
            return (it == null ? "leer" : PoVGearSlotsPlugin.NameOf(it)) + "@" + c.x + "," + c.y;
        }

        internal static string At(ItemDrop.ItemData it)
        {
            if (it == null) return "-";
            return PoVGearSlotsPlugin.NameOf(it) + "@" + it.m_gridPos.x + "," + it.m_gridPos.y;
        }

        static string LastSlot(ItemDrop.ItemData it)
        {
            try
            {
                IDictionary d = lastSlotF == null ? null : lastSlotF.GetValue(null) as IDictionary;
                if (d == null) return "?";
                return d.Contains(it) ? Convert.ToInt32(d[it]).ToString() : "-";
            }
            catch (Exception) { return "?"; }
        }

        sealed class Mover
        {
            readonly string part;
            readonly int slot;
            readonly List<float> times = new List<float>();
            ItemDrop.ItemData item, okFor;
            float since = -1f;
            bool stopped, warnedRoom;

            internal Mover(string part, int slot)
            {
                this.part = part;
                this.slot = slot;
            }

            // working: PoVs Tick hat in der letzten halben Sekunde seine Zellen bearbeitet (nicht in PoVs Wartezeit).
            internal void Pull(Inventory inv, ItemDrop.ItemData it, Vector2i cell, float now, bool working)
            {
                if (it == null || cell.x < 0 || cell.y >= inv.GetHeight()) { since = -1f; item = null; return; }
                if (it.m_gridPos.x == cell.x && it.m_gridPos.y == cell.y)
                {
                    since = -1f;
                    if (okFor != it)
                    {
                        okFor = it;
                        PoVGearSlotsPlugin.Log.LogInfo(part + ": Pruefung ok: " + At(it) + " liegt in Zelle " + slot + ".");
                    }
                    return;
                }
                if (stopped) return;
                if (!working) { since = -1f; return; }
                if (item != it || since < 0f) { item = it; since = now; return; }
                if (now - since < 1f) return;
                since = -1f;
                for (int n = times.Count - 1; n >= 0; n--)
                    if (now - times[n] > 60f) times.RemoveAt(n);
                if (times.Count >= 4)
                {
                    stopped = true;
                    PoVGearSlotsPlugin.Log.LogWarning(part + ": Nachzug gestoppt: " + At(it) + " wurde in einer Minute 4-mal in Zelle " + slot +
                                                      " gelegt und wieder herausgeschoben. Bis zum naechsten Spielstart kein Nachzug mehr.");
                    return;
                }
                Vector2i from = it.m_gridPos;
                ItemDrop.ItemData occ = inv.GetItemAt(cell.x, cell.y);
                string occNote = "";
                if (occ != null && occ != it)
                {
                    Vector2i to = from.y >= 0 && from.y < visible(inv) ? from : freeCell(inv);
                    if (to.x < 0)
                    {
                        if (!warnedRoom)
                        {
                            warnedRoom = true;
                            PoVGearSlotsPlugin.Log.LogWarning(part + ": Nachzug: " + At(it) + " gehoert in Zelle " + slot + ", dort liegt " + At(occ) +
                                                              " und der Beutel ist voll. Bitte Platz schaffen.");
                        }
                        return;
                    }
                    occ.m_gridPos = to;
                    occNote = ", " + PoVGearSlotsPlugin.NameOf(occ) + " aus der Zelle nach " + to.x + "," + to.y;
                }
                warnedRoom = false;
                string was = At(it) + " (PoV lastSlot " + LastSlot(it) + ")";
                it.m_gridPos = cell;
                changedM.Invoke(inv, new object[] { false, false });
                times.Add(now);
                Moves++;
                PoVGearSlotsPlugin.Log.LogWarning(part + ": Nachzug: " + was + " lag 1 s nicht in Zelle " + slot + " (" + cell.x + "," + cell.y +
                                                  "), PoVs EquipRows.Tick hat es nicht geholt. Jetzt in der Zelle" + occNote + ".");
            }
        }
    }

    // ---------------------------------------------------------------------------------------------------------------
    // Diagnose (Config [Debug] Trace): jedes Anlegen/Ablegen des lokalen Spielers, das einen Umhang, Rucksack oder Koecher
    // betrifft oder Schulter, gehaltenen Umhang oder angelegte Koecher veraendert, mit Aufrufer; dazu eine Zustandszeile bei
    // jeder Aenderung. Hoechstens 200 Zeilen je Spielstart. Aendert nichts am Spiel.
    // ---------------------------------------------------------------------------------------------------------------
    static class Trace
    {
        const int MaxLines = 200;
        static bool on;
        static int lines;
        static FieldInfo shoulderF, heldF;
        static Func<ItemDrop.ItemData, bool> isPack;
        static float nextState;
        static string lastState;

        sealed class Snap
        {
            internal ItemDrop.ItemData Shoulder, Held;
            internal string Quivers;
            internal bool Relevant;
        }

        internal static void Setup(Harmony h)
        {
            shoulderF = AccessTools.Field(typeof(Humanoid), "m_shoulderItem");
            Type cape = AccessTools.TypeByName("SeneaLUI.Mods.CapeSlot");
            if (cape != null) heldF = AccessTools.Field(cape, "Item");
            Type ab = AccessTools.TypeByName("AdventureBackpacks.API.ABAPI");
            MethodInfo isB = ab == null ? null : AccessTools.Method(ab, "IsBackpack", new[] { typeof(ItemDrop.ItemData) });
            if (isB != null)
            {
                try { isPack = (Func<ItemDrop.ItemData, bool>)Delegate.CreateDelegate(typeof(Func<ItemDrop.ItemData, bool>), isB); }
                catch (Exception) { isPack = null; }
            }
            MethodInfo equip = AccessTools.Method(typeof(Humanoid), "EquipItem", new[] { typeof(ItemDrop.ItemData), typeof(bool) });
            MethodInfo unequip = AccessTools.Method(typeof(Humanoid), "UnequipItem", new[] { typeof(ItemDrop.ItemData), typeof(bool) });
            if (shoulderF == null || equip == null || unequip == null)
            {
                PoVGearSlotsPlugin.Log.LogWarning("Diagnose aus: Humanoid.EquipItem/UnequipItem nicht gefunden.");
                return;
            }
            Type me = typeof(Trace);
            h.Patch(equip, First(me, "Pre"), Last(me, "EquipPost"));
            h.Patch(unequip, First(me, "Pre"), Last(me, "UnequipPost"));
            on = true;
            PoVGearSlotsPlugin.Log.LogInfo("Diagnose an ([Debug] Trace = true): Anlegen/Ablegen von Umhang, Rucksack und Koecher stehen als " +
                                           "'Diag:' im Log, hoechstens " + MaxLines + " Zeilen.");
        }

        static HarmonyMethod First(Type t, string name)
        {
            var m = new HarmonyMethod(t, name);
            // Vor SeneaLs CapeSlot (800), damit der Vorher-Stand stimmt. Liest nur.
            m.priority = Priority.First + 200;
            return m;
        }

        static HarmonyMethod Last(Type t, string name)
        {
            var m = new HarmonyMethod(t, name);
            m.priority = Priority.Last;
            return m;
        }

        static void Pre(Humanoid __instance, ItemDrop.ItemData item, out Snap __state)
        {
            __state = null;
            Player p = __instance as Player;
            if (!on || p == null || p != Player.m_localPlayer || lines >= MaxLines) return;
            try
            {
                var s = new Snap();
                s.Shoulder = shoulderF.GetValue(p) as ItemDrop.ItemData;
                s.Held = Held();
                s.Quivers = Quivers(p);
                s.Relevant = Relevant(item);
                __state = s;
            }
            catch (Exception) { __state = null; }
        }

        static void EquipPost(Humanoid __instance, ItemDrop.ItemData item, bool __result, Snap __state)
        {
            Report("EquipItem", __instance, item, __result ? "ja" : "nein", __state);
        }

        static void UnequipPost(Humanoid __instance, ItemDrop.ItemData item, Snap __state)
        {
            Report("UnequipItem", __instance, item, null, __state);
        }

        static void Report(string what, Humanoid h, ItemDrop.ItemData item, string result, Snap before)
        {
            Player p = h as Player;
            if (before == null || p == null || lines >= MaxLines) return;
            try
            {
                ItemDrop.ItemData sh = shoulderF.GetValue(p) as ItemDrop.ItemData;
                ItemDrop.ItemData held = Held();
                string q = Quivers(p);
                bool changed = sh != before.Shoulder || held != before.Held || q != before.Quivers;
                if (!before.Relevant && !changed) return;
                Write("Diag: " + what + "(" + Follow.At(item) + ")" + (result == null ? "" : " angelegt=" + result) +
                      (item == null ? "" : p.IsItemEquiped(item) ? ", jetzt an" : ", jetzt nicht an") +
                      " | Schulter " + Change(Follow.At(before.Shoulder), Follow.At(sh)) +
                      " | Umhang gehalten " + Change(Follow.At(before.Held), Follow.At(held)) +
                      " | Koecher an " + Change(before.Quivers, q) +
                      " | Aufruf " + Caller());
            }
            catch (Exception e) { Write("Diag: Protokoll fehlgeschlagen: " + PoVGearSlotsPlugin.Inner(e)); }
        }

        internal static void Tick()
        {
            if (!on || lines >= MaxLines) return;
            float now = Time.time;
            if (now < nextState) return;
            nextState = now + 1f;
            Player p = Player.m_localPlayer;
            if (p == null) { lastState = null; return; }
            try
            {
                Inventory inv = p.GetInventory();
                if (inv == null) return;
                string s = "Diag: Zustand: Schulter " + Follow.At(shoulderF.GetValue(p) as ItemDrop.ItemData) +
                           " | Umhang gehalten " + Follow.At(Held()) + " | Koecher an " + Quivers(p) +
                           " | Zelle 3 " + Follow.Describe(inv, 3) + " | Zelle 7 " + Follow.Describe(inv, 7) +
                           " | Zelle 63 " + Follow.Describe(inv, 63);
                if (s == lastState) return;
                lastState = s;
                Write(s);
            }
            catch (Exception) { }
        }

        static ItemDrop.ItemData Held()
        {
            return heldF == null ? null : heldF.GetValue(null) as ItemDrop.ItemData;
        }

        static bool IsPack(ItemDrop.ItemData item)
        {
            if (item == null || isPack == null) return false;
            try { return isPack(item); }
            catch (Exception) { return false; }
        }

        static bool LooksLikeQuiver(ItemDrop.ItemData item)
        {
            return item != null && (QuiverPart.IsQuiver(item) || PoVGearSlotsPlugin.NameOf(item).IndexOf("Quiver", StringComparison.OrdinalIgnoreCase) >= 0);
        }

        static bool Relevant(ItemDrop.ItemData item)
        {
            if (item == null || item.m_shared == null) return false;
            return item.m_shared.m_itemType == ItemDrop.ItemData.ItemType.Shoulder || IsPack(item) || LooksLikeQuiver(item);
        }

        static string Quivers(Player p)
        {
            Inventory inv = p.GetInventory();
            if (inv == null) return "-";
            List<ItemDrop.ItemData> all = inv.GetAllItems();
            string s = null;
            for (int n = 0; n < all.Count; n++)
            {
                ItemDrop.ItemData it = all[n];
                if (!LooksLikeQuiver(it) || !p.IsItemEquiped(it)) continue;
                s = (s == null ? "" : s + "+") + Follow.At(it);
            }
            return s ?? "-";
        }

        static string Change(string before, string after)
        {
            return before == after ? before : before + " -> " + after;
        }

        static string Caller()
        {
            var st = new System.Diagnostics.StackTrace(3, false);
            var sb = new System.Text.StringBuilder();
            int shown = 0;
            for (int n = 0; n < st.FrameCount && shown < 6; n++)
            {
                MethodBase m = st.GetFrame(n).GetMethod();
                if (m == null) continue;
                Type t = m.DeclaringType;
                if (t == typeof(Trace)) continue;
                if (shown > 0) sb.Append(" < ");
                sb.Append(t == null ? m.Name : t.FullName + "." + m.Name);
                shown++;
            }
            return sb.ToString();
        }

        static void Write(string line)
        {
            lines++;
            PoVGearSlotsPlugin.Log.LogInfo(line);
            if (lines == MaxLines)
                PoVGearSlotsPlugin.Log.LogInfo("Diag: Grenze von " + MaxLines + " Zeilen erreicht, weitere erst nach dem naechsten Spielstart.");
        }
    }

#if TESTBUILD
    // ---------------------------------------------------------------------------------------------------------------
    // Nur im Testbau (csc /define:TESTBUILD, Build-PoVGearSlots.ps1 -Test): spielt nach dem Einloggen die Ablaeufe durch
    // und schreibt "GEARTEST ok/FEHLER" ins Log. Phase 1 beim ersten Einloggen, Phase 2 (Zustand nach dem
    // Wiedereinloggen) beim naechsten. Gehoert nie in dist\ oder den Installer.
    // ---------------------------------------------------------------------------------------------------------------
    static class SelfTest
    {
        const string PhaseKey = "senfdeckel.geartest.phase";
        const int Cape = 3, Quiver = 7, Backpack = 63;
        static PoVGearSlotsPlugin plugin;
        static int pass, fail;
        static Type slotType, azuSlotType;
        static MethodInfo assign, accepts, arrowCount, pos, sAssign, sTakeOut, sRead, map, find, abEquipped;
        static FieldInfo heldF, povF, originalF, shoulderF;

        internal static void Hook(Harmony h, PoVGearSlotsPlugin p)
        {
            plugin = p;
            h.Patch(AccessTools.Method(typeof(Player), "OnSpawned", new[] { typeof(bool) }), null,
                    new HarmonyMethod(typeof(SelfTest), "Spawned"));
            PoVGearSlotsPlugin.Log.LogWarning("GEARTEST: Testbau aktiv, Selbsttest laeuft 15 s nach dem Einloggen.");
        }

        static void Spawned(Player __instance)
        {
            if (__instance != null && __instance == Player.m_localPlayer) plugin.StartCoroutine(Run(__instance));
        }

        static bool Bind()
        {
            slotType = AccessTools.TypeByName("PassiveTree.Gear.Slot");
            Type state = AccessTools.TypeByName("PassiveTree.Gear.State");
            Type rows = AccessTools.TypeByName("PassiveTree.Gear.EquipRows");
            Type gear = AccessTools.TypeByName("SeneaLUI.Mods.PovGear");
            Type model = AccessTools.TypeByName("SeneaLUI.Inv.AzuModel");
            Type cape = AccessTools.TypeByName("SeneaLUI.Mods.CapeSlot");
            Type slots = AccessTools.TypeByName("SeneaL.API.CustomSlots");
            Type ab = AccessTools.TypeByName("AdventureBackpacks.API.ABAPI");
            azuSlotType = AccessTools.TypeByName("SeneaLUI.Mods.AzuSlot");
            if (slotType == null || state == null || rows == null || gear == null || model == null || cape == null || slots == null ||
                ab == null || azuSlotType == null) return false;
            assign = AccessTools.Method(state, "Assign", new[] { typeof(Player), slotType, typeof(ItemDrop.ItemData) });
            accepts = AccessTools.Method(state, "Accepts", new[] { slotType, typeof(ItemDrop.ItemData) });
            arrowCount = AccessTools.Method(state, "ArrowCount", new[] { typeof(Player) });
            pos = AccessTools.Method(rows, "Pos", new[] { typeof(Inventory), slotType });
            sAssign = AccessTools.Method(gear, "Assign", new[] { typeof(Player), typeof(int), typeof(ItemDrop.ItemData) });
            sTakeOut = AccessTools.Method(gear, "TakeOut", new[] { typeof(Player), typeof(int) });
            foreach (MethodInfo m in gear.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
                if (m.Name == "Read" && m.GetParameters().Length == 3) sRead = m;
            map = AccessTools.Method(model, "Map", new[] { azuSlotType });
            find = AccessTools.Method(slots, "Find", new[] { typeof(string), typeof(string) });
            abEquipped = AccessTools.Method(ab, "IsBackpackEquipped", new[] { typeof(Player) });
            heldF = AccessTools.Field(cape, "Item");
            povF = AccessTools.Field(azuSlotType, "Pov");
            originalF = AccessTools.Field(azuSlotType, "Original");
            shoulderF = AccessTools.Field(typeof(Humanoid), "m_shoulderItem");
            return assign != null && accepts != null && arrowCount != null && pos != null && sAssign != null && sTakeOut != null &&
                   sRead != null && map != null && find != null && abEquipped != null && heldF != null && povF != null &&
                   originalF != null && shoulderF != null;
        }

        static IEnumerator Run(Player p)
        {
            yield return new WaitForSeconds(15f);
            int waited = 0;
            while (p != null && (p.IsAttached() || p.InIntro()) && waited < 180) { yield return new WaitForSeconds(1f); waited++; }
            yield return new WaitForSeconds(5f);
            if (p == null || p != Player.m_localPlayer) yield break;
            pass = 0; fail = 0;
            if (!Bind()) { PoVGearSlotsPlugin.Log.LogError("GEARTEST FEHLER: Stellen fuer den Selbsttest nicht gefunden."); yield break; }
            string phase;
            p.m_customData.TryGetValue(PhaseKey, out phase);
            if (phase == "2") { PoVGearSlotsPlugin.Log.LogWarning("GEARTEST: beide Phasen schon gelaufen, nichts zu tun."); yield break; }
            if (phase == "1")
            {
                PoVGearSlotsPlugin.Log.LogWarning("GEARTEST Phase 2 (nach dem Wiedereinloggen) beginnt.");
                Phase2(p);
                p.m_customData[PhaseKey] = "2";
                Summary("Phase 2");
                yield break;
            }
            PoVGearSlotsPlugin.Log.LogWarning("GEARTEST Phase 1 beginnt.");
            IEnumerator steps = Phase1(p);
            while (steps.MoveNext()) yield return steps.Current;
            Summary("Phase 1");
        }

        static IEnumerator Phase1(Player p)
        {
            Inventory inv = p.GetInventory();
            ItemDrop.ItemData cape = Add(inv, "CapeDeerHide");
            ItemDrop.ItemData pack = Add(inv, "BackpackMeadows");
            ItemDrop.ItemData pack2 = Add(inv, "BackpackBlackForest");
            ItemDrop.ItemData hq = Add(inv, "ArmorForestSentinelQuiver_DO");
            ItemDrop.ItemData pq = Add(inv, "PoV_QuiverLeather");
            if (!Check("Testgegenstaende ins Inventar gelegt", cape != null && pack != null && pack2 != null && hq != null && pq != null)) yield break;
            yield return new WaitForSeconds(2f);

            Check("Umhang-Zelle nimmt Umhang", Accepts(Cape, cape));
            Check("Umhang-Zelle lehnt Rucksack ab", !Accepts(Cape, pack));
            Check("Rucksack-Zelle nimmt Rucksack", Accepts(Backpack, pack));
            Check("Rucksack-Zelle lehnt Umhang ab", !Accepts(Backpack, cape));
            Check("Koecher-Zelle nimmt Hunter-Koecher", Accepts(Quiver, hq));
            Check("Koecher-Zelle nimmt PoV-Koecher", Accepts(Quiver, pq));

            Assign(p, Cape, cape);
            yield return new WaitForSeconds(5f);
            Check("Umhang angelegt (Schulter) und in der Umhang-Zelle", Shoulder(p) == cape && At(cape, inv, Cape));

            SAssign(p, Backpack, pack);
            yield return new WaitForSeconds(5f);
            Check("Rucksack ueber SeneaL-Feld angelegt (Schulter)", Shoulder(p) == pack);
            Check("Rucksack liegt in Zelle 63", At(pack, inv, Backpack));
            Check("Umhang von SeneaL gehalten und angelegt", Held() == cape && p.IsItemEquiped(cape));
            Check("gehaltener Umhang liegt in der Umhang-Zelle", At(cape, inv, Cape));
            Check("AdventureBackpacks meldet Rucksack angelegt", (bool)abEquipped.Invoke(null, new object[] { p }));
            Check("SeneaL liest Feld 63 und setzt es auf Puppenplatz 8", ReadMaps63(p));

            p.UseItem(inv, pack2, true);
            yield return new WaitForSeconds(5f);
            Check("zweiter Rucksack per Rechtsklick angelegt", Shoulder(p) == pack2 && At(pack2, inv, Backpack));
            Check("erster Rucksack abgelegt", !p.IsItemEquiped(pack));
            Check("Umhang weiter gehalten, in der Umhang-Zelle", Held() == cape && p.IsItemEquiped(cape) && At(cape, inv, Cape));

            STakeOut(p, Backpack);
            yield return new WaitForSeconds(5f);
            Check("Rucksack ueber SeneaL abgelegt: Umhang wieder Schulter", Shoulder(p) == cape && Held() == null);
            Check("abgelegter Rucksack nicht mehr angelegt", !p.IsItemEquiped(pack2));
            Check("Umhang in der Umhang-Zelle", At(cape, inv, Cape));

            Assign(p, Backpack, pack);
            yield return new WaitForSeconds(5f);
            Check("Rucksack ueber PoV-Zuweisung wieder an, Umhang gehalten",
                  Shoulder(p) == pack && Held() == cape && At(pack, inv, Backpack) && At(cape, inv, Cape));

            Assign(p, Quiver, hq);
            yield return new WaitForSeconds(5f);
            Check("Hunter-Koecher angelegt und in der Koecher-Zelle", p.IsItemEquiped(hq) && At(hq, inv, Quiver));
            Check("Umhang nach dem Koecher weiter gehalten (kein Koecher als Umhang)", Held() == cape && p.IsItemEquiped(cape) && At(cape, inv, Cape));
            Check("Koecher-Zelle gibt 3 Pfeilzellen", (int)arrowCount.Invoke(null, new object[] { p }) == 3);

            Assign(p, Quiver, pq);
            yield return new WaitForSeconds(5f);
            Check("PoV-Koecher angelegt, Hunter-Koecher abgelegt", p.IsItemEquiped(pq) && !p.IsItemEquiped(hq) && At(pq, inv, Quiver));

            p.UseItem(inv, hq, true);
            yield return new WaitForSeconds(5f);
            Check("Rechtsklick Hunter-Koecher: nur er angelegt, in der Zelle", p.IsItemEquiped(hq) && !p.IsItemEquiped(pq) && At(hq, inv, Quiver));
            Check("Rechtsklick Hunter-Koecher: Umhang weiter gehalten", Held() == cape && p.IsItemEquiped(cape));
            Check("Hunters eigenes Koecher-Feld ausgeblendet", HunterSlotHidden());
            Check("Pruefung: PoVs EquipRows.Tick fragt die Rucksack-Zelle 63 ab", BackpackPart.Seen63);
            Check("kein Nachzug noetig (PoV legt Rucksack und Koecher selbst in die Zellen)", Follow.Moves == 0);

            p.m_customData[PhaseKey] = "1";
            PoVGearSlotsPlugin.Log.LogWarning("GEARTEST Phase 1 fertig. Jetzt ausloggen und mit demselben Charakter wieder einloggen.");
        }

        static void Phase2(Player p)
        {
            Inventory inv = p.GetInventory();
            ItemDrop.ItemData sh = Shoulder(p);
            ItemDrop.ItemData cape = Find(inv, "CapeDeerHide");
            ItemDrop.ItemData hq = Find(inv, "ArmorForestSentinelQuiver_DO");
            ItemDrop.ItemData pq = Find(inv, "PoV_QuiverLeather");
            Check("nach Einloggen: Rucksack ist Schulter und liegt in Zelle 63",
                  sh != null && PoVGearSlotsPlugin.NameOf(sh) == "BackpackMeadows" && At(sh, inv, Backpack));
            Check("nach Einloggen: Umhang angelegt (gehalten) und in der Umhang-Zelle",
                  cape != null && Held() == cape && p.IsItemEquiped(cape) && At(cape, inv, Cape));
            Check("nach Einloggen: Hunter-Koecher angelegt und in der Koecher-Zelle", hq != null && p.IsItemEquiped(hq) && At(hq, inv, Quiver));
            Check("nach Einloggen: PoV-Koecher nicht angelegt", pq != null && !p.IsItemEquiped(pq));
            Check("nach Einloggen: Hunters eigenes Koecher-Feld ausgeblendet", HunterSlotHidden());
            Check("nach Einloggen: SeneaL liest Feld 63", ReadMaps63(p));
            Check("nach Einloggen: kein Nachzug noetig", Follow.Moves == 0);
        }

        static bool Check(string what, bool okay)
        {
            if (okay) { pass++; PoVGearSlotsPlugin.Log.LogWarning("GEARTEST ok: " + what); }
            else { fail++; PoVGearSlotsPlugin.Log.LogError("GEARTEST FEHLER: " + what); }
            return okay;
        }

        static void Summary(string phase)
        {
            PoVGearSlotsPlugin.Log.LogWarning("GEARTEST " + phase + " Ergebnis: " + pass + " ok, " + fail + " Fehler.");
        }

        static ItemDrop.ItemData Add(Inventory inv, string prefab)
        {
            return inv.AddItem(prefab, 1, 1, 0, 0L, "GearTest", false, false);
        }

        static ItemDrop.ItemData Find(Inventory inv, string prefab)
        {
            foreach (ItemDrop.ItemData it in inv.GetAllItems())
                if (PoVGearSlotsPlugin.NameOf(it) == prefab) return it;
            return null;
        }

        static object S(int slot) { return Enum.ToObject(slotType, slot); }

        static bool Accepts(int slot, ItemDrop.ItemData item) { return (bool)accepts.Invoke(null, new object[] { S(slot), item }); }

        static void Assign(Player p, int slot, ItemDrop.ItemData item)
        {
            bool r = (bool)assign.Invoke(null, new object[] { p, S(slot), item });
            PoVGearSlotsPlugin.Log.LogWarning("GEARTEST: State.Assign(" + slot + ", " + PoVGearSlotsPlugin.NameOf(item) + ") = " + r);
        }

        static void SAssign(Player p, int slot, ItemDrop.ItemData item)
        {
            bool r = (bool)sAssign.Invoke(null, new object[] { p, slot, item });
            PoVGearSlotsPlugin.Log.LogWarning("GEARTEST: SeneaL PovGear.Assign(" + slot + ", " + PoVGearSlotsPlugin.NameOf(item) + ") = " + r);
        }

        static void STakeOut(Player p, int slot)
        {
            bool r = (bool)sTakeOut.Invoke(null, new object[] { p, slot });
            PoVGearSlotsPlugin.Log.LogWarning("GEARTEST: SeneaL PovGear.TakeOut(" + slot + ") = " + r);
        }

        static ItemDrop.ItemData Shoulder(Player p) { return shoulderF.GetValue(p) as ItemDrop.ItemData; }

        static ItemDrop.ItemData Held() { return heldF.GetValue(null) as ItemDrop.ItemData; }

        static bool At(ItemDrop.ItemData item, Inventory inv, int slot)
        {
            if (item == null) return false;
            Vector2i want = (Vector2i)pos.Invoke(null, new object[] { inv, S(slot) });
            bool okay = item.m_gridPos.x == want.x && item.m_gridPos.y == want.y;
            if (!okay)
                PoVGearSlotsPlugin.Log.LogWarning("GEARTEST: " + PoVGearSlotsPlugin.NameOf(item) + " liegt bei " + item.m_gridPos.x + "," +
                                                  item.m_gridPos.y + ", Zelle " + slot + " ist " + want.x + "," + want.y);
            return okay;
        }

        static bool ReadMaps63(Player p)
        {
            IList into = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(azuSlotType));
            IList pool = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(azuSlotType));
            sRead.Invoke(null, new object[] { p, into, pool });
            foreach (object s in into)
            {
                if (Convert.ToInt32(povF.GetValue(s)) != Backpack) continue;
                int seat = (int)map.Invoke(null, new object[] { s });
                PoVGearSlotsPlugin.Log.LogWarning("GEARTEST: SeneaL-Feld 63 '" + originalF.GetValue(s) + "' auf Puppenplatz " + seat);
                return seat == 8;
            }
            PoVGearSlotsPlugin.Log.LogWarning("GEARTEST: SeneaL las " + into.Count + " Felder, Feld 63 fehlt.");
            return false;
        }

        static bool HunterSlotHidden()
        {
            object def = find.Invoke(null, new object[] { "AzuEPI.emulated", "$quiver_DO" });
            if (def == null) { PoVGearSlotsPlugin.Log.LogWarning("GEARTEST: Hunters Feld $quiver_DO ist in SeneaL nicht angemeldet."); return true; }
            PropertyInfo vis = def.GetType().GetProperty("Visible");
            Func<bool> f = vis == null ? null : vis.GetValue(def, null) as Func<bool>;
            return f != null && !f();
        }
    }
#endif
}
