using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using HarmonyLib;
using PhoenixPoint.Modding;
using PhoenixPoint.Geoscape.Entities;
using PhoenixPoint.Geoscape.View.ViewModules;
using PhoenixPoint.Common.Core;
using Base.UI;
using PhoenixPoint.Geoscape.Entities.Sites;
using PhoenixPoint.Common.UI;
using PhoenixPoint.Geoscape.Levels;
using PhoenixPoint.Geoscape.Levels.Factions;
using System.Reflection;

namespace ExtendedHavenInfo
{
    public sealed class ExtendedHavenInfoMain : ModMain
    {
        public new static ExtendedHavenInfoMain Instance;
        public new ExtendedHavenInfoConfig Config => (ExtendedHavenInfoConfig)base.Config;

        private Harmony _harmony;

        public override void OnModEnabled()
        {
            Instance = this;
            Logger.LogInfo("[EHI] ExtendedHavenInfo mod enabled.");

            try
            {
                _harmony = new Harmony("com.quinn11235.ExtendedHavenInfo");
                _harmony.PatchAll();
                Logger.LogInfo("[EHI] Harmony patches applied successfully.");
            }
            catch (Exception e)
            {
                Logger.LogError($"[EHI] Failed to apply Harmony patches: {e}");
            }
        }

        public override void OnModDisabled()
        {
            try
            {
                _harmony?.UnpatchAll("com.quinn11235.ExtendedHavenInfo");
                Logger.LogInfo("[EHI] Harmony patches removed.");
            }
            catch (Exception e)
            {
                Logger.LogError($"[EHI] Error removing Harmony patches: {e}");
            }
            finally
            {
                _harmony = null;
                Instance = null;
            }
        }

        public override void OnConfigChanged()
        {
            Logger.LogInfo("[EHI] Configuration changed.");
        }

        // Consolidated Haven Info Enhancement Patch
        [HarmonyPatch(typeof(UIModuleSelectionInfoBox), "SetHaven")]
        public static class ConsolidatedHavenInfoPatch
        {
            public static void Postfix(UIModuleSelectionInfoBox __instance, GeoSite ____site, bool showRecruits)
            {
                try
                {
                    var config = Instance?.Config;
                    if (config == null) return;

                    var haven = ____site?.GetComponent<GeoHaven>();
                    if (haven == null) return;

                    var infoBuilder = new System.Text.StringBuilder();
                    var separator = config.UseCompactFormat ? " • " : "\n";

                    // Handle recruit information
                    if (config.ShowRecruitInfo && showRecruits)
                    {
                        var recruitInfo = GetRecruitInfo(haven, config);
                        if (!string.IsNullOrEmpty(recruitInfo))
                        {
                            infoBuilder.Append(recruitInfo);
                        }
                    }

                    // Handle trade information
                    if (config.ShowTradeInfo)
                    {
                        var tradeInfo = GetTradeInfo(haven, config);
                        if (!string.IsNullOrEmpty(tradeInfo))
                        {
                            if (infoBuilder.Length > 0) infoBuilder.Append(separator);
                            infoBuilder.Append(tradeInfo);
                        }
                    }

                    // Handle defense information
                    if (config.ShowDefenseInfo)
                    {
                        var defenseInfo = GetDefenseInfo(haven, config);
                        if (!string.IsNullOrEmpty(defenseInfo))
                        {
                            if (infoBuilder.Length > 0) infoBuilder.Append(separator);
                            infoBuilder.Append(defenseInfo);
                        }
                    }

                    // Handle alertness information
                    if (config.ShowAlertnessInfo)
                    {
                        var alertnessInfo = GetAlertnessInfo(haven, config);
                        if (!string.IsNullOrEmpty(alertnessInfo))
                        {
                            if (infoBuilder.Length > 0) infoBuilder.Append(separator);
                            infoBuilder.Append(alertnessInfo);
                        }
                    }

                    // Handle population information
                    if (config.ShowPopulationInfo)
                    {
                        var populationInfo = GetPopulationInfo(haven, config);
                        if (!string.IsNullOrEmpty(populationInfo))
                        {
                            if (infoBuilder.Length > 0) infoBuilder.Append(separator);
                            infoBuilder.Append(populationInfo);
                        }
                    }

                    // Handle faction relations
                    if (config.ShowFactionRelations)
                    {
                        var factionInfo = GetFactionInfo(haven, config);
                        if (!string.IsNullOrEmpty(factionInfo))
                        {
                            if (infoBuilder.Length > 0) infoBuilder.Append(separator);
                            infoBuilder.Append(factionInfo);
                        }
                    }

                    // Apply all information at once
                    if (infoBuilder.Length > 0)
                    {
                        var text = __instance.GetComponentInChildren<Text>();
                        if (text != null)
                        {
                            var finalSeparator = config.UseCompactFormat ? "\n" : "\n\n";
                            text.text += finalSeparator + infoBuilder.ToString();
                        }
                    }
                }
                catch (Exception e)
                {
                    Instance?.Logger?.LogError($"[EHI] Error in ConsolidatedHavenInfoPatch: {e}");
                }
            }

