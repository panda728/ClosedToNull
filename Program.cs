// LT「トランプを C# 15 の closed クラスで書いてみた」のコードを、スライドの順に実行する。
//
// 警告が出るコードは #if で囲んである。次のように指定すると有効になる。
//   dotnet build -p:Demo=CS8600        null の代入（警告 CS8600）
//   dotnet build -p:Demo=CS8509        closed の階層で分岐を書き忘れた switch 式（警告 CS8509）
//   dotnet build -p:Demo=CS8509_OPEN   closed がない階層で `_ =>` を書かない switch 式（警告 CS8509）
namespace ClosedToNull;

public static class Program
{
    public static void Main()
    {
        Subject();
        Premise();
        Run();
        Question1();
        Question2();
        Question3();
        TryUnion();
        Fix();
    }

    // ---- スライドに出てくる switch 式 ----

    // Card と Wild に closed を付けたので、`_ =>` の分岐がなくても警告は出ない。
    static string Name(Card c) => c switch
    {
        Normal n => $"{n.S} {n.R}",
        Joker1   => "joker 1",
        Joker2   => "joker 2",
    };

#if CS8509
    // Joker2 の分岐を書き忘れた switch 式。次の警告が出る
    // warning CS8509: The switch expression does not handle all possible values
    //                 of its input type (it is not exhaustive).
    //                 For example, the pattern 'Joker2' is not covered.
    static string NameMissingJoker2(Card c) => c switch
    {
        Normal n => $"{n.S} {n.R}",
        Joker1   => "joker 1",
    };
#endif

    // 対処。null の分岐を足したもの。
    static string NameOrNone(Card c) => c switch
    {
        null     => "(カードなし)",
        Normal n => $"{n.S} {n.R}",
        Joker1   => "joker 1",
        Joker2   => "joker 2",
    };

    // union の switch 式。2 つのケースを書けば、警告は出ない。
    static string NameOfUnion(PokerCard c) => c switch
    {
        Joker1 => "joker 1",
        Joker2 => "joker 2",
    };

    // union の switch 式に、null の分岐を足したもの。
    static string NameOfUnionOrNone(PokerCard c) => c switch
    {
        null   => "(カードなし)",
        Joker1 => "joker 1",
        Joker2 => "joker 2",
    };

    // ---- スライドの各ページ ----

    // 題材：トランプのカード。通常のカード 52 通りにジョーカー 2 通りを足して、54 通り。
    static void Subject()
    {
        Section("題材：カードの値は 52 + 2 = 54 通り");
        Show("Name(new Normal(Suit.Spade, Rank.Ace))", () => Name(new Normal(Suit.Spade, Rank.Ace)));
        Show("Name(new Joker1())", () => Name(new Joker1()));
        Show("Name(new Joker2())", () => Name(new Joker2()));
    }

    // 前提：Card に closed があれば、`_ =>` は不要。
    static void Premise()
    {
        Section("前提：closed がない階層では、switch 式に `_ =>` が要る");
        Show("WithoutClosed.Demo.Name(new WithoutClosed.Joker1())",
            () => WithoutClosed.Demo.Name(new WithoutClosed.Joker1()));
#if CS8509_OPEN
        Show("WithoutClosed.Demo.NameWithoutDiscard(new WithoutClosed.Joker1())",
            () => WithoutClosed.Demo.NameWithoutDiscard(new WithoutClosed.Joker1()));
#endif
#if CS8509
        Section("前提：closed の階層で分岐を書き忘れると、警告 CS8509 が出る");
        Show("NameMissingJoker2(new Joker2())", () => NameMissingJoker2(new Joker2()));
#endif
    }

    // 実行：手札の 1 枚目の名前を調べる。警告なしでビルドが通り、実行時に例外になる。
    static void Run()
    {
        Section("実行：手札の 1 枚目の名前を調べる");
        var hand = new Card[2];
        Card first = hand[0];
        Show("Name(first)", () => Name(first));
    }

    // 問い 1：switch 式に、何が渡されたのか。答えは null。
    static void Question1()
    {
        Section("問い 1：switch 式に、何が渡されたのか");
        var hand = new Card[2];   // 要素 2 つの配列を作る。要素の初期値は null
        Card first = hand[0];     // null が取り出される
        Show("first is null", () => first is null);
    }

    // 問い 2：なぜ、その値を入れることができるのか。答えは、Card が参照型だから。
    static void Question2()
    {
        Section("問い 2：なぜ、その値を入れることができるのか");
        var numbers = new int[2];    // 値型の配列。要素の初期値は 0
        var hand    = new Card[2];   // 参照型の配列。要素の初期値は null
        Show("typeof(Card).IsValueType", () => typeof(Card).IsValueType);
        Show("numbers[0]", () => numbers[0]);
        Show("hand[0] is null", () => hand[0] is null);
    }

    // 問い 3：なぜ、警告が出なかったのか。答えは、配列の要素が検査の対象外だから。
    static void Question3()
    {
        Section("問い 3：なぜ、警告が出なかったのか");
        var hand = new Card[2];
#if CS8600
        // null を直接代入すると、次の警告が出る
        // warning CS8600: Converting null literal or possible null value to non-nullable type.
        Card direct = null;
        Show("direct is null", () => direct is null);
#endif
        Card first = hand[0];     // 配列の要素を代入しても、警告は出ない
        Show("first is null", () => first is null);
    }

    // 試す：union にすれば、null は入らないか。警告なしで入り、実行時に例外になる。
    static void TryUnion()
    {
        Section("試す：union にすれば、null は入らないか");
        Show("typeof(PokerCard).IsValueType", () => typeof(PokerCard).IsValueType);
        PokerCard card = default;   // 警告は出ない
        // union に対する null のパターンは、中身が null かどうかを調べる
        Show("card is null", () => card is null);
        Show("NameOfUnion(card)", () => NameOfUnion(card));
        Show("NameOfUnionOrNone(card)", () => NameOfUnionOrNone(card));
    }

    // 対処：値を受け取る箇所で null を検査する。
    static void Fix()
    {
        Section("対処：値を受け取る箇所で null を検査する");
        var hand = new Card[2];
        Show("NameOrNone(hand[0])", () => NameOrNone(hand[0]));
        Show("ArgumentNullException.ThrowIfNull(hand[0])",
            () => { ArgumentNullException.ThrowIfNull(hand[0]); return "通った"; });
    }

    // ---- 表示用 ----

    static void Section(string title)
    {
        Console.WriteLine();
        Console.WriteLine($"== {title}");
    }

    // 式の結果を 1 行で表示する。例外が出たときは、例外の型の名前を表示する。
    static void Show(string label, Func<object?> f)
    {
        try
        {
            Console.WriteLine($"  {label} => {f() ?? "null"}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  {label} => !! {ex.GetType().Name}");
        }
    }
}
