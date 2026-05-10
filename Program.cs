using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

class Block
{
    public string BlockHash { get; set; } = "";
    public string Data { get; set; } = "";
    public long Nonce { get; set; }
    public int StartingZeros { get; set; }
}

class Program
{
    static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("Usage:");
            Console.WriteLine("dotnet run create");
            Console.WriteLine("dotnet run verify block.json");
            return;
        }

        if (args[0] == "create")
        {
            CreateBlock();
        }
        else if (args[0] == "verify")
        {
            if (args.Length < 2)
            {
                Console.WriteLine("Please provide block file path.");
                return;
            }

            VerifyBlock(args[1]);
        }
        else
        {
            Console.WriteLine("Unknown command.");
        }
    }

    static void CreateBlock()
    {
        Console.WriteLine("Mining block...");

        Console.Write("Data: ");
        string data = Console.ReadLine() ?? "";

        Console.Write("StartingZeros: ");
        int startingZeros = int.Parse(Console.ReadLine() ?? "16");

        long nonce = 0;
        string hash;

        while (true)
        {
            hash = CalculateSHA256(data + nonce);

            if (HasStartingZeroBits(hash, startingZeros))
            {
                break;
            }

            nonce++;
        }

        Block block = new Block
        {
            BlockHash = hash,
            Data = data,
            Nonce = nonce,
            StartingZeros = startingZeros
        };

        string json = JsonSerializer.Serialize(block, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText("block.json", json);

        Console.WriteLine();
        Console.WriteLine("Block created successfully.");
        Console.WriteLine("Hash: " + hash);
        Console.WriteLine("Nonce: " + nonce);
        Console.WriteLine("Saved to file: block.json");
    }

    static void VerifyBlock(string path)
    {
        if (!File.Exists(path))
        {
            Console.WriteLine("File not found.");
            return;
        }

        string json = File.ReadAllText(path);
        Block? block = JsonSerializer.Deserialize<Block>(json);

        if (block == null)
        {
            Console.WriteLine("Invalid block file.");
            return;
        }

        string recalculatedHash = CalculateSHA256(block.Data + block.Nonce);

        Console.WriteLine("Stored hash:       " + block.BlockHash);
        Console.WriteLine("Recalculated hash: " + recalculatedHash);
        Console.WriteLine("Data:              " + block.Data);
        Console.WriteLine("Nonce:             " + block.Nonce);
        Console.WriteLine("StartingZeros:     " + block.StartingZeros);
        Console.WriteLine();

        bool hashMatches = recalculatedHash == block.BlockHash;
        bool zerosCorrect = HasStartingZeroBits(recalculatedHash, block.StartingZeros);

        if (hashMatches && zerosCorrect)
        {
            Console.WriteLine("Block is VALID.");
        }
        else
        {
            Console.WriteLine("Block is INVALID.");
        }
    }

    static string CalculateSHA256(string input)
    {
        using SHA256 sha256 = SHA256.Create();

        byte[] bytes = Encoding.UTF8.GetBytes(input);
        byte[] hashBytes = sha256.ComputeHash(bytes);

        StringBuilder builder = new StringBuilder();

        foreach (byte b in hashBytes)
        {
            builder.Append(b.ToString("x2"));
        }

        return builder.ToString();
    }

    static bool HasStartingZeroBits(string hash, int zeroBits)
    {
        int fullZeroHexChars = zeroBits / 4;
        int remainingBits = zeroBits % 4;

        for (int i = 0; i < fullZeroHexChars; i++)
        {
            if (hash[i] != '0')
            {
                return false;
            }
        }

        if (remainingBits == 0)
        {
            return true;
        }

        int nextHexDigit = Convert.ToInt32(hash[fullZeroHexChars].ToString(), 16);
        int mask = 0xF << (4 - remainingBits);

        return (nextHexDigit & mask) == 0;
    }
}