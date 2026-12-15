# CodeVR

CodeVR is an visual programming language implementation inside VR that is based on [Blockly](https://developers.google.com/blockly). It allows you to program javascript inside VR by connecting block together.

<img src="https://raw.githubusercontent.com/AdamJonsson/CodeVR/issue/74-new-readme/Readme/Banner.png">


---

## Tip and tricks for Developers
* Enable movement by pressing down both joysticks on the controllers.

---

## Setup for Users
* Setup the config to the correct IP adress. See the development setup.
* Build the Unity project to an Oculus Quest headset.
* Start the website, both the backend and frontend.

---

## Setup for Developers

### Requirements
* Enable "Developer Mode" for the headset. Tutorial here: [Setup Developer Mode](https://developer.oculus.com/documentation/native/android/mobile-device-setup/#enable-developer-mode).
* Download Oculus Developer Hub (ODH). [ODH for Windows](https://developer.oculus.com/downloads/package/oculus-developer-hub-win/) or [ODH for Mac](https://developer.oculus.com/downloads/package/oculus-developer-hub-mac/). This allows you to maintain the device, as well as performance profiling and logging.
* Install Unity Hub.
* Install Unity version 2021.2.x. **OBS**, Android build support must be added when asked during the installation!
* Close this project and open the *CodeVR* > *Unity* > *CodeVR* folder with UnityHub.

### Website
#### Setup
* Located the `_config.json` file located in *Website* > *Frontend* > *src* > *_config.json*
* Duplicate the file and rename it to `config.json`.
* Open the file and enter the IP adress of your computer.
* Go to the *Backend* folder and run `npm install`
* Go to the *Frontend* folder and run `npm install`

#### First time Start
* Go to the *Backend* folder and run `npm start`
* Go to the *Frontend* folder and run `npm start`


### Unity
#### Setup
* Go the the `_Config.cs` file located in *Unity* > *CodeVR* > *Assets* > *Settings* > *_Config.cs*.
* Duplicated the file and rename the new file to `Config.cs`.
* Open the file and remove the underscore in the class name.
* Write the IP adress of where the blockly website is hosted. 

#### To make an APK build
* Go to *File* > *Build Settings*.
* Select Android under the *Platform* list.
* Click *Switch Platform*
* Under *Run Device*, select your Oculus Quest. If the device do not appear, check Error Checklist 2).
* Click *Build* or *Build and Run*. If the installation failed, see Error Checklist 1).
* Done

---

### Error Checklist

**1) Failing to install APK to headset**
* Delete other installed apps that you have developed. It will fail if there is another project using the same developer signature. You can do this easly in the headset or using the ODH.
* Check that the ADB in the ODH is the same as the one used with Unity. Otherwise it wont install.

**2) Can not see device in Unity Build Settings**
* Check that the ADB in the ODH is the same as the one used with Unity.

# Additional Help

## Setup

### Requirements

- Unity Hub and the Unity Editor version specified in `ProjectSettings/ProjectVersion.txt`.
- A compatible VR headset, controllers and XR runtime.
- Node.js and npm.
- Azure OpenAI credentials

### 1. Start the Blockly website

Open a terminal in the website's frontend directory:

```sh
npm install
npm run build
npm start
```

This builds the React frontend, which the backend serves from `Frontend/build`.

Open another terminal in the backend directory:

```sh
npm install
npm run build
npm start
```

Recompile and restart the backend after changing its TypeScript files so that Node runs the updated JavaScript.

### 2. Configure Unity

1. Open the Unity project through Unity Hub and allow the required packages to resolve.
2. Open the tutorial or main application scene.
3. Set the participant ID and assign the study configuration CSV, if conducting a study.
4. Ensure you have an Eviroment Variable called AZURE_KEY with the appropriate key as its value
5. Connect the headset, launch the application and select the correct microphone

Restart Unity and its launcher after changing environment variables. Confirm that the headset's microphone, not an unused PC microphone, is selected.

## Using the application

1. Complete the tutorial, including asking the AI professor a question if required to unlock the Start button.
2. Read the current problem in the Task tab.
3. Use the starting blocks and obtain additional blocks from the block menu.
4. Connect blocks to build the program.
5. Open the Tests tab to view passed and failed test cases. Select a test to compare its inputs, expected output and current output.
6. Use the recording action to ask the AI professor a question. Stop recording to submit it.
7. Complete the task or move on when permitted by the study settings.

