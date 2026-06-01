# BrightVoice AAC

BrightVoice AAC is a free, offline Windows-friendly augmentative and alternative
communication (AAC) starter app. It is designed to support communication,
vocabulary development, and vocalization practice for autistic children and
other children who benefit from visual communication tools.

The app uses an original emoji-based interface and does not include proprietary
AAC artwork.

## Download For Windows

1. Open the latest release on the GitHub **Releases** page.
2. Download `BrightVoice-AAC-Windows.zip`.
3. Extract the ZIP file.
4. Double-click `BrightVoice-AAC-Windows.exe`.

The executable opens the offline app in the default browser. No login or
internet connection is required after download.

## Download For Samsung And Android

1. Open the latest release on the GitHub **Releases** page.
2. Download `BrightVoice-AAC-Android-v1.0.0.apk`.
3. Open the APK on the Samsung phone.
4. If prompted, allow installation from the browser or file manager used to
   open the APK.
5. Tap **Install**, then open **BrightVoice AAC**.

The Android app supports Android 7.0 and newer. It works offline and uses the
phone's built-in text-to-speech engine.

## Features

- Picture-based communication board with large touch-friendly cards
- Sentence builder with Speak, Undo, and Clear actions
- Always-available core-word strip
- Starter, growing, and full vocabulary levels
- Boards for core words, questions, feelings, needs, people, food, Indian
  breakfast foods, activities, places, things, and describing words
- Favorites for frequently used words
- Keyboard mode with quick phrase suggestions
- Vocabulary matching practice
- Caregiver settings for the child's name, card size, speech speed, and personal
  vocabulary
- Local-only settings storage

## Feedback

Public feedback is welcome. Open a
[feedback issue](../../issues/new?template=feedback.yml) to report usability
observations, suggest vocabulary, or request an enhancement.

For a bug, open a [bug report](../../issues/new?template=bug_report.yml).

## Important Note

BrightVoice AAC is a starter communication tool. It is not medical advice and
is not a substitute for an individualized AAC assessment. A speech-language
pathologist, educator, or occupational therapist can help adapt vocabulary and
access methods for a specific child.

## Development

The app is intentionally lightweight:

- `index.html` contains the interface structure.
- `styles.css` contains the responsive design.
- `app.js` contains vocabulary, speech, personalization, and practice behavior.
- `BrightVoiceLauncher.cs` contains the Windows executable launcher source.
- `android/` contains the Samsung and Android app source.

To run from source, open `index.html` or double-click
`Start-BrightVoice-AAC.cmd`.

## License

MIT License. See [LICENSE](LICENSE).
