using BepInEx;
using EntityStates;
using MonsterHunter.Content.Enchantments;
using MonsterHunter.Content.Greatswords;
using MonsterHunter.Modules;
using R2API.Networking;
using R2API.Networking.Interfaces;
using Rewired.Utils;
using RoR2;
using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;

namespace MonsterHunter.Content.Components
{
    public class MonsterHunterController : NetworkBehaviour
    {
        public WeaponDef weaponDef { get; private set; }
        public GritHandler gritHandler { get; private set; }

        public float storedChargeValue = 0f;
        public float fallSpeedModifier = 1.1665f;
        public float slashMovementModifier = 3f;
        public float leapSpeed = 25f;
        public float boostTimer = 0f;
        private float zoom;
        private float targetZoom;
        public float zoomSmoothSpeed = 2f;

        private float z = 0.01337f;
        public MeleeWeaponTrail swordTrail;
        public MeleeWeaponTrail swordTrailB;
        public float baseTurnSpeed { get; private set; }
        public HealthComponent healthComponent { get; private set; }
        public Animator animator { get; private set; }
        public RuntimeAnimatorController animatorController { get; private set; }
        public CharacterBody characterBody { get; private set; }
        public CharacterDirection characterDirection { get; private set; }
        public ModelSkinController skinController { get; private set; }
        public CharacterModel characterModel { get; private set; }
        public SkillLocator skillLocator { get; private set; }
        public ChildLocator childLocator { get; private set; }
        public CameraTargetParams cameraController;
        private CharacterCameraParams cameraParams;
        public MonsterHunterPassive passive { get; private set; }
        public MonsterHunterTracker tracker { get; private set; }

        public event Action<GameObject> OnWeaponEquipped;

        public static Action<Inventory> onInventoryUpdate;

        public float stopwatch;
        public float jumpLockoutStopwatch;
        private float notMovingStopwatch;
        private float zoomResetStopwatch;
        private GameObject weaponModelInstance;

        public GameObject tackleEffect;

        private Inventory inventory
        {
            get
            {
                if (this.characterBody && this.characterBody.inventory) return this.characterBody.inventory;
                return null;
            }
        }

        public bool HasEnchantment(string enchantment)
        {
            if (!this.weaponDef) return false;

            if (this.weaponDef.enchantments != null && this.weaponDef.enchantments.Length > 0)
            {
                for (int i = 0; i < this.weaponDef.enchantments.Length; i++)
                {
                    if (!this.weaponDef.enchantments[i].IsNullOrWhiteSpace() && this.weaponDef.enchantments[i] == enchantment) return true;
                }
            }

            return false;
        }

        private void Awake()
        {
            this.gritHandler = this.gameObject.AddComponent<GritHandler>();
            this.characterBody = this.GetComponent<CharacterBody>();
            this.characterDirection = this.GetComponent<CharacterDirection>();
            this.healthComponent = this.GetComponent<HealthComponent>();
            this.baseTurnSpeed = this.GetComponent<CharacterDirection>().turnSpeed;
            Transform modelTransform = this.GetComponent<ModelLocator>().modelTransform;
            this.animator = modelTransform.GetComponent<Animator>();
            if (this.animator) this.animatorController = this.animator.runtimeAnimatorController;
            this.childLocator = modelTransform.GetComponent<ChildLocator>();
            this.characterModel = modelTransform.GetComponent<CharacterModel>();
            this.skillLocator = this.GetComponent<SkillLocator>();
            this.skinController = this.GetComponentInChildren<ModelSkinController>();
            this.passive = this.GetComponent<MonsterHunterPassive>();
            this.tracker = this.GetComponent<MonsterHunterTracker>();
            this.cameraController = this.GetComponent<CameraTargetParams>();

            this.Invoke("SetInventoryHook", 0.5f);
        }

        private void Start()
        {
            this.Invoke("ValidateWeapon", 0.1f);
            this.CreateTackleEffect();
        }

        private void CreateTackleEffect()
        {
            this.tackleEffect = GameObject.Instantiate(Addressables.LoadAssetAsync<GameObject>("RoR2/Base/Bison/BisonBody.prefab").WaitForCompletion().GetComponent<ModelLocator>().modelTransform.Find("BisonArmature/ROOT/SprintEffect").gameObject, this.childLocator.FindChild("Chest"));
            this.tackleEffect.transform.localPosition = new Vector3(0f, 0.35f, 0f);
            this.tackleEffect.transform.localRotation = Quaternion.Euler(new Vector3(270f, 0f, 0f));
            this.tackleEffect.transform.localScale = Vector3.one;

            this.tackleEffect.GetComponent<ParticleSystemRenderer>().material = Addressables.LoadAssetAsync<Material>("RoR2/DLC1/VoidSurvivor/matVoidBlinkTrailCorrupted.mat").WaitForCompletion();
            this.tackleEffect.GetComponent<ParticleSystemRenderer>().trailMaterial = Addressables.LoadAssetAsync<Material>("RoR2/DLC3/ExplosiveJunkBombDestructible/matJunkDroneBombExplosionChargePuffs.mat").WaitForCompletion();
            this.tackleEffect.transform.Find("SmokeRings").localScale = new Vector3(0.25f, 0.25f, 0.75f);
            this.tackleEffect.transform.Find("SmokeRings").GetComponent<ParticleSystemRenderer>().material = Addressables.LoadAssetAsync<Material>("RoR2/Base/Common/VFX/matDustDirectional.mat").WaitForCompletion();
            this.tackleEffect.transform.Find("Glow").GetComponent<ParticleSystemRenderer>().material = Addressables.LoadAssetAsync<Material>("RoR2/DLC3/ExplosiveJunkBombDestructible/matJunkDroneBombExplosionChargePuffs.mat").WaitForCompletion();

            this.tackleEffect.SetActive(false);
        }

