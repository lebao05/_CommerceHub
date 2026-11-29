# Notification Service — Database Design

**Database:** `notificationdb`  
**Owner:** `Notification.Service`

The initial schema covers notification delivery, preferences, templates,
provider retries, inbound-event idempotency, and push-device registration.
Campaign management and open/click/bounce analytics are intentionally outside
this core model.

## Tables

### `notifications`

One queued or delivered message to one recipient on one channel. User IDs are
references to the identity system and intentionally have no cross-database
foreign key. Rendered content is stored as a snapshot so later template
changes do not alter existing messages.

Important fields include:

- Recipient user ID, address, and optional display name.
- Category and channel (`email`, `sms`, or `push`).
- Optional template ID, idempotency key, subject, title, body, and JSON payload.
- Status (`queued`, `sending`, `sent`, `delivered`, `failed`, or `skipped`),
  retry count, next attempt time, provider message ID, and failure reason.
- Security-sensitive flag and scheduled/sent/delivered timestamps.

The nullable idempotency key is unique when provided. A filtered status/time
index supports workers polling queued messages.

### `notification_templates`

Versioned content by template key, channel, and locale. That combination plus
version is unique. Templates can be disabled without deleting notification
history.

### `notification_preferences`

One preference per user, channel, and category. This supports channel-specific
choices such as email order updates versus SMS promotions. User IDs are not
foreign keys to another service's database.

### `notification_delivery_attempts`

Append-only provider attempt records associated with a notification. Each
attempt has a sequence number, provider, outcome, provider message ID, error
details, and start/completion timestamps.

### `notification_devices`

Push-device tokens registered to a user, with provider, platform, active
state, and last-seen timestamp. Tokens are unique and should be treated as
sensitive data.

### `processed_messages`

Inbound event idempotency, keyed by consumer and event ID so independent
consumers can process the same event once each.

## Connection configuration

Set `ConnectionStrings__NotificationDb` for the API and EF Core tools. The
database is not created by this migration; create `notificationdb` first.
