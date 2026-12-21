Console.WriteLine("---Society Visitors---");
string FirstName;
string LastName;
int age;
string Purpose;
int NumberVis;
string Owners_H_N;
DateTime inTime;
DateTime outTime;
string Name;

string left;

bool status; //true -in, false-out

NAME:
Console.Write("Enter the First Name of Visitor:- ");
FirstName=Console.ReadLine();

Console.Write("Enter the Last Name of Visitor:- ");
LastName=Console.ReadLine();


if (string.IsNullOrEmpty(FirstName) || string.IsNullOrEmpty(LastName))
{
    Console.WriteLine("Invalid Name");
    goto NAME;   
    
}
else
{
    Name=FirstName+LastName;
}



AGE: 
Console.Write("Enter the Age  of Visitor:- ");
int.TryParse(Console.ReadLine(), out age);
if(age<=0){
    Console.WriteLine("Invalid age, try again.");
    goto AGE;
}

PURPOSE:
Console.Write("Enter the purpose of Visitor:- ");
Purpose=Console.ReadLine();

if (string.IsNullOrEmpty(Purpose) )
{
    Console.WriteLine("Purpose can't be empty.");
    goto PURPOSE;   
}



NUMVIS :
Console.Write("Enter the number of Visitor:- ");
int.TryParse(Console.ReadLine(),out NumberVis);
if(NumberVis<=0){
    Console.WriteLine("Number of visitor can't be negative, try again.");
    goto NUMVIS;
}

HSN :
Console.Write("Enter the house number of Owner:- ");
Owners_H_N=Console.ReadLine();

if(string.IsNullOrEmpty(Purpose)){
    Console.WriteLine("House no. is required, try again.");
    goto HSN;
}



inTime=DateTime.Now;
Console.WriteLine(inTime.ToString("HH:mm:ss"));

LEFT:
Console.WriteLine("Did the visitor left:- (Y/N)");
left=Console.ReadLine();

if(string.IsNullOrEmpty(left)){
    Console.WriteLine("status required");
    goto LEFT;
}
else if (left == "Y")
{
status=true;    
}
else if(left=="N")
{
status=false;
}
else{
    Console.WriteLine("Give write status");
    goto LEFT;
}

if(status){
    outTime=DateTime.Now;
    Console.WriteLine(outTime.ToString("HH:mm:ss"));
}



object[] arr={Name,age,Purpose,NumberVis, Owners_H_N, inTime};
Console.WriteLine($"Name of visitor:- {arr[0]}\nAge of Visitor={arr[1]}\nPurpose={arr[2]}\n NumberVis={arr[3]}\nOwners_H_N={arr[4]}inTime={arr[5]}\n");