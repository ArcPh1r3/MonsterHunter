using BepInEx;
using HG.Reflection;
using MonsterHunter.Content.MonsterParts;
using Newtonsoft.Json.Utilities;
using R2API.Utils;
using RoR2;
using System;
using System.Reflection;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace MonsterHunter.Modules
{
    public enum PartIndex
    {
        None = -1,
    }

    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public sealed class RegisterPartAttribute : SearchableAttribute
    {
        [CompilableComment("unique identifier for part type. should be the same as the class name also")]
        public string identifier { get; private set; }

        [CompilableComment("relative drop weight for this part type")]
        public float weight { get; private set; }

        [CompilableComment("name of the body to associate this part with")]
        public string bodyName { get; private set; }

        public RegisterPartAttribute(string identifier, float weight, string bodyName)
        {
            this.identifier = identifier;
            this.weight = weight;
            this.bodyName = bodyName;
        }
    }

    public static class PartCatalog
    {
        public readonly struct RegisteredPart
        {
            public readonly PartIndex partIndex;
            public readonly string identifier;
            public readonly string bodyName;
            public readonly float weight;
            public readonly Type partType;

            internal RegisteredPart(PartIndex partIndex, Type partType, string identifier, string bodyName, float weight)
            {
                this.partIndex = partIndex;
                this.identifier = identifier;
                this.bodyName = bodyName;
                this.weight = weight;
                this.partType = partType;
            }
        }

        private static RegisteredPart[] _registeredParts = Array.Empty<RegisteredPart>();
        public static int registeredPartCount => _registeredParts.Length;
        private static readonly Dictionary<Type, BaseMonsterPart> _partInstances = new Dictionary<Type, BaseMonsterPart>();
        private static Dictionary<Type, PartIndex> _typeToPartIndex = new Dictionary<Type, PartIndex>();
        private static Dictionary<PartIndex, Type> _partIndexToType = new Dictionary<PartIndex, Type>();
        private static Dictionary<string, PartIndex> _identifierToPartIndex = new Dictionary<string, PartIndex>();
        private static Dictionary<PartIndex, ItemDef> _partIndexToItemDef = new Dictionary<PartIndex, ItemDef>();
        private static Dictionary<ItemDef, PartIndex> _itemDefToPartIndex = new Dictionary<ItemDef, PartIndex>();
        private static Dictionary<PartIndex, string> _partIndexToBodyName = new Dictionary<PartIndex, string>();
        private static Dictionary<PartIndex, float> _partIndexToWeight = new Dictionary<PartIndex, float>();

        private static List<BodyIndex> _bodiesWithAssociatedParst = new List<BodyIndex>();
        private static List<string> _bodyNamesToTryWeLiveInHell = new List<string>();
        public static List<ItemDef> _partItemDefs = new List<ItemDef>();
        private static Dictionary<string, List<PartIndex>> _bodyNamesToPartIndicies = new Dictionary<string, List<PartIndex>>();
        private static Dictionary<BodyIndex, List<PartIndex>> _bodyIndexToPartIndices = new Dictionary<BodyIndex, List<PartIndex>>();
        private static Dictionary<BodyIndex, WeightedSelection<PartIndex>> _bodyIndexToPartSelection = new Dictionary<BodyIndex, WeightedSelection<PartIndex>>();

        // this timings a little finnicky. if its too soon then the searchable attribute wont return any results
        [InitDuringStartupPhase(GameInitPhase.PreSplash)]
        public static void Initalize()
        {
            Debug.Log("MonsterHunter.PartCatalog.Initialize : Initializing monster parts");

            List<RegisterPartAttribute> foundParts = new List<RegisterPartAttribute>();
            SearchableAttribute.GetInstances<RegisterPartAttribute>(foundParts);
            Debug.Log("MonsterHunter.PartCatalog.Initialize : Initial scan found " + foundParts.Count + " parts to attempt to register..");

            List<RegisterPartAttribute> validParts = new List<RegisterPartAttribute>();
            Type baseType = typeof(BaseMonsterPart);

            // validate parts
            foreach (RegisterPartAttribute part in foundParts)
            {
                Type type = (Type)part.target;

                if (type.IsAbstract)
                {
                    Debug.LogWarning("MonsterHunter.PartCatalog.Initialize : " + type.FullName + " is Abstract and can't be registered");
                    continue;
                }

                if (!type.IsSubclassOf(baseType))
                {
                    Debug.LogWarning("MonsterHunter.PartCatalog.Initialize : " + type.FullName + " does not derive from BaseMonsterPart and will not be registered");
                    continue;
                }

                if (string.IsNullOrWhiteSpace(part.identifier))
                {
                    Debug.LogWarning("MonsterHunter.PartCatalog.Initialize : " + type.FullName + " has null/whitespace identifier and will not be registered");
                    continue;
                }

                if (part.weight <= 0)
                {
                    Debug.LogWarning("MonsterHunter.PartCatalog.Initialize : " + type.FullName + " has a weight of 0 or less and will not be registered");
                    continue;
                }

                validParts.Add(part);
            }

            // maybe overkill to fully catalogue these but oh well lets have some fun
            validParts.Sort((a, b) => string.CompareOrdinal(a.identifier, b.identifier));
            Array.Resize(ref _registeredParts, validParts.Count);

            // add each part to catalog + dicts
            for (PartIndex i = 0; i < (PartIndex)validParts.Count; ++i)
            {
                RegisterPartAttribute att = validParts[(int)i];
                Type targetType = (Type)att.target;

                _identifierToPartIndex.Add(att.identifier, i);
                _typeToPartIndex.Add(targetType, i);
                _partIndexToType.Add(i, targetType);

                BaseMonsterPart instance = (BaseMonsterPart)Activator.CreateInstance(targetType, true);
                _partInstances.Add(targetType, instance);
                // initialize an instance of each part type to set up their HUD components & setup itemdef
                instance.Initialize();

                ItemDef partItemDef = instance.GetItemDef();
                if (partItemDef != null)
                {
                    _partIndexToItemDef.Add(i, partItemDef);
                    _itemDefToPartIndex.Add(partItemDef, i);
                    _partItemDefs.Add(partItemDef);
                }
                else
                {
                    Debug.LogError("MonsterHunter.PartCatalog.Initialize : Failed to find ItemDef associated wtih " + targetType.FullName + "!!");
                    continue;
                }

                if (!att.bodyName.IsNullOrWhiteSpace())
                {
                    _partIndexToBodyName.Add(i, att.bodyName); // SIIIIIIIIIIGHHHHHHH

                    if (!_bodyNamesToTryWeLiveInHell.Contains(att.bodyName))
                    {
                        _bodyNamesToTryWeLiveInHell.Add(att.bodyName);
                    }

                    if (!_bodyNamesToPartIndicies.TryGetValue(att.bodyName, out var parts))
                    {
                        parts = new List<PartIndex>();
                        _bodyNamesToPartIndicies.Add(att.bodyName, parts);
                    }

                    parts.Add(i);
                }

                _partIndexToWeight.Add(i, att.weight);

                RegisteredPart part = new RegisteredPart(i, targetType, att.identifier, att.bodyName, att.weight);
                _registeredParts[(int)i] = part;
            }

            Debug.Log("MonsterHunter.PartCatalog.Initialize : Initialized a total of " + _registeredParts.Length + " parts!");
        }

        public static void InitializationSoGoodWeDoItASecondTime()
        {
            // to-do: stop crying over this or at least put a giant ascii mario sit emoji over it if its gonna stay
            // this foreach and the foreach below could be compressed into one foreach im sure but im just hastily restructuring this for the sake of making it work atp
            // TO-DO: review and probably rewrite this logic :')
            Debug.Log("MonsterHunter.PartCatalog.Initialize : Attempting to locate and assign parts to " + _bodyNamesToTryWeLiveInHell.Count + " bodies.");
            foreach (string s in _bodyNamesToTryWeLiveInHell)
            {
                BodyIndex bodyIndex = BodyCatalog.FindBodyIndex(s);
                if (bodyIndex != BodyIndex.None)
                {

                    if (_bodyNamesToPartIndicies.TryGetValue(s, out var parts))
                    {
                        _bodyIndexToPartIndices.Add(bodyIndex, parts);
                    }

                    // i actually wnat to kill myself as i rewrite this

                    // add body to list of ones with parts
                    if (!_bodiesWithAssociatedParst.Contains(bodyIndex))
                    {
                        _bodiesWithAssociatedParst.Add(bodyIndex);
                    }
                }
                else
                {
                    Debug.LogError("MonsterHunter.PartCatalog.Initialize : Failed to find BodyPrefab from string \"" + s + "\"!!");
                }
            }

            // make weighted selections of all registered parts
            foreach (BodyIndex bodyi in _bodiesWithAssociatedParst)
            {
                Debug.Log("MonsterHunter.PartCatalog.Initialize : Creating WeightedSelection for " + BodyCatalog.GetBodyName(bodyi));
                WeightedSelection<PartIndex> selection = new WeightedSelection<PartIndex>();
                if (_bodyIndexToPartIndices.TryGetValue(bodyi, out var parts))
                {
                    foreach (PartIndex i in parts)
                    {
                        if (_partIndexToWeight.TryGetValue(i, out float w))
                        {
                            selection.AddChoice(i, w);
                        }
                    }
                }

                _bodyIndexToPartSelection.Add(bodyi, selection);
            }
        }

        [ConCommand(commandName = "list_monsterparts", flags = ConVarFlags.None, helpText = "Lists all registered Monster Parts.")]
        private static void CC_ListParts(ConCommandArgs args)
        {
            var parts = new List<PartCatalog.RegisteredPart>();

            PartCatalog.GetRegisteredParts(parts);

            var output = new System.Text.StringBuilder();

            foreach (var part in parts)
            {
                output.AppendLine($"[{(int)part.partIndex}] {part.identifier}");
            }

            if (parts.Count == 0)
            {
                args.Log("No monster parts registered.");
            }
            else
            {
                foreach (var part in parts)
                {
                    Debug.Log(part.partIndex + " | " + part.identifier + " from " + part.bodyName + " @ weight of " + part.weight);
                }
            }
        }

        [ConCommand(commandName = "give_monsterpart", flags = ConVarFlags.None, helpText = "Gives a specific Monster Part.")]
        private static void CC_GivePart(ConCommandArgs args)
        {
            string id = args.TryGetArgString(0);
            if (id.IsNullOrWhiteSpace())
            {
                args.Log("\"give_monsterpart\" command requires a string identifier to give");
            }

            PartIndex i = FindPartIndex(args[0].ToString());
            int? j = args.TryGetArgInt(1);

            if (i != PartIndex.None)
            {
                if (j != null)
                {
                    AttemptGrantPart(i, LocalUserManager.GetFirstLocalUser().userProfile, (int)j);
                }
                else
                {
                    AttemptGrantPart(i, LocalUserManager.GetFirstLocalUser().userProfile, 1);
                }
            }
            else
            {
                args.Log("Couldn't find part for id \"" + id + "\"");
            }
        }

        public static PartIndex FindPartIndex(Type type)
        {
            if (_typeToPartIndex.TryGetValue(type, out var index))
            {
                return index;
            }
            Debug.LogWarning("PartCatalog.FindPartIndex : Failed to find PartIndex for Type " + type.Name);

            return PartIndex.None;
        }

        public static PartIndex FindPartIndex(string id)
        {
            if (_identifierToPartIndex.TryGetValue(id, out var index))
            {
                return index;
            }
            Debug.LogWarning("PartCatalog.FindPartIndex : Failed to find PartIndex for identifier \"" + id + "\"");

            return PartIndex.None;
        }

        public static ItemDef FindItemDefFromPartIndex(PartIndex i)
        {
            if (_partIndexToItemDef.TryGetValue(i, out var itemDef))
            {
                return itemDef;
            }
            Debug.LogWarning("PartCatalog.FindItemDefFromPartIndex : Failed to find ItemDef for PartIndex " + i);
            return null;
        }

        public static PartIndex FindPartIndexFromItemDef(ItemDef itemDef)
        {
            if (_itemDefToPartIndex.TryGetValue(itemDef, out var i))
            {
                return i;
            }
            Debug.LogWarning("PartCatalog.FindPartIndexFromItemDef : Failed to find PartIndex for ItemDef " + itemDef);
            return PartIndex.None;
        }

        public static PartIndex? RollPartIndexFromBody(BodyIndex bodyIndex)
        {
            if (bodyIndex == BodyIndex.None)
            {
                //Debug.LogWarning("PartCatalog.RollPartIndexFromBody : BodyIndex is None!!");
                return null;
            }

            if (_bodyIndexToPartSelection.TryGetValue(bodyIndex, out WeightedSelection<PartIndex> selection))
            {
                return selection.Evaluate(UnityEngine.Random.Range(0f, 1f));
            }
            else
            {
                //Debug.LogWarning("PartCatalog.RollPartIndexFromBody : Failed to find WeightedSelection for body " + BodyCatalog.GetBodyName(bodyIndex));
                return null;
            }
        }

        public static void AttemptGrantPart(PartIndex i, UserProfile profile, int amount = 1)
        {
            Debug.Log("PartCatalog.AttemptGrantPart : Attempgint to grant part " + PartCatalog.FindItemDefFromPartIndex(i).name);

            if (profile == null)
            {
                Debug.LogWarning("PartCatalog.AttemptGrantPart : Profile was null!!");
                return;
            }

            if (_partIndexToType.TryGetValue(i, out Type type))
            {
                if (_partInstances.TryGetValue(type, out BaseMonsterPart part))
                {
                    part.AddPart(profile, (uint)amount);
                }
                else
                {
                    Debug.LogWarning("PartCatalog.AttemptGrantPart : Failed to find part instance for type " + type.Name);
                }
            }
            else
            {
                Debug.LogWarning("PartCatalog.AttemptGrantPart : Failed to find part type from index " + i);
            }
        }

        public static int GetPartAmount(PartIndex i)
        {
            return GetPartAmount(i, LocalUserManager.GetFirstLocalUser().userProfile);
        }

        public static int GetPartAmount(PartIndex i, UserProfile profile)
        {
            if (profile == null)
            {
                Debug.LogWarning("PartCatalog.GetPartAmount : Profile was null!!");
                return 0;
            }

            if (_partIndexToType.TryGetValue(i, out Type type))
            {
                if (_partInstances.TryGetValue(type, out BaseMonsterPart part))
                {
                    return (int)part.GetNumbedOfOwnedPart(profile);
                }
                else
                {
                    Debug.LogWarning("PartCatalog.GetPartAmount : Failed to find part instance for type " + type.Name);
                    return 0;
                }
            }
            else
            {
                Debug.LogWarning("PartCatalog.GetPartAmount : Failed to find part type from index " + i);
                return 0;
            }
        }

        public static void GetRegisteredParts(in List<RegisteredPart> output)
        {
            output.Clear();
            for (int i = 0; i < registeredPartCount; i++) 
            {
                output.Add(_registeredParts[i]);
            }
        }
    }
}