# ClosedToNull

Sample code for the lightning talk **"トランプを C# 15 の closed クラスで書いてみた"** (*Playing Cards, Written with C# 15 Closed Classes*), given at .NET Lab (.NETラボ) on November 28, 2026.

**Slides:** https://speakerdeck.com/panda728/closed-to-null-dot-union2 (in Japanese)

## Overview

A deck of playing cards is modeled as a C# 15 closed class hierarchy: 52 normal cards plus 2 jokers, 54 values in all. A switch expression covers all 54 and builds without a warning. Then it throws `SwitchExpressionException` at run time.

```csharp
public closed record Card;
public record Normal(Suit S, Rank R) : Card;
public closed record Wild : Card;
public record Joker1 : Wild;
public record Joker2 : Wild;

static string Name(Card c) => c switch
{
    Normal n => $"{n.S} {n.R}",
    Joker1   => "joker 1",
    Joker2   => "joker 2",
};

var hand = new Card[2];
Card first = hand[0];   // no warning
Name(first);            // SwitchExpressionException
```

The program walks through the reason in the same order as the slides:

1. The value passed to the switch expression is `null`.
2. `Card` is a reference type, so the elements of a new array start as `null`.
3. Nullable analysis does not track array elements, so the compiler gives no warning.
4. A `union` does not help. It is a struct, but its `default` value contains `null`.
5. The fix is to check for `null` where the value is received.

## Requirements

- .NET SDK 11.0.100 or later (C# 15)

## Run

```
dotnet run
```

The output looks like this. Section titles are in Japanese and match the slides. `!!` means the expression threw an exception.

```
== 題材：カードの値は 52 + 2 = 54 通り
  Name(new Normal(Suit.Spade, Rank.Ace)) => Spade Ace
  Name(new Joker1()) => joker 1
  Name(new Joker2()) => joker 2

== 前提：closed がない階層では、switch 式に `_ =>` が要る
  WithoutClosed.Demo.Name(new WithoutClosed.Joker1()) => joker 1

== 実行：手札の 1 枚目の名前を調べる
  Name(first) => !! SwitchExpressionException

== 問い 1：switch 式に、何が渡されたのか
  first is null => True

== 問い 2：なぜ、その値を入れることができるのか
  typeof(Card).IsValueType => False
  numbers[0] => 0
  hand[0] is null => True

== 問い 3：なぜ、警告が出なかったのか
  first is null => True

== 試す：union にすれば、null は入らないか
  typeof(PokerCard).IsValueType => True
  card is null => True
  NameOfUnion(card) => !! SwitchExpressionException
  NameOfUnionOrNone(card) => (カードなし)

== 対処：値を受け取る箇所で null を検査する
  NameOrNone(hand[0]) => (カードなし)
  ArgumentNullException.ThrowIfNull(hand[0]) => !! ArgumentNullException
```

## Reproducing the warnings

Code that produces a warning is wrapped in `#if`. Build with `-p:Demo=<name>` to enable it.

| Command | Code enabled | Warning |
|---|---|---|
| `dotnet build -p:Demo=CS8600` | `Card direct = null;` | CS8600 |
| `dotnet build -p:Demo=CS8509` | A switch expression over the closed hierarchy with the `Joker2` arm missing | CS8509 |
| `dotnet build -p:Demo=CS8509_OPEN` | A switch expression over the non-closed hierarchy with no `_ =>` arm | CS8509 |

A plain `dotnet build` produces no warnings. Assigning an array element to a `Card` variable gives no warning, and neither does assigning `default` to a union.

## Files

| File | Contents |
|---|---|
| `Cards.cs` | The card hierarchy written with closed classes, and the `PokerCard` union |
| `WithoutClosed.cs` | For comparison: the same hierarchy and switch expression without `closed` |
| `Program.cs` | Runs each step in the order of the slides |

Code comments are in Japanese.

## Slide-to-code map

| Method | Slide | What it shows |
|---|---|---|
| `Subject` | 題材は、トランプのカード | The subject: 52 + 2 = 54 card values |
| `Premise` | Card に closed があれば、`_ =>` は不要 | A closed hierarchy needs no `_ =>` arm; a non-closed one does |
| `Run` | では、手札の 1 枚目の名前を調べてみましょう | Looking up the name of the first card in a hand throws |
| `Question1` | 1. switch 式に、何が渡されたのか | What was passed to the switch expression? `null` |
| `Question2` | 2. なぜ、その値を入れることができるのか | Why can that value be stored? `Card` is a reference type |
| `Question3` | 3. なぜ、警告が出なかったのか | Why was there no warning? Array elements are not tracked |
| `TryUnion` | union にすれば、null は入らないか | Does a union keep `null` out? No |
| `Fix` | 対処：値を受け取る箇所で null を検査する | The fix: check for `null` where the value is received |

## References

- **Closed classes and unions.** dotnet/csharplang, C# 15 proposals:
  [Closed hierarchies](https://github.com/dotnet/csharplang/blob/main/proposals/csharp-15.0/closed-hierarchies.md) and
  [Unions](https://github.com/dotnet/csharplang/blob/main/proposals/csharp-15.0/unions.md).
- **The playing card example.** Based on the `pokercard` declaration in Section 5 of C. A. R. Hoare, "Notes on Data Structuring," in O.-J. Dahl, E. W. Dijkstra, and C. A. R. Hoare, *Structured Programming*, Academic Press, 1972, pp. 83–174.
- **Array elements and nullable analysis.** The missing warning is a documented limitation. See "Known pitfalls" in
  [Nullable reference types](https://learn.microsoft.com/dotnet/csharp/fundamentals/null-safety/nullable-reference-types#known-pitfalls) on Microsoft Learn.
- **The default value of a union.** A default union contains `null`. See
  [Union types](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/union) in the C# reference on Microsoft Learn.

The output and warnings above were checked with .NET SDK 11.0.100.

## License

[MIT](LICENSE)

## Author

Hideyuki Kitao (@kitaohx)
