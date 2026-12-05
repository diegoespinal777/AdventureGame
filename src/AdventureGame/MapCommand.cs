using System;
using System.Collections.Generic;
using System.Text;

namespace AdventureGame;

/// <summary>
/// BONUS: MAP command. Draws the rooms the player has visited (plus the
/// unexplored rooms next to them) as a grid built from the existing Room graph.
/// </summary>
public class MapCommand : ICommand
{
	public string Verb => ICommand.MAP;

	public bool HasValidArguments(string[] words, out string message)
	{
		if (words.Length == 1)
		{
			message = string.Empty;
			return true;
		}

		message = $"{Verb} takes no arguments.";
		return false;
	}

	public void Execute(Player player, string target)
	{
		Console.Write(Render(player));
	}

	public string DescribeInterruptedAttempt()
	{
		return "You unfold your map, but it is too dark to read it. Something else sees you just fine.";
	}

	public static string Render(Player player)
	{
		ArgumentNullException.ThrowIfNull(player);

		// 1. Walk the Room graph from the current room and give each room grid coordinates.
		//    Only rooms the player has visited are expanded, so unexplored areas stay hidden.
		Dictionary<Room, (int X, int Y)> positions =
			new Dictionary<Room, (int X, int Y)>(ReferenceEqualityComparer.Instance);
		Dictionary<(int X, int Y), Room> grid = new Dictionary<(int X, int Y), Room>();
		Queue<Room> pending = new Queue<Room>();

		positions[player.CurrentRoom] = (0, 0);
		grid[(0, 0)] = player.CurrentRoom;
		pending.Enqueue(player.CurrentRoom);

		while (pending.Count > 0)
		{
			Room room = pending.Dequeue();

			if (!player.HasVisited(room))
			{
				continue;
			}

			(int x, int y) = positions[room];

			foreach (string direction in new[] { Room.NORTH, Room.SOUTH, Room.EAST, Room.WEST })
			{
				Room? neighbor = room.GetNeighbor(direction);

				if (neighbor is null || positions.ContainsKey(neighbor))
				{
					continue;
				}

				(int X, int Y) cell = direction switch
				{
					Room.NORTH => (x, y - 1),
					Room.SOUTH => (x, y + 1),
					Room.EAST => (x + 1, y),
					_ => (x - 1, y)
				};

				if (grid.ContainsKey(cell))
				{
					continue;
				}

				positions[neighbor] = cell;
				grid[cell] = neighbor;
				pending.Enqueue(neighbor);
			}
		}

		// 2. Draw the grid.
		int minX = int.MaxValue, maxX = int.MinValue, minY = int.MaxValue, maxY = int.MinValue;
		int width = 3;

		foreach (KeyValuePair<Room, (int X, int Y)> entry in positions)
		{
			minX = Math.Min(minX, entry.Value.X);
			maxX = Math.Max(maxX, entry.Value.X);
			minY = Math.Min(minY, entry.Value.Y);
			maxY = Math.Max(maxY, entry.Value.Y);
			width = Math.Max(width, entry.Key.Name.Length + 2);
		}

		StringBuilder map = new StringBuilder();
		map.AppendLine("Dungeon Map:");

		for (int y = minY; y <= maxY; y++)
		{
			StringBuilder roomLine = new StringBuilder("  ");
			StringBuilder linkLine = new StringBuilder("  ");

			for (int x = minX; x <= maxX; x++)
			{
				grid.TryGetValue((x, y), out Room? room);
				roomLine.Append(Center(Label(player, room), width));

				if (x < maxX)
				{
					grid.TryGetValue((x + 1, y), out Room? east);
					roomLine.Append(Link(player, room, east, Room.EAST, "---", "-#-"));
				}

				grid.TryGetValue((x, y + 1), out Room? south);
				linkLine.Append(Center(Link(player, room, south, Room.SOUTH, "|", "#"), width));

				if (x < maxX)
				{
					linkLine.Append("   ");
				}
			}

			map.AppendLine(roomLine.ToString().TrimEnd());

			if (y < maxY)
			{
				map.AppendLine(linkLine.ToString().TrimEnd());
			}
		}

		map.AppendLine("  Legend: *Room* = you are here, [?] = unexplored, # = closed door");
		return map.ToString();
	}

	private static string Label(Player player, Room? room)
	{
		if (room is null)
		{
			return string.Empty;
		}

		if (ReferenceEquals(room, player.CurrentRoom))
		{
			return $"*{room.Name}*";
		}

		return player.HasVisited(room) ? $"[{room.Name}]" : "[?]";
	}

	private static string Link(Player player, Room? from, Room? to, string direction, string open, string closed)
	{
		string blank = new string(' ', open.Length);

		if (from is null || to is null || !ReferenceEquals(from.GetNeighbor(direction), to))
		{
			return blank;
		}

		if (!player.HasVisited(from) && !player.HasVisited(to))
		{
			return blank;
		}

		Door? door = from.GetDoor(direction);
		return door is not null && !door.IsOpen ? closed : open;
	}

	private static string Center(string text, int width)
	{
		int left = (width - text.Length) / 2;
		return text.PadLeft(text.Length + Math.Max(left, 0)).PadRight(width);
	}
}
