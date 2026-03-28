using System;
using System.Collections.Generic;
using System.Text;

namespace TP_MODUL5_103022400040
{
    class HaloGeneric
    {
        public void SapaUser<T>(T user)
        {
            Console.WriteLine("Halo user " + user);
        }
    }
    
    class DataGeneric<T>
    {
        private T data;

        // Constructor
        public DataGeneric(T data)
        {
            this.data = data;
        }

        // Method PrintData
        public void PrintData()
        {
            Console.WriteLine("Data yang tersimpan adalah: " + data);
        }
    }

   
    }


