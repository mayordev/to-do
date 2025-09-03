using Microsoft.Maui.ApplicationModel.Communication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDo.Maui.Models
{
    //The Class that holds the data to be used in the app and everyother functions thatb will be used in the app
    public static class ToDoRepository
    {
        /* So, this is a list of data that will be loaded into the ToDoPage.
        The toDoItems is a lost of type of class ToDoItem.*/

        private static List<ToDoItem> toDoItems = new List<ToDoItem>()
        {
            new ToDoItem{ToDoId = 1, Title ="Read", Description = "I must read chapter 1 of Rich and Poor dad today"},
            new ToDoItem{ToDoId = 2, Title ="Pray", Description = "I must pray for 5 hours tonight and this weekend."},
            new ToDoItem{ToDoId = 3, Title ="Eat", Description = "I must eat balanced diet starting next week"},
            new ToDoItem{ToDoId = 4, Title ="Code", Description = "I must finish up this task before next week Monday!"}
        };

        //This returns the list toDoItems and gives access to the list to other classes in the app.
        public static List<ToDoItem> GetToDoItems() => toDoItems;

        //Function to delete a Todo Item
        public static void DeleteToDoIem(int toDoId)
        {
            var toDoItem = toDoItems.FirstOrDefault(x => x.ToDoId == toDoId);
            if (toDoItem != null)
            {
                toDoItems.Remove(toDoItem);
            }
        }

        public static List<ToDoItem> SearchToDo(string filterText)
        {
            var toDoItem = toDoItems.Where(x => !string.IsNullOrWhiteSpace(x.Title) && x.Title.Contains(filterText, StringComparison.OrdinalIgnoreCase))?.ToList();
            if (toDoItem == null || toDoItems.Count <= 0)
            {
                toDoItem = toDoItems.Where(x => !string.IsNullOrWhiteSpace(x.Description) && x.Description.Contains(filterText, StringComparison.OrdinalIgnoreCase))?.ToList();
            }
            else
                return toDoItem;
          
            return toDoItem;
        }

        public static ToDoItem GetToDoItemById(int toDoId)
        {
            return toDoItems.FirstOrDefault(x => x.ToDoId == toDoId);
        }


        public static void UpdateToDoItem(int toDoId, ToDoItem toDoItem)
        {
            if (toDoId != toDoItem.ToDoId) return;

            var toDoItemToUpdate = toDoItems.FirstOrDefault(x => x.ToDoId == toDoId);
            if (toDoItemToUpdate != null)
            {
                toDoItemToUpdate.Title = toDoItem.Title;
                toDoItemToUpdate.Description = toDoItem.Description;
                toDoItemToUpdate.IsCompleted = toDoItem.IsCompleted;

            }
        }
        public static void AddToDoItem(ToDoItem toDoItem)
        {
            var maxId = toDoItems.Max(x => x.ToDoId);
            toDoItem.ToDoId = maxId + 1;
            toDoItems.Add(toDoItem);
        }
    }
}
