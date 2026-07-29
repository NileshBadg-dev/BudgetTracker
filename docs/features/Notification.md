# Notification Module

## Purpose

Notify users about important events in the application.

The notification system should improve user experience by informing users about actions that require their attention.

---

## Features

- Create Notification
- Get User Notifications
- Mark Notification as Read
- Mark All Notifications as Read
- Delete Notification
- Get Unread Notification Count

---

## Notification Types

- Success
- Information
- Warning
- Error

Business Notifications

- New Expense Added
- Expense Updated
- Expense Deleted
- Income Added
- Income Updated
- Income Deleted
- Monthly Budget Exceeded
- Low Balance Warning
- Password Changed
- Login From New Device

---

## Notification Channels

Current Version

- In-App Notification

Future Enhancements

- Email
- SMS
- Push Notification
- Microsoft Teams
- Slack

---

## Fields

Id

UserId

Title

Message

NotificationType

IsRead

CreatedOn

ReadOn

---

## APIs

POST /api/notifications

GET /api/notifications

GET /api/notifications/unread

PUT /api/notifications/{id}/read

PUT /api/notifications/read-all

DELETE /api/notifications/{id}

---

## Validation

Title is required.

Message is required.

UserId is required.

NotificationType is required.

---

## Business Rules

Only the owner can view their notifications.

Notifications are ordered by CreatedOn descending.

Unread notifications appear first.

Read notifications are retained until deleted.

---

## Security

Only authenticated users can access notifications.

Users cannot access another user's notifications.

---

## Future Scope

Email Notifications

SMS Notifications

Push Notifications

SignalR Real-time Notifications

Notification Preferences