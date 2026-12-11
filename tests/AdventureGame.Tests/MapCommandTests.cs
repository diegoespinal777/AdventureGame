using System;
using System.IO;
using Xunit;

namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class MapCommandTests
{
	[Fact]
	public void MapCommand_FollowsTheCommandInterface()
	{
		ICommand command = new MapCommand();

		Assert.Equal(ICommand.MAP, command.Verb);
		Assert.True(command.HasValidArguments(new[] { ICommand.MAP }, out _));
		Assert.False(command.HasValidArguments(new[] { ICommand.MAP, "EXTRA" }, out string message));
		Assert.Equal("MAP takes no arguments.", message);
	}

	[Fact]
	public void Player_RemembersOnlySuccessfullyVisitedRooms()
	{
		Room entrance = new Room("Entrance", "A lit entrance.");
		Room gallery = new Room("Gallery", "A lit gallery.");
		entrance.Connect(Room.EAST, gallery);
		Player player = new Player(entrance);

		Assert.True(player.HasVisited(entrance));
		Assert.False(player.HasVisited(gallery));
		Assert.False(player.TryMove(Room.NORTH, out _));
		Assert.False(player.HasVisited(gallery));
		Assert.True(player.TryMove(Room.EAST, out _));
		Assert.True(player.HasVisited(gallery));
	}

	[Fact]
	public void Render_ShowsVisitedRoomsAndHidesUnexploredNames()
	{
		Room entrance = new Room("Entrance", "A lit entrance.");
		Room gallery = new Room("Gallery", "A lit gallery.");
		Room archive = new Room("Archive", "A dark archive.", false);
		Room storage = new Room("Storage", "A lit storeroom.");
		entrance.Connect(Room.EAST, gallery);
		gallery.Connect(Room.NORTH, archive);
		gallery.Connect(Room.EAST, storage);
		gallery.AttachDoor(Room.EAST, new Door("Iron Door", new BasicItem("Iron Key", "A key.")));
		Player player = new Player(entrance);
		Assert.True(player.TryMove(Room.EAST, out _));

		string map = MapCommand.Render(player);

		Assert.Contains("[Entrance]---*Gallery*", map);
		Assert.Contains("-#-", map);
		Assert.Contains("[?]", map);
		Assert.DoesNotContain("Archive", map);
		Assert.DoesNotContain("Storage", map);
	}

	[Fact]
	public void Execute_PrintsMapWithoutChangingState()
	{
		Room entrance = new Room("Entrance", "A lit entrance.");
		Player player = new Player(entrance);
		TextWriter original = Console.Out;
		using StringWriter output = new StringWriter();

		try
		{
			Console.SetOut(output);
			new MapCommand().Execute(player, string.Empty);
		}
		finally
		{
			Console.SetOut(original);
		}

		Assert.Contains("Dungeon Map:", output.ToString());
		Assert.Contains("*Entrance*", output.ToString());
		Assert.Same(entrance, player.CurrentRoom);
		Assert.Null(player.ReturnDirection);
	}
}
