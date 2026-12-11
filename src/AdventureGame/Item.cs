namespace AdventureGame;

public abstract class Item{
	public string Name { get; }
	public string Description { get; }

protected Item(string name, string description)	{
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new ArgumentException("Item name cannot be blank.", nameof(name));
		}

		Name = name;
		Description = description;
	}

	public virtual bool TryUse(Player player, string? target, out string message)
	{
		message = $"You cannot use the {Name}.";
		return false;
	}
}
