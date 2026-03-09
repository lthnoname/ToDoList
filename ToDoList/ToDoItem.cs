using System;
using System.Collections.Generic;
using System.Text;

namespace ToDoList
{
    public class ToDoItem
    {
        public string content { get; set; }
        public ToDoItem(string content)
        {
            this.content = content;
        }
    }
}
