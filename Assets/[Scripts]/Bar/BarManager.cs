using System.Collections.Generic;

namespace HUL.Bar
{
    public class BarManager : Manager<BarManager>
    {
        private readonly HashSet<BarChair> availableChairs = new HashSet<BarChair>();
        
        public void RegisterChair(BarChair chair)
        {
            availableChairs.Add(chair);
        }

        public void DeregisterChair(BarChair chair)
        {
            availableChairs.Remove(chair);
        }

        public BarChair GetChair()
        {
            return availableChairs.Count == 0 ? null : availableChairs.GetRandomElement();
        }
    }
}