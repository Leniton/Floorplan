using System;
using System.Collections.Generic;

namespace Gameplay.Draft
{
    public class DraftPool
    {
        private Func<Room, bool> poolCriteria;

        private List<Room> pool;

        public List<RoomFilter> filters;

        public DraftPool(Func<Room, bool> criteria)
        {
            poolCriteria = criteria;
            pool = new();
            filters = new();
        }

        public void TryAdd(Room room)
        {
            if (!poolCriteria(room)) return;
            pool.Add(room);
        }

        public void Shuffle()
        {
        }

        public Room GetFirst(params RoomFilter[] extraFilters)
        {
            Room room = null;
            foreach (var r in pool)
            {
                room = r;
                foreach (var filter in filters)
                {
                    if (filter.Check(room)) continue;
                    room = null;
                    break;
                }
                if (room != null) break;
                foreach (var filter in extraFilters)
                {
                    if (filter.Check(room)) continue;
                    room = null;
                    break;
                }
                if (room != null) break;
            }

            if (room != null) PickedCallback(room);
            return room;
        }

        private void PickedCallback(Room room)
        {
            foreach (var filter in filters)
                filter.Picked(room);
        }
    }

    public abstract class RoomFilter
    {
        public abstract bool Check(Room room);
        public virtual void Picked(Room room) { }
    }

    public class GenericFilter : RoomFilter
    {
        private Func<Room, bool> filter;
        public GenericFilter(Func<Room, bool> filter) => this.filter = filter;
        public override bool Check(Room room) => filter(room);
    }

    public class RepeatFilter : RoomFilter
    {
        private Room lastPickedRoom;
        public override bool Check(Room room) => room != lastPickedRoom;

        public override void Picked(Room room) => lastPickedRoom = room;
    }
}