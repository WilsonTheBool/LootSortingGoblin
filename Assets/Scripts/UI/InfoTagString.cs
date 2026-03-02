using NUnit.Framework.Internal;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;


namespace Assets.Scripts.UI
{
    public class InfoTagString
    {
        List<String> variables = new List<String>();

        StringBuilder StringBuilder = new StringBuilder();

        public int variablesCount;
        private int insertedCount;

        private bool useSeperators;
        private string separator;

        public InfoTagString(bool useSeperators, string separator)
        {
            this.useSeperators = useSeperators;
            this.separator = separator;
        }

        public InfoTagString()
        {
        }

        public bool HasVariables
        {
            get
            {
                return variablesCount > 0; 
            }
        }

        public void Clear()
        {
            variablesCount = 0;
            insertedCount = 0;

            StringBuilder.Clear();
            variables.Clear();
        }

        public void Add(String str)
        {
            StringBuilder.Append(str);

            if(str.Contains("{" + variablesCount + "}"))
            {
                variablesCount++;
            }

            if (useSeperators)
            {
                StringBuilder.Append(separator);
            }
        }

        public void Add(String str, Color color)
        {
            string c = ColorUtility.ToHtmlStringRGB(color);
            StringBuilder.Append($"<Color=#{c}>{str}</Color>");


            if (str.Contains("{" + variablesCount + "}"))
            {
                variablesCount++;
            }

            if (useSeperators)
            {
                StringBuilder.Append(separator);
            }
        }

        public void AddVariable(String str)
        {
            variables.Add(str);
        }

        public void AddVariable(String str, Color color)
        {
            string c = ColorUtility.ToHtmlStringRGB(color);
            variables.Add($"<Color=#{c}>{str}</Color>");
        }

        void TryIncertVariables()
        {
            if(insertedCount < variablesCount)
            {
                for (int i = 0; i < variablesCount; i++)
                {
                    StringBuilder.Replace("{" + i + "}", variables[i]);
                }

                insertedCount = variablesCount;
            }

            
        }


        public override string ToString()
        {
            TryIncertVariables();

            if(useSeperators)
            if (StringBuilder[StringBuilder.Length - 1] == separator[separator.Length - 1])
            {
                StringBuilder.Remove(StringBuilder.Length - separator.Length, separator.Length);
            }

            return StringBuilder.ToString();
        }
    }
}
