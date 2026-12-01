using MonsterHunter;
using MonsterHunter.Modules;
using RoR2;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MonsterHunter.Content.Components.UI
{
    public class MonsterPartNotification : MonoBehaviour
    {
        public ItemDef itemDef;
        public int amount;

        public float smoothSpeed = 0.5f;
        public float fadeSpeed = 12f;

        public Vector3 inactivePosition;
        public Vector3 activePosition;

        public float stopwatch;

        private Image itemIcon;
        private Image secondaryIcon;
        private TextMeshProUGUI nameText;
        private TextMeshProUGUI descText;
        private TextMeshProUGUI amountText;
        private GameObject newIcon;
        private GameObject descriptionBox;
        private GameObject amountBox;
        private CanvasGroup canvasGroup;
        private float alpha = 0f;

        private void Awake()
        {
            this.itemIcon = this.transform.Find("Icon").gameObject.GetComponent<Image>();
            this.secondaryIcon = this.transform.Find("SecondaryIcon").gameObject.GetComponent<Image>();
            this.nameText = this.transform.Find("TitleBar/Title").gameObject.GetComponent<TextMeshProUGUI>();
            this.descText = this.transform.Find("DescriptionBox/Description").gameObject.GetComponent<TextMeshProUGUI>();
            this.amountText = this.transform.Find("AmountBox/Amount").gameObject.GetComponent<TextMeshProUGUI>();
            this.newIcon = this.transform.Find("NewOverlay").gameObject;
            this.descriptionBox = this.transform.Find("DescriptionBox").gameObject;
            this.amountBox = this.transform.Find("AmountBox").gameObject;
            this.canvasGroup = this.GetComponent<CanvasGroup>();

            this.nameText.font = Modules.MonsterHunterAssets.hgFont;
            this.descText.font = Modules.MonsterHunterAssets.hgFont;
            this.amountText.font = Modules.MonsterHunterAssets.hgFont;
        }

        private void Start()
        {
            this.transform.localPosition = this.inactivePosition;
        }

        private void FixedUpdate()
        {
            this.stopwatch -= Time.fixedDeltaTime;

            if (this.stopwatch > 0f)
            {
                this.alpha = Mathf.Clamp01(this.alpha + (this.fadeSpeed * Time.fixedDeltaTime));
                this.canvasGroup.alpha = this.alpha;
                this.transform.localPosition = Vector3.Lerp(this.transform.localPosition, this.activePosition, Time.fixedDeltaTime * this.smoothSpeed);
            }
            else
            {
                this.alpha = Mathf.Clamp01(this.alpha - (this.fadeSpeed * Time.fixedDeltaTime));
                this.canvasGroup.alpha = this.alpha;
                this.transform.localPosition = Vector3.Lerp(this.transform.localPosition, this.inactivePosition, Time.fixedDeltaTime * this.smoothSpeed * 0.5f);
            }
        }

        public void RefreshAndAddStack()
        {
            this.amount++;

            if (Modules.Helpers.getLocalUserBody)
            {
                Inventory inventory = Modules.Helpers.getLocalUserBody.master.inventory;
                //if (inventory) this.amount = inventory.GetItemCountEffective(this.itemDef);
                this.amount = PartCatalog.GetPartAmount(PartCatalog.FindPartIndexFromItemDef(this.itemDef));
            }

            this.amountText.text = this.amount.ToString();
            if (this.stopwatch <= 3f) this.stopwatch = 3f;
        }

        private void ShowCustomInteraction()
        {
            /*if (Modules.MonsterHunterAssets.customItemInteractionNotifications.ContainsKey(this.itemDef) && Modules.Helpers.isLocalUserHunk)
            {
                this.itemIcon.sprite = Modules.HunkAssets.mainAssetBundle.LoadAsset<Sprite>("texHunk2Icon");
                this.nameText.text = Language.GetString(MainPlugin.developerPrefix + "_HUNK_ITEM_EFFECT_TITLE");
                this.descText.text = Language.GetString(Modules.HunkAssets.customItemInteractionNotifications[this.itemDef]);
                this.secondaryIcon.sprite = this.GetSprite(this.itemDef);
                this.secondaryIcon.gameObject.SetActive(true);
                this.newIcon.SetActive(false);
                this.nameText.color = Modules.Survivors.Hunk.characterColor;
                Util.PlaySound("sfx_hunk_menu_click", this.gameObject);
            }*/
        }

        private Sprite GetSprite(ItemDef itemDef)
        {
            if (itemDef.pickupIconSprite) return itemDef.pickupIconSprite;
            else if (itemDef.pickupIconSpriteReference.RuntimeKeyIsValid()) return itemDef.pickupIconSpriteReference.LoadAssetAsync().WaitForCompletion();
            return null;
        }

        public void Init(ItemDef itemDef, ItemDef oldItemDef)
        {
            this.itemDef = itemDef;

            if (!this.itemDef) return;
            if (!oldItemDef) return;

            this.nameText.text = Language.GetStringFormatted(this.itemDef.nameToken);
            this.descText.text = Language.GetStringFormatted(this.itemDef.descriptionToken);
            this.itemIcon.sprite = this.GetSprite(this.itemDef);
            this.secondaryIcon.sprite = this.GetSprite(oldItemDef);

            this.secondaryIcon.gameObject.SetActive(true);
            this.newIcon.SetActive(false);

            //sfx_hunk_get_common
            //sfx_hunk2_ammo_get
            string soundString = "sfx_hunk_get_common";

            switch (this.itemDef.tier)
            {
                case ItemTier.Tier1:
                    this.nameText.color = Modules.Helpers.whiteItemColor;
                    break;
                case ItemTier.Tier2:
                    this.nameText.color = Modules.Helpers.greenItemColor;
                    break;
                case ItemTier.Tier3:
                    this.nameText.color = Modules.Helpers.redItemColor;
                    soundString = "sfx_hunk_get_rare";
                    break;
                case ItemTier.Boss:
                    this.nameText.color = Modules.Helpers.yellowItemColor;
                    soundString = "sfx_hunk_get_rare";
                    break;
                case ItemTier.Lunar:
                    this.nameText.color = Modules.Helpers.lunarItemColor;
                    break;
                case ItemTier.VoidTier1:
                    this.nameText.color = Modules.Helpers.voidItemColor;
                    break;
                case ItemTier.VoidTier2:
                    this.nameText.color = Modules.Helpers.voidItemColor;
                    break;
                case ItemTier.VoidTier3:
                    this.nameText.color = Modules.Helpers.voidItemColor;
                    soundString = "sfx_hunk_get_rare";
                    break;
                case ItemTier.VoidBoss:
                    this.nameText.color = Modules.Helpers.voidItemColor;
                    soundString = "sfx_hunk_get_rare";
                    break;
                case ItemTier.Hex:
                    this.nameText.color = Modules.Helpers.voidItemColor;
                    soundString = "sfx_hunk_get_rare";
                    break;
                case ItemTier.Cursed:
                    this.nameText.color = Modules.Helpers.voidItemColor;
                    soundString = "sfx_hunk_get_rare";
                    break;
                case ItemTier.FoodTier:
                    this.nameText.color = Modules.Helpers.redItemColor;
                    soundString = "sfx_hunk_get_rare";
                    break;
                default:
                    this.nameText.color = Modules.Helpers.whiteItemColor;
                    break;
            }

            //Util.PlaySound(soundString, this.gameObject);

            Content.Survivors.MonsterHunter.discoveredItems.Add(this.itemDef);

            this.descText.text = Language.GetStringFormatted(this.itemDef.pickupToken);
            this.stopwatch = 5f;

            this.amountBox.SetActive(false);
            this.descriptionBox.SetActive(true);
        }

        public void Init(ItemDef itemDef, int amount)
        {
            this.itemDef = itemDef;
            this.amount = amount;

            if (!this.itemDef) return;

            this.nameText.text = Language.GetString(this.itemDef.nameToken);
            this.itemIcon.sprite = this.GetSprite(this.itemDef);

            this.secondaryIcon.gameObject.SetActive(false);

            string soundString = "sfx_hunk_get_common";

            switch (this.itemDef.tier)
            {
                case ItemTier.Tier1:
                    this.nameText.color = Modules.Helpers.whiteItemColor;
                    break;
                case ItemTier.Tier2:
                    this.nameText.color = Modules.Helpers.greenItemColor;
                    soundString = "sfx_hunk2_ammo_get";
                    break;
                case ItemTier.Tier3:
                    this.nameText.color = Modules.Helpers.redItemColor;
                    soundString = "sfx_hunk_get_rare";
                    break;
                case ItemTier.Boss:
                    this.nameText.color = Modules.Helpers.yellowItemColor;
                    soundString = "sfx_hunk_get_rare";
                    break;
                case ItemTier.Lunar:
                    this.nameText.color = Modules.Helpers.lunarItemColor;
                    break;
                case ItemTier.VoidTier1:
                    this.nameText.color = Modules.Helpers.voidItemColor;
                    break;
                case ItemTier.VoidTier2:
                    this.nameText.color = Modules.Helpers.voidItemColor;
                    break;
                case ItemTier.VoidTier3:
                    this.nameText.color = Modules.Helpers.voidItemColor;
                    soundString = "sfx_hunk_get_rare";
                    break;
                case ItemTier.VoidBoss:
                    this.nameText.color = Modules.Helpers.voidItemColor;
                    soundString = "sfx_hunk_get_rare";
                    break;
                case ItemTier.Hex:
                    this.nameText.color = Modules.Helpers.voidItemColor;
                    soundString = "sfx_hunk_get_rare";
                    break;
                case ItemTier.Cursed:
                    this.nameText.color = Modules.Helpers.voidItemColor;
                    soundString = "sfx_hunk_get_rare";
                    break;
                case ItemTier.FoodTier:
                    this.nameText.color = Modules.Helpers.redItemColor;
                    soundString = "sfx_hunk_get_rare";
                    break;
                default:
                    this.nameText.color = Modules.Helpers.whiteItemColor;
                    break;
            }

            Util.PlaySound(soundString, this.gameObject);

            if (Content.Survivors.MonsterHunter.discoveredItems.Contains(this.itemDef))
            {
                if (Modules.Helpers.getLocalUserBody)
                {
                    Inventory inventory = Modules.Helpers.getLocalUserBody.master.inventory;
                    //if (inventory) this.amount = inventory.GetItemCountEffective(this.itemDef);
                    this.amount = PartCatalog.GetPartAmount(PartCatalog.FindPartIndexFromItemDef(this.itemDef));
                }

                this.amountText.text = this.amount.ToString();
                this.stopwatch = 3f;

                this.newIcon.SetActive(false);
                this.amountBox.SetActive(true);
                this.descriptionBox.SetActive(false);
            }
            else
            {
                Content.Survivors.MonsterHunter.discoveredItems.Add(this.itemDef);

                this.descText.text = Language.GetString(this.itemDef.pickupToken);
                this.stopwatch = 5f;

                this.newIcon.SetActive(true);
                this.amountBox.SetActive(false);
                this.descriptionBox.SetActive(true);

                // custom logic for custom interactions
                /*if (Modules.MonsterHunterAssets.customItemInteractionNotifications.ContainsKey(this.itemDef) && Modules.Helpers.isLocalUserHunk)
                {
                    this.stopwatch = 8f;
                    this.CancelInvoke();
                    this.Invoke("ShowCustomInteraction", 4f);
                }*/
            }
        }
    }
}