# Design notes

## The basic idea

K.S.E. changes the career layer around the space programme, rather than replacing the spacecraft-building side of KSP. Stock contracts remain in the game. K.S.E. adds customers, commercial work and ongoing services alongside them.

The market is a mix of permanent organisations and generated demand. A few companies should have an identity and a history; the actual work they offer should change as the game develops and as the player supplies services.

## Companies

Companies are persistent save-game records. Each one has a sector, available budget and reputation value. The initial list is deliberately small and generic. Later versions can add demand profiles, preferred orbits, contract types and customer relationships.

## Spacecraft

A spacecraft is tracked on its own record, not just as a member of a constellation. The record is intended to hold its assigned mission, hardware capability, operational state, service capacity and running costs.

A key rule for the finished design: mission selection happens in the editor, before launch. Launching the craft commits it to that role. A satellite launched for imaging should not become an internet satellite later just because it has an antenna available.

The current 0.1 foundation only has manual vessel registration. It is a temporary test interface, not the final mission assignment workflow.

## Contracts

K.S.E. should add contracts without silently deleting the game's existing generated contracts. The stock contract system remains responsible for its own offers and completion. K.S.E. contracts will be implemented as native KSP contracts where practical, with their own requirements and customer data.

## Economy

The long-term economy includes one-off contract payments and recurring service income. It also needs costs: maintenance, replacement, operations and penalties where appropriate. Revenue should be based on actual service quality and availability, not simply on the number of parts launched.

## Career saves

The intended supported path is a new career created with K.S.E. installed. The mod is not designed to retrofit a career that has already progressed without it. Save data will be versioned so future releases can migrate K.S.E.'s own records safely.
