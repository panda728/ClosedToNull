// 比較用。Card と Wild に closed を付けない場合。
//
// 別のアセンブリが Card の派生クラスを足せるので、コンパイラは
// 「列挙した型で全部」と判断できない。switch 式には `_ =>` の分岐が要る。
using System.Diagnostics;

namespace ClosedToNull.WithoutClosed;

public abstract record Card;
public record Normal(Suit S, Rank R) : Card;
public abstract record Wild : Card;
public record Joker1 : Wild;
public record Joker2 : Wild;

public static class Demo
{
    // `_ =>` があるので警告は出ない。
    // ただし、分岐を書き忘れても警告が出なくなる。
    public static string Name(Card c) => c switch
    {
        Normal n => $"{n.S} {n.R}",
        Joker1   => "joker 1",
        Joker2   => "joker 2",
        _        => throw new UnreachableException(),
    };

#if CS8509_OPEN
    // `_ =>` を書かない場合。次の警告が出る
    // warning CS8509: The switch expression does not handle all possible values
    //                 of its input type (it is not exhaustive).
    public static string NameWithoutDiscard(Card c) => c switch
    {
        Normal n => $"{n.S} {n.R}",
        Joker1   => "joker 1",
        Joker2   => "joker 2",
    };
#endif
}
