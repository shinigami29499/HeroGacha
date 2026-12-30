/// <summary>The three sizes of an area (owner, 27 December 2026: "add aoe type: small, med, large"). Every skill that works on a round area takes its reach from here, metres from the middle.
/// Small: the areas of basic attacks, passives and skills (owner, 30 December 2026: "reduce aoe range"), and the inner area of Dragon Flame. Medium: the single strike of an ultimate (Call Her Down), the pull of Dark Star, how near counts as at her for Sanctuary.
/// Large: an ultimate that is a storm or a field (Dragon Flame, Winter's Ring, Nightfall, Black Veil). Not a round area and so without a size: the fans in front (at most as far as a hand reaches), the giant fist, arrows.</summary>
public static class Sizes { public const float Small = 1.4f, Medium = 1.9f, Large = 2.4f; }
