# Changelog

## Unreleased — economy and commercial expansion

- Added a one-time new-career starter package offering 50,000 Funds and early rocket technology in exchange for -50 KSP/KSE reputation.
- Reworked the management window into a stock-KSP-inspired four-section interface: Market, Services, Fleet and Companies.
- Added configurable monthly service tariffs and marketing activation for communications, observation, weather, navigation, research and logistics services.
- Added recurring service revenue to the K.S.E. transaction ledger based on marketed services and operational spacecraft.
- Added diversified native commercial contracts for relay deployment, Mun/Minmus landing and exploration, and planetary targets including Duna, Ike and Eve.
- Expanded the company roster with navigation and lunar infrastructure customers.


## Unreleased — contract registration correction

- Added an explicit runtime registration step for all three native K.S.E. contract classes.
- Registration waits until the active stock ContractSystem and its contract type list are available.
- Added Player.log diagnostics to distinguish contract registration from later eligibility or offer-generation problems.
- Updated build configuration, README and troubleshooting notes.

This change addresses the missing Mission Control offers by ensuring K.S.E. contract classes are present in the active ContractSystem.ContractTypes list. It still requires a live KSP 1.12.5 test; source changes alone cannot confirm offer generation.

## Previous unreleased — native market and fleet milestone

- Added native commercial KSP contracts for communications, orbital observation and research-platform deployment.
- Added customer agencies and assigned them to their corresponding commercial contracts.
- Added persistent K.S.E. commercial standing and competitor pressure.
- Added Tracking Station support for manually registered spacecraft and their last-known orbital data.
- Increased the save schema to version 3.