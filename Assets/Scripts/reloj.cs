using System;
using UnityEngine;

public class reloj : MonoBehaviour
{
    public Transform manecillaHora;
    public Transform manecillaMinuto;
    public Transform manecillaSegundo;

    // Update is called once per frame
    void Update()
    {
        DateTime horaActual = DateTime.Now;
        float segundo = horaActual.Second;
        float minutos = horaActual.Minute + segundo/60f;
        float horas = horaActual.Hour % 12 + minutos /60f;

        float anguloSeg = segundo * 6f;
        float anguloMin = minutos * 6f;
        float anguloHora = horas * 30f;

        manecillaSegundo.localRotation = Quaternion.Euler(anguloSeg,0,0);
        manecillaMinuto.localRotation = Quaternion.Euler(anguloMin,0,0);
        manecillaHora.localRotation = Quaternion.Euler(anguloHora,0,0);
    }
}
