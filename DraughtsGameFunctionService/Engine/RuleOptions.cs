#nullable enable

namespace DraughtsGameFunctionService.Engine;

/// <summary>
/// The rule options that a game can turn on, for both players (spec section 2.7). The default value has both off,
/// which is the house rules. It is a required parameter everywhere, so no caller can use the house rules by mistake.
/// </summary>
/// <param name="MenCanTakeKings">A man can capture kings as well as men. It still captures forward only.</param>
/// <param name="MustFinishChain">
/// A piece that has made a jump must keep jumping until it has no further jump. The first jump stays optional.
/// </param>
public readonly record struct RuleOptions(bool MenCanTakeKings, bool MustFinishChain);
