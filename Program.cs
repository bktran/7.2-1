namespace _7._2_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Number of array elements: ");
            int size = int.Parse(Console.ReadLine());
            Console.WriteLine("enter elements: ");
            int[] array = new int[size];
            for (int i = 0; i < size; i++)
            {
                array[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine();
            Console.WriteLine("Before Sorting");
            DisplayArray(array);

            Console.WriteLine();
            Console.WriteLine("After Sorting");
            Divide(array, 0, array.Length-1);
            DisplayArray(array);

        }

        public static void Divide(int[] array, int left, int right)
        {
            if (left < right)
            { 
                int mid = (left + right) / 2;
                //divide left side
                Divide(array, left, mid);
                //divide right side
                Divide(array, mid+1, right);
                Merge(array, left, mid, right);
            }

        }

        public static void Merge(int[] array, int left, int mid, int right)
        {
            int iOfLeftSubArr = left; //-> 0
            int iOfRightSubArr = mid + 1;
            int[] temp = new int[right + 1];
            int iOfMergedArr = left;// ->0

            while (iOfLeftSubArr <= mid && iOfRightSubArr <= right)
            {
                if (array[iOfLeftSubArr] <= array[iOfRightSubArr])
                {
                    temp[iOfMergedArr] = array[iOfLeftSubArr];
                    iOfLeftSubArr++;
                }
                else
                {
                    temp[iOfMergedArr] = array[iOfRightSubArr];
                    iOfRightSubArr++;
                }
                iOfMergedArr++;
            }
            while (iOfLeftSubArr <= mid)
            {
                temp[iOfMergedArr] = array[iOfLeftSubArr];
                iOfLeftSubArr++;
                iOfMergedArr++;
            }
            while (iOfRightSubArr <= right)
            {
                temp[iOfMergedArr] = array[iOfRightSubArr];
                iOfRightSubArr++;
                iOfMergedArr++;
            }

            for (int i = left; i <= right; i++) 
            {
                array[i] = temp[i];
            }
        }

        public static void DisplayArray(int[] array)
        {
            foreach (int i in array)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();
        }
    }
}
