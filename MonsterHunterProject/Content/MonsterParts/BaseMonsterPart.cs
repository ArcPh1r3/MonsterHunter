using MonsterHunter.Modules;
using RoR2;
using RoR2.UI;
using System;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UI;

namespace MonsterHunter.Content.MonsterParts
{
    // TO-DO: figure out networking proper. this is a hurdle in shipmod too atp, but just because its entirely untested there. literally 0 clue how itll work in mp as-is but shouldnt be dangerous..
    // probably just a matter of RPCing get/set/add/subtract. we'll see soon, holding off until we get pickups for these
    public abstract class BaseMonsterPart
    {
        // TO-DO: associate with a pickup. needs a gameobj model prefab and texture pickup icon
        public BaseMonsterPart()
        {
            partIndex = PartCatalog.FindPartIndex(GetType());
        }

        public PartIndex partIndex { get; private set; }

        public ItemDef itemDef { get; private set; }

        private sealed class PartAmount
        {
            public uint ownedParts;
        }

        private readonly ConditionalWeakTable<UserProfile, PartAmount> partTrackers = new ConditionalWeakTable<UserProfile, PartAmount>();

        public abstract string xmlKey { get; }
        public abstract Color32 partColor { get; }
        public abstract string partName { get; }
        public abstract string partDesc { get; }
        public abstract Sprite partIcon { get; }

        public virtual void Initialize()
        {
            itemDef = CreateItemDef();
            CreateHUDElement();

            On.RoR2.XmlUtility.FromXml += XmlUtility_FromXml;
            On.RoR2.XmlUtility.ToXml += XmlUtility_ToXml;
            On.RoR2.SaveSystem.Copy += SaveSystem_Copy;
            On.RoR2.UserProfile.Copy += UserProfile_Copy;
        }

        private void UserProfile_Copy(On.RoR2.UserProfile.orig_Copy orig, UserProfile src, UserProfile dest)
        {
            uint owned = GetNumbedOfOwnedPart(src);
            orig(src, dest);
            partTrackers.GetOrCreateValue(dest).ownedParts = owned;
        }

        private void SaveSystem_Copy(On.RoR2.SaveSystem.orig_Copy orig, UserProfile src, UserProfile dest)
        {
            orig(src, dest);
            partTrackers.GetOrCreateValue(dest).ownedParts = GetNumbedOfOwnedPart(src);
        }

        private System.Xml.Linq.XDocument XmlUtility_ToXml(On.RoR2.XmlUtility.orig_ToXml orig, UserProfile userProfile)
        {
            XDocument xml = orig(userProfile);

            bool tracked = partTrackers.TryGetValue(userProfile, out var tracker);
            uint owned = tracked ? tracker.ownedParts : 0u;

            xml?.Root?.SetElementValue(xmlKey, owned);
            return xml;
        }

        private UserProfile XmlUtility_FromXml(On.RoR2.XmlUtility.orig_FromXml orig, System.Xml.Linq.XDocument doc)
        {
            UserProfile profile = orig(doc);
            if (profile != null)
            {
                uint.TryParse(doc?.Root?.Element(xmlKey)?.Value, out uint owned);
                partTrackers.GetOrCreateValue(profile).ownedParts = owned;
            }

            return profile;
        }

        public virtual ItemDef CreateItemDef()
        {
            ItemDef newItemDef = (ItemDef)ScriptableObject.CreateInstance<ItemDef>();

            newItemDef.name = GetType().Name;
            newItemDef.nameToken = partName;
            newItemDef.descriptionToken = partDesc;
            newItemDef.pickupToken = partDesc;
            // tierdef for notier doesn't exist? i mean it is no tier.. but still
            newItemDef._itemTierDef = Addressables.LoadAssetAsync<ItemTierDef>("RoR2/Base/Common/BossTierDef.asset").WaitForCompletion();
            newItemDef.pickupIconSprite = partIcon;
            newItemDef.hidden = true;

            MonsterHunter.Content.Survivors.MonsterHunter.logbookBlacklist.Add(newItemDef);
            // ContentAddition.AddItemDef(newItemDef);

            return newItemDef;
        }

