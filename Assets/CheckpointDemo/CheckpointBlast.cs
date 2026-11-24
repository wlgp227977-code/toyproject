using UnityEngine;
namespace ZeroCola.Checkpoint
{
    [DefaultExecutionOrder(-100)]
    public sealed class CheckpointBlast : MonoBehaviour
    {
        private CheckpointMission mission;
        private float naturalExpiry;
        public void Arm(CheckpointMission owner) { mission = owner; naturalExpiry = Time.time + 5f; }
        private void OnCollisionEnter(Collision contact)
        {
            if (!mission) return;
            var owner = mission; mission = null;
            Vector3 origin = contact.contactCount > 0
                ? contact.GetContact(0).point + contact.GetContact(0).normal * 0.14f : transform.position;
            owner.Blast(origin);
        }
        private void OnDisable()
        {
            // The item's native collision callback can deactivate it before this callback runs.
            // A parent being disabled for a retry and the item's normal lifetime are not impacts.
            if (!mission || gameObject.activeSelf || Time.time >= naturalExpiry) return;
            var owner = mission; mission = null;
            owner.Blast(transform.position);
        }
    }
}
