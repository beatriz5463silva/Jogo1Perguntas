using UnityEngine;


public class pontos : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
// código suposto dos pontos
{
        public void acertou()
{
    pontos += 10;
    Pontos.text = "Points - " + pontos.ToString();
    nova();
}

public void errou()
{
    pontos -= 10;
    Pontos.text = "Points - " + pontos.ToString();
    nova();
}
}