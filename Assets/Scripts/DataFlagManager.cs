using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DataFlagManager : MonoBehaviour
{

    [Serializable]
    public class DataFlag
    {
        public string flagName;
        public List<Color> colors;
        public Sprite flagPattern;
        public Sprite flagDetails;
        public int correctOption;
        public string patternDescription;
        public string detailsDescription;
        public string factDescription;
        public string[] options = new string[4]
        {
            "Option 1",
            "Option 2",
            "Option 3",
            "Option 4"
        };
    }

    public List<DataFlag> quizFlags;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
