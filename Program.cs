





// using System.Runtime;
// using exam;



List<int> list = new List<int>() {1, 0, 5, -4, 5, 10, -80, 24, 0, -4, 100, 24, 45, 6, -1};

Console.WriteLine($"Max = {list.Max()}");

for(int i = 0; i < list.Count; i++ )
{
    for(int j = i+1; j < list.Count; j++)
    {
        if(list[i] == list[j])
        {
            list.RemoveAt(j);
        }
    }
}

foreach (var item in list)
{
   Console.Write($"{ item + "," } ");
}

System.Console.WriteLine();

list.Sort();
foreach (var item in list)
{
    System.Console.Write($"{ item + "," }");
}

System.Console.WriteLine();

for( int i = 0; i < list.Count; i++ )
{
    if(list[i] < 0 )
    {
        list[i] = 0;
    }
}

foreach (var item in list)
{
    System.Console.Write($"{ item + "," }");
}// Unnecessary assignment of a value

// // 1.array ba monandi list ast , vale razmeri
// u malum nest yane xudaw kalon fv xurd mewavad
// list funksiyahoi tayori xudroi dorad. misol:
//Add(), Remove(), sum();


// Мерос чист? vaqte ki mo yagon metodro az classi
//modari megirad va istifoda mebarad;
//Abstracniy metod tana nadorad yane az modarash znacheniya qabul mekunad.
//using exam;



Person person = new Person("Ahmad" , "Dushanbe");
Student student = new Student("Dodikhudoev" ,  , 1 , 28.978);
Staff staff = new Staff("Ahmad" , "Hisor , 7000);

System.Console.WriteLine(person.ToString());
System.Console.WriteLine(student.ToString());
System.Console.WriteLine(staff.ToString());
