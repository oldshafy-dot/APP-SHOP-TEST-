namespace UnityEngine
{
    public enum TouchPhase {Began=0,Moved=1,Stationary=2,Ended=3,Canceled=4}
    public struct Touch
    {
        public int fingerId {get{return 0;}}
        public Vector2 position {get{return new Vector2();}}
        public TouchPhase phase {get{return TouchPhase.Canceled;}}
    }
    public class Input
    {
        public static int touchCount {get{return 0;}}
        public static Touch GetTouch(int index){return new Touch();}
    }
}