        public uint GetNumbedOfOwnedPart(UserProfile profile)
        {
            return profile != null && partTrackers.TryGetValue(profile, out PartAmount partAmount) ? partAmount.ownedParts : 0u;
        }

        public void SetAmount(UserProfile profile, uint amount)
        {
            partTrackers.GetOrCreateValue(profile).ownedParts = amount;
            // we dont NEED to force a save right this second
            profile.RequestEventualSave();
            // but try to anyway:
            if (profile.canSave && PlatformSystems.saveSystem != null)
            {
                PlatformSystems.saveSystem.Save(profile, false);
            }
        }

        public void AddPart(UserProfile profile, uint amount = 1)
        {
            ulong total = (ulong)GetNumbedOfOwnedPart(profile) + amount;
            SetAmount(profile, (uint)Math.Min(total, (ulong)uint.MaxValue));
        }

        public bool TrySpend(UserProfile profile, uint amount)
        {
            uint current = GetNumbedOfOwnedPart(profile);
            if (current < amount)
            {
                return false;
            }

            SetAmount(profile, current - amount);
            return true;
        }

        public ItemDef GetItemDef()
        {
            return itemDef;
        }

        private void CreateHUDElement()
        {
            GameObject vanillaHUD = Addressables.LoadAssetAsync<GameObject>("d79990e6848003d438cabcf79e7e5bf7").WaitForCompletion();

            if (vanillaHUD && vanillaHUD.TryGetComponent(out HUD hud) && hud.voidCoinContainer)
            {
                GameObject container = GameObject.Instantiate(hud.voidCoinContainer.gameObject);
                container.name = this.GetType().Name + "Root";
                container.transform.SetParent(hud.voidCoinContainer.transform.parent, worldPositionStays: false);

                MonsterPartPanelController mppc = container.AddComponent<MonsterPartPanelController>();
                mppc.partToTrack = this;

                if (container.gameObject.TryGetComponent(out MoneyText mt))
                {
                    mppc.moneyText = mt;
                }
                
                if (container.transform.Find("BackgroundPanel").TryGetComponent(out RawImage img))
                {
                    img.color = partColor;
                }

                if (container.transform.Find("ValueText").TryGetComponent(out HGTextMeshProUGUI hgtmpugui))
                {
                    hgtmpugui.color = partColor;
                }

                if (container.transform.Find("VoidCoinSign").TryGetComponent(out HGTextMeshProUGUI hgtmpugui2))
                {
                    hgtmpugui2.color = partColor;
                    hgtmpugui2.text = Language.GetStringFormatted(partName); // TO-DO: this should ideally be a sprite of the part or smth lol
                    hgtmpugui2.fontSize = 24;
                    hgtmpugui2.gameObject.name = "DollarSign";
                }
            }
        }
    }

    public class MonsterPartPanelController : MonoBehaviour
    {
        public MoneyText moneyText;
        public UserProfile profile;
        // public static List<MonsterPartPanelController> instances = new List<MonsterPartPanelController>(); idk why i have instance tracking for these in shipmod either
        public BaseMonsterPart partToTrack;

        public void Awake()
        {
            profile = LocalUserManager.GetFirstLocalUser().userProfile;
            if (profile != null && TryGetComponent(out MoneyText mt))
            {
                moneyText = mt;
                moneyText.targetValue = (int)partToTrack.GetNumbedOfOwnedPart(profile);
            }

            if (Config.showAllParts.Value == true)
            {
                gameObject.SetActive(true);
            }
        }

        // would be nice to only update as needed but this is also what vanilla does even for lunar coins :')
        //  feels wrong but no real downside to doing it constantly so whatever right
        public void FixedUpdate()
        {
            if (profile != null && moneyText != null)
            {
                moneyText.targetValue = (int)partToTrack.GetNumbedOfOwnedPart(profile);
            }
        }

        // actually por que
        //public void OnEnable()
        //{
        //    if (!instances.Contains(this))
        //    {
        //        instances.Add(this);
        //    }
        //}

        //public void OnDisable()
        //{
        //    if (instances.Contains(this))
        //    {
        //        instances.Remove(this);
        //    }
        //}
    }
}
