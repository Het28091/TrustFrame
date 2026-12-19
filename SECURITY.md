# Security and responsible use

## Intended environment

Run the standalone course locally with fictional data. The application is designed for individual learning. Browser-side scores and answer keys are visible and editable by the learner. Do not use them as proof of identity, certification or compliance.

## Controls and limits

- The course uses a loopback listener, a restricted host list, same-origin assets, framing restrictions, a no-referrer policy and a 4 KiB request limit. It uses local HTTP. Do not expose it through a public tunnel or reverse proxy.
- Coding exercises parse a small Boolean grammar. They do not compile or execute arbitrary C# or JavaScript.
- The assistant uses pinned, digest-checked model files and two inference slots. It processes questions locally. Avoid entering credentials, customer records or proprietary material.
- Scores are stored in browser local storage. Other users of the same profile can read or change them.
- The sample API has no fallback signing key. Keep secrets outside source control.
- Supplemental labs deliberately illustrate unsafe behavior. They require explicit development opt-in. Use an isolated disposable environment with no real data, credentials or access to sensitive networks. Do not run shared classes against one lab instance.

## Upgrade notes

Previous development databases may contain predictable demo accounts. Removing automatic account creation does not remove existing records. Start with a fresh isolated database or retire the old accounts before enabling the lab host. Rotate any keys or credentials reused from historical samples. Git history still contains earlier example configuration.

## Verification and reporting

Use the [validation instructions](HOW_TO_RUN.md#validation) after changing dependencies, browser policy or model assets. Dependency audits cover known advisories from the configured sources. The browser checks exercise the standalone course. They do not certify the security of the optional lab and API projects.

Report suspected issues privately to the repository owner. Use GitHub private vulnerability reporting if enabled. Include the affected revision, component and expected behavior. Remove secrets, personal data and real customer records from any evidence.
