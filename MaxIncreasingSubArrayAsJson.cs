using System.Linq;
using System.Text.Json;
using System.Collections.Generic;

public static string MaxIncreasingSubArrayAsJson(List<int> numbers)
{
    if (numbers == null || numbers.Count == 0)
        return JsonSerializer.Serialize(new List<int>());

    List<int> maxSubArray = new List<int>();
    List<int> currentSubArray = new List<int> { numbers[0] };
    int maxSum = numbers[0];
    int currentSum = numbers[0];

    for (int i = 1; i < numbers.Count; i++)
    {
        if (numbers[i] > numbers[i - 1])
        {
            currentSubArray.Add(numbers[i]);
            currentSum += numbers[i];
        }
        else
        {
            if (currentSum > maxSum)
            {
                maxSum = currentSum;
                maxSubArray = new List<int>(currentSubArray);
            }
            
            currentSubArray = new List<int> { numbers[i] };
            currentSum = numbers[i];
        }
    }

    if (currentSum > maxSum)
    {
        maxSubArray = new List<int>(currentSubArray);
    }

    return JsonSerializer.Serialize(maxSubArray);
}