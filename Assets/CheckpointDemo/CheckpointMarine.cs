using UnityEngine;

namespace ZeroCola.Checkpoint
{
    [DefaultExecutionOrder(80)]
    public sealed class CheckpointMarine : MonoBehaviour, IDamageable
    {
        public const int MagazineSize = 24;
        private const float ShotInterval = 0.14f;
        private const float RecoilDuration = 0.13f;
        private const float FlashDuration = 0.045f;
        public int Ammo { get; private set; } = MagazineSize;
        public int Reserve { get; private set; } = 120;
        public int Grenades { get; private set; } = 3;
        public int Medkits { get; private set; } = 2;
        public float Health { get; private set; } = 100;
        public float ReloadUntil { get; private set; }
        public float HitUntil { get; private set; }
        public float HurtUntil { get; private set; }
        public string Notice { get; private set; }
        public float NoticeUntil { get; private set; }
        public bool Crouched { get; private set; }
        public Vector3 BodyCenter => transform.position + Vector3.up * (capsule.height * 0.5f);
        public Camera Eye => eye;
        public float AimBlend => viewMotion.AimBlend;
        [SerializeField] private Camera eye;
        [SerializeField] private Transform head, gun;
        [SerializeField] private Light flash;
        [SerializeField] private CheckpointShotEffects shotEffects;
        [SerializeField] private CheckpointViewMotion viewMotion;
        [SerializeField] private Transform rearSight, frontSight;
        [SerializeField] private Transform bodyVisual, torso, leftHip, rightHip;
        private CheckpointMission mission;
        private PlayerMovement movement;
        private PlayerLook look;
        private Rigidbody body;
        private CapsuleCollider capsule;
        private ImpactGrenade grenadePrefab;
        private float lean, eyeHeight = 1.62f, readyAt;
        private float stridePhase, strideWeight;
        private float lastShotAt = float.NegativeInfinity;
        private bool triggerArmed;
        private bool hasControl;

        public CheckpointMarine Spawn(Transform parent, Transform start, CheckpointMission mission,
            GameObject weaponPrefab, Material gunMaterial, ImpactGrenade grenades)
        {
            var p = Instantiate(this, start.position + Vector3.up * 0.035f, start.rotation, parent);
            p.mission = mission;
            p.grenadePrefab = grenades;
            p.body = p.GetComponent<Rigidbody>();
            p.capsule = p.GetComponent<CapsuleCollider>();
            p.movement = p.GetComponent<PlayerMovement>();
            p.look = p.GetComponent<PlayerLook>();
            var model = Instantiate(weaponPrefab, p.gun, false);
            model.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            p.FitWeapon(model, gunMaterial);
            return p;
        }