## How the application works

Unity represents each block as a prefab containing a Blockly type, fields and connectors. Connected blocks are serialized as Blockly XML and sent to the website. Blockly reconstructs the program and generates JavaScript, which is evaluated against the current task's test cases.

Remember to refresh webpage after ending trial in Unity otherwise Unity and the website may become out of sync

### Important files

| File or component                                 | Purpose                                                             |
| ------------------------------------------------- | ------------------------------------------------------------------- |
| `Assets/Prefabs/BlocklyBlocks`                    | Unity block prefabs.                                                |
| `CodeBlock.cs`                                    | Blockly type, fields, connector list and block configuration.       |
| `CodeBlockConnector.cs`                           | Physical connections and Blockly XML input names.                   |
| `CodeBlockSize.cs`                                | Block sizing and resizing when blocks are connected.                |
| `CodeBlockText.cs`                                | Visible block labels.                                               |
| `DropdownInput.cs`, `TextInput.cs`                | Editable block values.                                              |
| `BlocklyCodeManager`, `UnityBlocklyGenerator`     | Code generation workflow for Unity.                                 |
| `Tasks.ts`, `TaskManager.ts`                      | Task definitions, test cases, ordering and progress on the backend. |
| `index.ts`                                        | Backend API endpoints and WebSocket server.                         |
| `testBlocklyCode.ts`                              | Executes generated code against the task's tests.                   |
| `WebsiteBlocklyPage.tsx`, `ToolboxCategories`     | Browser Blockly workspace and block menu.                           |
| `ChatGPTManager`, `PromptGenerator`, `WhisperSTT` | AI assistance, prompt context and speech transcription.             |

## Creating new blocks

Most blocks can be implemented by duplicating an existing Unity prefab and configuring it to match an existing Blockly definition. No new JavaScript generator is required for an already supported block.

### 1. Find the Blockly block definition

Standard Blockly definitions are provided by the website's installed Blockly dependency. After running `npm install`, look under:

```text
Frontend/node_modules/blockly/
```

The important parts of a definition are:

| Property                 | Purpose                                                            |
| ------------------------ | ------------------------------------------------------------------ |
| Block type               | Unique identifier, such as `math_round`.                           |
| Fields                   | Names and accepted values for dropdowns, text and fixed options.   |
| Value inputs             | Named inputs for connected expressions, variables or numbers.      |
| Statement inputs         | Named inputs containing a sequence of blocks, such as a loop body. |
| Output / previous / next | Determines how the block connects to surrounding blocks.           |

If the block already exists in the website toolbox, inspecting the XML for that block is another way to identify its type, fields and input names.

### 2. Create the Unity prefab

1. Go to `Assets/Prefabs/BlocklyBlocks` and duplicate a block with a similar shape and number of inputs.
2. Rename the prefab and open it in Prefab Mode.
3. Change the displayed label using **Start Text** on the `CodeBlockText` component. Editing only the TextMeshPro label may be overwritten.
4. Adjust the block's dimensions, color and connector positions as needed. Preserve the working interaction components.
5. Configure the root `CodeBlock` component:

| Inspector field     | Configuration                                                                |
| ------------------- | ---------------------------------------------------------------------------- |
| Blockly Type String | Exact type identifier from the Blockly definition.                           |
| Category            | Appropriate block category.                                                  |
| Blockly Fields      | Add an entry for each required field.                                        |
| Connectors          | Include every connector belonging to the prefab.                             |
| Custom XML Elements | Only add or retain mutation/helper configuration required by the definition. |

For a Blockly Fields entry, **Name** is the exact field identifier. **Static Value** is a fixed value. **Dynamic Value** references an input component such as `DropdownInput` or `TextInput` and takes priority over the static value.

### 3. Configure connectors and inputs

Copy connectors from a working block with the same connection role. Configure the `CodeBlockConnector` component:

