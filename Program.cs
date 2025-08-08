Console.Write("Ingrese número destino: ");

string answerUser = Console.ReadLine();
int destinyNumber = int.Parse(answerUser);

List<int> listInts = new List<int> { 2, 4, 5, 7, 3};

Console.WriteLine();
findIndex(listInts, destinyNumber);

static void findIndex(List<int> myList, int number)
{
    bool numberFound = false;

    for(int i = 0; i < myList.Count; i++)
    {
        for(int j = i+1; j < myList.Count; j++ )
        {
            int sumNumbers = myList[i] + myList[j];

            if (myList[i] + myList[j] == number)
            {
                Console.WriteLine($"El número {myList[i]} se encuentra " +
                    $"en el indice {i}\n" +
                    $"el número {myList[j]} " +
                    $"se encuentra en el indice {j}\n" +
                    $"al sumarlos dan el número destino" +
                    $": {sumNumbers}\n");

                numberFound = true;
            }
        }

        if (numberFound) break;
    }

    if(!numberFound)
    {
        Console.WriteLine("No existen dos número sumados en la lista que den " +
            "el número destino");
    }
}