        private void ValidateWeapon()
        {
            if (passive.TryGetWeaponFromSkillSlot(out WeaponDef weapon))
            {
                EquipWeapon(weapon);
            }
            else
            {
                this.EquipWeapon(0);
            }
        }

        public void EquipWeapon(int index = 0)
        {
            // lots of leftover code from hunk here. clean up later, might be useful
            /*
            
            if (index >= this.weaponTracker.weaponData.Length)
            {
                this.weaponTracker.ValidateWeapons();
                this.weaponDef = Modules.Weapons.NoWeapon.instance.weaponDef;
                this.HandleAnimationLayer();
                if (this.heldWeaponInstance) Destroy(this.heldWeaponInstance);
                if (this.backWeaponInstance) Destroy(this.backWeaponInstance);

                this.crosshairPrefab = this.weaponDef.crosshairPrefab;
                this.characterBody._defaultCrosshairPrefab = this.crosshairPrefab;

                if (this.onWeaponUpdate == null) return;
                this.onWeaponUpdate(this);
                return;
            }

            this.weaponTracker.equippedIndex = index;

            if (this.weaponTracker.weaponData.Length <= 0)
            {
                this.weaponDef = Modules.Weapons.NoWeapon.instance.weaponDef;
                this.HandleAnimationLayer();
                if (this.heldWeaponInstance) Destroy(this.heldWeaponInstance);
                if (this.backWeaponInstance) Destroy(this.backWeaponInstance);

                this.crosshairPrefab = this.weaponDef.crosshairPrefab;
                this.characterBody._defaultCrosshairPrefab = this.crosshairPrefab;

                if (this.onWeaponUpdate == null) return;
                this.onWeaponUpdate(this);
                return;
            }

            this.weaponDef = this.weaponTracker.weaponData[index].weaponDef;
            if (!this.weaponDef) return;*/

            WeaponDef weaponDef1 = WeaponCatalog.GetWeaponDef(index);
            EquipWeapon(weaponDef1);
        }

        private void EquipWeapon(WeaponDef equippedWeapon)
        {
            if (weaponDef)
            {
                UnApplyEnchantmentsToBody();
            }

            this.weaponDef = equippedWeapon;

            // model
            GameObject modelPrefab = this.weaponDef.modelPrefab;
            if (!modelPrefab) modelPrefab = Content.Weapons.Greatsword.IronGreatsword.instance.modelPrefab;

            Transform baseSord = this.childLocator.FindChild("SwordModel");
            if (baseSord) baseSord.gameObject.SetActive(false);

            if (this.weaponModelInstance) Destroy(this.weaponModelInstance);

            if (modelPrefab)
            {
                string muzzleString = "WeaponR";

                this.weaponModelInstance = GameObject.Instantiate(modelPrefab);
                this.weaponModelInstance.transform.parent = this.childLocator.FindChild(muzzleString);
                this.weaponModelInstance.transform.localPosition = Vector3.zero;
                this.weaponModelInstance.transform.localRotation = Quaternion.identity;
                this.weaponModelInstance.transform.localScale = Vector3.one;
                // TODO rendererinfos. look at itemdisplay code for this
            }

            //make sure to null check
            OnWeaponEquipped?.Invoke(this.weaponModelInstance);

            // crosshair
            //this.crosshairPrefab = this.weaponDef.crosshairPrefab;
            //this.characterBody._defaultCrosshairPrefab = this.crosshairPrefab;

            this.HandleAnimatorOverride();

            ApplyEnchantmentsToBody();
        }

        private void ApplyEnchantmentsToBody()
        {
            for (int i = 0; i < this.weaponDef.enchantments.Length; i++)
            {
                EnchantmentCatalog.GetEnchantmentDef(weaponDef.enchantments[i])?.OnApplied?.Invoke(this);
            }
        }

        private void UnApplyEnchantmentsToBody()
        {
            for (int i = 0; i < this.weaponDef.enchantments.Length; i++)
            {
                EnchantmentCatalog.GetEnchantmentDef(weaponDef.enchantments[i])?.OnUnApplied?.Invoke(this);
            }
        }

        private void HandleAnimatorOverride()
        {
            if (this.animator && this.weaponDef)
            {
                if (this.weaponDef.animatorOverride) this.animator.runtimeAnimatorController = this.weaponDef.animatorOverride;
                else this.animator.runtimeAnimatorController = this.animatorController;
            }
        }

