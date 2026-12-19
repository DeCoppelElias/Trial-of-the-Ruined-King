# Android APK

Status: planned, see the [roadmap entry](../roadmap/android-apk.md).

## What it does

A basic Android build of the demo, in portrait, for the owner and friends to
play on their phones. The APK is debug-signed and shared as a file on a
GitHub release. Swipes are read as moves with a distance threshold and one
move per swipe, the camera frames the arena on a phone screen, and the run
pauses when the app goes to the background.

Sharing through a store, signing keys, performance work beyond running
smoothly, and touch buttons are left out.

## Why it is interesting

Mobile is the main target, and the demo ships as a web build. A phone build tells
early whether swiping feels good and whether the arena fits a tall screen.

## What it would touch

The Android player settings and package name, the touch input bindings, the
camera and UI layout on phones, and the release process.

## Open questions

- From 2027, Android asks for verified developers even for installs outside
  a store. Does a free hobbyist developer account cover friends' phones?
- Touch has no move bindings yet, since finger motion bound as presses made
  several moves per swipe. Is a swipe read from a touch's start and end, along
  its larger axis? It is read only once it passes its distance threshold,
  which delays the move. How short can the threshold be before swipes are
  misread?
- Swipes land in the thumb zone the
  [visual direction](../adr/visual-direction.md) keeps below the arena.
  Does its size suit real thumbs on a phone?
- On the game over screen a newly pressed direction retries. Does a swipe
  retry the same way, and how does a phone player reach the menu without
  Escape?
- The repository is public, so anyone can download a released APK. Is that
  fine?
- Is `manage_build`, already on in the Unity MCP server, enough to make
  the APK, or does another of the [MCP tools](mcp-tool-groups.md) help?
