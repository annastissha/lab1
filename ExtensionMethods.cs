using System;
using System.Collections.Generic;

namespace MyListProject
{
    public static class ExtensionMethods
    {
        // Метод расширения для string: подсчет количества слов с заглавной буквы
        public static int CountCapitalizedWords(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return 0;

            string[] words = str.Split(new char[] { ' ', '.', ',', '!', '?', ';', ':', '\t', '\n' }, 
                                     StringSplitOptions.RemoveEmptyEntries);
            
            int count = 0;
            foreach (string word in words)
            {
                if (!string.IsNullOrEmpty(word) && char.IsUpper(word[0]))
                {
                    count++;
                }
            }
            return count;
        }

        // Метод расширения для MyList: проверка на повторяющиеся элементы
        public static bool HasDuplicates(this MyList list)
        {
            if (list is null || list.Count == 0)
                return false;

            HashSet<object?> seen = new HashSet<object?>();
            for (int i = 0; i < list.Count; i++)
            {
                if (!seen.Add(list[i]))
                {
                    return true;
                }
            }
            return false;
        }

        // Дополнительный метод расширения для MyList: получение уникальных элементов
        public static MyList GetUniqueElements(this MyList list)
        {
            if (list is null)
                return new MyList();

            HashSet<object?> uniqueItems = new HashSet<object?>();
            MyList result = new MyList();

            for (int i = 0; i < list.Count; i++)
            {
                if (uniqueItems.Add(list[i]))
                {
                    result.Add(list[i]);
                }
            }

            return result;
        }
    }
}