using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Lektion3_opg_3._1_mySolution
{
    internal class MedarbejderList<K, V> where V : IHasAddress
    {
        private Dictionary<K, V> elements = new Dictionary<K, V>();

        public void AddElement(K key, V element)
        {
            elements.Add(key, element);
        }

        public V GetElement(K key)
        {
            return elements[key];
        }

        public int Size()
        {
            return elements.Count;
        }
    }

}
