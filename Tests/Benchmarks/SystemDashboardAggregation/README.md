# SYS-P05 collection benchmark

Run from the repository root:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File Tests/Benchmarks/SystemDashboardAggregation/Run.ps1
```

The execution policy option applies only to this PowerShell process. The script
does not change machine/user policy or Git configuration.

The harness reads the original projection from commit
`696e8be456293b5ae1ea35ceb9b80b591a8a2b48` using `git show` and extracts the current
projection, including dictionary construction, directly from the working tree.
Both are compiled in one Release executable with the actual row declarations,
ViewModels and constants. It has no packages, EF dependency, application startup
or database connection. Generated source/build files stay under ignored `obj/`
and `bin/`. Source boundary changes fail the script and require review.

Each dataset is materialized once. Complete ordered TopContent JSON must match
before measurement. Uniform and skewed distributions include colliding Course/Exam
IDs and empty content. Five warm-up calls precede calibration and five alternating
measurement pairs. Tiered compilation is disabled for stable JIT conditions in
both paths. Reported values are medians per operation; setup, equality checks and
warm-up are excluded, while dictionaries, projection, allocations and ranking are
included. Functional tests never assert timing.

`*_ms` is wall time, `*_cpu_ms` is process CPU time (including GC/runtime work),
and `*_bytes` is managed allocation on the synchronous measurement thread.
Windows CPU timer resolution limits precision for short operations. These are
local diagnostic measurements of collection processing, not endpoint latency or
database performance. The service's SQL, KPI/trend/recent-list processing is not
part of this benchmark.

## Local measurements

Measured on Windows 10.0.19045 x64, .NET 8.0.4, Release, with the settings above.
All six datasets passed ordered result equality before measurement. `Rows` means
the size of **each** of E, R and V. Values below are before → after.

| Distribution | C | Rows | Wall ms/op | Process CPU ms/op | Managed bytes/op |
| --- | ---: | ---: | ---: | ---: | ---: |
| Uniform | 10 | 100 | 0.0544 → 0.0533 | 0.0501 → 0.0463 | 8,744 → 6,208 |
| Skewed | 10 | 100 | 0.0586 → 0.0546 | 0.0618 → 0.0502 | 8,544 → 3,944 |
| Uniform | 100 | 10,000 | 45.6407 → 5.0389 | 46.8750 → 4.6875 | 157,752 → 34,384 |
| Skewed | 100 | 10,000 | 35.9154 → 4.0481 | 39.0625 → 4.3750 | 205,024 → 18,448 |
| Uniform | 1,000 | 100,000 | 6,492.5359 → 45.4027 | 6,421.8750 → 46.8750 | 1,570,392 → 349,080 |
| Skewed | 1,000 | 100,000 | 8,572.9174 → 52.6202 | 8,140.6250 → 54.6875 | 1,788,744 → 156,784 |

These observations are specific to this local run. They do not establish an
endpoint speedup ratio, and the small datasets show little wall-time difference.
