////Console.WriteLine("enter your salary:");
////int salary = int.Parse(Console.ReadLine());
////Console.WriteLine("how many children do you have?");
////int children = int.Parse(Console.ReadLine());

//Console.Write("enter your salary: ");
//double salary = double.Parse(Console.ReadLine());

//Console.Write("how many children do you have?");
//int childrenCount = int.Parse(Console.ReadLine());

//Console.Write("do yo have a disability? (y/n) ");
//string disability = Console.ReadLine().ToLower();

//double tax = 0;

//if (disability == "yes")
//{
//    tax = 0;
//    Console.WriteLine("A person is disability ,no tax is levied");
//}
//else
//{

//}

Console.Write("Enter salary: ");
float salary = float.Parse(Console.ReadLine());

Console.Write("Enter number of children: ");
int children = int.Parse(Console.ReadLine());

Console.Write("Disability status (yes/no): ");
string disability = Console.ReadLine().ToLower();
float income = 0;
float tax = 0;

float ChildrenBonus =ChildrenBonusCalculation(children);
 tax = taxCalculation(salary, disability);

income = salary+ ChildrenBonus;
float netIncome = income - tax;

Console.WriteLine("Salary: " + salary);
Console.WriteLine("Child bonus: " + ChildrenBonus);
Console.WriteLine("Tax deducted: " + tax);
Console.WriteLine("Total Income: " +income );
Console.WriteLine("Net income: " + netIncome);


float taxCalculation(float income, string disability)
{
    float tax = 0;
    if (disability == "yes")
    {
        tax = 0;
    }
    else
    {
        if (income <= 450)
            tax = 0;
        else if (income <= 1000)
            tax = income * 0.07f;
        else if (income <= 2500)
            tax = income * 0.14f;
        else
            tax = income * 0.25f;
    }
    return tax;
}

float ChildrenBonusCalculation(int children)
{
    float bonus = 0;
    if (children == 1)
        bonus = 50;
    else if (children == 2)
        bonus = 75;
    else if (children == 3)
        bonus = 100;
    else if (children > 3)
        bonus = 100 + (children - 3) * 15;
    return bonus;
}
