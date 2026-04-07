//Написати програму, що знаходить другий найбільший елемент масиву.
 int[] arr = [78, 54, 84, 35, 65];
 int currentMax = arr[0];
 int currentMax2 = arr[0];


 foreach (var number in arr)
 {
     if (number > currentMax)
     {
         currentMax = number;
     }
     
 }

 foreach (var number1 in arr)
 {
    
     if (number1 != currentMax && number1 > currentMax2)
     {
         currentMax2 = number1;
     }     
     
 }
 Console.WriteLine(currentMax2);
 
 Console.WriteLine();


//Написати програму, що буде сортувати за зростанням елементи двовимірного масиву.

int[,] array =
{
    {5, 24, 35},
    {67, 48, 14},
    {55, 20, 2}

};


for (int i = 0; i < array.GetLength(0); i++)
{
    for (int j = 0; j < array.GetLength(1); j++)
    {
        Console.Write(array[i,j] + ",");
        
    }
    Console.WriteLine();
}

Console.WriteLine("////////////////////");


for (int i = 0; i < array.GetLength(0); i++)
{
    for (int j = 0; j < array.GetLength(1); j++)
    {
        for (int r = 0; r < array.GetLength(0); r++)
        {
            for (int c = 0; c < array.GetLength(1); c++)
            {
                if (array[i, j] < array[r,c])
                {
                    int tempEl = array[i, j];
                    array[i, j] = array[r, c];
                    array[r, c] = tempEl;
                    
                }
            }
        }
    }
} 

Console.WriteLine("Результат сортування: ");

for (int i = 0; i < array.GetLength(0); i++)
{
    for (int j = 0; j < array.GetLength(1); j++)
    {
        Console.Write(array[i,j] + ",");
        
    }
    Console.WriteLine();
}

Console.WriteLine();

//Написати програму, що буде видаляти з масиву елемент за вказаним індексом.

int[] arrRem = {20, 45, 17, 33, 5};

for (int i = 0; i < arrRem.Length; i++)
{
    Console.Write(arrRem[i] + ",");
}

Console.WriteLine();

Console.Write("Введiть iндекс елементу: ");
int index = int.Parse(Console.ReadLine());

int[] arrayRemoveEl = new int[arrRem.Length - 1];

int indexArrayRemoveEl = 0;

for (int i = 0; i < arrRem.Length; i++)
{
    if (i != index)
    {
        arrayRemoveEl[indexArrayRemoveEl] = arrRem[i];
        indexArrayRemoveEl++;
    }
    
}

arrRem = arrayRemoveEl;

foreach (var el in arrayRemoveEl)
{
    Console.Write(el + ",");
}


Console.WriteLine();

//Написати програму, що буде знаходити суму елементів по діагоналі у двовимірному масиві.

int[,] arrayEl =
{
    { 6, 5, 10 },
    { 2, 4, 8 },
    { 7, 3, 1 }
};

int sum = 0;

for (int i = 0; i < arrayEl.GetLength(0); i++)
{
    sum = sum + arrayEl[i, i];
}

Console.Write($"Сума елементiв по дiагоналi: {sum} ");


