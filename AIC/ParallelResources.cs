using System;
using System.Collections.Generic;
using System.Threading;
using System.Text;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Hello.Presentation
{
    public partial class Actions
    {

        private class SharedListsAndLists
        {
            private static readonly List<ListAndList> _data = new List<ListAndList>();
            private static readonly ReaderWriterLockSlim _lock = new ReaderWriterLockSlim();

            private static void AddListAndList(ListAndList listAndList)
            {
                _lock.EnterWriteLock(); // Acquire a write lock
                try
                {
                    Console.WriteLine($"Writer {Thread.CurrentThread.ManagedThreadId} adding: {listAndList}");
                    _data.Add(listAndList);
                }
                finally
                {
                    _lock.ExitWriteLock(); // Release the write lock
                }
            }

            public static ListAndList GetListAndListForThread(int threadId)
            {
                _lock.EnterReadLock(); // Acquire a read lock
                try
                {

                    foreach (ListAndList testListAndList in _data)
                    {
                        if (testListAndList.ThreadId == threadId)
                        {
                            // we found an existing ListAndList Instance for that thread id
                            //Console.WriteLine ($"Reader {Thread.CurrentThread.ManagedThreadId} reading: Found {testListAndList.ThreadId}");
                            return testListAndList;
                        }
                    }
                }
                finally
                {
                    _lock.ExitReadLock(); // Release the read lock
                }

                ListAndList newListAndList = new ListAndList();
                newListAndList.ThreadId = threadId;
                AddListAndList(newListAndList);
                //Console.WriteLine ($"Reader {Thread.CurrentThread.ManagedThreadId} reading: Added {newListAndList.ThreadId}");
                return newListAndList;
            }
            
            public static List<ListAndList> ListAndLists { get { return _data; } }
            
        }
    }
}
