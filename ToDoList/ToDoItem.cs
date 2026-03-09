using System;
using System.Collections.Generic;
using System.Text;

namespace ToDoList
{
    public class ToDoItem
    {
        public string Content { get; set; }
        public ToDoItem(string content)
        {
            Content = content;
        }
    }
}
