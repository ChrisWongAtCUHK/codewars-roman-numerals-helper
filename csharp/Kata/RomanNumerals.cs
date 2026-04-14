using System.Text;

namespace Kata;

public class RomanNumerals
{
    public static string ToRoman(int n)
    {
        int thousands = n / 1000;
        int hundreds = (n % 1000) / 100;
        int tens = (n % 100) / 10;
        int ones = n % 10;
        StringBuilder result = new StringBuilder();

        for (int i = 0; i < thousands; i++)
        {
            result.Append('M');
        }

        if (hundreds == 9)
        {
            result.Append("CM");
        }
        else if (hundreds >= 5)
        {
            result.Append('D');
            for (int i = 0; i < hundreds - 5; i++)
            {
                result.Append('C');
            }
        }
        else if (hundreds == 4)
        {
            result.Append("CD");
        }
        else
        {
            for (int i = 0; i < hundreds; i++)
            {
                result.Append('C');
            }
        }

        if (tens == 9)
        {
            result.Append("XC");
        }
        else if (tens >= 5)
        {
            result.Append('L');
            for (int i = 0; i < tens - 5; i++)
            {
                result.Append('X');
            }
        }
        else if (tens == 4)
        {
            result.Append("XL");
        }
        else
        {
            for (int i = 0; i < tens; i++)
            {
                result.Append('X');
            }
        }

        if (ones == 9)
        {
            result.Append("IX");
        }
        else if (ones >= 5)
        {
            result.Append('V');
            for (int i = 0; i < ones - 5; i++)
            {
                result.Append('I');
            }
        }
        else if (ones == 4)
        {
            result.Append("IV");
        }
        else
        {
            for (int i = 0; i < ones; i++)
            {
                result.Append('I');
            }
        }

        return result.ToString();
    }

    public static int FromRoman(string romanNumeral)
    {
        return 0;
    }
}
