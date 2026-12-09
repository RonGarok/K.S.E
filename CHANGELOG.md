# Changelog

## 0.3.0 — DMP multiplayer economy and alliances

### DarkMultiPlayer integration
- Added optional reflection-based integration with DarkMultiPlayer's public DMPModInterface; KSE remains loadable without DMP installed.
- Added player-to-player Funds and Science transfers with unique message IDs and sender-side balance checks.
- Added economic alliances capped at five members, invitations, membership persistence, shared Funds and Science pools, deposits, withdrawals and departure splitting (half to the departing member, half retained by the alliance).
- Added a dedicated multiplayer economy panel and a hide/show control for the KSE interface.
- Bumped the KSE save schema to version 7.
- Note: DMP relays mod messages between clients but does not provide a server-authoritative economy API for third-party mods. This implementation is cooperative-client synchronization, not cheat-proof banking; simultaneous pool operations and hostile clients require a dedicated DMP server-side plugin to guarantee atomic validation.

## 0.2.0 — Economy, career setup and commercial expansion

### Economy and commercial services
- Expanded the native K.S.E. market with configurable service tariffs and marketing activation for communications, observation, weather, navigation, research and logistics.
- Added recurring service revenue based on marketed services and operational spacecraft.
- Added persistent commercial service records, billing state and financial transactions in the K.S.E. ledger.
- Added customer agencies, commercial standing and competitor pressure.
- Expanded the company roster with navigation and lunar infrastructure customers.

### Contracts and missions
- Added Mission Control assignment of saved VAB craft designs to accepted K.S.E. contracts, with save-persistent assignments keyed by the unique contract GUID.
- Expanded VAB craft validation for compact transmitters (100 k–5 M antenna power), deployable solar panels, at least 50 EC of battery capacity, science instruments, engines and landing legs.
- Added hardware diagnostics to contract assignment so missing or oversized equipment is visible before assigning a craft.
- Added an in-game mission guide covering VAB workflow, satellite equipment, deployment and operational checks.
- Added native commercial contracts for communications, orbital observation and research-platform deployment.
- Added relay deployment, Mun and Minmus landing and exploration contracts.
- Expanded planetary exploration targets to include Duna, Ike and Eve, with checks for the actual target-body orbit.
- Required every orbital contract to specify a deterministic body-specific altitude envelope, with three possible orbit classes per target.
- Registered the native K.S.E. contract types with the active stock ContractSystem once it is initialized.
- Added runtime diagnostics to help distinguish contract registration issues from contract eligibility or offer-generation issues.
- Improved KSP body lookup and contract compatibility.

### Career start package
- Added an optional one-time package for new careers: the career balance is set to 50,000 Funds and reputation to -50.
- Added starter technology unlocking for the complete early progression: Start, Basic Rocketry, Engineering 101, General Rocketry, Stability, Survivability, Advanced Rocketry, General Construction, Flight Control, Basic Science and Aerodynamic Systems (including the stock 1.25 m fairing technology).
- Added retry and persistence handling so technology unlocking can wait for the career R&D tree to initialize.

### Interface and fleet
- Restyled the management panel around the active stock KSP GUI skin and facility-specific sections.
- Removed the separate floating KSE launcher button; the contextual panel appears automatically while visiting supported facilities.
- Added Tracking Station support for manually registered spacecraft and their last-known orbital data.

### Save data and reliability
- Disabled the experimental recovery bonus hook: it added Funds on top of stock KSP recovery and did not yet enforce per-part integrity. A proper 60% intact-part reimbursement must replace the stock payout before being enabled.
- Expanded persistent save data for commercial services, startup choices, technology-unlock state and financial transactions.
- Updated the save schema to version 6.
- Improved startup initialization and visibility across supported KSP scenes.

## 0.1.0 — Initial native market and fleet milestone
- Added the initial native commercial market and fleet foundations.
- Added customer agencies and the first communications, orbital observation and research-platform contract concepts.
- Added persistent commercial standing, competitor pressure and Tracking Station vessel records.
