# Using C# variables in ink

An `.ink` script can read a C# variable by writing `Class.variable`, as a `.cs` file would. If the variable doesn't exist, the ink fails to compile and the Console shows the file and line.

```ink
finishQuest({QuestNameList.foodShortageQuestTitle}, true, {QuestNameList.foodShortageStepTitleThree})
playAnimation({taborIndex},{CharacterAnimationType.Attack_Normal_Front})

VAR candy = QuestItemList.candyKey

{PuzzleFlags.currentPuzzleIndex > 2: You're getting close.}
```

Put the name in braces inside text and commands. Leave the braces out where ink already expects a value, such as after `VAR x =` or inside a condition.

## What can be read

The type must be `string`, `int`, `float`, `bool` or an enum, and the variable must be `public` or `internal`.

| C# | In ink |
|---|---|
| `const` | Written into the story when the ink compiles |
| Enum value | Its name as text: `Facing.NorthEast` is `"NorthEast"` |
| `static` field or property | Read from the running game every time the line runs |

These are compile errors:

- a class or variable that doesn't exist, or is private or protected
- a variable that isn't static, including chains such as `Something.instance.name`
- a method; add a static property that returns its value instead
- a `static` field or property as the starting value of a `VAR` or `CONST`, since it can change during play (`const` and enum values are fine)
- changing a C# variable from ink

If a knot, stitch or list item has the same name, ink uses that instead.

## When C# changes

After scripts reload, any ink that uses a changed or missing C# variable is recompiled. Renaming a constant therefore shows an error in every script that still uses the old name. Builds stop if any ink uses a C# variable that can't be read.

A script that fails to compile keeps its last working `.json`, so fix Console errors before testing dialogue.

If you save new C# and the ink that uses it together, one "has no member" error may appear before the C# finishes compiling. The ink is recompiled after the reload.

## Watch out for

- **Commas and brackets in commands.** `DialogueManager` splits commands on `,`, `(` and `)`. A value such as `MonsterNameList.armoredBatShielded` ("Armored Bat (Shielded)") breaks a command if used as an argument. It's fine in ordinary text.
- **Choices in existing saves.** Saves remember chosen options by their position in the script. Adding `{...}` above a choice in the same knot can shift that position, so the choice may no longer show as already chosen.
