using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SdlDotNet.Core;
using SdlDotNet.Input;
using SdlDotNet.Graphics;
using System.Drawing;

namespace JPlatformer_Port
{
    public enum EVENT_DESC
    {
        KEYDOOR_OPEN,
        DEACTIVATE
    }

    public struct InteractionEvent
    {
        /// <summary>
        /// Tile that has called for the interaction
        /// </summary>
        public Point InteractingTile;

        /// <summary>
        /// Tile that was interacted with
        /// </summary>
        public Point InteractedTile;

        /// <summary>
        /// What the InteractingTile did to the InteractedTile
        /// </summary>
        public EVENT_DESC What;
    }

    public class TileInteraction
    {
        /// <summary>
        /// Log of events
        /// </summary>
        public static List<InteractionEvent> EventLog = new List<InteractionEvent>();

//#error TODO: Keys, Doors, Checkpoints

        /// <summary>
        /// Interacts with another tile given the following EVENT_DESC
        /// </summary>
        /// <param name="toInteractWith">Tile to interact with</param>
        /// <param name="callerTile">Tile calling the interaction</param>
        /// <param name="toDo">What interaction to perform</param>
        public static void Interact(Point toInteractWith, Point callerTile, EVENT_DESC toDo)
        {
            InteractionEvent NewEvent = new InteractionEvent();
            NewEvent.InteractingTile = callerTile;
            NewEvent.InteractedTile = toInteractWith;
            NewEvent.What = toDo;
            EventLog.Add(NewEvent);

            if (toDo == EVENT_DESC.DEACTIVATE)
            {
                Game.Tiles[toInteractWith.Y, toInteractWith.X].Active = false;
            }

            if (toDo == EVENT_DESC.KEYDOOR_OPEN)
            {
                Door T = (Door)Game.Tiles[toInteractWith.Y, toInteractWith.X];
                T.Locked = false;
                Game.Tiles[toInteractWith.Y, toInteractWith.X] = T;
            }
        }

        /// <summary>
        /// Undoes all of the events in the current EventLog
        /// </summary>
        public static void UndoEvents()
        {
            foreach (InteractionEvent ev in EventLog)
            {
                if (ev.What == EVENT_DESC.DEACTIVATE)
                {
                    Game.Tiles[ev.InteractedTile.Y, ev.InteractedTile.X].Active = true;
                }

                if (ev.What == EVENT_DESC.KEYDOOR_OPEN)
                {
                    Door T = (Door)Game.Tiles[ev.InteractedTile.Y, ev.InteractedTile.X];
                    T.Locked = true;
                    Game.Tiles[ev.InteractedTile.Y, ev.InteractedTile.X] = T;

                    tKey T2 = (tKey)Game.Tiles[ev.InteractingTile.Y, ev.InteractingTile.X];
                    T2.Locked = true;
                    Game.Tiles[ev.InteractingTile.Y, ev.InteractingTile.X] = T2;
                }
            }

            EventLog.Clear();
        }
    }
}
