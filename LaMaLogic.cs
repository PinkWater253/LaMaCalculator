using System;
using System.Collections.Generic;
using System.Text;

namespace LaMaCalculator
{
    public class LaMaLogic
    {
        public Dictionary<char, int> soLaMa = new Dictionary<char, int>
        {
            { 'I', 1 },
            { 'V', 5 },
            { 'X', 10 },
            { 'L', 50 },
            { 'C', 100 },
            { 'D', 500 },
            { 'M', 1000 }
        };

        public bool KiemTraSoLaMa(string soLM)
        {
            char[] mangKiTu = soLM.ToCharArray();
            
            foreach(char c in mangKiTu)
            {
                if(!soLaMa.ContainsKey(c))
                {
                    return false;
                }
            }
            return true;
        }

        public int ChuyenDoiSoLaMa(char[] mangKiTu)
        {
            int ketQua = 0;

            for (int i = 0; i < mangKiTu.Length-1; i++)
            {
                if (mangKiTu[i+1] == null)
                {
                    ketQua += soLaMa[mangKiTu[i]];
                    break;
                }

                if (soLaMa[mangKiTu[i + 1]] <= soLaMa[mangKiTu[i]])
                {
                    ketQua += soLaMa[mangKiTu[i]];
                }
                else
                {
                    ketQua -= soLaMa[mangKiTu[i]];
                }
            }
            ketQua += soLaMa[mangKiTu[mangKiTu.Length - 1]];
            return ketQua;
        }
    }
}
