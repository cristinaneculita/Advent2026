using System.Drawing;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

string[] lines = File.ReadAllLines("input.txt");

var l = lines.Length;


//acc = acc + 48 if acc < 460
//acc = 1538 - acc
//acc = 2109 - acc if acc > 1055
//acc = acc + 513
//acc = acc + -8 if acc > 1554
//acc = 3937 - acc
//acc = 4773 - acc if acc > 2385
//acc = acc + 1 if acc > 2380
//acc = 4765 - acc if acc < 2382
//acc = acc + -1 if acc < 2384
//acc = 4769 - acc if acc < 2385
//acc = acc + -359
var operations = new List<Operation>();
for (int i = 0; i < l; i++)
{
    var s = lines[i];
    var parts = s.Split(' ');
    if (parts.Contains("if"))
    {
        if (parts[2] == "acc")
        {
            var op = parts[3];
            var value = long.Parse(parts[4]);
            var condition = parts[7];
            var conditionValue = long.Parse(parts[8]);
            operations.Add(new Operation { FirstAcc = true, Op = op, Value = value, Condition = condition, ConditionValue = conditionValue });
        }
        else
        {
            var op = parts[3];
            var value = long.Parse(parts[2]);
            var condition = parts[7];
            var conditionValue = long.Parse(parts[8]);
            operations.Add(new Operation { Op = op, Value = value, Condition = condition, ConditionValue = conditionValue, FirstAcc = false });
        }

    }
    else
        if (parts[2] == "acc")
        {
            var op = parts[3];
            var value = long.Parse(parts[4]);
            operations.Add(new Operation { Op = op, Value = value, FirstAcc = true });
            //Console.WriteLine($"Operation: {op}, Value: {value}");
        }
        else
        {
            var op = parts[3];
            var value = long.Parse(parts[2]);
            operations.Add(new Operation { Op = op, Value = value, FirstAcc = false });
            //Console.WriteLine($"Operation: {op}, Value: {value}");
        }

}
long acc = 2026;
foreach (var op in operations)
{
    if (string.IsNullOrEmpty(op.Condition))
    {
        if (op.Op == "+")
            acc += op.Value;
        else
        {
            if (op.FirstAcc)
                acc = acc - op.Value;
            else
                acc = op.Value - acc;
        }
    }
    else
    {
        if (op.Condition == "<")
        {
            if (acc < op.ConditionValue)
            {
                if (op.Op == "+")
                    acc += op.Value;
                else
                {
                    if (op.FirstAcc)
                        acc = acc - op.Value;
                    else
                        acc = op.Value - acc;
                }
            }
        }
        else
        {
            if (acc > op.ConditionValue)
            {
                if (op.Op == "+")
                    acc += op.Value;
                else
                {
                    if (op.FirstAcc)
                        acc = acc - op.Value;
                    else
                        acc = op.Value - acc;
                }
            }
        }
    }
}


Console.WriteLine(acc);

public class Operation
{
    public bool FirstAcc { get; set; }
    public string Op { get; set; }
    public long Value { get; set; }
    public string Condition { get; set; }
    public long ConditionValue { get; set; }
}