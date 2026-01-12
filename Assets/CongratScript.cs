using System.Collections;
using UnityEngine;
using System.Collections.Generic;

public class CongratScript : MonoBehaviour
{
    public TextMesh Text;
    public ParticleSystem SparksParticles;
    
    // PERBAIKAN 1: Inisialisasi List agar tidak NullReferenceException
    private List<string> TextToDisplay = new List<string>();
    
    public float RotatingSpeed = 50.0f; // Contoh nilai rotasi
    private float TimeToNextText;
    private int CurrentText;
    
    void Start()
    {
        TimeToNextText = 0.0f;
        CurrentText = 0;

        TextToDisplay.Add("Congratulation");
        TextToDisplay.Add("All Errors Fixed");

        if (Text != null) 
            Text.text = TextToDisplay[0];
        
        if (SparksParticles != null)
            SparksParticles.Play();
    }

    void Update()
    {
        // Menambah fitur rotasi agar variabel RotatingSpeed berguna
        transform.Rotate(Vector3.up * RotatingSpeed * Time.deltaTime);

        TimeToNextText += Time.deltaTime;

        if (TimeToNextText > 1.5f)
        {
            TimeToNextText = 0.0f;
            CurrentText++;

            // PERBAIKAN 2: Reset urutan jika melebihi jumlah list
            if (CurrentText >= TextToDisplay.Count)
            {
                CurrentText = 0;
            }

            // PERBAIKAN 3: Pindahkan baris ini ke LUAR if (CurrentText >= ...)
            // Agar teks selalu terupdate setiap 1.5 detik
            Text.text = TextToDisplay[CurrentText];
       }
    }
}