        private void SetInventoryHook()
        {
            if (this.inventory)
            {
                this.inventory.onInventoryChanged += this.Inventory_onInventoryChanged;
                this.inventory.onItemAddedClient += this.Inventory_onItemAddedClient;
            }
        }

        private void Inventory_onInventoryChanged()
        {
            if (this.inventory)
            {
            }

            if (onInventoryUpdate != null)
            {
                onInventoryUpdate(this.inventory);
            }
        }

        private void Inventory_onItemAddedClient(ItemIndex obj)
        {
            if (this.inventory)
            {
                if (ItemCatalog.GetItemDef(obj) == RoR2Content.Items.FlatHealth)
                {
                    if (!this.inventory.gameObject.GetComponent<SOTASTY>())
                    {
                        this.inventory.gameObject.AddComponent<SOTASTY>();
                        Util.PlaySound("sfx_mh_bbq_success", this.gameObject);
                        this.Invoke("MMMMSOTASTY", 0.75f);
                    }
                }
            }

            if (onInventoryUpdate != null)
            {
                onInventoryUpdate(this.inventory);
            }
        }

        private void MMMMSOTASTY()
        {
            Util.PlaySound("sfx_mh_sotasty", this.gameObject);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1)) this.EquipWeapon(0);
            if (Input.GetKeyDown(KeyCode.Alpha2)) this.EquipWeapon(1);
            if (Input.GetKeyDown(KeyCode.Alpha3)) this.EquipWeapon(2);
            if (Input.GetKeyDown(KeyCode.Alpha4)) this.EquipWeapon(3);
        }

        private void FixedUpdate()
        {
            this.stopwatch += Time.fixedDeltaTime;
            this.jumpLockoutStopwatch -= Time.fixedDeltaTime;
            this.zoomResetStopwatch -= Time.fixedDeltaTime;
            this.boostTimer -= Time.fixedDeltaTime;

            if (this.hasAuthority)
            {
                if (this.characterBody.inputBank.moveVector.magnitude <= 0.1f && this.characterBody.characterMotor.isGrounded) this.notMovingStopwatch += Time.fixedDeltaTime;
                else this.notMovingStopwatch = 0f;

                if (this.cameraController)
                {
                    this.cameraParams = this.cameraController.cameraParams;
                    if (!this.cameraParams.IsNullOrDestroyed())
                    {
                        if (this.z == 0.01337f) this.z = this.cameraParams.data.idealLocalCameraPos.value.z;
                        if (this.zoomResetStopwatch <= 0f) this.targetZoom = 0f;
                        this.zoom = Mathf.Lerp(this.zoom, this.targetZoom, Time.fixedDeltaTime * this.zoomSmoothSpeed);
                        this.cameraParams.data.idealLocalCameraPos.value.z = this.z + this.zoom;
                    }
                }
            }
        }

        public void SetZoom(float newZoom, float duration)
        {
            this.targetZoom = newZoom;
            this.zoomResetStopwatch = duration;
        }

        private void OnDestroy()
        {
            if (this.z != 0.01337f && !this.cameraParams.IsNullOrDestroyed())
            {
                this.cameraParams.data.idealLocalCameraPos.value.z = this.z;
            }
        }

        public void ResetToNeutral()
        {
            foreach (EntityStateMachine e in this.gameObject.GetComponents<EntityStateMachine>())
            {
                if (e && e.customName == "Body")
                {
                    if (e.state.GetType() != typeof(SkillStates.MonsterHunter.MainState)) e.SetInterruptState(new SkillStates.MonsterHunter.MainState(), InterruptPriority.Frozen);
                }
            }
            foreach (EntityStateMachine e in this.gameObject.GetComponents<EntityStateMachine>())
            {
                if (e && e.customName == "Weapon")
                {
                    e.SetInterruptState(new EntityStates.Idle(), InterruptPriority.Frozen);
                }
            }
        }

        public bool SetWeaponState(EntityState newState, InterruptPriority i = InterruptPriority.Skill)
        {
            if (!this.characterBody.isPlayerControlled) i = InterruptPriority.Any;

            foreach (EntityStateMachine e in this.gameObject.GetComponents<EntityStateMachine>())
            {
                if (e && e.customName == "Weapon")
                {
                    return e.SetInterruptState(newState, i);
                };
            }

            return false;
        }

        public void ServerGetMonsterPart(int index)
        {
            NetworkIdentity identity = this.GetComponent<NetworkIdentity>();
            if (!identity) return;

            new SyncMonsterPartPickup(identity.netId, index).Send(NetworkDestination.Clients);
            new SyncItemPickupNotification(identity.netId, (int)PartCatalog.FindItemDefFromPartIndex((PartIndex)index).itemIndex).Send(NetworkDestination.Clients);
        }

        public void ClientGetMonsterPart(int index)
        {
            Debug.Log("MonsterHunterController.ClientGetMonsterPart : Client Get Monster Part");
            PartCatalog.AttemptGrantPart((PartIndex)index, LocalUserManager.GetFirstLocalUser().userProfile);
        }
    }
}