using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class CannonTubeParabola : MonoBehaviour
{
    [SerializeField] private bool drawParabola = false;
    [SerializeField] private int _parabolaResolution = 30;
    [SerializeField] private float _parabolaLength = 10f;

    private LineRenderer _lineRender;
    private List<Vector3> _parabola = new List<Vector3>();

    public List<Vector3> Parabola => _parabola;
    public float ParabolaLength => _parabolaLength;

    private void Start()
    {
        _lineRender = GetComponent<LineRenderer>();
        _lineRender.positionCount = _parabolaResolution;
        _lineRender.useWorldSpace = true;
    }

    public void CalculateParabola(Vector3 projectileSpawnerPosition, Vector3 weaponTargetPosition)
    {
        _parabola.Clear();

        if (projectileSpawnerPosition == null || weaponTargetPosition == null) return;

        Vector3 start = projectileSpawnerPosition;
        float distance = Vector3.Distance(start, weaponTargetPosition);
        float maxLength = Mathf.Max(_parabolaLength, distance);
        float height = maxLength > distance
                                 ? Mathf.Sqrt(3f * distance * (maxLength - distance) / 8f)
                                 : 0f;

        float maxT = 2f;
        Vector3 prevPoint = start;

        for (int i = 0; i < _parabolaResolution; i++)
        {
            float point = i / (float)(_parabolaResolution - 1);
            float t = Mathf.LerpUnclamped(0f, maxT, point);

            Vector3 position = Vector3.LerpUnclamped(start, weaponTargetPosition, t);
            position.y += height * (1f - 4f * Mathf.Pow(t - 0.5f, 2f));

            if (Physics.Linecast(prevPoint, position, out RaycastHit hit) &&
                hit.collider.CompareTag("Ground"))
            {
                _parabola.Add(hit.point);
                break;
            }

            _parabola.Add(position);
            prevPoint = position;
        }

        UpdateLineRenderer();
    }

    private void UpdateLineRenderer()
    {
        _lineRender.positionCount = _parabola.Count;
        _lineRender.SetPositions(_parabola.ToArray());
    }
}