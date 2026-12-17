using System;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar : MonoBehaviour
{
    [SerializeField] private EnemyEntity enemy;
    [SerializeField] private Image fill;
    [SerializeField] private Canvas barCanvas;
    private Camera targetCamera;
    private void Awake()
    {
        if (enemy == null) enemy = GetComponentInParent<EnemyEntity>();
        if (barCanvas == null) barCanvas = GetComponent<Canvas>();
    }
    private void OnEnable()
    {
        if (enemy == null) return;
        enemy.OnTakeHit += Refresh;
        enemy.OnDeath += Refresh;
    }
    private void Start() { Refresh(null, EventArgs.Empty); }
    private void OnDisable()
    {
        if (enemy == null) return;
        enemy.OnTakeHit -= Refresh;
        enemy.OnDeath -= Refresh;
    }
    private void Refresh(object sender, EventArgs args)
    {
        if (enemy == null) return;
        if (fill != null) fill.fillAmount = Mathf.Clamp01((float)enemy.CurrentHealth / Mathf.Max(1, enemy.MaxHealth));
        if (barCanvas != null) barCanvas.enabled = !enemy.IsDead && enemy.CurrentHealth > 0;
    }
    private void LateUpdate()
    {
        if (targetCamera == null) targetCamera = Camera.main;
        if (targetCamera != null) transform.rotation = targetCamera.transform.rotation;
    }
}
