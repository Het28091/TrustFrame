// Title, principle, excerpts, scenario, outcomes, question, options, answer index, rationale.
export const year = 2025;
export const lessons = [
  [
    "Broken access control",
    "Signing in proves identity. Each record still needs an ownership or permission check using the authenticated identity.",
    "db.Files.Single(f => f.Id == id)",
    "db.Files.SingleOrDefault(f =>\n    f.Id == id &&\n    f.OwnerId == currentUserId)",
    "Lee requests a private file owned by Jo.",
    "The lookup returns Jo’s file because its ID matches.",
    "The query finds no file for Lee. Return a generic missing response.",
    "Where should the owner ID come from?",
    [
      "The request body",
      "The authenticated principal",
      "A hidden form field"
    ],
    1,
    "The server establishes identity. A user can change form values."
  ],
  [
    "Security misconfiguration",
    "Diagnostic pages may include stack traces and internal paths. Restrict detailed errors to development.",
    "app.UseDeveloperExceptionPage();",
    "if (app.Environment.IsDevelopment())\n    app.UseDeveloperExceptionPage();\nelse\n    app.UseExceptionHandler(\"/error\");",
    "A production request encounters an unexpected exception.",
    "The response may disclose implementation details.",
    "A generic handler returns a safe error and a reference for support.",
    "Where do diagnostic details belong?",
    [
      "The page source",
      "A response header",
      "Restricted, redacted server logs"
    ],
    2,
    "Support can correlate an incident by reference without sharing internal details with the browser."
  ],
  [
    "Software supply chain failures",
    "A release inherits trust from its build environment, dependency sources and publishing process. Pin approved inputs and verify where the artifact was built.",
    "Publish(build.Output);",
    "RequireLockedRestore(build);\nRequireTrustedProvenance(build);\nPublish(build.Output);",
    "The release uses a known package version but came from an unapproved builder.",
    "The pipeline accepts the output based on its name alone.",
    "The release pauses until the build identity and artifact digest match trusted evidence.",
    "What evidence ties the artifact to an approved build?",
    [
      "A matching filename",
      "A passing UI test",
      "Verified provenance bound to its digest"
    ],
    2,
    "The release policy checks both the builder identity and the exact output. A version label alone cannot establish either."
  ],
  [
    "Cryptographic failures",
    "A private note stored as readable text is exposed in a database export. Protect the stored value and control access to the key ring separately.",
    "row.Note = note;",
    "var protector = provider\n    .CreateProtector(\"Notes.v1\");\nrow.Note = protector.Protect(note);",
    "A support engineer receives a database export without the key ring.",
    "The export includes readable notes.",
    "The export contains protected values. The application needs its original keys and purpose to read them.",
    "What must survive a redeployment?",
    [
      "Only the database",
      "A cached copy of each note",
      "The protected key ring and matching purpose"
    ],
    2,
    "Durable keys and a consistent application identity and purpose allow authorized recovery."
  ],
  [
    "Injection",
    "Queries should keep user values separate from SQL syntax. Parameter binding lets the database treat names as data.",
    "var sql = \"SELECT * FROM People \" +\n    \"WHERE Name='\" + name + \"'\";",
    "var people = db.People\n    .Where(p => p.Name == name);",
    "A customer searches for O’Neil using a straight apostrophe.",
    "The quote interrupts the assembled SQL string and the search fails.",
    "EF Core binds the captured name as a value and searches for the full surname.",
    "How should a selectable sort column be handled?",
    [
      "Map known choices to LINQ expressions",
      "Join the submitted text to SQL",
      "Only check the length"
    ],
    0,
    "Identifiers affect query structure. Map each permitted choice to a fixed expression."
  ],
  [
    "Insecure design",
    "A redemption limit must hold even when two requests arrive together. Enforce the invariant in one database operation.",
    "if (coupon.Active)\n    GrantCredit();",
    "var changed = await db.Coupons\n    .Where(c => c.Id == id && c.Active)\n    .ExecuteUpdateAsync(s =>\n        s.SetProperty(c => c.Active, false));",
    "Two checkouts redeem the same single-use coupon.",
    "Both can observe an active coupon and grant credit.",
    "Only one update changes a row. Grant credit only for that update, inside the same transaction.",
    "What if granting credit fails?",
    [
      "Ignore the error",
      "Roll back the transaction",
      "Mark the coupon used anyway"
    ],
    1,
    "Consumption and credit must succeed together or both roll back."
  ],
  [
    "Authentication failures",
    "Use the identity framework’s failure tracking and configure lockout limits. Combine this with rate limits and multi-factor authentication.",
    "await signIn.PasswordSignInAsync(\n    user, password, false, false);",
    "await signIn.PasswordSignInAsync(\n    user, password, false,\n    lockoutOnFailure: true);",
    "An eligible account reaches its configured failure threshold.",
    "This sign-in path does not count failures toward lockout.",
    "Identity applies the configured temporary lockout. Keep public error messages generic.",
    "Which control adds independent proof of identity?",
    [
      "A longer username",
      "A second factor",
      "A detailed failure message"
    ],
    1,
    "A second factor requires additional proof beyond knowing the password."
  ],
  [
    "Software or data integrity failures",
    "Verify release artifacts against an independently trusted publisher policy before installation. Treat the verification step as mandatory.",
    "Install(package);",
    "if (!policy.VerifySignature(package))\n    throw new InvalidDataException();\nInstall(package);",
    "A release arrives without a recognized publisher signature.",
    "The installer accepts an unverified release.",
    "The policy rejects the package before installation.",
    "Who defines trusted publishers?",
    [
      "The incoming archive",
      "The download filename",
      "The deployment team through protected configuration"
    ],
    2,
    "Trust decisions must come from configuration controlled separately from the artifact."
  ],
  [
    "Security logging and alerting failures",
    "A useful event must reach someone who can act. Group repeated failures by service, set an actionable threshold and test the notification route.",
    "logger.LogWarning(\"Export denied\");",
    "denials.Add(1);\nlogger.LogWarning(\n    \"Export denied {Trace}\", traceId);",
    "Twenty denials occur in a minute while the support queue is empty.",
    "The events remain in storage until someone checks manually.",
    "A configured monitor on the counter alerts the on-call team. Trace references support investigation.",
    "How do you check that the alert works end to end?",
    [
      "Count log files",
      "Send a labeled test event and confirm delivery",
      "Add more personal details"
    ],
    1,
    "Confirm delivery, acknowledgment and routing with a controlled test. A counter alone cannot notify anyone."
  ],
  [
    "Mishandling of exceptional conditions",
    "Decide in advance what happens if a dependency fails. Keep protected operations closed, preserve consistent state and distinguish outages from policy denials.",
    "catch (TimeoutException) {\n    return Allow();\n}",
    "catch (TimeoutException) {\n    return Results.StatusCode(503);\n}",
    "A permission service times out before a payroll export.",
    "The export starts without a permission decision.",
    "The operation stops before any file is written. The caller receives a temporary failure.",
    "What should an outage test verify?",
    [
      "No file was created and a retry is safe",
      "The export always runs",
      "The caller sees a stack trace"
    ],
    0,
    "Assert both the response and the absence of side effects. Record a safe diagnostic event."
  ]
];
