# About, Help, Guides and commit history

## Open the interface

Use Tools > Meshy > About & Help or the About & Help button in the validator. The utility window has About, Help, Changelog, Guides and Feedback tabs. Guides can open the existing validator alongside the instructions.

## Interactive guides

Choose one of the three workflows, read the current step, and use Next step, Back, Finish guide or Restart. Steps reference existing controls and leave consequential actions to the user. Close or leave the panel to perform a step, then reopen Guides to continue.

Guide position survives closing/reopening the support window during the Editor session. The window uses Unity Editor controls and does not invoke asset validation or change imports automatically.

## How the changelog is produced

Opening the support window or selecting Tools > Meshy > Refresh Changelog refreshes source history. The build preprocessor uses the same generator. Imported plugin copies retain `Assets/Editor/MeshyPipeline/Resources/Meshy/AppChangelog.json`; the origin/root checks prevent publishing the host game’s unrelated private history.

The asset contains the newest 30 available repository commits (fewer for a younger or shallow repository), with commit subject, date and SHA. The generator excludes author identities, email addresses and commit bodies. It never requests GitHub credentials or makes a runtime API call. Subjects render as text, not HTML or rich-text markup.

`sourceRevision` is labelled **History through** in the UI. It is a history boundary, not a claim that the newest upstream commit is deployed. Source archives or installations without Git use the checked-in snapshot and show that status. Shallow history is explicitly limited. Refresh from a full checkout when a longer history is required, review the generated subjects, and commit a refreshed snapshot before distributing source archives.

## Validation

Validate the generator on a real checkout and on a source archive. Check tab navigation, close/reopen guide restoration, empty history, long commit subjects, feedback routing and current revision labels. Test responsive/keyboard behavior on web; compile and run native projects in their actual Unity, Xcode or .NET/Avalonia environment before release. Static checks do not establish native compilation, VR input or installed app behavior.
