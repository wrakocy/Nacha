namespace Wrak.Nacha.UnitTests.Parsing;

internal sealed class ChunkedTextReader : TextReader
{
    private readonly string _content;
    private readonly int _chunkSize;
    private int _position;

    public ChunkedTextReader(string content, int chunkSize)
    {
        _content = content;
        _chunkSize = chunkSize;
    }

    public override int Peek() => _position < _content.Length ? _content[_position] : -1;

    public override int Read() => _position < _content.Length ? _content[_position++] : -1;

    public override int Read(char[] buffer, int index, int count)
    {
        var length = Math.Min(Math.Min(count, _chunkSize), _content.Length - _position);
        _content.CopyTo(_position, buffer, index, length);
        _position += length;
        return length;
    }
}
