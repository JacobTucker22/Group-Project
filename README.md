# Scaling the Simulation

**A Comparative Evaluation of Real-Time Architectural Patterns**

CIS 566 — Software Architecture and Design Patterns | Fall 2026  
University of Michigan–Dearborn  
Instructor: Prof. Anwar Ghammam

## Project Overview

This academic project uses a Unity-based 3D simulation to investigate how entity allocation, resource sharing, and data organization affect real-time performance as workloads increase.

The target is 60 FPS, corresponding to a frame budget of approximately 16.67 ms.

The project compares architectural trade-offs rather than attempting to identify a universally superior design pattern.

## Team Members

- Jacob A. Tucker
- Abhinav Suresh
- Angela Allen
- Giovanna Ponce Cisternas

## Project Objectives

- Develop a scalable real-time simulation using Unity.
- Implement and compare four architectural approaches.
- Apply software design patterns to improve entity management.
- Evaluate performance under static and dynamic workloads.
- Identify architectural trade-offs involving execution time, memory consumption, and scalability.
- Validate functional behavior and investigate runtime defects.

## Software Architecture

The simulation manager delegates entity initialization, updates, count changes, and cleanup through the `ISimulationArchitecture` interface.

The Strategy Pattern allows the simulation to switch between four interchangeable architectural implementations at runtime.

| Architecture | Implementation |
|---|---|
| Naive | Creates and destroys individual GameObjects on demand, with per-entity updates. |
| Object Pool | Reuses preallocated GameObjects to reduce repeated instantiation and destruction. |
| Flyweight | Shares rendering resources while retaining individual entity state, using centralized updates and instanced rendering. |
| Data Locality | Stores component data in separate arrays for efficient sequential access, using centralized updates and instanced rendering. |

### Strategy Interface

The common architecture interface provides the following operations:

- `Initialize()`
- `UpdateSimulation()`
- `SetEntityCount()`
- `Cleanup()`

This design separates the simulation manager and runtime diagnostic overlay from the concrete architectural implementations.

## Phase 3 Implementation

The Phase 3 implementation includes:

- Four interchangeable simulation architectures.
- Runtime architecture switching through the Strategy Pattern.
- Configurable entity workloads.
- Cycle Stress Mode.
- Background Churn Mode.
- Runtime performance diagnostic overlay.
- Functional validation and performance benchmarking.
- Quaternion normalization correction.
- Regression testing and comparative performance analysis.

The complete Phase 3 implementation was verified in the `JacobDev` branch snapshot at commit `4c26af454755264cc558e8311cc6f1e3c8bcad5c`.

## Requirements

- Unity Hub
- Unity Editor 6.6 (`6000.6.7f1`)
- Git
- C#
- Visual Studio, Visual Studio Code, or JetBrains Rider (optional)
- Supported graphics environment

The documented performance tests were conducted using:

- Windows x64
- DirectX 11
- Unity Editor Play Mode

Unity dependencies are defined in:

`DesignPatternsProject/Packages/manifest.json`

The required Unity version is specified in:

