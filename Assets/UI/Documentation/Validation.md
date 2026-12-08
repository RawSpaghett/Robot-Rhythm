# UI checks

In the preview scene, check Home → Routes → Placeholder → Routes, Home → Controls → Home, and Home → Settings → Home. Confirm route/package highlights, menu volume, reduced motion, and logo entrance/idle motion.

In MainMenu, try Perfect, 50% Hit, then Miss on the Scoring page. Expect 170 points and 50% accuracy. Reset clears the example. Finish a standard scored run and check both personal bests beneath the run values.

Check a short landscape screen and a wide landscape screen. Text should be sharp, labels should fit, and buttons should stay inside safe areas. Controls should show the action first, with the colored gesture and arrow below it.

The optional `UiMobileChecks` component checks menu navigation, selections, the static placeholder, logo/reduced-motion behavior, text density and overflow, and safe-area bounds. `UiWalkthrough` records menus only. These tools validate and capture the interface; input bindings are configured separately.

Before Android delivery, verify notches, touch target size, text density, background/resume behavior, and saved settings on a real phone using the team's editor version. A local renderer is not a substitute for that device check.
