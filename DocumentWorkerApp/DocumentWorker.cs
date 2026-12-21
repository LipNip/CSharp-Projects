using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentWorkerApp
{
    public class DocumentWorker
    {
        public void OpenDocument()
        {
            Console.WriteLine("Документ відкритий");
        }
        public virtual void EditDocument()
        {
            Console.WriteLine("Правка документа доступна у версії Про");
        }
        public virtual void SaveDocument()
        {
            Console.WriteLine("Збереження документа доступно у версії  Про");
        }
    }
}