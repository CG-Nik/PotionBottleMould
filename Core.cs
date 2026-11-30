using MelonLoader;
using UnityEngine;
using System.Reflection;
using Alta.Inventory;
using Alta.Networking;

[assembly: MelonInfo(typeof(PotionBottleMould.Core), "PotionBottleMould", "1.0.0", "CGNik", null)]
[assembly: MelonGame("Alta", "A Township Tale")]

namespace PotionBottleMould
{
    public class Core : MelonMod
    {
        public override void OnInitializeMelon()
        {
            LoggerInstance.Msg("Initialized.");
            CGNiksCustomResources.Core.SetUpGlassRecipes += SetUpRecipes;
        }

        private void SetUpRecipes()
        {
            AssetBundle assetBundle;
            using (System.IO.Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("PotionBottleMould.Resources.!potionbottlemould"))
            {
                assetBundle = AssetBundle.LoadFromStream(stream);
            }

            NetworkPrefab networkPrefab_potionMedium = Resources.Load<GameObject>("network prefabs/props/alchemy/Potion Medium").GetComponent<NetworkPrefab>();
            NetworkEntity networkEntity_potionMedium = networkPrefab_potionMedium.Entity;

            PhysicalMaterialPart physicalMaterialPart = networkPrefab_potionMedium.gameObject.AddComponent<PhysicalMaterialPart>();

            typeof(NetworkEntityBehaviour).GetField("entity", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(physicalMaterialPart, networkEntity_potionMedium);
            FieldInfo field = typeof(NetworkEntity).GetField("networkEntityBehaviours", BindingFlags.Instance | BindingFlags.NonPublic);
            List<MonoBehaviour> list = ((MonoBehaviour[])field.GetValue(networkEntity_potionMedium)).ToList();
            list.Add(physicalMaterialPart);
            field.SetValue(networkEntity_potionMedium, list.ToArray());

            typeof(PhysicalMaterialPart).GetField("physicalMaterial", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(physicalMaterialPart, CGNiksCustomResources.Core.glassPhysicalMaterials[0]);
            typeof(PhysicalMaterialPart).GetField("materialChannel", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(physicalMaterialPart, PhysicalMaterialChannel.A);
            typeof(PhysicalMaterialPart).GetField("materialDistribution", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(physicalMaterialPart, CGNiksCustomResources.Core.glassMaterialDistribution);

            Renderer[] renderers = networkPrefab_potionMedium.gameObject.GetComponentsInChildren<Renderer>().Where(renderer => renderer.gameObject.name == "potion_medium_flask_01").ToArray();
            typeof(PhysicalMaterialPart).GetField("renderers", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(physicalMaterialPart, renderers);

            MouldDefinition mouldDefinition = assetBundle.LoadAsset<MouldDefinition>("Potion Bottle Mould.asset");
            Item item_potionMedium = Item.All.Where(item => item.Hash == 37408u).First();
            CustomRecipesAPI.Core.SetUpMould(item_potionMedium, mouldDefinition, true, true, false, null, null, CGNiksCustomResources.Core.glassItemSet);
        }
    }
}