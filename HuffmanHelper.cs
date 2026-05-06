using System;
using System.Collections.Generic;
using System.Text;

namespace HuffmanWPF_N
{
    public static class HuffmanHelper
    {

        // Builds the Huffman tree by repeatedly combining
        // the two nodes with the smallest frequencies.
        public static HuffmanNode BuildHuffmanTree(Dictionary<char, int> frequencies)
        {
            if (frequencies == null || frequencies.Count == 0)
                throw new ArgumentException("Frequency table cannot be empty.");

            var nodes = new List<HuffmanNode>();

            foreach (var pair in frequencies)
                nodes.Add(new HuffmanNode(pair.Key, pair.Value));

            if (nodes.Count == 1)
            {
                return new HuffmanNode('\0', nodes[0].Frequency)
                {
                    Left = nodes[0]
                };
            }

            while (nodes.Count > 1)
            {
                nodes.Sort((a, b) => a.Frequency.CompareTo(b.Frequency));

                var left = nodes[0];
                var right = nodes[1];

                nodes.RemoveAt(0);
                nodes.RemoveAt(0);

                HuffmanNode parent = new HuffmanNode('\0', left.Frequency + right.Frequency)
                {
                    Left = left,
                    Right = right
                };

                nodes.Add(parent);
            }

            return nodes[0];
        }


        // Generates binary codes by traversing the tree.
        // Left path = 0, right path = 1.
        public static void GenerateCodes(HuffmanNode? node, string code, Dictionary<char, string> codes)
        {
            if (node == null)
                return;

            if (node.IsLeaf())
            {
                codes[node.Character] = string.IsNullOrEmpty(code) ? "0" : code;
                return;
            }

            GenerateCodes(node.Left, code + "0", codes);
            GenerateCodes(node.Right, code + "1", codes);
        }


        // Compresses text by replacing each character
        // with its Huffman binary code.
        public static string Compress(string text, Dictionary<char, string> codes)
        {
            var sb = new StringBuilder();

            foreach (char c in text)
            {
                if (!codes.ContainsKey(c))
                    throw new InvalidOperationException("Character missing in Huffman codes.");

                sb.Append(codes[c]);
            }

            return sb.ToString();
        }

        // Decompresses binary data by walking through the Huffman tree
        // until a leaf node is reached.

        public static string Decompress(string compressed, HuffmanNode root)
        {
            if (string.IsNullOrEmpty(compressed))
                return "";

            var result = new StringBuilder();
            HuffmanNode? current = root;

            foreach (char bit in compressed)
            {
                if (bit == '0')
                    current = current?.Left;
                else if (bit == '1')
                    current = current?.Right;
                else
                    throw new InvalidOperationException("Invalid bit.");

                if (current == null)
                    throw new InvalidOperationException("Invalid compressed data.");

                if (current.IsLeaf())
                {
                    result.Append(current.Character);
                    current = root;
                }
            }

            return result.ToString();
        }

        public static double CalculateEntropy(Dictionary<char, int> freq, int total)
        {
            if (freq == null || total == 0)
                return 0;

            double entropy = 0;

            foreach (var pair in freq)
            {
                double p = (double)pair.Value / total;
                entropy += -p * Math.Log(p, 2);
            }

            return entropy;
        }

        public static byte[] BitStringToBytes(string bits)
        {
            if (string.IsNullOrEmpty(bits))
                return Array.Empty<byte>();

            int byteCount = (bits.Length + 7) / 8;
            byte[] bytes = new byte[byteCount];

            for (int i = 0; i < bits.Length; i++)
            {
                if (bits[i] == '1')
                {
                    int byteIndex = i / 8;
                    int bitIndex = 7 - (i % 8);
                    bytes[byteIndex] |= (byte)(1 << bitIndex);
                }
            }

            return bytes;
        }

        public static string BytesToBitString(byte[] bytes, int bitLength)
        {
            if (bytes == null || bytes.Length == 0 || bitLength == 0)
                return "";

            var sb = new StringBuilder();

            foreach (byte b in bytes)
            {
                for (int i = 7; i >= 0; i--)
                {
                    sb.Append(((b >> i) & 1) == 1 ? '1' : '0');
                }
            }

            string result = sb.ToString();
            return result.Length >= bitLength ? result.Substring(0, bitLength) : result;
        }

        public static HuffmanNode BuildTreeFromCodes(Dictionary<char, string> codes)
        {
            if (codes == null || codes.Count == 0)
                throw new ArgumentException("Codes cannot be empty.");

            HuffmanNode root = new HuffmanNode('\0', 0);

            foreach (var pair in codes)
            {
                HuffmanNode current = root;

                foreach (char bit in pair.Value)
                {
                    if (bit == '0')
                    {
                        if (current.Left == null)
                            current.Left = new HuffmanNode('\0', 0);

                        current = current.Left;
                    }
                    else if (bit == '1')
                    {
                        if (current.Right == null)
                            current.Right = new HuffmanNode('\0', 0);

                        current = current.Right;
                    }
                    else
                    {
                        throw new InvalidOperationException("Invalid Huffman code.");
                    }
                }

                current.Character = pair.Key;
            }

            return root;
        }


    }
}
