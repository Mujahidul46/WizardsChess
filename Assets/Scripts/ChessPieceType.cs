// There are 6 types of pieces in chess.
// Having this enum allows us to do ChessPieceType.Rook - way more readable than
// using a number to identify piece types.
// Also enums prevent us from having typos as there are fixed, expected values, and the
// compiler will complain if something differs
public enum ChessPieceType 
{
    Pawn,
    Rook,
    Bishop,
    Knight,
    King,
    Queen,
    Invalid
}