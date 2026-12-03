string[] lines = File.ReadAllLines("input.txt");

var l = lines.Length;
var dictionary = new Dictionary<int, int>();
List<char> car;
char[][] padure = new char[l][];
bool[][] luat = new bool[l][];
int total = 0;
for (int i = 0; i < l; i++)
{
    padure[i] = lines[i].ToCharArray();
}

for (int i=0;i<l;i++)
	for (int j = 0; j < l; j++)
	{
		if (padure[i][j] == '#')
		{
			for (int k = j + 1; k < l; k++)
				if (padure[i][k] == '#')
				{
					var x = GasestePosibilPatrat(i, j, k);
					if (x)
						total++;
				}
		}
	}

bool GasestePosibilPatrat(int i, int j, int k)
{
	var lungime = k - j;
	if (i + lungime >= l)
		return false;
	if (j + lungime >= l)
		return false;
	if (padure[i + lungime][j] == '.')
		return false;
	if (padure[i + lungime][j+lungime]=='.')
			return false;
	return true;
}

Console.WriteLine(total);

Console.ReadKey();