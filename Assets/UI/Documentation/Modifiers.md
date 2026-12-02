## Modifier menu

Open MainMenu and choose a level. Play starts a standard run. Modifiers opens the separate game-mode options. Tutorial only has Play.

Tap a modifier to turn it on or off, then press Start Run. Gold cards are selected. Retry keeps the selection. Choosing a level again clears it.

## Adding a modifier

Select ModifierDatabase in MainMenu and use Add modifier. The menu rebuilds from the database each time it opens. Do not add buttons by hand.

A modifier must inherit ModifierBase, have [System.Serializable], and implement Enabled(). Its gameplay effect stays in that class. The UI fills ModifierManager.activeModifiers before the effects run. Selected instances are reused on Retry, so reset any per-run state in Enabled().

On ModifierMenu, add a matching entry under Descriptions: use the exact class name for modifierType, the player-facing name for title, a short subtitle for badge, an accent color, and an explanation. NO SIGHT is the displayed name for the existing Modifier_Brutal class.

One card is wider and centered. Two sit side by side. Three use three columns when space permits, otherwise a centered last row. Four use two columns. Larger lists use up to three columns, depending on available width, and scroll without shrinking the text. Longer descriptions increase the whole row's height. Names, category badges, descriptions, and selection states have separate text areas. Database order is preserved; duplicate types are omitted.

Battery Life and Rage Bait cannot be selected together. The unavailable card explains which selection blocks it. For future incompatible modifiers, add the exact other class name to incompatibleTypes in either card's Description entry; the UI checks both directions.

BatteryLifeDisplay follows the player robot with a three-section battery. Its four images represent the remaining fraction of the configured starting charges. When the last charge is spent, BatteryLifeConnection leaves time for the impact sound before opening Level Over.

To give a new modifier a card icon, place a square transparent PNG in Assets/UI/Resources/ModifierIcons using the exact modifier class name. Cards without artwork keep the full header width for their title.

## Records and unlocks

Modifiers are a separate game mode. Modified runs display score and accuracy, but do not save standard records, award standard perfect ribbons, or unlock skins. Standard runs keep the existing behavior.
