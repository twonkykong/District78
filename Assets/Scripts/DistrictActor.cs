using UnityEngine;

namespace District78
{
    public sealed class DistrictActor : MonoBehaviour
    {
        public Transform visual, leftArm, rightArm, leftLeg, rightLeg, torso;
        public Renderer jacket;
        float phase, attack, exercise;
        public void Strike() => attack = 1;
        public void Exercise() => exercise = 1;
        public void Shape(int strength)
        {
            if (torso) torso.localScale = new Vector3(1 + Mathf.Min(.45f, (strength - 10) * .003f), 1, 1 + Mathf.Min(.2f, (strength - 10) * .002f));
        }
        public void Animate(float speed, bool guard = false)
        {
            float dt = Time.deltaTime;
            phase += dt * (speed > .1f ? 8f : 2f);
            attack = Mathf.Max(0, attack - dt * 3.8f);
            exercise = Mathf.Max(0, exercise - dt * 2.8f);
            float swing = Mathf.Sin(phase) * Mathf.Clamp01(speed / 3) * 29;
            float hit = Mathf.Sin(attack * Mathf.PI) * 105;
            float rep = Mathf.Sin(exercise * Mathf.PI) * 100;
            if (leftArm) leftArm.localRotation = Quaternion.Euler(guard ? -65 : -swing - rep, 0, 7);
            if (rightArm) rightArm.localRotation = Quaternion.Euler(guard ? -65 : swing - hit - rep, 0, -7);
            if (leftLeg) leftLeg.localRotation = Quaternion.Euler(swing, 0, 0);
            if (rightLeg) rightLeg.localRotation = Quaternion.Euler(-swing, 0, 0);
            if (visual) visual.localPosition = Vector3.up * (Mathf.Abs(Mathf.Sin(phase)) * Mathf.Clamp01(speed / 3) * .035f);
        }
    }
}
