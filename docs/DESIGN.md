# Design notes

## The basic idea

K.S.E. changes the career layer around the space programme, rather than replacing the spacecraft-building side of KSP. Stock contracts remain in the game. K.S.E. adds customers, commercial work and ongoing services alongside them.

The market is a mix of permanent organisations and generated demand. A few companies should have an identity and a history; the actual work they offer should change as the game develops and as the player supplies services.

## Companies and commercial standing

Companies are persistent save-game records. Each one has a sector, available budget and competitive rating. The player's K.S.E. commercial standing is stored separately on a 0–100 scale. It is not the stock KSP reputation currency.

Successful K.S.E. contracts improve the player's commercial standing. Failed contracts reduce it. A basic monthly simulation allows stronger competitors to improve their rating and, when they become sufficiently dominant, gradually erode the player's standing. This is only an initial pressure model; future versions should calculate actual market share, service coverage, customer demand and contract availability.

## Spacecraft

A spacecraft is tracked on its own record, not just as a member of a constellation. The record stores its assigned role, operational state and last known orbit information.

The current implementation registers a vessel manually from Flight and exposes registered spacecraft in a compact Tracking Station panel. The panel refreshes data when the vessel is available through KSP's loaded vessel list; otherwise it preserves the last known values. It does not replace the stock Tracking Station vessel list.

The finished design still aims to select the commercial mission in the editor before launch and lock that role after launch. The current panel allows role changes as a development convenience.

## Contracts

K.S.E. adds native KSP Contract subclasses, so the commercial missions use the same Mission Control and contract-detail flow as stock missions. Company agencies are declared through KSP agency config nodes and assigned to the contracts.

The current commercial contracts cover basic orbital deployment for communications, observation and research customers. Their objectives currently check orbital situation only. Hardware, vessel launch identity, sensor capability and service-quality checks remain future work.

The separate prototype market-offer records are not yet linked to the native contracts. They must be linked carefully so that the local ledger and KSP's built-in advance/reward handling never pay the same contract twice.

## Economy

The long-term economy includes one-off contract payments and recurring service income. It also needs costs: maintenance, replacement, operations and penalties where appropriate. Revenue should be based on actual service quality and availability, not simply on the number of parts launched.

## Career saves

The intended supported path is a new career created with K.S.E. installed. The mod is not designed to retrofit a career that has already progressed without it. Save data is versioned; new fields use defaults when loading older K.S.E. scenario nodes.