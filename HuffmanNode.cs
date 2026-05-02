namespace HuffmanWPF_N
{
    public class HuffmanNode
    {
        public char Character { get; set; }
        public int Frequency { get; set; }
        public HuffmanNode? Left { get; set; }
        public HuffmanNode? Right { get; set; }
        public double X { get; set; }
        public double Y { get; set; }

        public HuffmanNode(char character, int frequency)
        {
            Character = character;
            Frequency = frequency;
        }

        public bool IsLeaf()
        {
            return Left == null && Right == null;
        }
    }
}