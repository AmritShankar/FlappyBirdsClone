
using UnityEngine;

public class ParticleFeedback : MonoBehaviour {
    [Header("Gameplay References")]
    [SerializeField]
    private GameManager gameManager;

    [SerializeField]
    private BirdController birdController;

    [Header("Particle Systems")]
    [SerializeField]
    private ParticleSystem flapParticles;

    [SerializeField]
    private ParticleSystem scoreParticles;

    [SerializeField]
    private ParticleSystem impactParticles;

    [SerializeField]
    private ParticleSystem ambientParticles;

    [Header("Emission Settings")]
    [SerializeField, Min(1)]
    private int flapParticleCount = 6;

    [SerializeField, Min(1)]
    private int scoreParticleCount = 12;

    [SerializeField, Min(1)]
    private int impactParticleCount = 20;

    [SerializeField]
    private Vector3 flapOffset = new Vector3(-0.25f, -0.1f, 0f);

    private Transform birdTransform;

    private void Awake() {
        if (!HasRequiredReferences()) {
            Debug.LogError(
                "ParticleFeedback references are missing.",
                this
            );

            enabled = false;
            return;
        }

        birdTransform = birdController.transform;
    }

    private void OnEnable() {
        birdController.FlapPerformed += PlayFlapEffect;
        gameManager.ScoreChanged += PlayScoreEffect;
        gameManager.StateChanged += HandleStateChanged;

        UpdateAmbientParticles(gameManager.State);
    }

    private void OnDisable() {
        if (birdController != null) {
            birdController.FlapPerformed -= PlayFlapEffect;
        }

        if (gameManager != null) {
            gameManager.ScoreChanged -= PlayScoreEffect;
            gameManager.StateChanged -= HandleStateChanged;
        }

        if (ambientParticles != null) {
            ambientParticles.Stop(
                false,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }
    }

    private void PlayFlapEffect() {
        EmitAtPosition(
            flapParticles,
            birdTransform.position + flapOffset,
            flapParticleCount
        );
    }

    private void PlayScoreEffect(int score) {
        EmitAtPosition(
            scoreParticles,
            birdTransform.position,
            scoreParticleCount
        );
    }

    private void PlayImpactEffect() {
        EmitAtPosition(
            impactParticles,
            birdTransform.position,
            impactParticleCount
        );
    }

    private void HandleStateChanged(GameState state) {
        UpdateAmbientParticles(state);

        if (state == GameState.GameOver) {
            PlayImpactEffect();
        }
    }

    private void UpdateAmbientParticles(GameState state) {
        if (state == GameState.Playing) {
            ambientParticles.Play();
        } else if (state == GameState.GameOver) {
            ambientParticles.Pause();
        } else {
            ambientParticles.Stop(
                false,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }
    }

    private void EmitAtPosition(
        ParticleSystem particles,
        Vector3 position,
        int count) {
        particles.transform.position = position;
        particles.Emit(count);
    }

    private bool HasRequiredReferences() {
        return gameManager != null &&
               birdController != null &&
               flapParticles != null &&
               scoreParticles != null &&
               impactParticles != null &&
               ambientParticles != null;
    }
}
