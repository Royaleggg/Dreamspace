using System;
using UnityEngine;

namespace Dreamspace.Npcs
{
    [AddComponentMenu("Dreamspace/Nytherra Resident")]
    [DisallowMultipleComponent]
    public sealed class NpcActor : MonoBehaviour
    {
        [SerializeField] string npcId = "sera";
        [SerializeField, Min(.5f)] float reach = 3.2f;
        [SerializeField] bool generateModel = true;
        public NpcDefinition Definition => NpcRoster.Find(npcId);
        public string Id => npcId;
        public float Reach => reach;
        public NpcDialogue Conversation { get; private set; }
        public bool Busy => Conversation != null;
        public event Action<NpcDialogue> Started;
        public event Action Closed;
        NpcAppearance look;
        Transform visitor;
        float speechUntil;
        bool initialized;

        public void Configure(string id)
        {
            if (initialized) throw new InvalidOperationException("Call Configure before Start.");
            npcId = NpcRoster.Find(id).Id;
        }

        void Start() => Initialize();

        void Initialize()
        {
            if (initialized) return;
            initialized = true;
            if (!generateModel) return;
            var child = new GameObject(Definition.Name) { layer = gameObject.layer };
            child.transform.SetParent(transform, false);
            look = child.AddComponent<NpcAppearance>();
            look.Build(npcId);
        }

        public Vector3 Focus => transform.TransformPoint(Vector3.up * (Id switch {
            "bor" => 1.315f, "iss" => 1.50f, "mara" or "pip" => 1.49f,
            "king" or "kleen" => 1.66f, _ => 1.594f
        }));

        public bool CanSpeak(Transform eyes)
        {
            if (!eyes || !isActiveAndEnabled || (Focus - eyes.position).sqrMagnitude > reach * reach) return false;
            if (Physics.Linecast(eyes.position, Focus, out var hit, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                return hit.transform.IsChildOf(transform);
            return true;
        }

        // Apply after CanSpeak. The third-person camera can look away from the visitor's heading.
        public bool HasMutualAttention(Transform eyes, Transform view)
        {
            if (!eyes || !view || !isActiveAndEnabled || Busy) return false;
            var face = Focus;
            var towardsEyes = eyes.position - face;
            return towardsEyes.sqrMagnitude <= 2.6f * 2.6f
                && Vector3.Dot(transform.forward, towardsEyes.normalized) >= .55f
                && Vector3.Dot(view.forward, (face - view.position).normalized) >= .93f;
        }

        // A passing remark gives way immediately to a real conversation.
        public void GlanceAt(Transform eyes)
        {
            if (look && !Busy) look.LookAt(eyes, eyes != null);
        }

        public NpcDialogue Talk(Transform eyes, string nameOfVisitor, NpcMemory memory)
        {
            if (Busy || !CanSpeak(eyes)) return null;
            Initialize();
            visitor = eyes;
            Conversation = new NpcDialogue(Id, nameOfVisitor, memory, DateTime.Now);
            Conversation.Answered += Respond;
            Respond(null);
            Started?.Invoke(Conversation);
            return Conversation;
        }

        void Respond(NpcChoice _)
        {
            if (Conversation.Ended) { Leave(); return; }
            speechUntil = Time.unscaledTime + Mathf.Clamp(Conversation.Line.Length / 18f, 1, 8);
        }

        void Update()
        {
            if (!Busy) return;
            if (!visitor || (visitor.position - Focus).sqrMagnitude > (reach + .8f) * (reach + .8f))
            {
                Leave();
                return;
            }
            if (look) look.LookAt(visitor, Time.unscaledTime < speechUntil);
        }

        public void Leave()
        {
            if (!Busy) return;
            Conversation.Answered -= Respond;
            Conversation = null;
            visitor = null;
            if (look) look.LookAt(null, false);
            Closed?.Invoke();
        }

        void OnDisable()
        {
            if (Busy) Leave();
            else GlanceAt(null);
        }
    }
}
