# BitWise – Huffman Compression Analyzer

BitWise is a C# WPF desktop application that demonstrates text compression using the Huffman Coding algorithm.  
The project combines algorithm implementation with statistical analysis and visualization.

## Features
- Huffman compression and decompression
- Huffman tree visualization
- Compression statistics:
  - Entropy
  - Compression ratio
  - Efficiency
  - Redundancy
- File import/export support
- Exportable compression report

## Technologies Used
- C#
- WPF (XAML)
- .NET

## How It Works
The application:
1. Analyzes character frequency
2. Builds a Huffman Tree
3. Generates optimal prefix codes
4. Compresses text into binary form
5. Allows decompression using the same tree

Huffman coding assigns shorter binary codes to more frequent characters and longer codes to less frequent ones, reducing overall data size.

## Author
Arpi
