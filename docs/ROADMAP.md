# Development roadmap

The order is deliberate: get reliable save data and game integration first, then connect market offers to native contracts, and only after that let the economy affect career funds.

## 0.1 — Foundation
- [x] Plugin project and repository layout
- [x] Career scenario data node
- [x] Initial company records
- [x] Individual spacecraft records
- [x] Basic in-game management window
- [x] Persistent market offer records
- [x] Basic offer acceptance state
- [x] Transaction ledger for recorded advances
- [x] First native KSP contract type
- [ ] Verify compilation against a local KSP 1.12.5 installation
- [ ] Test contract discovery and save/load in-game

## 0.2 — Contracts and customers
- [ ] Connect market offers to native KSP contract instances
- [ ] Add deadlines, parameters and completion checks
- [ ] Pay advances and final rewards through the KSP career funds system
- [ ] Keep stock-generated contracts available
- [ ] Add persistent customer demand and contract generation rules

## 0.3 — Economy
- [ ] Transaction ledger tied to actual career funds
- [ ] Recurring service income and operating expenses
- [ ] Maintenance and replacement costs
- [ ] Reputation and customer history
- [ ] Market demand affected by available services

## 0.4 — Spacecraft operations
- [ ] Assign a mission in the editor before launch
- [ ] Lock the mission role once the vessel is launched
- [ ] Read antenna and part capabilities from the craft
- [ ] Track orbit, condition, service life and capacity per spacecraft
- [ ] Detect vessel destruction and loss of service

## 0.5 — Commercial services
- [ ] Communications coverage and network capacity
- [ ] Customer subscriptions and demand
- [ ] Observation and scientific data services
- [ ] Navigation and orbital infrastructure contracts

## 1.0 — Career overhaul
- [ ] Full integration with the career economy
- [ ] Dynamic market demand and persistent companies
- [ ] Balancing and performance testing
- [ ] Compatibility notes and release packaging
