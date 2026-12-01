# Development roadmap

The order is deliberate: establish reliable save data and native game integration first, then connect market offers and fleet services, and only after that let the economy affect career funds.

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
- [x] Native commercial contracts for communications, observation and research
- [x] Company agency definitions for Mission Control attribution
- [x] Persistent commercial-standing score
- [x] First competitor-pressure simulation
- [x] Contract outcome updates to commercial standing
- [x] Tracking Station scene support and registered-vessel overview
- [ ] Verify compilation against a local KSP 1.12.5 installation
- [ ] Test contract discovery, agency display and save/load in-game

## 0.2 — Contracts and customers
- [ ] Add vessel-specific launch identification so pre-existing vessels cannot satisfy new contracts
- [ ] Add hardware requirements for antennas, sensors and payload capabilities
- [ ] Connect native contracts to persistent market-offer records without duplicate payments
- [ ] Add customer-specific relationship history
- [x] Add diversified commercial contracts for Kerbin, Mun, Minmus and selected planetary targets
- [x] Add service catalogue, marketing state and configurable monthly tariffs
- [ ] Add dynamic contract generation based on customer demand
- [ ] Keep stock-generated contracts available

## 0.3 — Economy and competition
- [x] Initial commercial-standing score and competitor pressure
- [x] Add optional new-career starter package
- [ ] Tie the K.S.E. ledger to actual career funds
- [x] Recurring service income and configurable service pricing in the K.S.E. ledger
- [ ] Recurring service income paid directly into stock career Funds
- [ ] Operating expenses
- [ ] Maintenance and replacement costs
- [ ] Market share, service coverage and customer subscriptions
- [ ] More nuanced competitor strategies and company finances

## 0.4 — Spacecraft operations
- [x] Persistent individual spacecraft records
- [x] Last-known orbit and situation fields
- [x] Tracking Station overview for registered spacecraft
- [x] Basic commercial role assignment from the Tracking Station panel
- [ ] Assign a mission in the editor before launch
- [ ] Lock the mission role once the vessel is launched
- [ ] Read antenna and part capabilities from the craft
- [ ] Track service life, capacity and operating condition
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