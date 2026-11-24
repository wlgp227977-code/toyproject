using UnityEngine;
namespace ZeroCola.Checkpoint
{
    [RequireComponent(typeof(CheckpointMission))]
    public sealed class CheckpointHud : MonoBehaviour
    {
        private CheckpointMission run;

        [SerializeField]
        private UsingItems usingItems;

        private Font font;
        private GUIStyle label;
        private readonly Color ink = new Color(0.045f,0.075f,0.09f,0.96f);
        private readonly Color amber = new Color(1f,0.68f,0.22f);
        private readonly Color mint = new Color(0.41f,0.95f,0.84f);
        private void Awake()
        {
            run=GetComponent<CheckpointMission>();
            font=Font.CreateDynamicFontFromOSFont(new[]{"Malgun Gothic","Noto Sans CJK KR","Apple SD Gothic Neo","Arial"},24);
        }
        void Start()
        {
            usingItems = GameObject.FindGameObjectWithTag("Player").GetComponent<UsingItems>();
        }
        private void OnDestroy() { if (font) Destroy(font); }
        private void Box(Rect r,Color c)
        {
            Color previous=GUI.color; GUI.color=c; GUI.DrawTexture(r,Texture2D.whiteTexture); GUI.color=previous;
        }
        private void Text(Rect r,string value,int size,Color color,TextAnchor align=TextAnchor.MiddleLeft)
        {
            label.fontSize=size; label.normal.textColor=color; label.alignment=align;
            GUI.Label(r,value,label);
        }
        private void OnGUI()
        {
            if (!run) return;
            if (label==null) label=new GUIStyle(GUI.skin.label){font=font,wordWrap=false};
            Matrix4x4 before=GUI.matrix; Color tint=GUI.color;
            float scale=Mathf.Min(Screen.width/1100f,Screen.height/650f);
            if (scale<=0) return;
            GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
            float w=Screen.width/scale,h=Screen.height/scale;
            if (!run.Playing) Menu(w,h); else Hud(w,h);
            GUI.matrix=before; GUI.color=tint;
        }
        private void Menu(float w,float h)
        {
            bool brief=run.Phase==MissionPhase.Briefing, error=run.Phase==MissionPhase.SetupError;
            bool won=run.Phase==MissionPhase.Won;
            float x=(w-660)*0.5f,y=(h-370)*0.5f;
            Box(new Rect(x,y,660,400),Color.gray);
            Text(new Rect(x+36,y+26,550,28),"중간 테스트",18,Color.white);
            Text(new Rect(x+36,y+64,590,60),error?"미션 준비 실패":brief?"미션 : 점령":won?"탈출 성공":"작전 실패",40,Color.white);
            string details=error?run.Error:brief?"주황색 점령지에서 24초간 통신을 확보하세요.":won?
                $"점령지 확보 | 웨이브 {run.Wave}회 격퇴 | 적 {run.Kills}명 처치":$"적 {run.Kills}명 처치 · 점령 진행 {run.Progress/CheckpointMission.CaptureSeconds:P0}";
            Text(new Rect(x+36,y+137,610,35),details,20,Color.white);
            if (brief)
            {
                Text(new Rect(x+36,y+175,610,31),"구역을 떠나면 진행이 멈춥니다. 적을 정리한 뒤 청록색 시작점으로 복귀하세요.",16,Color.white);
                Text(new Rect(x+36,y+222,620,25),"WASD 이동   Shift+W 질주   Q/E 기울이기   C 앉기",16,Color.white);
                Text(new Rect(x+36,y+249,620,60),"좌클릭 사격   우클릭 정조준   R 재장전   G 충격탄  \nH 치료 키트 T 강화벽 설치 V 강화벽 해제",16,Color.white);
            }
            if (!error && GUI.Button(new Rect(x+36,y+320,290,43),GUIContent.none))
                run.Deploy();
            if (!error)
            {
                Box(new Rect(x+36,y+320,290,43),amber);
                Text(new Rect(x+36,y+320,290,43),brief?"시작   [Enter]":"다시 하기   [Enter]",19,ink,TextAnchor.MiddleCenter);
            }
        }
        private void Hud(float w,float h)
        {
            var p=run.Marine; if (!p) return;
            if (p.HurtUntil>Time.time) Box(new Rect(0,0,w,h),new Color(0.8f,0.05f,0.04f,0.16f));
            string title=run.Phase==MissionPhase.Approach?"점령지로 이동":run.Phase==MissionPhase.Capture?
                (run.InZone?"점령지 점령 중":"구역을 벗어남 · 점령 일시정지"):run.Phase==MissionPhase.Clear?"남은 적 소탕":"시작 지점으로 탈출";
            Box(new Rect(20,20,365,91),Color.gray);
            Text(new Rect(35,25,335,24),$"목표     /     웨이브 {run.Wave}    /     적 {run.Alive}",15,mint);
            Text(new Rect(35,51,335,37),title,23,Color.white);
            Box(new Rect(35,94,334,5),Color.gray);
            Box(new Rect(35,94,334*run.Progress/CheckpointMission.CaptureSeconds,5),amber);
            Text(new Rect(33,h-69,395,38),$"HP {Mathf.CeilToInt(p.Health)} / G 충격탄 {p.Grenades} / H 치료 {p.Medkits} / T 강화벽 {usingItems.wallcount}",19,Color.mintCream);

            Text(new Rect(w-240,h-70,210,38),p.ReloadUntil>Time.time?"재장전 중…":$"{p.Ammo:00}  /  {p.Reserve:000}",24,Color.white,TextAnchor.MiddleCenter);
            if (p.NoticeUntil>Time.time) Text(new Rect(w/2-180,h-110,360,30),p.Notice,18,Color.white,TextAnchor.MiddleCenter);
            float cx=w*0.5f,cy=h*0.5f; Color ret=p.HitUntil>Time.time?amber:Color.white;
            if (p.HitUntil <= Time.time) ret.a = 1f - p.AimBlend;
            Vector3 goal=run.GetObjectiveForHUD();
            Vector3 vp=p.Eye.WorldToViewportPoint(goal);
            float xx=vp.z>0?vp.x*w:(vp.x<0.5f?w:0f);
            float yy=vp.z>0?(1-vp.y)*h-30f:h*0.50f;
            xx=Mathf.Clamp(xx,65,w-65); yy=Mathf.Clamp(yy,133,h-125);
            Color c=run.Phase==MissionPhase.Extract?mint:amber;
            string mark=run.Phase==MissionPhase.Extract?"탈출":run.Phase==MissionPhase.Clear?"적":"점령";
            Box(new Rect(xx-52,yy-12,104,25),Color.gray);
            Text(new Rect(xx-52,yy-12,104,25),$"{mark}  {Vector3.Distance(goal,p.BodyCenter):0} m",14,c,TextAnchor.MiddleCenter);
        }
    }
}
