using System;

namespace ZeroCola.Checkpoint
{
    public enum MissionPhase { Briefing, Approach, Capture, Clear, Extract, Won, Lost, SetupError }

    internal sealed class RelayObjective
    {
        public const float Duration = 24f;
        public MissionPhase Phase { get; private set; } = MissionPhase.Briefing;
        public float Seconds { get; private set; }
        public int Wave { get; private set; }
        public bool Playing => Phase == MissionPhase.Approach || Phase == MissionPhase.Capture ||
            Phase == MissionPhase.Clear || Phase == MissionPhase.Extract;

        public void Start() { if (Phase == MissionPhase.Briefing) Phase = MissionPhase.Approach; }
        public void SetupFailed() { Phase = MissionPhase.SetupError; }
        public void End(bool won) { if (Playing) Phase = won ? MissionPhase.Won : MissionPhase.Lost; }

        public void Advance(float delta, bool inZone, Action<int> sendWave)
        {
            if (!inZone) return;
            if (Phase == MissionPhase.Approach) Phase = MissionPhase.Capture;
            if (Phase != MissionPhase.Capture) return;
            Seconds = Math.Min(Duration, Seconds + Math.Max(0f, delta));
            while (Wave < 8 && Seconds >= Wave * (Duration / 5f)) sendWave(++Wave);
            if (Seconds >= Duration) Phase = MissionPhase.Clear;
        }
        public bool CanExtract(int defenders, bool atStart)
        {
            if (Phase == MissionPhase.Clear && defenders == 0) Phase = MissionPhase.Extract;
            return Phase == MissionPhase.Extract && atStart;
        }
    }
}
