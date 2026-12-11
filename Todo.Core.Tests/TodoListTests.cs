using System;
using System.IO;
using System.Linq;
using Todo.Core;
using Xunit;

namespace Todo.Core.Tests
{
    public class TodoListTests
    {
        [Fact]
        public void Add_IncreasesCount()
        {
            var list = new TodoList();
            list.Add(" task ");
            Assert.Equal(1, list.Count);
            Assert.Equal("task", list.Items.First().Title);
        }

        [Fact]
        public void Remove_ById_Works()
        {
            var list = new TodoList();
            var item = list.Add("a");
            Assert.True(list.Remove(item.Id));
            Assert.Equal(0, list.Count);
        }

        [Fact]
        public void Find_ReturnsMatches()
        {
            var list = new TodoList();
            list.Add("Buy milk");
            list.Add("Read book");
            var found = list.Find("buy").ToList();
            Assert.Single(found);
            Assert.Equal("Buy milk", found[0].Title);
        }

        [Fact]
        public void TodoItem_MarkDoneUndoneAndRename_WorkAndValidate()
        {
            var item = new TodoItem("Initial");
            Assert.False(item.IsDone);

            item.MarkDone();
            Assert.True(item.IsDone);

            item.MarkUndone();
            Assert.False(item.IsDone);

            item.Rename("  Updated title  ");
            Assert.Equal("Updated title", item.Title);

            Assert.Throws<ArgumentException>(() => item.Rename("   "));
            Assert.Throws<ArgumentNullException>(() => new TodoItem(null!));
            Assert.Throws<ArgumentException>(() => new TodoItem("  "));
        }

        [Fact]
        public void SaveAndLoad_PreservesItemsAndProperties()
        {
            string tempFile = Path.Combine(Path.GetTempPath(), $"todo-test-{Guid.NewGuid()}.json");

            try
            {
                var originalList = new TodoList();
                var firstItem = originalList.Add("Write tests");
                firstItem.MarkDone();
                var secondItem = originalList.Add("Publish NuGet package");

                originalList.Save(tempFile);
                Assert.True(File.Exists(tempFile));

                var loadedList = new TodoList();
                loadedList.Add("Temporary item that should be replaced");
                loadedList.Load(tempFile);

                Assert.Equal(2, loadedList.Count);

                Assert.Equal(firstItem.Id, loadedList.Items[0].Id);
                Assert.Equal("Write tests", loadedList.Items[0].Title);
                Assert.True(loadedList.Items[0].IsDone);

                Assert.Equal(secondItem.Id, loadedList.Items[1].Id);
                Assert.Equal("Publish NuGet package", loadedList.Items[1].Title);
                Assert.False(loadedList.Items[1].IsDone);
            }
            finally
            {
                if (File.Exists(tempFile))
                {
                    File.Delete(tempFile);
                }
            }
        }

        [Fact]
        public void Load_ThrowsFileNotFoundException_WhenFileDoesNotExist()
        {
            var list = new TodoList();
            string missingPath = Path.Combine(Path.GetTempPath(), $"missing-{Guid.NewGuid()}.json");

            Assert.Throws<FileNotFoundException>(() => list.Load(missingPath));
        }
    }
}
