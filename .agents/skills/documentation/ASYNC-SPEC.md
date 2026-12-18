Branch reference for repositories using third-party APIs, webhooks, queues, cron jobs, or event pub/sub channels.

## Extraction

Scan outbound HTTP/SDK clients, webhook handlers, queue producers/consumers, scheduled jobs, and event emitters/listeners. Record each integration or channel, its direction (`outbound`, `inbound`, `pubsub`, `schedule`), trigger/schedule expression, and participating `moduleId`s.

## Schema extension

Add to `REPO_DATA` and append `"async"` to `meta.branches`:

```json
{
  "async": {
    "integrations": [
      { "id": "", "name": "", "kind": "third-party-api|webhook", "direction": "outbound|inbound", "moduleIds": [], "summary": "" }
    ],
    "channels": [
      { "id": "", "name": "", "kind": "queue|pubsub|cron", "schedule": "", "producers": [], "consumers": [], "summary": "" }
    ]
  }
}
```

## View: Integrations & Async

- Add an **Integrations & Async** tab to the navigation bar.
- Render a producer-to-consumer flow diagram for queues, pub/sub topics, and cron jobs alongside a filterable table of third-party APIs and webhooks, with every module reference opening the detail drawer.
