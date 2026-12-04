using Resume.Core.Models;

namespace Resume.Core.Data;

public static class StevanResume
{
  public static Uri RepositoryUrl { get; } = new("https://github.com/StevanFreeborn/resume.stevanfreeborn.com");

  public static ResumeDocument Default { get; } = new(
    Header: new ResumeHeader(
      Name: "Stevan Freeborn",
      Headline: "Senior Software Quality Engineer  •  Test Automation Architect  •  Quality Platform Engineer",
      Location: "Olathe, KS",
      Phone: "417-540-8870",
      Email: "stevan.freeborn@gmail.com",
      Links:
      [
        new ContactLink("linkedin.com/in/stevan-freeborn", new Uri("https://www.linkedin.com/in/stevan-freeborn")),
        new ContactLink("github.com/StevanFreeborn", new Uri("https://github.com/StevanFreeborn")),
      ]
    ),
    Summary: RichText.FromPlain(
      "Quality engineer who builds test automation from the ground up. I have designed the " +
      "frameworks, pipelines, and standards that let Onspring ship an enterprise ASP.NET platform with " +
      "confidence. I test across UI, API, and database layers; write production C#, TypeScript, and Rust; " +
      "and build practical tooling, including CLIs, agent skills, and MCP servers, that keeps AI agents useful " +
      "and accountable against real systems. Before software, I worked as a food scientist under USDA and FDA " +
      "regulations after earning a degree in biochemistry, training me early in strict specifications, " +
      "traceability, and empirical testing."
    ),
    Skills:
    [
      new SkillGroup("Languages", ["C#", "TypeScript", "SQL", "Rust", "Python", "Go"]),
      new SkillGroup("Testing", [
        "Playwright (Screenplay pattern)",
        "xUnit",
        "Moq",
        "Vitest",
        "UI, API, integration, and regression automation",
        "flaky-test and race-condition diagnosis",
        "AST-enforced architecture guardrails",
        "E2E performance observability",
      ]),
      new SkillGroup(".NET & Web", ["ASP.NET Core", ".NET Aspire", "Razor", "Roslyn analyzers", "REST APIs", "Vue", "React"]),
      new SkillGroup("Data", ["PostgreSQL", "relational design and SQL", "SQLite", "Prisma", "test-data management"]),
      new SkillGroup("CI/CD & Infrastructure", [
        "GitHub Actions",
        "multi-environment release validation",
        "Docker",
        "cross-platform release pipelines",
        "Codecov",
        "semantic-release",
        "sharded CI execution and concurrency tuning",
      ]),
      new SkillGroup("AI", [
        "Agent Skills",
        "Model Context Protocol",
        "LLM APIs (Anthropic, Gemini)",
        "Microsoft.Extensions.AI",
        "AI coding-agent orchestration (Antigravity, OpenCode, Pi, Copilot, Claude Code, Codex)",
        "deterministic verification of AI-generated output",
      ]),
      new SkillGroup("Practices", [
        "Test architecture",
        "release-readiness standards",
        "quality metrics",
        "test planning",
        "root-cause analysis",
        "Six Sigma",
        "developer enablement",
        "technical writing",
      ]),
    ],
    Experience:
    [
      new WorkExperience(
        Title: "Senior Quality & Reliability Engineer",
        Company: "Onspring",
        DateRange: "Aug 2020 – Present",
        Location: "Olathe, KS",
        Subtitle: "Enterprise GRC SaaS platform (ASP.NET backend, Vue front end)",
        Bullets:
        [
          RichText.FromPlain(
            "Built and own the end-to-end UI test platform for an enterprise GRC SaaS product: 1,600+ Playwright " +
            "test cases across 90+ spec files, run in Chrome and Edge against permission-driven workflows. Drove " +
            "full-suite CI to zero flaky tests and zero failures across consecutive runs."
          ),
          new RichText([
            new PlainRun("Led an "),
            new LinkRun(
              "~800-file migration from Page Object Model to the Screenplay pattern",
              new Uri("https://blog.stevanfreeborn.com/migrating-playwright-from-pom-to-screenplay")
            ),
            new PlainRun(
              ", restructuring the suite into five packages with strict downward dependencies and TypeScript " +
              "AST guardrails that keep raw Playwright out of specs and fixtures."
            ),
          ]),
          RichText.FromPlain(
            "Built the backend's unit and integration test framework in C# with xUnit and Moq. Integration tests " +
            "verify relational database state and data integrity, and the framework sets the patterns developers follow."
          ),
          RichText.FromPlain(
            "Introduced Vitest unit and component tests for the Vue front end."
          ),
          RichText.FromPlain(
            "Wired the suites into GitHub Actions: acceptance runs against seven environments, lint and format " +
            "gates, and automated cleanup that keeps runs repeatable."
          ),
          new RichText([
            new PlainRun(
              "Built a Dockerized, authenticated report portal and instrumented Playwright to capture per-request " +
              "TTFB, status, and error telemetry across CI shards. Used the resulting "
            ),
            new LinkRun(
              "performance report",
              new Uri("https://blog.stevanfreeborn.com/finding-flaky-playwright-tests-with-a-performance-report")
            ),
            new PlainRun(
              " to diagnose environment saturation, right-size CI concurrency, and eliminate load-induced flakes " +
              "before fixing the remaining deterministic test bugs."
            ),
          ]),
          new RichText([
            new PlainRun("Built "),
            new LinkRun(
              "Stagehand",
              new Uri("https://blog.stevanfreeborn.com/building-stagehand-a-cli-for-ai-assisted-e2e-authoring")
            ),
            new PlainRun(
              ", an internal CLI and orchestration layer for AI-assisted test authoring. It gives coding agents " +
              "repository-specific context and deterministic verification, and wraps multiple agent CLIs with " +
              "isolated git worktrees, batch runs, and bounded retries so test coverage keeps moving alongside " +
              "other quality work."
            ),
          ]),
          RichText.FromPlain(
            "Built a cross-platform .NET CLI for the Onspring API and contributed to its SDKs in .NET, Python, " +
            "JavaScript, Go, and Rust."
          ),
          RichText.FromPlain(
            "Write regression test plans and testing standards, partner with product and development during design " +
            "so features arrive testable, and validate new features against functional, performance, and " +
            "reliability requirements."
          ),
        ]
      ),
      new WorkExperience(
        Title: "Food Scientist",
        Company: "Ajinomoto Foods North America, Inc.",
        DateRange: "Jun 2019 – Aug 2020",
        Location: "Joplin & Carthage, MO",
        Subtitle: "Returned after a brief construction project management role",
        Bullets:
        [
          RichText.FromPlain("Resumed product testing, regulatory compliance, and process development work described below."),
        ]
      ),
      new WorkExperience(
        Title: "Project Manager",
        Company: "Mid-Land Enterprises",
        DateRange: "Feb 2019 – May 2019",
        Location: "Joplin, MO",
        Subtitle: null,
        Bullets:
        [
          RichText.FromPlain(
            "Estimated, planned, and managed industrial and commercial construction projects from bid to closeout, " +
            "including budgets and billing."
          ),
        ]
      ),
      new WorkExperience(
        Title: "Food Scientist",
        Company: "Ajinomoto Foods North America, Inc.",
        DateRange: "Jan 2016 – Feb 2019",
        Location: "Joplin & Carthage, MO",
        Subtitle: null,
        Bullets:
        [
          RichText.FromPlain(
            "Planned and ran production trials for new and revised products, and reported results that guided " +
            "launch decisions."
          ),
          RichText.FromPlain(
            "Wrote product controls that kept products within customer specifications and USDA and FDA regulations."
          ),
          RichText.FromPlain(
            "Kept formula and process-control records, including ingredient and nutrition data, accurate and traceable."
          ),
          RichText.FromPlain(
            "Designed manufacturing processes with engineering and production teams, and trained operations and QA staff."
          ),
        ]
      ),
    ],
    Projects:
    [
      new ProjectItem(
        Name: "onx",
        Qualifier: "Rust",
        Url: new Uri("https://github.com/StevanFreeborn/onx"),
        Description: RichText.FromPlain(
          "Agent-friendly CLI for the Onspring API. Emits structured JSON for machines, includes 206 unit tests, " +
          "and ships binaries for six OS and architecture targets through GitHub Actions."
        )
      ),
      new ProjectItem(
        Name: "onx-skill",
        Qualifier: null,
        Url: new Uri("https://github.com/StevanFreeborn/onx-skill"),
        Description: RichText.FromPlain(
          "Agent Skill, built to the open Agent Skills specification, that teaches AI agents to operate Onspring " +
          "through onx. CI validates it against the spec; a test checks its CLI reference against onx's help output " +
          "to catch documentation drift."
        )
      ),
      new ProjectItem(
        Name: "Stagehand",
        Qualifier: "TypeScript",
        Url: new Uri("https://github.com/StevanFreeborn/OnspringEnd2EndTests/tree/master/tools/stagehand"),
        Description: RichText.FromPlain(
          "Harness-agnostic CLI and orchestration layer for AI-assisted Playwright test authoring. Indexes " +
          "existing Screenplay building blocks, searches platform documentation, drives authenticated UI " +
          "exploration, runs a deterministic verification gate, and isolates runs in git worktrees across " +
          "multiple coding-agent CLIs."
        )
      ),
      new ProjectItem(
        Name: "Aspire End-to-End Testing",
        Qualifier: "C#",
        Url: new Uri("https://github.com/StevanFreeborn/aspire-end-to-end-testing"),
        Description: RichText.FromPlain(
          "Uses .NET Aspire, Playwright, and xUnit to start and test a full stack (React, Go, PostgreSQL) from a " +
          "single test run."
        )
      ),
      new ProjectItem(
        Name: "Onspring MCP Server",
        Qualifier: null,
        Url: new Uri("https://github.com/StevanFreeborn/onx-mcp-server"),
        Description: RichText.FromPlain(
          "Model Context Protocol server that gives AI assistants access to Onspring apps, records, reports, and files."
        )
      ),
      new ProjectItem(
        Name: "AsyncSyncFlagAnalyzer",
        Qualifier: "C#, NuGet",
        Url: new Uri("https://www.nuget.org/packages/StevanFreeborn.AsyncSyncFlagAnalyzer"),
        Description: RichText.FromPlain(
          "Roslyn analyzer and code fix that enforces a safe sync/async pattern in legacy codebases."
        )
      ),
    ],
    Education:
    [
      new EducationItem("B.S., Biochemistry", "Missouri Southern State University"),
      new EducationItem("Software Engineering", "Boot.dev (2026)  •  freeCodeCamp (2021-2022)"),
      new EducationItem("Food Science", "Rutgers University (2016)"),
    ],
    Certifications:
    [
      "Six Sigma Green Belt",
      "Foundational C# with Microsoft",
      "Quality Assurance",
      "Relational Database",
    ],
    Theme: new ResumeTheme()
  );
}
