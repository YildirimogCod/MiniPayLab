# MiniPayLab

Checkout & Payment domain'inde (3D Secure, Stok/Kupon, PSP, MockBank, Webhook, Inquiry, Outbox, Telafi/Kurtarma) bilinçli **Kaos Anahtarları (Chaos Switches)** ile gerçek prod hatalarını gözlemleyip Redis ve Kafka ile çözmeye odaklanan mikroservis öğrenme ve kaos laboratuvarı.

## Mimari Genel Bakış

- **4 API + 1 Worker + Shared (.NET 10)**
  - `MiniPayLab.Shared` — Ortak sabitler, `X-Trace-Id` yayılımı ve `LogAi` istemcisi
  - `Checkout.Api` — 3D Checkout Orkestratörü (`http://localhost:5101`)
  - `Inventory.Api` — Stok Rezervasyonu & Kupon (`http://localhost:5102`)
  - `PaymentGateway.Api` — PSP Köprüsü & Webhook Alıcı (`http://localhost:5103`)
  - `MockBank.Api` — Sahte Banka, 3D Ekranı & Webhook Gönderici (`http://localhost:5104`)
  - `Payment.Worker` — Arka Plan İşçisi (Inquiry, Outbox Relay, Telafi)
- **Altyapı & Gözlemlenebilirlik**
  - **PostgreSQL 16** (`Database-per-Service`: `checkout_db`, `inventory_db`, `payment_db`, `mockbank_db`)
  - **Redis** (Idempotency Key, Distributed Lock, TTL, Kaos Flag'leri)
  - **Kafka / Redpanda** (Event Streaming & DLQ)
  - **LogAi** — Merkezi structured log platformu (`http://localhost:5050/api/logs`, ortak `X-Trace-Id`)

## Port Haritası

| Bileşen | Lokal Adres |
| --- | --- |
| `Checkout.Api` | `http://localhost:5101` |
| `Inventory.Api` | `http://localhost:5102` |
| `PaymentGateway.Api` | `http://localhost:5103` |
| `MockBank.Api` | `http://localhost:5104` |
| `LogAi.Api` | `http://localhost:5050` |
