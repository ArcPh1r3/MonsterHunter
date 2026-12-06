using UnityEngine;
using RoR2;
using EntityStates;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;
using MonsterHunter.Content.Enchantments;

namespace MonsterHunter.SkillStates.MonsterHunter.Greatsword
{
    public class ChargeSlash : BaseMonsterHunterSkillState
    {
        protected override bool normalizeModel => true;
        protected override bool turningAllowed
            { get { return this.airSlash; } }

        public float baseDuration = 1f;

        private float duration;
        private float lateWindow = 2f;
        private float stopwatch;
        public int charge = 0;
        private bool airSlash = false;
        private CharacterCameraParams cameraParams;
        private bool isBoosted = false;
        private float cap = 3f;

        public override void OnEnter()
        {
            base.OnEnter();
            this.duration = this.baseDuration;// / this.attackSpeedStat;
            this.characterMotor.mass *= 100f;

            this.isBoosted = this.monsterHunter.boostTimer > 0f;
            this.monsterHunter.boostTimer = 0f;

            if (NetworkServer.active) this.characterBody.AddBuff(RoR2Content.Buffs.ArmorBoost);

            if (!this.isGrounded)
            {
                this.PlaySound("sfx_mh_foley_02");
                this.PlaySound("sfx_mh_charge_start");
                //if (this.isBoosted) this.PlaySound("sfx_mh_foley_03");
                if (this.isBoosted) base.PlayAnimation("FullBody, Override", "ChargeAirBoosted", "Action.playbackRate", this.duration);
                else base.PlayAnimation("FullBody, Override", "ChargeAir", "Action.playbackRate", this.duration);
                this.characterMotor.velocity *= 0.25f;
                this.characterMotor.velocity.y = 3f;
                this.airSlash = true;
                this.duration = 0.36f;
            }
            else
            {
                this.PlaySound("sfx_mh_foley_01");
                this.PlaySound("sfx_mh_charge_start");
                base.PlayCrossfade("FullBody, Override", "ChargeGroundStart", "Action.playbackRate", this.duration * 0.5f, 0.1f);
            }

            //this.cameraParams = this.GetComponent<CameraTargetParams>().cameraParams;
            //if (this.cameraParams && base.isAuthority) this.z = this.cameraParams.data.idealLocalCameraPos.value.z;
        }

        public override void OnExit()
        {
            base.OnExit();
            //if (this.cameraParams && base.isAuthority) this.cameraParams.data.idealLocalCameraPos.value.z = this.z;
            this.characterMotor.mass *= 0.01f;
            if (NetworkServer.active) this.characterBody.RemoveBuff(RoR2Content.Buffs.ArmorBoost);
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.stopwatch += Time.fixedDeltaTime;
            this.monsterHunter.jumpLockoutStopwatch = 0.1f;
            this.characterBody.outOfCombatStopwatch = 0f;
            this.characterBody.isSprinting = false;
            if (this.airSlash) this.StartAimMode(0.1f);

            this.monsterHunter.SetZoom(0.25f + (this.charge * -2f), 1f);

            if (this.characterMotor.velocity.y >= this.cap) this.characterMotor.velocity.y = this.cap;

            if (this.isGrounded) this.characterMotor.moveDirection *= 0f;
            else this.characterMotor.moveDirection *= 0.75f;

            /*if (!this.airSlash && base.isAuthority)
            {
                if (this.inputBank.jump.justPressed && base.fixedAge >= 0.5f)
                {
                    this.outer.SetNextState(new Quickstep
                    {
                        charge = this.charge
                    });
                    return;
                }
            }*/

            if (this.characterMotor.velocity.y > 0f && this.airSlash) this.characterMotor.velocity.y *= this.monsterHunter.fallSpeedModifier;

            if (this.skillLocator && this.skillLocator.secondary && this.skillLocator.secondary.stock == 0)
            {
                if (this.stopwatch >= this.duration * this.lateWindow)
                {
                    // force slash with a penalty
                    if (base.isAuthority)
                    {
                        if (this.airSlash)
                        {
                            // no penalty for aerial slash (:
                            this.outer.SetNextState(new AirSlash
                            {
                                charge = this.charge,
                                isBoosted = this.isBoosted
                            });
                            return;
                        }
                        else
                        {
                            // no overcharge. too harsh here
                            //int newCharge = Mathf.RoundToInt(Mathf.Clamp(this.charge - 1, 0, Mathf.Infinity));

                            if (this.inputBank.moveVector.magnitude > 0.1f)
                            {
                                this.outer.SetNextState(new LeapSlash
                                {
                                    charge = this.charge,
                                    isBoosted = this.isBoosted
                                });
                            }
                            else
                            {
                                this.outer.SetNextState(new SlashStartup
                                {
                                    charge = this.charge,
                                    isBoosted = this.isBoosted
                                });
                            }
                            return;
                        }
                    }
                }
            }

            float chargeTimer = this.duration;
            if (this.charge == 0 && !this.airSlash) chargeTimer *= 0.5f;

            // focus
            if (this.HasEnchantment(EnchantmentCatalog.Focus1)) chargeTimer /= 1.1f;
            if (this.HasEnchantment(EnchantmentCatalog.Focus2)) chargeTimer /= 1.2f;
            if (this.HasEnchantment(EnchantmentCatalog.Focus3)) chargeTimer /= 1.3f;

            if (this.stopwatch >= chargeTimer)
            {
                this.AddCharge();
            }

            //if (this.cameraParams && base.isAuthority)
            //{
                //float desiredZ = this.z * Util.Remap(this.charge, 0f, 1f, 1f, 1.75f);
                //this.cameraParams.data.idealLocalCameraPos.value.z = desiredZ;
            //}

            if (base.isAuthority)
            {
                if (!this.airSlash)
                {
                    if (this.inputBank && !this.inputBank.skill2.down && base.fixedAge >= 0.4f)
                    {
                        // grounded slash
                        if (this.inputBank.moveVector.magnitude > 0.1f)
                        {
                            this.outer.SetNextState(new LeapSlash
                            {
                                charge = this.charge,
                                isBoosted = this.isBoosted
                            });
                        }
                        else
                        {
                            this.outer.SetNextState(new SlashStartup
                            {
                                charge = this.charge,
                                isBoosted = this.isBoosted
                            });
                        }
                        return;
                    }
                }
                else
                {
                    if (this.inputBank && !this.inputBank.skill2.down && base.fixedAge >= 0.25f)
                    {
                        // standard aerial slash
                        this.outer.SetNextState(new AirSlash
                        {
                            charge = this.charge,
                            isBoosted = this.isBoosted
                        });
                        return;
                    }

                    if (this.isGrounded)
                    {
                        // grounded slash, but instant
                        this.outer.SetNextState(new AirSlash
                        {
                            charge = this.charge,
                            isBoosted = this.isBoosted
                        });
                        return;
                    }
                }
            }
        }

