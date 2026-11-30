// トランプのカードを、C# 15 の closed クラスの階層で表す。
//
// もとの宣言は C. A. R. Hoare「Notes on Data Structuring」（1972）5 節の pokercard。
//   type pokercard = (normal: (s: suit; r: rank), wild: (joker 1, joker 2)).
namespace ClosedToNull;

public enum Suit { Club, Diamond, Heart, Spade }

public enum Rank { Ace, Two, Three, Four, Five, Six, Seven, Eight, Nine, Ten, Jack, Queen, King }

public closed record Card;                     // トランプのカード
public record Normal(Suit S, Rank R) : Card;   // 通常のカード。4 × 13 = 52 通り
public closed record Wild : Card;              // ジョーカー
public record Joker1 : Wild;                   // 1 枚目
public record Joker2 : Wild;                   // 2 枚目

// 「union にすれば、null は入らないか」で使う。union の宣言は構造体にコンパイルされる。
public union PokerCard(Joker1, Joker2);
