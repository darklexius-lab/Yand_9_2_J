string Word = Console.ReadLine();

int[] NandM=Array.ConvertAll(Word.Split(' '), int.Parse);

Word = Console.ReadLine();
string BigString = Console.ReadLine();

var wordDict = new Dictionary<char, int>()
{
    { 'A' , 0 },
    { 'B' , 0 },
    { 'C' , 0 },
    { 'D' , 0 },
    { 'E' , 0 },
    { 'F' , 0 },
    { 'G' , 0 },
    { 'H' , 0 },
    { 'I' , 0 },
    { 'J' , 0 },
    { 'K' , 0 },
    { 'L' , 0 },
    { 'M' , 0 },
    { 'N' , 0 },
    { 'O' , 0 },
    { 'P' , 0 },
    { 'Q' , 0 },
    { 'R' , 0 },
    { 'S' , 0 },
    { 'T' , 0 },
    { 'U' , 0 },
    { 'V' , 0 },
    { 'W' , 0 },
    { 'X' , 0 },
    { 'Y' , 0 },
    { 'Z' , 0 },
    { 'a' , 0 },
    { 'b' , 0 },
    { 'c' , 0 },
    { 'd' , 0 },
    { 'e' , 0 },
    { 'f' , 0 },
    { 'g' , 0 },
    { 'h' , 0 },
    { 'i' , 0 },
    { 'j' , 0 },
    { 'k' , 0 },
    { 'l' , 0 },
    { 'm' , 0 },
    { 'n' , 0 },
    { 'o' , 0 },
    { 'p' , 0 },
    { 'q' , 0 },
    { 'r' , 0 },
    { 's' , 0 },
    { 't' , 0 },
    { 'u' , 0 },
    { 'v' , 0 },
    { 'w' , 0 },
    { 'x' , 0 },
    { 'y' , 0 },
    { 'z' , 0 }
};
var BigStringDict = new Dictionary<char, int>()
{
    { 'A' , 0 },
    { 'B' , 0 },
    { 'C' , 0 },
    { 'D' , 0 },
    { 'E' , 0 },
    { 'F' , 0 },
    { 'G' , 0 },
    { 'H' , 0 },
    { 'I' , 0 },
    { 'J' , 0 },
    { 'K' , 0 },
    { 'L' , 0 },
    { 'M' , 0 },
    { 'N' , 0 },
    { 'O' , 0 },
    { 'P' , 0 },
    { 'Q' , 0 },
    { 'R' , 0 },
    { 'S' , 0 },
    { 'T' , 0 },
    { 'U' , 0 },
    { 'V' , 0 },
    { 'W' , 0 },
    { 'X' , 0 },
    { 'Y' , 0 },
    { 'Z' , 0 },
    { 'a' , 0 },
    { 'b' , 0 },
    { 'c' , 0 },
    { 'd' , 0 },
    { 'e' , 0 },
    { 'f' , 0 },
    { 'g' , 0 },
    { 'h' , 0 },
    { 'i' , 0 },
    { 'j' , 0 },
    { 'k' , 0 },
    { 'l' , 0 },
    { 'm' , 0 },
    { 'n' , 0 },
    { 'o' , 0 },
    { 'p' , 0 },
    { 'q' , 0 },
    { 'r' , 0 },
    { 's' , 0 },
    { 't' , 0 },
    { 'u' , 0 },
    { 'v' , 0 },
    { 'w' , 0 },
    { 'x' , 0 },
    { 'y' , 0 },
    { 'z' , 0 }
}
;


for (int i = 0; i < NandM[0]; i++)
{

    wordDict[Word[i]] ++;
    BigStringDict[BigString[i]] ++;

}


int keysMath = 0;
foreach (var (key, val) in wordDict)
{
    if(wordDict[key] == BigStringDict[key])
    {
        keysMath++; 
    }

}
int WorldsMatch = 0;

if (keysMath == wordDict.Count)
{
    WorldsMatch ++;
}
if (NandM[0] < NandM[1])
{
    for (int i = NandM[0]; i < NandM[1]; i++)
    {
        if (BigString[i - NandM[0]] != BigString[i])
        {
            int a = wordDict[BigString[i - NandM[0]]] - BigStringDict[BigString[i - NandM[0]]];
            if (a==0)
            {
                keysMath--;
            }
            BigStringDict[BigString[i - NandM[0]]] --;
            if (a==-1)
            {
                keysMath++;
            }


            a = wordDict[BigString[i]] - BigStringDict[BigString[i]];
            if (a==0)

            {
                keysMath--;
            }
            BigStringDict[BigString[i]] ++;
            if (a==1)
            {
                keysMath++;
            }
        }
        if (keysMath == wordDict.Count)
        {
            WorldsMatch ++;
        }

    }
}
Console.WriteLine(WorldsMatch);