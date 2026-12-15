# Dynamic font churn

Status: idea.

## What it does

Stops `MoriaCitadel SDF.asset` from changing on disk after every play. The
font asset fills its atlas at runtime, and the editor saves the new glyphs
into the asset when the project is saved or the editor closes, about 940
lines each time. The fix is either a static atlas that holds every glyph
the game shows, or a way to keep the runtime glyphs out of the saved file.

## Why it is interesting

Every play leaves a change in the working tree that has to be thrown away
by hand, and a careless commit would add it to the history.

## What it would touch

The TextMeshPro font asset and its atlas settings.

## Open questions

- Static atlas with a fixed character set, or keep it dynamic and clear the
  glyphs before saving?
- Does a static atlas cover every text the King commentary will show?