        private void FitWeapon(GameObject model, Material gunMaterial)
        {
            // Calculate local bounds before the first render; the prefab has a scene placement offset.
            var meshes = model.GetComponentsInChildren<MeshFilter>();
            if (meshes.Length == 0) return;
            Bounds b = default; bool first = true;
            foreach (var mf in meshes)
            {
                if (!mf.sharedMesh) continue;
                Bounds part = MeshBoundsIn(mf, model.transform);
                if (first) { b = part; first = false; } else b.Encapsulate(part);
            }
            float length = Mathf.Max(b.size.x, b.size.z);
            if (first || length < 0.001f) return;
            model.transform.localScale = Vector3.one * (0.72f / length);
            // The AKM muzzle is at the negative end of the mesh's long axis.
            float yaw = b.size.x > b.size.z ? 90f : 180f;
            model.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            model.transform.localPosition = new Vector3(0.175f,-0.18f,0.39f) -
                model.transform.localRotation * Vector3.Scale(b.center, model.transform.localScale);
            // Use the project's AKM meshes when present; other models use the prefab's sight anchors.
            foreach (var mesh in meshes)
            {
                if (!mesh.sharedMesh) continue;
                Transform anchor;
                switch (mesh.name)
                {
                    case "Cube.012_low": anchor = rearSight; break;
                    case "Cube.014_low": anchor = frontSight; break;
                    case "Cylinder.006_low": anchor = flash.transform; break;
                    default: continue;
                }
                Bounds part = MeshBoundsIn(mesh, gun);
                Vector3 point = part.center;
                if (anchor == flash.transform) point.z = part.max.z;
                else point.y = part.max.y + 0.001f;
                anchor.localPosition = point;
            }
            foreach (var renderer in model.GetComponentsInChildren<Renderer>())
            {
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                if (gunMaterial)
                {
                    var mats = renderer.sharedMaterials;
                    for (int i=0;i<mats.Length;i++) mats[i] = gunMaterial;
                    renderer.sharedMaterials = mats;
                }
            }
        }
        private static Bounds MeshBoundsIn(MeshFilter mesh, Transform space)
        {
            Bounds source = mesh.sharedMesh.bounds;
            Matrix4x4 matrix = space.worldToLocalMatrix * mesh.transform.localToWorldMatrix;
            var result = new Bounds(matrix.MultiplyPoint3x4(source.center), Vector3.zero);
            for (int k = 0; k < 8; k++)
            {
                Vector3 signs = new Vector3((k & 1) == 0 ? -1f : 1f, (k & 2) == 0 ? -1f : 1f, (k & 4) == 0 ? -1f : 1f);
                result.Encapsulate(matrix.MultiplyPoint3x4(source.center + Vector3.Scale(signs, source.extents)));
            }
            return result;
        }
        public void SetControl(bool active)
        {
            hasControl = active; movement.SetMoveInput(Vector3.zero, false);
            if (!body.isKinematic) { body.linearVelocity = Vector3.zero; body.angularVelocity = Vector3.zero; }
            body.isKinematic = !active; movement.enabled = active; look.enabled = active;
            ReloadUntil = 0; flash.enabled = false; readyAt = Time.time + 0.2f;
            triggerArmed = false;
            lastShotAt = float.NegativeInfinity;
            shotEffects.Clear();
            viewMotion.ResetPose();
            Cursor.lockState = active ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !active;
        }
        private void Update()
        {
            if (!hasControl) return;
            Vector2 mouse = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
            bool aimHeld = Input.GetMouseButton(1);
            look.SetLookInput(mouse.x * viewMotion.LookScale, mouse.y * viewMotion.LookScale);
            if (Input.GetKeyDown(KeyCode.C)) ToggleStance();
            Vector3 input = new Vector3(Input.GetAxisRaw("Horizontal"),0,Input.GetAxisRaw("Vertical"));
            movement.SetMoveInput(input, !aimHeld && !Crouched && input.z > 0f && Input.GetKey(KeyCode.LeftShift));
            TickView();
            if (ReloadUntil > 0 && Time.time >= ReloadUntil)
            {
                int count = Mathf.Min(MagazineSize - Ammo, Reserve);
                Ammo += count; Reserve -= count; ReloadUntil = 0;
            }
            if (Input.GetKeyDown(KeyCode.R)) Reload();
            if (Input.GetKeyDown(KeyCode.H)) Heal();
            if (Input.GetKeyDown(KeyCode.G)) ThrowGrenade();
            bool fired = TryFire();
            UpdateWeaponPose(mouse, aimHeld);
            if (fired) ResolveShot();
        }
        private void FixedUpdate()
        {
            if (!hasControl || !Crouched) return;
            Vector3 v = body.linearVelocity;
            Vector3 flat = Vector3.ClampMagnitude(new Vector3(v.x,0,v.z), 2.3f);
            body.linearVelocity = new Vector3(flat.x,v.y,flat.z);
        }
        private void ToggleStance()
        {
            if (Crouched && Physics.CheckCapsule(transform.position+Vector3.up*0.76f,
                transform.position+Vector3.up*1.47f,0.32f,1,QueryTriggerInteraction.Ignore))
            { Say("위에 장애물이 있습니다"); return; }
            Crouched = !Crouched;
            capsule.height = Crouched ? 1.12f : 1.8f;
            capsule.center = Vector3.up * (capsule.height*0.5f);
        }
        private void TickView()
        {
            eyeHeight = Mathf.MoveTowards(eyeHeight,Crouched?0.96f:1.62f,3.8f*Time.deltaTime);
            float wanted = (Input.GetKey(KeyCode.E)?1:0)-(Input.GetKey(KeyCode.Q)?1:0);
            lean = Mathf.MoveTowards(lean,wanted,5.5f*Time.deltaTime);
            Vector3 center = transform.position + Vector3.up*eyeHeight;
            float side = lean*0.36f;
            if (Mathf.Abs(side)>0.001f && Physics.SphereCast(center,0.12f,transform.right*Mathf.Sign(side),
                out var hit,Mathf.Abs(side),1,QueryTriggerInteraction.Ignore))
                side = Mathf.Sign(side)*Mathf.Max(0f,hit.distance-0.02f);
            head.localPosition = new Vector3(side,eyeHeight-0.05f*Mathf.Abs(side/0.36f),0);
            head.localRotation = Quaternion.Euler(0,0,-side/0.36f*15f);

            bodyVisual.localScale = new Vector3(1f, eyeHeight / 1.62f, 1f);
            torso.localRotation = head.localRotation;
            Vector3 velocity = transform.InverseTransformDirection(body.linearVelocity);
            float speed = new Vector2(velocity.x, velocity.z).magnitude;
            strideWeight = Mathf.MoveTowards(strideWeight, Mathf.Clamp01(speed / movement.WalkSpeed), 6f * Time.deltaTime);
            float direction = velocity.z < -0.1f ? -1f : 1f;
            stridePhase = Mathf.Repeat(stridePhase + direction * speed * Time.deltaTime * 2.5f, Mathf.PI * 2f);
            float step = 22f * strideWeight * Mathf.Sin(stridePhase);
            leftHip.localRotation = Quaternion.Euler(step, 0f, 0f);
            rightHip.localRotation = Quaternion.Euler(-step, 0f, 0f);
        }
        private void UpdateWeaponPose(Vector2 mouse, bool aimHeld)
        {
            float sinceShot = Time.time - lastShotAt;
            flash.enabled = sinceShot < FlashDuration;
            float kick = Mathf.Clamp01(1f - sinceShot / RecoilDuration);
            float reloadDip = ReloadUntil>Time.time ? Mathf.Sin(Mathf.PI*Mathf.Clamp01((ReloadUntil-Time.time)/1.6f)) : 0;
            float cameraKick = kick * Mathf.Clamp01(sinceShot / 0.025f);
            Vector3 velocity = transform.InverseTransformDirection(body.linearVelocity);
            viewMotion.Tick(mouse, velocity, movement.WalkSpeed, movement.IsSprinting, Crouched,
                aimHeld && ReloadUntil == 0f, reloadDip, kick, cameraKick);
        }
        private bool TryFire()
        {
            bool pressed = Input.GetMouseButtonDown(0);
            if (!Input.GetMouseButton(0) || Time.time < readyAt || ReloadUntil > 0f)
            {
                triggerArmed = false;
                return false;
            }
            if (Ammo <= 0)
            {
                triggerArmed = false;
                if (pressed) Say(Reserve > 0 ? "R · 재장전" : "탄약 소진");
                return false;
            }

            if (pressed) triggerArmed = true;
            if (!triggerArmed || Time.time - lastShotAt < ShotInterval) return false;
            Ammo--;
            lastShotAt = Time.time;
            return true;
        }
        private void ResolveShot()
        {
            const float range = 90f;
            Ray ray = Eye.ViewportPointToRay(new Vector3(0.5f,0.5f,0));
            Vector3 end = ray.GetPoint(range);
            if (Physics.Raycast(ray,out var hit,range,(1<<0)|(1<<11),QueryTriggerInteraction.Ignore))
            {
                end = hit.point;
                var guard = hit.collider.GetComponentInParent<CheckpointGuard>();
                if (guard) { guard.OnDamage(42f,hit.point,hit.normal); HitUntil=Time.time+0.15f; }
                else if (hit.collider.gameObject.layer == 0 && hit.rigidbody == null)
                    shotEffects.MarkSurface(hit.point, hit.normal);
            }
            Vector3 muzzle = flash.transform.position;
            if (Vector3.Dot(end - muzzle, ray.direction) < 0f) muzzle = ray.origin;
            shotEffects.DrawTracer(muzzle, end);
        }
        private void Reload()
        {
            if (Ammo<MagazineSize && Reserve>0 && ReloadUntil==0) ReloadUntil=Time.time+1.6f;
        }
        private void Heal()
        {
            if (Medkits<=0 || Health>=100) { Say(Health>=100?"체력이 가득 찼습니다":"치료 키트 소진"); return; }
            Medkits--; Health=Mathf.Min(100,Health+45); Say("치료 +45");
        }
        private void ThrowGrenade()
        {
            if (Grenades<=0) { Say("충격탄 소진"); return; }
            Grenades--;
            Vector3 pos=Eye.transform.position + Eye.transform.forward*0.2f;
            var g=Instantiate(grenadePrefab,pos,Quaternion.identity,transform.parent);
            foreach (var col in g.GetComponentsInChildren<Collider>())
                Physics.IgnoreCollision(col,capsule);
            g.gameObject.AddComponent<CheckpointBlast>().Arm(mission);
            float angle=Mathf.Clamp(16f+Mathf.Asin(Mathf.Clamp(Eye.transform.forward.y,-1f,1f))*Mathf.Rad2Deg,-55f,78f);
            g.Throw(pos,Eye.transform.forward,12f,angle);
            Destroy(g.gameObject,5.2f);
        }
        public void ShowImpact(Vector3 point)
        {
            var go=new GameObject("Impact flash"); go.transform.SetParent(transform.parent,false);
            go.transform.position=point + Vector3.up*0.2f;
            var l=go.AddComponent<Light>(); l.range=7; l.color=new Color(1,0.6f,0.18f); l.intensity=7;
            Destroy(go,0.12f);
        }
        public void OnDamage(float amount,Vector3 point,Vector3 normal)
        {
            if (!hasControl) return;
            Health=Mathf.Max(0,Health-amount); HurtUntil=Time.time+0.22f;
            if (Health<=0) mission.End(false);
        }
        private void Say(string text) { Notice=text; NoticeUntil=Time.time+1.4f; }
    }
}
