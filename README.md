# ChessLib

A chess rules library in C# with a Windows Forms board and unit tests. Team project for CS 350.

![Chess board](docs/board.png)

## Tech

- C# / .NET 8
- Windows Forms (`ChessClubClient`)
- MSTest (`TestProject1`)

## Build and run

Needs Windows and the .NET 8 SDK.

```
dotnet build ChessLib.sln
dotnet run --project ChessClubClient
dotnet test
```

## Status

- 35 of 36 tests pass. The failing one, `T05_DoesMovePutKingInCheck_ReturnsTrue_WhenKingIsInCheckAfterMove`, is marked in the code as not working.
- `ChessState.WhiteToMove` is not implemented.

## Team

Eric Mynes, Rene Bourdeth, Sameen Rahman, Namrata Upadhyaya Acharya, J. R. Fisher

## My contribution (Rene Bourdeth)

- Wrote about half of `ChessState`, including king-side castling checks, detecting moves that leave the king in check, and converting square names to coordinates.
- Worked on the movement of the knight, bishop, rook, queen and king, and refactored their shared move checks.
- Wrote unit tests and most of the mock game state used for testing.

## Credits

- The Windows Forms board (`ChessClubClient`) was written mostly by our professor, Randy Ribler, who also added the piece images. The player pictures are simple placeholder drawings.
