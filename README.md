## Usage

### 1. Create a Jira Project

Create a new Jira project using the desired project key (for example: `TSU`).

### 2. Generate the CSV

```bash
dotnet run -- -n 190 -c TSU
```

Parameters:

* `-n` : Last issue number to generate.
* `-c` : Jira project key.

Example:

```bash
dotnet run -- -n 190 -c TSU
```

This will generate placeholder issues from `TSU-1` through `TSU-190`.

### 3. Import the CSV into Jira

Navigate to:

```text
Issues → Import issues from CSV
```

Map the following fields:

| CSV Field   | Jira Field  |
| ----------- | ----------- |
| Summary     | Summary     |
| Issue Type  | Issue Type  |
| Description | Description |

Leave the checkbox beside each mapping **unchecked**.

Complete the import process.

### 4. Move Placeholders to Done

After the import completes and the issues appear in the issue search results:

1. Open the **Tools** menu.
2. Select:

```text
Bulk change: All N issue(s)
```

3. In the bulk operation screen:

   * Check the top checkbox to select all issues.
   * Click **Next**.

4. Choose:

```text
Transition Issues
```

5. Select the desired completed state (for example: `Done`).

6. Continue through the wizard and complete the bulk transition.

All placeholder issues will be moved to the completed state, allowing the next real issue to continue from the next available issue number.

> Note: "Delete Issues" was not tested, but may be useful if you need to remove placeholders later while investigating whether issue numbering continuity is preserved.
****
