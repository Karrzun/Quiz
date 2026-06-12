using UnityEngine;
using UnityEngine.Video;

namespace SeanWelton.Games.Quiz
{
    [System.Serializable]
    public class QuestionMedia
    {
        [SerializeField] private QuestionMediaType type = QuestionMediaType.None;

        [SerializeField] private Sprite image;
        [SerializeField] private AudioClip audio;
        [SerializeField] private VideoClip video;

        public QuestionMediaType Type => type;

        public Sprite Image => image;
        public AudioClip Audio => audio;
        public VideoClip Video => video;

        public bool IsValid()
        {
            return type switch
            {
                QuestionMediaType.None => true,
                QuestionMediaType.Image => image != null,
                QuestionMediaType.Audio => audio != null,
                QuestionMediaType.Video => video != null,
                _ => false
            };
        }
    }
}