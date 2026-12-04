using UnityEngine;

public class MothmanChild : MonoBehaviour
{
    private GameObject _target;
    private float _distanceThreshold;
    private float _speed;
    private float _debuffDuration;
    private float _speedDebuff;
    private int _pointDrain;
    private RacerState _racerState;

    public void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, _target.transform.position, _speed);

        if ((transform.position - _target.transform.position).magnitude < _distanceThreshold)
        {
            _racerState.ApplyDebuff(RacerState.Debuff.SPEEDREDUCTION, _debuffDuration, _speedDebuff);
            _racerState.ApplyDebuff(RacerState.Debuff.ABILITYPOINTDRAIN, _pointDrain);
            //TODO: PLAY VFX
            Destroy(gameObject);
        }
    }
}
