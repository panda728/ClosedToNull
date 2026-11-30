# ClosedToNull

LT「トランプを C# 15 の closed クラスで書いてみた」（.NETラボ）で使ったコードです。

トランプのカードを C# 15 の closed クラスの階層で書き、54 通りを網羅した switch 式を実行します。警告なしでビルドが通ったコードが、実行時に `SwitchExpressionException` を投げます。その理由を、スライドと同じ順に確かめます。

## 必要な環境

- .NET SDK 11.0.100 以降（C# 15）

## 実行

```
dotnet run
```

出力は次のようになります。`!!` は、その式が例外を投げたことを表します。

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

## 警告を再現する

警告が出るコードは `#if` で囲んであります。`-p:Demo=名前` を付けてビルドすると有効になります。

| 指定 | 有効になるコード | 出る警告 |
|---|---|---|
| `dotnet build -p:Demo=CS8600` | `Card direct = null;` | CS8600 |
| `dotnet build -p:Demo=CS8509` | closed の階層で、`Joker2` の分岐を書き忘れた switch 式 | CS8509 |
| `dotnet build -p:Demo=CS8509_OPEN` | closed がない階層で、`_ =>` を書かない switch 式 | CS8509 |

何も指定しないビルドでは、警告は出ません。配列の要素を `Card` 型の変数に入れる行と、union の `default` を代入する行にも、警告は出ません。

## ファイル

| ファイル | 内容 |
|---|---|
| `Cards.cs` | closed クラスで書いたカードの階層と、union の `PokerCard` |
| `WithoutClosed.cs` | 比較用。closed を付けない場合の階層と switch 式 |
| `Program.cs` | スライドの順に実行するコード |

## スライドとの対応

| スライドのページ | メソッド |
|---|---|
| 題材は、トランプのカード | `Subject` |
| Card に closed があれば、`_ =>` は不要 | `Premise` |
| では、手札の 1 枚目の名前を調べてみましょう | `Run` |
| 1. switch 式に、何が渡されたのか | `Question1` |
| 2. なぜ、その値を入れることができるのか | `Question2` |
| 3. なぜ、警告が出なかったのか | `Question3` |
| union にすれば、null は入らないか | `TryUnion` |
| 対処：値を受け取る箇所で null を検査する | `Fix` |

## 参考

- トランプのカードの例は、C. A. R. Hoare「Notes on Data Structuring」（1972）の pokercard の宣言がもとです。
- 配列の要素に警告が出ないことは、Microsoft Learn「Nullable reference types」の Known pitfalls に、既知の制限として載っています。
  https://learn.microsoft.com/dotnet/csharp/nullable-references
- union の既定値が null を含むことは、Microsoft Learn の union 型のリファレンスに載っています。
  https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/union

@kitaohx