`DesignPatternsProject/ProjectSettings/ProjectVersion.txt`

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/JacobTucker22/Group-Project.git
cd Group-Project
```

### 2. Select the Phase 3 branch

```bash
git fetch origin
git switch JacobDev
```

Use the final integrated submission branch if the team has merged the complete Phase 3 implementation into another branch.

### 3. Open the Unity project

1. Open Unity Hub.
2. Select Add Project from Disk.
3. Navigate to the cloned repository.
4. Select the `DesignPatternsProject` folder.
5. Open the project using Unity Editor `6000.6.7f1`.
6. Allow Unity to restore packages and compile scripts.

### 4. Run the simulation

1. Navigate to `Assets/Scenes/`.
2. Open `Simulation.unity`.
3. Enter Play Mode.
4. Open the Game view.
5. Select an architecture using the runtime controls.
6. Configure the desired entity count.
7. Start the simulation.
8. Monitor the runtime diagnostic overlay and Unity Console.

No external backend, database, or service is required to run the simulation.

## Runtime Controls

| Control | Action |
|---|---|
| Start / Stop or Space | Start or stop the simulation. |
| `<` / `>` or `[` / `]` | Select a lower or higher entity-count preset. |
| Apply | Apply the selected entity count. |
| Pattern | Switch between architectures. |
| 1 | Select Naive. |
| 2 | Select Object Pool. |
| 3 | Select Flyweight. |
| 4 | Select Data Locality. |
| Cycle or C | Toggle Cycle Stress Mode. |
| Churn or B | Toggle Background Churn Mode. |

### Entity Count Presets

The simulation provides six predefined workloads:

- 100 entities
- 300 entities
- 600 entities
- 1,000 entities
- 5,000 entities
- 10,000 entities

## Workload Modes

### Static Load

Maintains a selected entity population while measuring runtime performance.

Both Cycle Stress and Background Churn are disabled.

### Cycle Stress

Repeatedly increases and decreases the active entity population to evaluate entity-management operations.

Phase 3 configuration:

- Target: 5,000 entities
- Configured spawn rate: 450 entities per second
- Configured despawn rate: 450 entities per second
- Hold duration: 2 seconds
- Loop Cycle: Enabled
- Background Churn: Disabled

### Background Churn

Continuously replaces entities while maintaining a population near the selected target.

Phase 3 configuration:

- Entity preset: 5,000
- Configured churn rate: 240 per second
- Churn band: 8%
- Cycle Stress: Disabled

## Runtime Performance Metrics

The diagnostic overlay provides the following performance indicators:

| Metric | Description |
|---|---|
| FPS | Displayed frames per second. |
| Frame Time | Displayed frame-processing time in milliseconds. |
| Maximum Spike | Maximum frame time within a rolling five-second window. |
| SetCount | Time required to adjust the active entity population. |
| Memory | Reported managed-memory estimate. |
| Instantiate | Recorded object creation operations. |
| Destroy | Recorded object destruction operations. |
| Pool Activate | Recorded pooled-object activation operations. |
| Pool Deactivate | Recorded pooled-object deactivation operations. |
| Pool Reuse | Recorded reuse of pooled objects. |
| Garbage Collection | Garbage collection activity counters. |
| Spawn / Despawn Rate | Observed entity-management operations per second. |

FPS and frame time are independently smoothed using `Mathf.Lerp` with a smoothing factor of 0.15. Consequently, the displayed metrics are not necessarily mathematical reciprocals.

SetCount measures entity-count adjustment latency rather than continuous per-frame update cost.

## Phase 3 Testing and Validation

The final testing campaign included functional validation, static and dynamic performance evaluation, CPU profiling, bug investigation, and regression testing.

| Testing Activity | Scope |
|---|---|
| Functional Validation | All four architectures |
| Static Load Testing | 72 performance samples |
| Dynamic Load Testing | 8 performance snapshots |
| Unity CPU Profiling | 2 profiling runs |
| Quaternion Regression Testing | 4 regression scenarios |
| Boundary Handling | Static source-code inspection |

### Static Load Testing

The static evaluation included:

- Four architectures
- Six entity-count presets
- Three manual measurements per configuration

Total:

`4 × 6 × 3 = 72 static performance samples`

### Static Load Results

Mean sampled FPS:

| Entities | Naive | Object Pool | Flyweight | Data Locality |
|---:|---:|---:|---:|---:|
| 100 | 280.07 | 282.60 | 279.37 | 299.10 |
| 300 | 215.10 | 260.67 | 326.27 | 289.37 |
| 600 | 197.87 | 205.70 | 273.77 | 283.20 |
| 1,000 | 170.13 | 152.70 | 273.77 | 276.47 |
| 5,000 | 56.70 | 61.97 | 146.63 | 163.57 |
| 10,000 | 32.23 | 27.60 | 104.60 | 126.00 |

Each value represents the arithmetic mean of three manually captured runtime overlay measurements rather than a continuous execution average.

### High-Load Performance Comparison

Results at 10,000 entities:

| Architecture | FPS | Frame Time (ms) | SetCount (ms) | Memory (MB) | Worst Recorded Spike (ms) |
|---|---:|---:|---:|---:|---:|
| Naive | 32.23 | 65.29 | 256.376 | 114.10 | 1542.87 |
| Object Pool | 27.60 | 138.46 | 35.512 | 176.90 | 1643.98 |
| Flyweight | 104.60 | 20.32 | 4.124 | 107.80 | 1490.05 |
| Data Locality | 126.00 | 8.47 | 3.082 | 170.30 | 40.51 |

The worst recorded spike represents the highest reported spike among the three captured measurement windows.

### Dynamic Load Results

The dynamic evaluation included one representative performance snapshot per architecture in each of the two dynamic workload modes.

Object Pool demonstrated 100% recorded reuse during the measured dynamic scenarios.

Flyweight and Data Locality demonstrated stronger sampled FPS under background churn. However, effective churn rates and cycle phases differed between architectures, limiting direct performance comparisons.

### CPU Profiling

Unity Profiler was used to investigate Naive and Data Locality with 10,000 configured entities.

| Selected-Frame Metric | Naive | Data Locality |
|---|---:|---:|
| Update Marker Self Time | 9.557 ms | 2.124 ms |
| Scripts | 10.354 ms | 4.189 ms |
| CPU Active Time | 32.058 ms | 65.213 ms |
| EditorLoop Self Time | 4.778 ms | 55.709 ms |

The selected Data Locality update marker reported approximately 77.8% lower self time.

However, different marker scopes and Unity Editor overhead prevent interpreting this observation as an overall application speedup.

## Bug Investigation and Regression Testing

During functional validation, repeated invalid quaternion-to-matrix conversion errors were identified in the Flyweight and Data Locality implementations.

### Identified Issue

Repeated quaternion multiplication without normalization could cause rotation values to deviate from their expected unit magnitude.

The Unity Console displayed 999+ errors before the correction.

### Implemented Correction

Quaternion normalization was applied after rotation multiplication and before matrix conversion.

Modified files:

- `FlyweightSimulationArchitecture.cs`
- `DataLocalitySimulationArchitecture.cs`

Investigation and fix implementation:

**Giovanna Ponce Cisternas**

Fix commit:

[`4c26af4`](https://github.com/JacobTucker22/Group-Project/commit/4c26af454755264cc558e8311cc6f1e3c8bcad5c)

Original testing branch:

`feature/giovanna-phase3-testing`

### Regression Results

| Architecture | Entity Count | Console Errors | Warnings | Result |
|---|---:|---:|---:|---|
| Flyweight | 100 | 0 | 0 | PASS |
| Flyweight | 10,000 | 0 | 0 | PASS |
| Data Locality | 100 | 0 | 0 | PASS |
| Data Locality | 10,000 | 0 | 0 | PASS |

The observed quaternion defect did not recur under the tested conditions.

Some frame-time spikes remained after the correction and require separate investigation.

## Key Findings

- Data Locality achieved the highest mean sampled FPS at 10,000 static entities.
- Flyweight demonstrated strong scalability with relatively low reported memory consumption.
- Object Pool reduced measured static SetCount latency by approximately 86–91% compared with Naive.
- Object Pool achieved 100% recorded reuse in the measured dynamic scenarios.
- Faster entity-management operations did not necessarily produce higher FPS.
- Higher FPS did not necessarily guarantee consistent frame delivery.
- Architectural benefits depended on the workload and the performance metric being evaluated.

## Repository Structure

```text
Group-Project/
├── DesignPatternsProject/
│   ├── Assets/
│   │   ├── Scenes/
│   │   │   └── Simulation.unity
│   │   ├── Prefabs/
│   │   └── Scripts/
│   │       └── Simulation/
│   │           ├── Naive/
│   │           │   ├── NaiveSimulationManager.cs
│   │           │   └── NaiveEntityController.cs
│   │           ├── FlyweightSimulationArchitecture.cs
│   │           ├── DataLocalitySimulationArchitecture.cs
│   │           └── InstancedEntityRenderer.cs
│   ├── Packages/
│   └── ProjectSettings/
├── Documentation/
├── .gitattributes
├── .gitignore
└── README.md
```

The simulation manager, Strategy interface, and Naive and Object Pool implementations are located in:

`DesignPatternsProject/Assets/Scripts/Simulation/Naive/NaiveSimulationManager.cs`

## Project Documentation and Supporting Evidence

The final project documentation is maintained in the team's shared Google Drive folder:

`CIS 566 / Phase 3`

The submission package includes:

- Final IEEE Report prepared in Overleaf
- Final PowerPoint Presentation
- Presentation Recordings
- Testing and Validation Report
- Static Load Results Workbook
- Dynamic Load and CPU Profiler Results Workbook
- Functional Validation Evidence
- Bug Investigation Evidence
- Regression Testing Evidence

### Testing Evidence Structure

```text
screenshots-and-reports/
├── 01-Environment/
├── 02-Functional-Validation/
├── 03-Static-Load-Testing/
├── 04-Dynamic-Load-Testing/
├── 05-Profiler/
├── 06-Results/
├── 07-Bug-Investigation/
└── 08-Regression-Testing/
```

### Performance Results Workbooks

- `CIS566_Phase3_Static_Load_Results.xlsx`
- `CIS566_Phase3_Dynamic_Profiler_Results.xlsx`

The workbooks contain detailed measurements, comparative results, charts, and screenshot references.

The static-load screenshot references include SS29–SS64 and SS76–SS111.

The dynamic-load and CPU profiling evidence includes SS112–SS124.

## Limitations

The experimental results should be interpreted within the following limitations:

- Measurements were collected inside the Unity Editor.
- Static results were based on manually captured performance samples.
- Dynamic snapshots were collected under unequal effective operation rates or cycle phases.
- CPU profiling compared selected frames rather than continuous executions.
- Earlier Naive and Object Pool measurements were not repeated after the quaternion correction.
- Reported memory measurements do not isolate architecture-specific allocations.
- GPU performance and hardware cache behavior were not directly measured.
- Extreme frame-time spikes remain partially investigated.
- Automated boundary assertions and exhaustive behavioral equivalence testing were not completed.
- Quantitative code-quality analysis remains incomplete.

## Future Work

- Conduct standalone-build performance benchmarks.
- Automate performance data collection.
- Standardize warm-up periods and measurement durations.
- Use consistent random seeds and equivalent workloads.
- Analyze continuous frame-time distributions and percentiles.
- Investigate memory allocation and cache behavior.
- Improve automated functional and regression testing.
- Evaluate architectural complexity, coupling, and maintainability.

## References

- Gamma, E., Helm, R., Johnson, R., and Vlissides, J. Design Patterns: Elements of Reusable Object-Oriented Software. Addison-Wesley, 1994.
- Nystrom, R. Game Programming Patterns. 2014. https://gameprogrammingpatterns.com/
- Wedyan, F., and Abufakher, S. Impact of Design Patterns on Software Quality: A Systematic Literature Review. IET Software, 2020.
- Unity Technologies. https://unity.com/
- Ponce Cisternas, G. A. Phase 3 — Testing and Validation Report. CIS 566, University of Michigan–Dearborn, December 2026.

## Academic Project

This project was developed as part of CIS 566 — Software Architecture and Design Patterns at the University of Michigan–Dearborn, Fall 2026.