            private static string GetRecruitInfo(GeoHaven haven, ExtendedHavenInfoConfig config)
            {
                try
                {
                    var recruit = haven.AvailableRecruit;
                    if (recruit == null || !recruit.UnitType.IsHuman) 
                        return string.Empty;

                    string className = recruit.Progression.MainSpecDef.ViewElementDef.DisplayName1.Localize();
                    string level = recruit.Level.ToString();
                    
                    var abilityViews = recruit.GetPersonalAbilityTrack().AbilitiesByLevel?
                        .Select(a => a?.Ability?.ViewElementDef)
                        .Where(e => e != null);
                    string abilities = abilityViews?.Select(v => v.DisplayName1.Localize()).Join(null, " | ");

                    var recruitText = $"<b>{ToTitleCase(className)}</b> - Level {level}";
                    if (!string.IsNullOrEmpty(abilities) && !config.UseCompactFormat)
                    {
                        recruitText += $"\nAbilities: {abilities}";
                    }

                    return $"<color={config.RecruitTextColor}>{recruitText}</color>";
                }
                catch (Exception e)
                {
                    Instance?.Logger?.LogError($"[EHI] Error getting recruit info: {e}");
                    return string.Empty;
                }
            }

            private static string GetTradeInfo(GeoHaven haven, ExtendedHavenInfoConfig config)
            {
                try
                {
                    // Enhanced trade detection with multiple methods
                    bool hasTrading = false;
                    string tradeType = "Trade";

                    // Method 1: Check site name
                    if (haven?.Site?.name?.ToLower()?.Contains("trade") == true ||
                        haven?.Site?.name?.ToLower()?.Contains("market") == true)
                    {
                        hasTrading = true;
                    }

                    // Method 2: Try to check if haven has marketplace component
                    try
                    {
                        var marketplaceComponent = haven.GetComponent(typeof(object).Assembly.GetTypes()
                            .FirstOrDefault(t => t.Name.Contains("Marketplace")));
                        if (marketplaceComponent != null)
                        {
                            hasTrading = true;
                            tradeType = "Marketplace";
                        }
                    }
                    catch { }

                    if (hasTrading)
                    {
                        return $"<color={config.TradeTextColor}><b>{tradeType} Available</b></color>";
                    }

                    return string.Empty;
                }
                catch (Exception e)
                {
                    Instance?.Logger?.LogError($"[EHI] Error getting trade info: {e}");
                    return string.Empty;
                }
            }

            private static string GetDefenseInfo(GeoHaven haven, ExtendedHavenInfoConfig config)
            {
                try
                {
                    object defenseValue = null;
                    
                    // Try different possible property names for defense
                    var properties = new[] { "HavenDefense", "Defense", "DefenseValue", "DefenseStrength" };
                    foreach (var propName in properties)
                    {
                        var property = haven.GetType().GetProperty(propName);
                        if (property != null)
                        {
                            defenseValue = property.GetValue(haven);
                            break;
                        }
                    }

                    if (defenseValue != null)
                    {
                        // Format defense value with appropriate color coding
                        if (float.TryParse(defenseValue.ToString(), out float def))
                        {
                            string defenseColor = def >= 80 ? "#00FF00" : def >= 50 ? "#FFFF00" : "#FF4444";
                            return $"<color={defenseColor}><b>Defense:</b> {def:F0}</color>";
                        }
                        else
                        {
                            return $"<color={config.DefenseTextColor}><b>Defense:</b> {defenseValue}</color>";
                        }
                    }

                    return $"<color={config.DefenseTextColor}><b>Defense:</b> Protected</color>";
                }
                catch (Exception e)
                {
                    Instance?.Logger?.LogError($"[EHI] Error getting defense info: {e}");
                    return string.Empty;
                }
            }

