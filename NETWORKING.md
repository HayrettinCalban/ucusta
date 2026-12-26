# Networking Architecture Decision Record

- **Stack:** Existing host-authoritative custom protocol (`Oda.cs` / `Tur.cs` / `Ses.cs`) transported over **Unity Relay + Unity Transport (DTLS)** (`OdaRelay.cs`).
- **Decision Basis:** Keep the existing working 3-player state/voice stack (preserving custom asymmetric voice routing without rewriting gameplay into NGO/Entities) while fulfilling the explicit requirement to connect players online via **Unity Relay Join Codes** instead of manual IPv4 addresses.
- **Installed Packages:**
  - `com.unity.services.relay@1.2.0`
  - `com.unity.services.authentication@3.9.1`
  - `com.unity.transport@6.5.0`
  - `com.unity.services.core@1.19.1` (transitive)
- **Pipelines:**
  - `guvenilirHat`: `FragmentationPipelineStage` + `ReliableSequencedPipelineStage` (`payloadCapacity: 16384`, `windowSize: 128`) for game state snapshots and player commands.
  - `sesHat`: `FragmentationPipelineStage` (unreliable) for 20 ms Opus voice packets without head-of-line blocking.
- **Unity Cloud Project:** `Usta` (`e2db3bd6-f453-4183-b5cf-463336d973c1`), Organization `Hycalbann` (`136ad9ec-a5fc-4496-0000-11404bdc57c8`), COPPA `not_compliant`.
- **Budgets:** 3 players (1 host + 2 Relay clients), compact JSON state snapshots (~30 Hz in-round, ~13 Hz lobby), 48 kHz mono Opus at 48 kbps VBR (50 packets/s during speech). Each message carries a sequence number, the current frame and a redundant previous frame. Clients must run the same voice protocol version.
