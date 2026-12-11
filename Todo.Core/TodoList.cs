using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Todo.Core
{
    public class TodoList
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true
        };

        private readonly List<TodoItem> _items = new();

        public IReadOnlyList<TodoItem> Items => _items.AsReadOnly();

        public int Count => _items.Count;

        public TodoItem Add(string title)
        {
            var item = new TodoItem(title);
            _items.Add(item);
            return item;
        }

        public bool Remove(Guid id) => _items.RemoveAll(i => i.Id == id) > 0;

        public IEnumerable<TodoItem> Find(string substring) =>
            _items.Where(i => i.Title.Contains(substring ?? string.Empty, StringComparison.OrdinalIgnoreCase));

        public void Save(string path)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(path);

            string? directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string json = JsonSerializer.Serialize(Items, JsonOptions);
            File.WriteAllText(path, json);
        }

        public void Load(string path)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(path);

            if (!File.Exists(path))
            {
                throw new FileNotFoundException("Todo list file not found.", path);
            }

            string json = File.ReadAllText(path);
            List<TodoItem>? loadedItems = JsonSerializer.Deserialize<List<TodoItem>>(json, JsonOptions);

            _items.Clear();
            if (loadedItems is not null)
            {
                _items.AddRange(loadedItems);
            }
        }
    }
}
