using EntityStates;
using MonsterHunter.Content.Components;
using MonsterHunter.SkillStates.MonsterHunter.Greatsword;
using RoR2;
using UnityEngine;
using UnityEngine.Networking;

namespace MonsterHunter.SkillStates.SwaxeHunterStates.Swaxe
{
    public class SwaxeSwordCounterSlash : BaseSkillState
    {
        public float baseDuration => 1;// SwaxeHunter.m3s_Counter_Duration.Value;

        private GameObject counter;
        private Transform mainhurtBoxTransform;

        public override void OnEnter()
        {
            base.OnEnter();

            PlayAnimation("FullBody, Override", "Counter", "Action.playbackRate", baseDuration);
            mainhurtBoxTransform = FindModelChild("MainHurtbox");
            //todo the wacky client side hitboxes won't work without this spawned
            if (NetworkServer.active)
            {
                counter = Instantiate(Modules.MonsterHunterAssets.counterHurtBoxPrefab, mainhurtBoxTransform.position, mainhurtBoxTransform.rotation);
                counter.GetComponent<SwaxeCounterHurtBox>().Init(gameObject);
            }
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (NetworkServer.active)
            {
                counter.transform.position = mainhurtBoxTransform.position;
            }
            if(isAuthority && fixedAge > baseDuration)
            {
                float damage = GetComponent<SwaxeCounterReporter>().ConsumeDamageAuthority();
                var nextState = new SwaxeSwordCounterSlashRetaliate();
                nextState.inDamage = damage / damageStat * 6;
                outer.SetNextState(nextState);
            }
        }

        public override void OnExit()
        {
            if (NetworkServer.active)
            {
                Destroy(counter);
            }

            base.OnExit();
        }
    }
    
    public class SwaxeSwordCounterSlashRetaliate : Combo
    {
        public float inDamage;

        public override float damageCoefficient => inDamage;
    }
}
