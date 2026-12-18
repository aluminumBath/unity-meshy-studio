# Unity Meshy Studio

A Claude Code plugin for building Unity games, with a guarded pipeline for
generating 3D assets through [Meshy](https://www.meshy.ai) and getting them
into your project as proper prefabs.

I built this because asking Claude for Unity help kept producing the same
problems: code that compiles but ignores the render pipeline you're actually
on, generated models dumped into `Assets/` with no import settings, and
nothing stopping an agent from quietly burning API credits. The plugin packs
the Unity knowledge into 13 focused skills, and wraps every Meshy call that
costs money behind an explicit confirmation step.

## Technology stack

| Layer | Implementation and source |
| --- | --- |
| Plugin | Claude Code plugin/marketplace manifests, Markdown skills and review agents — [.claude-plugin/](.claude-plugin/) |
| Meshy integration | Optional Node/npm MCP server plus Python REST fallback; the fallback uses `requests` and optional OS `keyring` storage — [DEPENDENCIES.md](DEPENDENCIES.md) |
| Unity tooling | C# Editor import/postprocessing, validation and scene/prefab/texture scanners |
| Asset interchange | Meshy task results such as GLB/FBX, textures, rigging/animation outputs and task metadata |
| Validation | Python release validator and Unity EditMode test sources; editor compatibility must be checked against the target project |

## Current uses

- Turn an asset brief into an explicitly approved Meshy generation/refinement
  task, poll it and download the produced assets.
- Use the REST fallback for text/image generation, remesh, retexture, rigging
  and animation when the MCP integration is unavailable.
- Prepare Unity import settings, wrapper prefabs and health checks; use the
  focused skills/review agents for game implementation and asset review.
  Supported helper commands are defined in [meshy_client.py](tools/meshy_client.py);
  the [changelog](CHANGELOG.md) records historical validation separately.

## Projected uses

A prospective downstream use is a consistent, production-ready asset library
for a particular Unity game. That requires the project's art-direction,
material, rigging, collision and performance review; generation alone does not
provide that acceptance. Broader editor/render-pipeline coverage likewise
requires testing the target versions. These are intended applications and
validation goals, not a committed new-feature release schedule.

## Project and file structure

| Path | Purpose |
| --- | --- |
| [.claude-plugin/](.claude-plugin/) and [.mcp.json](.mcp.json) | Plugin discovery and optional MCP configuration |
| [skills/](skills/) | Orchestrator and focused Unity/Meshy workflows |
| [agents/](agents/) | Technical, art, performance and pipeline review roles |
| [hooks/](hooks/) | Post-edit validation reminders |
| [tools/](tools/) | REST client, credential helpers and release checks |
| [Assets/Editor/MeshyPipeline/](Assets/Editor/MeshyPipeline/) | Unity import profiles, postprocessor and health scanners |
| [Assets/Tests/EditMode/](Assets/Tests/EditMode/) | Unity helper test sources |
| [Docs/AssetBriefs/](Docs/AssetBriefs/) | Asset-brief template |

## Best practices

- Agree on the asset brief and spending limit before each paid operation;
  preserve the explicit `--confirm-spend` gate and record the task ID/results.
- Keep `MESHY_API_KEY` in the environment or OS credential store, never in
  scenes, prefabs, browser bundles or distributed player builds.
- Put gameplay components on a wrapper prefab so reimporting a generated model
  preserves them. Keep Humanoid mapping opt-in and inspect the actual rig.
- Review scale, materials, colliders, missing scripts, animation and texture/mesh
  budgets in the target Unity project using the
  [visual-quality checklist](skills/unity-meshy-studio/references/visual-quality-checklist.md).
- Follow [CONTRIBUTING.md](CONTRIBUTING.md): run
  `python tools/validate_release.py` for package changes and exercise modified
  Editor scripts in the intended Unity version.

## References

- [Dependencies](DEPENDENCIES.md) and [Python constraints](tools/requirements.txt):
  runtime setup and optional integrations.
- [Security](SECURITY.md): credential storage and distribution boundaries.
- [Changelog](CHANGELOG.md): implemented features and recorded validation.
- [Asset brief template](Docs/AssetBriefs/template.md) and
  [visual-quality checklist](skills/unity-meshy-studio/references/visual-quality-checklist.md):
  direction and acceptance criteria.
- [Publishing checklist](PUBLISHING.md) and [contribution guide](CONTRIBUTING.md):
  package verification and maintenance.

## Install

```
claude plugin marketplace add aluminumBath/unity-meshy-studio
claude plugin install unity-meshy-studio@unity-meshy-studio
```

Then start a new Claude Code session inside your Unity project. The main
orchestrator is `/unity-meshy-studio:unity-meshy-studio`, but the specialist
skills also fire on their own when the task matches (performance work,
lighting, animation, and so on).

To use the Meshy features you need an API key from
[Meshy's API settings](https://app.meshy.ai/settings/api). Either export it
as `MESHY_API_KEY` before starting Claude Code, or run the guided login:

```
python -m pip install -r tools/requirements.txt
python tools/meshy_auth.py login
```

The login helper never asks for your Meshy password. It opens the browser for
you, prompts for the key without echoing it, verifies it against the balance
endpoint, and stores it in your OS credential store. An exported
`MESHY_API_KEY` always wins over the stored one.


## How to use

1. Install the plugin using the marketplace commands above, then start a new Claude Code
   session in the Unity project you want to work on.
2. Invoke `/unity-meshy-studio:unity-meshy-studio` and describe the intended asset or Unity
   task, including the project's render pipeline and target platform.
3. Review the proposed asset brief and generation operation. Approve each paid Meshy
   operation when you are ready; the existing credit confirmation rules still apply.
4. Poll the resulting task, download the completed asset, and follow the
   [Unity import](#unity-import) steps to make a wrapper prefab.
5. Run the editor validation tools on that prefab before adding it to a scene.

For the Python helpers, use a source checkout so the paths in this README are explicit:

```bash
git clone https://github.com/aluminumBath/unity-meshy-studio.git
cd unity-meshy-studio
python3 -m venv .venv
source .venv/bin/activate
python -m pip install -r tools/requirements.txt
python tools/meshy_auth.py login
```

On Windows PowerShell use `.venv\Scripts\Activate.ps1` for activation.
The login helper stores the key in the OS credential store; do not paste API keys into
prompts or README files. Local plugin loading can be checked with
`claude --plugin-dir /absolute/path/to/unity-meshy-studio`, as described in
[PUBLISHING.md](PUBLISHING.md).

## Example requests and responses

**Example conversational request:**

> Inspect this Unity project's render pipeline, then propose a stylized stone golem
> asset brief and import plan. Show me the generation operation before spending credits.

**Illustrative response:** a project-specific brief covering the pose, silhouette,
textures, scale, and intended prefab components, followed by the proposed Meshy operation
and an approval request. Asset generation happens only after the operation is approved;
the exact wording depends on the project.

**Read-only CLI request: check the connected Meshy account's balance.**

```bash
python tools/meshy_client.py balance
```

Illustrative JSON response; the number depends on your account:

```json
{"balance": 3742}
```

**Request: inspect a task you already created.** Substitute your returned task ID:

```bash
python tools/meshy_client.py task --kind text-to-3d --id TASK_ID
```

A completed task's response contains `"status": "SUCCEEDED"`; pending or failed tasks
have different statuses. Download a completed task into the chosen Unity asset folder:

```bash
python tools/meshy_client.py download --kind text-to-3d --id TASK_ID \
  --output /path/to/UnityProject/Assets/Art/Generated/Meshy/StoneGolem
```

The command prints downloaded filenames and saves sanitized `task.json` metadata.
Available formats depend on that task. These examples are defined by
[tools/meshy_client.py](tools/meshy_client.py); no new paid task is implied by the examples.

## Deployment and locations

Source/configuration reviewed **2026-12-18**. This repository is a locally installed
plugin and Unity editor toolset, not a separately hosted web application.

| Component | Location | Status / purpose |
|---|---|---|
| Canonical source | [aluminumBath/unity-meshy-studio](https://github.com/aluminumBath/unity-meshy-studio), branch `main` | Public source and marketplace installation target |
| Plugin manifest / skills | [.claude-plugin/plugin.json](.claude-plugin/plugin.json), [skills/](skills/) | Manifest version `1.2.0` at this review; a user's installed version may differ |
| Python helpers | [tools/](tools/) | Run from a local source checkout; dependencies in [tools/requirements.txt](tools/requirements.txt) |
| Remote generation provider | [Meshy API](https://api.meshy.ai) | External provider used by the client; actual account/job state is queried at runtime |
| Unity editor integration | [Assets/Editor/MeshyPipeline/](Assets/Editor/MeshyPipeline/) | Copy/import into the Unity project |
| Generated files | Your selected output path, normally `Assets/Art/Generated/Meshy/<AssetName>/` inside the Unity project | Models, textures, previews, and task metadata are local project assets |
| Release instructions | [PUBLISHING.md](PUBLISHING.md), [GitHub Releases](https://github.com/aluminumBath/unity-meshy-studio/releases) | Publishing procedure and release location; latest published artifact was not verified here |

## What generating an asset actually looks like

Here's a real run. Preview generation cost 20 credits and took about 80
seconds:

```
$ python tools/meshy_client.py balance
{ "balance": 3742 }

$ python tools/meshy_client.py text-to-3d-preview \
    --prompt "A single stylized stone golem, neutral pose, game-ready" \
    --confirm-spend
Current balance: {"balance": 3742}
{ "result": "019f568e-cab2-73ef-99cf-67ce47173639" }

$ python tools/meshy_client.py download --kind text-to-3d \
    --id 019f568e-cab2-73ef-99cf-67ce47173639 \
    --output Assets/Art/Generated/Meshy/StoneGolem
StoneGolem.glb
StoneGolem.fbx
StoneGolem.usdz
StoneGolem.obj
StoneGolem.stl
StoneGolem_thumbnail.png
task.json
```

![Stone golem preview generated by Meshy](Docs/images/stone-golem.png)

Previews are untextured drafts. Once you like the shape, refine it (that's a
second paid step), then rig and animate if it's a character:

```
$ python tools/meshy_client.py text-to-3d-refine \
    --preview-task-id 019f568e-... --confirm-spend

$ python tools/meshy_client.py rig --input-task-id TASK_ID \
    --height-meters 1.8 --confirm-spend
$ python tools/meshy_client.py animate --rig-task-id RIG_TASK_ID \
    --action-id 0 --confirm-spend
```

Rigging returns the character plus free walking and running animations;
`animate` applies any action from [Meshy's animation
library](https://docs.meshy.ai/en/api/animation-library) by ID. One thing to
know: rigging runs pose estimation on the mesh, and it will reject models
without clear limb separation ("Pose estimation failed"). Generating
characters in a T-pose or A-pose avoids this — the bulky golem above fails,
a T-posed adventurer rigs fine.

There's also `image-to-3d` (pass `--image` a URL, data URI, or local
.jpg/.png; repeat it for multi-image up to 4), `remesh` for topology and
polycount changes, and `retexture` for restyling a model's surface.

### The credit rule

Every command that can spend credits refuses to run without
`--confirm-spend`, and prints your balance before submitting. When Claude is
driving, the skills require it to describe the exact operation and get your
approval first, every time. There is no batch mode and no way to pre-approve
a category of spending. That's deliberate.

## Unity import

The `Assets/Editor/MeshyPipeline` scripts give you sane defaults and health
checks inside the editor. Copy them into your project (or let the import
skill do it):

- Models under `Assets/Art/Generated/Meshy/` get import defaults applied
  automatically: materials imported, mesh optimization on, Generic rig with
  no avatar. Humanoid stays opt-in because auto-mapped avatars on generated
  meshes are wrong more often than they're right.
- `Tools > Meshy > Validate Generated Asset` inspects a model's importer
  settings in one place.
- `Tools > Unity Meshy Studio > Scan Generated Prefabs` flags generated
  prefabs missing renderers or colliders.

The editor scripts are verified against Unity 6000.0. The import skill keeps
gameplay code off the imported model itself and puts it on a wrapper prefab,
so a re-download never nukes your components.

## What's in the box

- **13 skills** — an orchestrator plus specialists for architecture, gameplay
  systems, UI, scenes/lighting, performance, animation, shaders, audio,
  testing/CI, release readiness, Meshy asset direction, and Unity import.
- **4 review agents** — technical director, art director, performance
  auditor, and a Meshy pipeline reviewer, for independent second passes.
- **A post-edit hook** that reminds Claude to re-validate Unity assets after
  it edits them.
- **Meshy's MCP server** declared in `.mcp.json` (reads `MESHY_API_KEY` from
  your environment; the key is never written into config).
- **`tools/meshy_client.py`** — a REST client used as a fallback when the MCP
  server isn't available. Covers balance, text-to-3D preview/refine,
  image-to-3D and multi-image (URLs, data URIs, or local files), remesh,
  retexture, rigging, animation (with FPS post-processing), task polling, and
  downloads. Every operation is tested against the live API.

## Troubleshooting

**`ModuleNotFoundError: No module named 'requests'`** — run
`python -m pip install -r tools/requirements.txt` first.

**Downloaded URLs from `task.json` return 403 (`MissingKey`)** — expected.
Meshy signs its asset URLs, and this tool strips the signature (along with
everything else in the query string) from any URL it saves or prints, so a
leaked log can't hand out your files. Re-run the `download` command instead
of fetching saved URLs by hand.

**Editor scripts don't compile on older Unity** — the scripts target the
Unity 6 `ModelImporter` API (`materialImportMode`,
`meshOptimizationFlags`). On 2022 LTS or earlier you'd need to swap those
back to the legacy properties.

**Plugin installed but skills don't show up** — plugins load at session
start. Restart Claude Code and check `/plugin`.

## Notes

MIT licensed. Independent project — not affiliated with or endorsed by Unity
Technologies, Anthropic, or Meshy. See `LICENSE`, `NOTICE.md`, `SECURITY.md`,
and `DEPENDENCIES.md`. Contributions welcome; `CONTRIBUTING.md` is short.

## About, Help, Guides and changelog

Use Tools > Meshy > About & Help or the About & Help button in the validator. The utility window has About, Help, Changelog, Guides and Feedback tabs. Guides can open the existing validator alongside the instructions.

The Guides tab provides three interactive walkthroughs with progress, Back/Next, finish and restart. Changelog shows recent Git commits bundled with the app, with an explicit history revision and offline snapshot fallback. See [APP_HELP.md](docs/APP_HELP.md) for generation hooks, packaging and validation.
