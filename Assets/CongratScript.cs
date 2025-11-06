using System.Collections;
using UnityEngine;
using System.Collections.Generic;

public class CongratScript : MonoBehaviour
{
    public TextMesh Text;
    public ParticleSystem SparksParticles;

    private List<string> TextToDisplay = new List<string>();

    public float RotatingSpeed;
    private float TimeToNextText;

    private int CurrentText;

    private int limit = 3;

    // Start is called before the first frame update
    void Start()
    {
        TimeToNextText = 0.0f;
        CurrentText = 0;

        TextToDisplay.Add("Congratulation");
        TextToDisplay.Add("All Errors Fixed");

        Text.text = TextToDisplay[0];

        SparksParticles.Play();
    }

    // Update is called once per frame
    void Update()
    {
        TimeToNextText += Time.deltaTime;

        transform.Rotate(0f, 0f, RotatingSpeed * Time.deltaTime, Space.Self);

        Debug.Log(TextToDisplay);

        if (TimeToNextText > 1.5f)
        {
            TimeToNextText = 0.0f;

            CurrentText++;
            if (CurrentText >= limit)
            {
                CurrentText = 0;


                Text.text = TextToDisplay[CurrentText];
            }
            else
            {
                Text.text = TextToDisplay[CurrentText];
            }
        }
    }
}