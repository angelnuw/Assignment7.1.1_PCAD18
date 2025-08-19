namespace Assignment7._1._1
{
    internal class Program
    {
        //look through and find the smallest number in the array
        static int FindSmallest(int[] scores, int startPosition)
        {
            int minIndex = startPosition;
            for (int i = startPosition; i < scores.Length; i++)
            {
                if (scores[i] < scores[minIndex])
                {
                    minIndex = i;
                }
            }
            return minIndex;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the number of scores:");
            string input = Console.ReadLine();

            string[] inputArray = input.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
            int[] scores = new int[inputArray.Length];
            for (int i = 0; i < inputArray.Length; i++)
            {
                if (int.TryParse(inputArray[i].Trim(), out int score))
                {
                    scores[i] = score;
                }
                
            }
            //call the FindSmallest method to sort the array
            for (int i = 0; i < scores.Length - 1; i++)
            {
                int minIndex = FindSmallest(scores, i);
                //swap the smallest number with the first number in the unsorted part of the array
                if (minIndex != i)
                {
                    int temp = scores[i];
                    scores[i] = scores[minIndex];
                    scores[minIndex] = temp;
                }
            }

            //print the sorted array
            Console.WriteLine("Sorted scores:");
            for (int i = 0; i < scores.Length; i++)
            {
                Console.WriteLine(scores[i] + " ");
            }


        }
    }
}
