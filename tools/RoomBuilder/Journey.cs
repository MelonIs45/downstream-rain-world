using System;
using System.Collections.Generic;
using System.Linq;

namespace Downstream.RoomBuilder;

/// <summary>Works out how far along the way each room is, so that colours can change a little at a time.</summary>
internal static class Journey
{
    public static void Measure(List<RegionPlan> regions, string start, params string[] ends)
    {
        List<Layout> rooms = regions.SelectMany(r => r.Rooms).Select(r => r.Room).Distinct().ToList();
        Dictionary<string, Layout> named = rooms.ToDictionary(r => r.Name, StringComparer.OrdinalIgnoreCase);
        Dictionary<Layout, int> fromStart = Steps(named, named[start]), fromEnd = Steps(named, ends.Select(end => named[end]).ToArray());
        double At(Layout room) => fromStart[room] / (double)(fromStart[room] + fromEnd[room]);

        foreach (Layout room in rooms)
            foreach ((int cameraX, int cameraY) in room.Cameras)
            {
                // Screens near a way out lean towards the room on the other side. Cameras count down from the top, in pixels.
                double middleX = cameraX / 20.0 + 35, middleY = room.Height - cameraY / 20.0 - 20;
                Pipe nearest = room.Pipes.Where(p => p.Kind == PipeKind.Exit).OrderBy(p => Math.Abs(p.Mouth.X - middleX) + Math.Abs(p.Mouth.Y - middleY)).First();
                double here = At(room), next = At(named[nearest.Target]);
                room.Progress.Add(here + (next - here) * (room.Cameras.Count > 1 ? 0.3 : 0));
            }
    }

    private static Dictionary<Layout, int> Steps(Dictionary<string, Layout> named, params Layout[] from)
    {
        // With several to start from, each room counts from the nearest.
        var steps = from.ToDictionary(room => room, _ => 0);
        var queue = new Queue<Layout>(from);
        while (queue.Count > 0)
        {
            Layout room = queue.Dequeue();
            foreach (Pipe pipe in room.Pipes.Where(p => p.Kind == PipeKind.Exit))
            {
                Layout next = named[pipe.Target];
                if (steps.ContainsKey(next)) continue;
                steps[next] = steps[room] + 1;
                queue.Enqueue(next);
            }
        }
        return steps;
    }
}
