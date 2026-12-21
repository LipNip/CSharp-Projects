using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentWorkerApp
{
    public class ExpertDocumentWorker : ProDocumentWorker
    {
        public override void SaveDocument()
        {
            Console.WriteLine("Документ збережено у новому форматі");
        }
    }
}