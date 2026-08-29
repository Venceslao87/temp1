
using System.Diagnostics;

int[] array = new int[1000_000_000];
// Input data in array
for (int i = 0; i < array.Length; i++)
{
    array[i] = i + 1;
   
}
// Test by Foreach
long sumForeach = 0;
Stopwatch swForeach = Stopwatch.StartNew();
foreach (int item in array)
{
    sumForeach += item;
}
swForeach.Stop();
Console.WriteLine($"foreach: {swForeach.ElapsedMilliseconds} ms (сума: {sumForeach}");
// Test by "For"
long sumFor = 0;
Stopwatch swFor = Stopwatch.StartNew();
for (int index = 0;index < array.Length; index++)
{
    sumFor += array[index];
}
swFor.Stop();
Console.WriteLine($"for: {swFor.ElapsedMilliseconds} ms (сума: {sumFor}");

