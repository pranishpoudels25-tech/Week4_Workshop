namespace ClassObjectMethods
{
    public class ParameterDemo
    {
        // TODO 1: void Increase(ref int number) — add 10 to number
        public void Increase(ref int number)
        {
            number = number+10;
        }
        // TODO 2: void GetFullName(out string fullname) — assign your full name
        public void GetFullName(out string fullname)
        {
            fullname = "Pranish Poudel";
        }
        // TODO 3: int SumAll(params int[] numbers) — return the total
        public int SumAll(params int[] numbers)
        {
            int sum = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
             sum+= numbers[i];   
            }
            return sum;
        }
    }
}