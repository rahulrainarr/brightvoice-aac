# BrightVoice AAC

## Executive Summary

BrightVoice AAC is a free, offline augmentative and alternative communication starter app for Windows and Android. It supports picture-based communication, sentence building, vocabulary development, and speech practice for children who benefit from visual communication tools.

## Business Value

The project demonstrates local-first product design, accessible interaction patterns, offline operation, privacy-aware settings storage, and practical Windows/Android packaging. It is not positioned as an enterprise AI project, but it strengthens the portfolio by showing user-centered software delivery and responsible local app design.

## Key Features

- Picture-based communication board with large touch-friendly cards
- Sentence builder with Speak, Undo, and Clear actions
- Core-word strip and multiple vocabulary levels
- Boards for questions, feelings, needs, people, food, activities, places, things, and describing words
- Favorites for frequently used words
- Keyboard mode with quick phrase suggestions
- Vocabulary matching practice
- Caregiver settings for name, card size, speech speed, and personal vocabulary
- Local-only settings storage
- Windows and Android distribution paths

## Target Users

- Children who benefit from visual communication support
- Caregivers and families
- Educators and therapists evaluating starter communication tools
- Developers reviewing offline-first accessibility app patterns

## Architecture Overview

```text
Windows / Android User Interface
|
Vocabulary Boards / Sentence Builder / Practice Modes
|
Text-To-Speech And Local Personalization
|
Local Settings Storage
```

## Technology Stack

- HTML
- CSS
- JavaScript
- Windows C# launcher
- Android WebView packaging
- Device text-to-speech engine
- Local browser/app storage

## Installation

### Windows

1. Open the latest GitHub release.
2. Download `BrightVoice-AAC-Windows.zip`.
3. Extract the ZIP file.
4. Double-click `BrightVoice-AAC-Windows.exe`.

The executable opens the offline app in the default browser. No login or internet connection is required after download.

### Android

1. Open the latest GitHub release.
2. Download `BrightVoice-AAC-Android-v1.0.0.apk`.
3. Open the APK on the Android phone.
4. Allow installation from the selected browser or file manager if prompted.
5. Install and open BrightVoice AAC.

Android 7.0 or newer is recommended.

## Usage

1. Choose a vocabulary board.
2. Tap cards to build a sentence.
3. Use Speak to vocalize the sentence.
4. Use Undo or Clear to edit.
5. Adjust caregiver settings for personalization.

## Example Outputs

- Spoken sentence from selected vocabulary cards
- Personalized vocabulary board
- Favorite words list
- Practice activity result

## Security And Privacy

The app is designed to work offline after download. Settings are stored locally. Do not enter private medical records, therapy notes, or sensitive personal information into public issue reports or screenshots.

## Current Status

Portfolio app / usable offline starter tool.

## Roadmap

- Add screenshots for Windows and Android usage
- Add more caregiver guidance for customization
- Add export/import of vocabulary settings
- Add additional language and regional vocabulary packs
- Add accessibility QA checklist

## Important Note

BrightVoice AAC is a starter communication tool. It is not medical advice and is not a substitute for an individualized AAC assessment. A speech-language pathologist, educator, or occupational therapist can help adapt vocabulary and access methods for a specific child.

## Feedback

Public feedback is welcome through GitHub issues. Avoid including private child, family, school, or medical information in public reports.

## Disclaimer

This is personal portfolio and accessibility-support software unless otherwise stated. Review suitability with qualified professionals before relying on it for a specific child.

## License

MIT License. See [LICENSE](LICENSE).
