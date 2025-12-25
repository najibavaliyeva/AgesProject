int[] age = { 22, 34, 56, 49, 54 };
 int i= 0;
i = 0;
do
{
    age[i] *= 4;
    i++;
    Console.WriteLine(age[i]);
}while (i < age.Length);



foreach(int element in age)
{
    Console.WriteLine(element);
}
/////////////////////
///

do { 
age [i] /= 2;
    Console.WriteLine(age[i]); i++;
}while (i < age.Length);


foreach (int element in age)
    {
    Console.WriteLine(element);
}