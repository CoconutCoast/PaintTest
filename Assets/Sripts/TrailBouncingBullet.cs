using UnityEngine;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;

public class TrailBouncingBullet : MonoBehaviour
{
    public GameObject TrailBouncingT;

    public float TrailBouncingDistance;
    private float TrailBouncingDistanceCumulative;
    private Vector3 PreviousPL;
    public float randomQuaternion;

    public float destructioTime;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        DistanceCumulative();

        destructioTime-=Time.deltaTime;
        if (destructioTime<=0)
        {
            Destroy(gameObject);
        }
    }

    private void DistanceCumulative()
    {
        Vector3 nowPL = transform.position;
        float distance = (nowPL - PreviousPL).magnitude;
        TrailBouncingDistanceCumulative += distance;
        if (TrailBouncingDistanceCumulative>= TrailBouncingDistance)
        {
            TrailBouncingDistanceCumulative -= TrailBouncingDistance;
            GameObject TrailBouncing = Instantiate<GameObject>(TrailBouncingT);
            TrailBouncing.transform.position = transform.position+ Vector3.down*0.5f;
            TrailBouncing.transform.rotation = Quaternion.LookRotation(Vector3.down)*Quaternion.Euler(0,0, Random.Range(-randomQuaternion, randomQuaternion));
        }

        PreviousPL =transform.position;
    }

}