        private void AddCharge()
        {
            if (this.skillLocator && this.skillLocator.secondary && this.skillLocator.secondary.stock == 0) return;

            this.charge++;
            this.stopwatch = 0f;
            if (this.skillLocator && this.skillLocator.secondary) this.skillLocator.secondary.DeductStock(1);

            // woo!
            this.duration *= 0.9f;

            // animate
            if (!this.airSlash)
            {
                base.PlayAnimation("FullBody, Override", "ChargeGround", "Action.playbackRate", this.duration);
            }

            //if (this.airSlash)
            //{
            //      slight lift if midair
            //      if (this.characterMotor.velocity.y <= 2f) this.characterMotor.velocity.y = 2f;
            //}

            float pitch = 1f + (this.charge * 0.5f);
            // spawn effect
            if (!this.airSlash)
            {
                if (this.HasEnchantment(EnchantmentCatalog.RockSteady)) this.TryStun();

                if (this.charge == 1) this.PlaySound("sfx_mh_charge2_01");
                else if (this.charge == 2) this.PlaySound("sfx_mh_charge2_02");
                else if (this.charge == 3) this.PlaySound("sfx_mh_charge2_03");
                else this.PlaySound("sfx_mh_charge_air", pitch);
                //this.PlaySound("sfx_mh_charge", pitch);
                EffectManager.SpawnEffect(Modules.MonsterHunterAssets.groundPunchEffectPrefab, new EffectData
                    {
                        origin = this.transform.position + (Vector3.up * -1.1f),
                        rotation = Quaternion.identity,
                        scale = 1f
                    }, false);
            }
            else this.PlaySound("sfx_mh_charge_air", pitch);

            // add temporaryoverlay
            if (this.modelLocator && this.modelLocator.modelTransform)
            {
                TemporaryOverlayInstance temporaryOverlay = TemporaryOverlayManager.AddOverlay(this.modelLocator.modelTransform.gameObject);
                temporaryOverlay.duration = 0.5f;
                temporaryOverlay.destroyComponentOnEnd = true;
                temporaryOverlay.originalMaterial = Addressables.LoadAssetAsync<Material>("RoR2/Base/CritOnUse/matFullCrit.mat").WaitForCompletion();
                temporaryOverlay.inspectorCharacterModel = this.modelLocator.modelTransform.GetComponent<CharacterModel>();
                temporaryOverlay.alphaCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
                temporaryOverlay.animateShaderAlpha = true;
            }
        }

        private void TryStun()
        {
            this.PlaySound("sfx_rob_heavyboot_land");

            if (base.isAuthority)
            {
                BlastAttack blastAttack = new BlastAttack();
                blastAttack.radius = 5f;
                blastAttack.procCoefficient = 1f;
                blastAttack.position = this.transform.position;
                blastAttack.attacker = this.gameObject;
                blastAttack.crit = false;
                blastAttack.baseDamage = 0f;
                blastAttack.falloffModel = BlastAttack.FalloffModel.None;
                blastAttack.baseForce = 0f;
                blastAttack.bonusForce = Vector3.up * 500f;
                blastAttack.teamIndex = TeamComponent.GetObjectTeam(blastAttack.attacker);
                blastAttack.damageType = DamageType.Stun1s | DamageType.BypassArmor | DamageType.BypassBlock | DamageType.NonLethal;
                blastAttack.attackerFiltering = AttackerFiltering.NeverHitSelf;
                blastAttack.losType = BlastAttack.LoSType.None;

                blastAttack.Fire();
            }
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.Pain;
        }
    }
}