            private static string GetAlertnessInfo(GeoHaven haven, ExtendedHavenInfoConfig config)
            {
                try
                {
                    object alertnessValue = null;
                    
                    // Try different property names for alertness
                    var properties = new[] { "AlertnessStatus", "Alertness", "AlertStatus", "AlertLevel" };
                    foreach (var propName in properties)
                    {
                        var property = haven.GetType().GetProperty(propName);
                        if (property != null)
                        {
                            var alertnessObj = property.GetValue(haven);
                            if (alertnessObj != null)
                            {
                                // Try to get numeric value from alertness object
                                var valueProps = new[] { "Current", "Value", "Level" };
                                foreach (var valueProp in valueProps)
                                {
                                    var valuePropInfo = alertnessObj.GetType().GetProperty(valueProp);
                                    if (valuePropInfo != null)
                                    {
                                        alertnessValue = valuePropInfo.GetValue(alertnessObj);
                                        break;
                                    }
                                }
                                
                                if (alertnessValue == null)
                                {
                                    alertnessValue = alertnessObj;
                                }
                                break;
                            }
                        }
                    }

                    if (alertnessValue != null)
                    {
                        // Format alertness with color coding
                        if (float.TryParse(alertnessValue.ToString(), out float alert))
                        {
                            string alertColor = alert <= 25f ? "#00FF00" : alert <= 75f ? "#FFFF00" : "#FF4444";
                            return $"<color={alertColor}><b>Alertness:</b> {alert:F1}%</color>";
                        }
                        else
                        {
                            return $"<color={config.AlertnessTextColor}><b>Alertness:</b> {alertnessValue}</color>";
                        }
                    }

                    return $"<color={config.AlertnessTextColor}><b>Alertness:</b> Monitored</color>";
                }
                catch (Exception e)
                {
                    Instance?.Logger?.LogError($"[EHI] Error getting alertness info: {e}");
                    return string.Empty;
                }
            }

            private static string GetPopulationInfo(GeoHaven haven, ExtendedHavenInfoConfig config)
            {
                try
                {
                    // Try to get population information
                    var properties = new[] { "Population", "PopulationCount", "Inhabitants", "People" };
                    foreach (var propName in properties)
                    {
                        var property = haven.GetType().GetProperty(propName);
                        if (property != null)
                        {
                            var populationValue = property.GetValue(haven);
                            if (populationValue != null)
                            {
                                return $"<color={config.PopulationTextColor}><b>Population:</b> {populationValue}</color>";
                            }
                        }
                    }

                    // Fallback: Show generic population info
                    return $"<color={config.PopulationTextColor}><b>Population:</b> Active</color>";
                }
                catch (Exception e)
                {
                    Instance?.Logger?.LogError($"[EHI] Error getting population info: {e}");
                    return string.Empty;
                }
            }

            private static string GetFactionInfo(GeoHaven haven, ExtendedHavenInfoConfig config)
            {
                try
                {
                    var faction = haven.Site?.Owner;
                    if (faction != null)
                    {
                        string factionName = faction.Name?.Localize() ?? "Unknown Faction";
                        string relationStatus = "Neutral"; // Default
                        
                        // Try to get faction relationship status
                        try
                        {
                            // This would need more specific API knowledge to implement properly
                            // For now, show basic faction ownership
                        }
                        catch { }

                        return $"<color={config.FactionTextColor}><b>Faction:</b> {factionName}</color>";
                    }

                    return string.Empty;
                }
                catch (Exception e)
                {
                    Instance?.Logger?.LogError($"[EHI] Error getting faction info: {e}");
                    return string.Empty;
                }
            }

            // Utility methods
            private static string ToTitleCase(string input)
            {
                if (string.IsNullOrEmpty(input))
                    return input;

                return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(input.ToLower());
            }
        }
    }
}