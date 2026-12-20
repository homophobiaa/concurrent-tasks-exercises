# Concurrent Tasks Exercises

Twenty C# console exercises for `async` and `await`, using one .NET 8 project with a separate entry point and commit for each exercise.

## Run an exercise

From the repository root, use the .NET 8 SDK or newer. The first command runs exercise 01. Set `StartupObject` to choose another exercise.

```sh
dotnet run
dotnet run -p:StartupObject=Exercise09.Program
```

In Visual Studio, set **Startup object** in the project properties to the corresponding `ExerciseNN.Program`.

Exercises 07, 12, and 16 need internet access to [JSONPlaceholder](https://jsonplaceholder.typicode.com/). Exercises 11, 12, and 13 prompt for an integer. Exercises 08 and 20 write files beside the compiled app (normally `bin/Debug/net8.0/`).

## Solutions

| Exercise | Source |
| --- | --- |
| 01 - Two Coffees | [Exercise01_TwoCoffees.cs](Exercise01_TwoCoffees.cs) |
| 02 - Make It Concurrent: Breakfast | [Exercise02_Breakfast.cs](Exercise02_Breakfast.cs) |
| 03 - Fix the Bug: Still Slow | [Exercise03_ConcurrentUploads.cs](Exercise03_ConcurrentUploads.cs) |
| 04 - Dice for Three Players | [Exercise04_ThreeDice.cs](Exercise04_ThreeDice.cs) |
| 05 - Make It Concurrent: Weather in Three Cities | [Exercise05_ThreeCities.cs](Exercise05_ThreeCities.cs) |
| 06 - Make It Concurrent: Grading in a Loop | [Exercise06_ConcurrentGrading.cs](Exercise06_ConcurrentGrading.cs) |
| 07 - Three Posts at Once | [Exercise07_ThreePosts.cs](Exercise07_ThreePosts.cs) |
| 08 - School Week Files | [Exercise08_SchoolWeekFiles.cs](Exercise08_SchoolWeekFiles.cs) |
| 09 - Fastest Pizza | [Exercise09_FastestPizza.cs](Exercise09_FastestPizza.cs) |
| 10 - Fix the Bug: WhenAny Returns a Task | [Exercise10_FirstVehicle.cs](Exercise10_FirstVehicle.cs) |
| 11 - Timeout | [Exercise11_ServerTimeout.cs](Exercise11_ServerTimeout.cs) |
| 12 - Download with a Timeout | [Exercise12_DownloadTimeout.cs](Exercise12_DownloadTimeout.cs) |
| 13 - Ticket Check | [Exercise13_TicketCheck.cs](Exercise13_TicketCheck.cs) |
| 14 - Fix the Bug: Lost Exception | [Exercise14_LostException.cs](Exercise14_LostException.cs) |
| 15 - One Fails, the Others Finish | [Exercise15_FolderLoads.cs](Exercise15_FolderLoads.cs) |
| 16 - Which Posts Exist? | [Exercise16_PostStatus.cs](Exercise16_PostStatus.cs) |
| 17 - Fix the Bug: await Inside lock | [Exercise17_MuseumVisitors.cs](Exercise17_MuseumVisitors.cs) |
| 18 - Fitting Room | [Exercise18_FittingRoom.cs](Exercise18_FittingRoom.cs) |
| 19 - Fix the Bug: Forgotten Release | [Exercise19_PrinterRelease.cs](Exercise19_PrinterRelease.cs) |
| 20 - Safe Log File | [Exercise20_SafeLogFile.cs](Exercise20_SafeLogFile.cs) |
