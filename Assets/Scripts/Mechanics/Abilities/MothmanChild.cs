using UnityEngine;

public class MothmanChild : MonoBehaviour
{
    private float _distanceThreshold;
    private float _speed;
    private float _debuffDuration;
    private float _speedDebuff;
    private int _pointDrain;
    private RacerState _racerState;

    public void Update()
    {  
        Vector3 target = _racerState.RacerController.Drive.gameObject.transform.position + new Vector3(0, 1.5f, 0);
        transform.position = Vector3.MoveTowards(transform.position, target, _speed * Time.deltaTime);
        transform.LookAt(target);

        if ((transform.position - target).magnitude < _distanceThreshold)
        {
            _racerState.ApplyDebuff(RacerState.Debuff.SPEEDREDUCTION, _debuffDuration, _speedDebuff);
            _racerState.ApplyDebuff(RacerState.Debuff.ABILITYPOINTDRAIN, _pointDrain);
            //TODO: PLAY VFX
            Destroy(gameObject);
        }
    }

    public void Instantiate(RacerState racerState, float distanceThreshold, float speed, float debuffDuration, float speedDebuff, int pointDrain)
    {
        _racerState = racerState;
        _distanceThreshold = distanceThreshold;
        _speed = speed;
        _debuffDuration = debuffDuration;
        _speedDebuff = speedDebuff;
        _pointDrain = pointDrain;
    }
}
