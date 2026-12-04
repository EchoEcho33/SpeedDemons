using System.Collections;
using UnityEngine;

public class CreditsScroll : MonoBehaviour
{
    [SerializeField]
    private Vector3 _startPos;
    [SerializeField]
    private float _endY;
    [SerializeField]
    private float _scrollSpeed;

    private bool _ending;

    private void Start()
    {
        _ending = false;
    }

    private void Update()
    {
        if (transform.position.y < _endY)
        {
            transform.position = transform.position + new Vector3(0, _scrollSpeed * Time.deltaTime, 0);
        } else
        {
            if (!_ending)
            {
                _ending = true;
                StartCoroutine(EndCredits());
            }
        }
    }

    private IEnumerator EndCredits()
    {
        yield return new WaitForSeconds(2.0f);
        GameManager.Instance.LoadScene("Scenes/MAIN/StartMenu");
    }
}
