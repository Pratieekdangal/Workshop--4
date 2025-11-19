using OOPTasks;

var p = new ParameterDemo();

int value = 20;
p.AddRef(ref value);
Console.WriteLine(value);

p.GenerateName(out string personName);
Console.WriteLine(personName);

Console.WriteLine(p.Combine(3, 6, 9, 12));