| Connector purpose         | XML Tag     | Name Attribute Value                          |
| ------------------------- | ----------- | --------------------------------------------- |
| Expression or value input | `value`     | Exact input name, e.g. `NUM` or `LIST`.       |
| Nested statement body     | `statement` | Exact statement input name, e.g. `DO`.        |
| Following statement       | `next`      | Leave empty; set automatically for Next flow. |

Match the template's **Connection Category**, **Connection Type** and **Connection Flow**. Make sure **Block Attached To** references the new prefab's root block. For expression outputs and previous-statement connectors, copy a corresponding working connector rather than guessing its settings.

If adding or removing connectors, also update the root connector list and the relevant expandable lists in `CodeBlockSize`. This allows the block to resize when other blocks are attached.

### 4. Configure dropdowns (if needed)

Duplicate an existing dropdown and edit its `DropdownInput` options. Each option has display **Text**, internal **Value**, and a default selection setting. The displayed text can be changed freely, but the internal value must match Blockly's definition.

Assign the dropdown component to the corresponding Blockly Fields entry's **Dynamic Value**. For a fixed operation, use Static Value instead and leave Dynamic Value unassigned.

### Example block configurations

| Block            | Blockly Type String        | Fields and values               | Value inputs    |
| ---------------- | -------------------------- | ------------------------------- | --------------- |
| Round            | `math_round`               | `OP = ROUND`                    | `NUM`           |
| List operations  | `math_on_list`             | `OP = SUM / MIN / MAX`          | `LIST`          |
| List index of    | `lists_indexOf`            | `END = FIRST / LAST`            | `VALUE`, `FIND` |
| Text index of    | `text_indexOf`             | `END = FIRST / LAST`            | `VALUE`, `FIND` |
| Append to list   | `lists_setIndex`           | `MODE = INSERT`, `WHERE = LAST` | `LIST`, `TO`    |
| Continue / break | `controls_flow_statements` | `FLOW = CONTINUE / BREAK`       | None            |

The append block and continue/break block use previous and next statement connectors. The other examples return an expression. Continue/break must be placed inside a suitable loop.

For example, the append block has two static fields, `MODE = INSERT` and `WHERE = LAST`, and two value connectors named `LIST` and `TO`. It does not need an index input. Appending an item to a list named output generates JavaScript equivalent to:

```js
output.push(item);
```

Using `SET` instead of `INSERT` replaces the last item instead of appending.

### 5. Register and test the block

- Add the new prefab to the appropriate Unity block menu/category configuration.
- If it should be available on the website, add its type to `ToolboxCategories`.
- Update the AI professor's available-block list in its environment prompt.
- Spawn the block in Play mode, check its connections and resizing, and test all dropdown options.
- Inspect the generated XML/JavaScript and verify the resulting test-case outputs.

## Adding tasks and configuring the study

Add a task in the backend's `Tasks.ts` with a unique ID, title, description, function name, variables and test cases. Test inputs are strings containing JavaScript literals, and expected outputs are strings. For example, a numeric input of 3 is represented as `"3"`, while a text input requires its JavaScript quotes.

Create a corresponding Unity starting-block prefab, populate its `StartingBlocksContainer` and register it under the task ID. The function name must match the task definition. Add browser starting XML in `taskStartBlocksWebsite` and configure the task's example text if applicable.

The study configuration CSV is headerless. Each row represents a participant and contains alternating task IDs and AI behaviors:

```csv
caesar_cipher,Encouraging,abundant_number,Explanation,rle_decompression,DirectSolution
```

Participant ID 1 uses row 1, ID 2 uses row 2, and so on. Each task must have a corresponding behavior. Unity sends the task order to the backend and changes the AI behavior as tasks advance. The completion task, `all_task_completed`, is appended on the backend in the updated implementation; it does not belong in the CSV.

## Troubleshooting

| Issue                        | Check                                                                                                        |
| ---------------------------- | ------------------------------------------------------------------------------------------------------------ |
| Block does not generate code | Verify the Blockly type, field names, connector input names and generator registration.                      |
| Dropdown has no effect       | Check its internal option values and Dynamic Value reference.                                                |
| Copied function name reverts | In Unity's Debug Inspector, clear or update the hidden serialized `TextInput._value` as well as Start Value. |

The loop guard protects against accidental infinite loops.

