using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace UnityChan.Pipeline
{
    public static class ClothingClassifier
    {
        public enum GarmentKind
        {
            Shirt,          // Standard Top: stops at waist (Z > ~0.43)
            LongShirt,      // Long Top / Coat / Tunic: extends below waist, weighted to legs, no skirt spring bones
            Dress,          // One-Piece Dress: covers chest to thighs, has skirt spring bones or conical skirt geometry
            Skirt,          // Separate Bottom: skirt geometry around pelvis/legs
            PantsOrShorts,  // Separate Bottom: bifurcated pants/shorts/bloomers around legs
            Underwear,      // Undergarment (bloomers/panties)
            Footwear,       // Shoes, boots, socks
            Accessory       // Tie, ribbon, collar, badges
        }

        [Serializable]
        public class GarmentClassification
        {
            public string modelName;
            public int islandId;
            public int submeshIndex;
            public string materialName;
            public int triangleCount;
            public float zMin;
            public float zMax;
            public float height;
            public bool hasSkirtSpringBones;
            public bool hasLegBones;
            public bool hasSpineBones;
            public GarmentKind kind;
            public string suggestedUmaWardrobeSlot;
            public List<string> suggestedUmaSuppressedSlots = new List<string>();
            public string explanation;
        }

        [Serializable]
        public class ClassificationReport
        {
            public List<GarmentClassification> garments = new List<GarmentClassification>();
        }

        public static GarmentClassification Classify(string modelName, MeshTopologyProfiler.IslandInfo island, Transform[] bones)
        {
            var g = new GarmentClassification
            {
                modelName = modelName,
                islandId = island.islandId,
                submeshIndex = island.submeshIndex,
                materialName = island.materialName,
                triangleCount = island.triangleCount,
                zMin = island.boundsMin[2],
                zMax = island.boundsMax[2],
                height = island.size[2]
            };

            string boneStr = string.Join(" ", island.topBones.Select(b => b.boneName.ToLowerInvariant()));
            g.hasSkirtSpringBones = boneStr.Contains("skirt");
            g.hasSpineBones = boneStr.Contains("spine") || boneStr.Contains("chest");
            g.hasLegBones = boneStr.Contains("leg") || boneStr.Contains("knee");

            bool spansUpperTorso = g.zMax > 0.55f && g.hasSpineBones;
            bool reachesBelowWaist = g.zMin < 0.40f;

            if (spansUpperTorso)
            {
                if (!reachesBelowWaist)
                {
                    g.kind = GarmentKind.Shirt;
                    g.suggestedUmaWardrobeSlot = "Chest";
                    g.explanation = "Standard upper-body shirt/blouse terminating at waist. Compatible with all bottoms.";
                }
                else
                {
                    if (g.hasSkirtSpringBones)
                    {
                        g.kind = GarmentKind.Dress;
                        g.suggestedUmaWardrobeSlot = "Chest"; // or "Dress"
                        g.suggestedUmaSuppressedSlots.Add("Legs");
                        g.suggestedUmaSuppressedSlots.Add("Waist");
                        g.explanation = "One-piece Dress/Uniform: Continuous mesh spanning chest down past hips with dynamic skirt bones. In UMA, this equips to Chest and suppresses Legs/Waist.";
                    }
                    else if (g.hasLegBones)
                    {
                        g.kind = GarmentKind.LongShirt;
                        g.suggestedUmaWardrobeSlot = "Chest"; // or "Outerwear"
                        g.explanation = "Long Shirt / Coat / Tunic: Spans past hips weighted to leg bones without skirt spring bones. Can be worn over pants or suppress Waist.";
                    }
                    else
                    {
                        g.kind = GarmentKind.Dress;
                        g.suggestedUmaWardrobeSlot = "Chest";
                        g.suggestedUmaSuppressedSlots.Add("Legs");
                        g.explanation = "Long Dress/Robe spanning upper torso past pelvis.";
                    }
                }
            }
            else
            {
                if (g.hasSkirtSpringBones || (g.zMin >= 0.28f && g.zMax <= 0.46f && !g.hasLegBones))
                {
                    g.kind = GarmentKind.Skirt;
                    g.suggestedUmaWardrobeSlot = "Waist"; // or "Legs"
                    g.explanation = "Separate bottom skirt with dynamic spring bones or conical shape.";
                }
                else if (g.hasLegBones)
                {
                    if (g.zMin < 0.20f)
                    {
                        g.kind = GarmentKind.Footwear;
                        g.suggestedUmaWardrobeSlot = "Feet";
                        g.explanation = "Footwear (shoes, boots, or low socks).";
                    }
                    else
                    {
                        g.kind = GarmentKind.PantsOrShorts;
                        g.suggestedUmaWardrobeSlot = "Legs";
                        g.explanation = "Pants, shorts, or bloomers weighted across leg bones.";
                    }
                }
                else
                {
                    g.kind = GarmentKind.Accessory;
                    g.suggestedUmaWardrobeSlot = "Accessory";
                    g.explanation = "Small accessory, tie, ribbon, or belt.";
                }
            }

            return g;
        }
    }
}
