<div align="center">

# 📈 Pico Monitor

**A desktop serial monitor and plotter for Raspberry Pi Pico sensors: C++ firmware on one end, an Avalonia app on the other**

*Sensor → RP2040 → USB serial → live chart → SQLite → history and statistics.*

</div>

---

<p align="center">
  <img src="docs/screenshots/live-light.png" alt="Live mode: light sensor plotted in real time" width="820">
</p>

---

## 📖 Table of contents

- [What it does](#-what-it-does)
- [Screenshots](#-screenshots)
- [Features](#-features)
- [Architecture](#-architecture)
- [Serial protocol](#-serial-protocol)
- [Database](#-database)
- [Hardware](#-hardware)
- [Tech stack](#-tech-stack)
- [Getting started](#-getting-started)
- [Project layout](#-project-layout)
- [Known limitations](#-known-limitations)
- [License](#-license)

---

## 🎯 What it does

A Raspberry Pi Pico reads a light, a temperature and a distance sensor and sends the values over USB. Pico Monitor connects to it, asks which sensors it has, plots the selected one live and stores every received sample in a local SQLite database. You can then pick any time range and get the chart back, along with count, min, max and average.

---

## 🖼 Screenshots

### Live mode

| Temperature | Ultrasonic |
|---|---|
| ![Live temperature chart](docs/screenshots/live-temperature.png) | ![Live distance chart](docs/screenshots/live-ultrasonic.png) |

### Historic mode

<p align="center">
  <img src="docs/screenshots/history-light.png" alt="Historic mode: light samples with statistics" width="820">
</p>

| Temperature | Ultrasonic |
|---|---|
| ![Temperature history](docs/screenshots/history-temperature.png) | ![Distance history](docs/screenshots/history-ultrasonic.png) |

---

## ✨ Features

### 🔌 Connection
- Lists available serial ports (on Linux, only `/dev/ttyACM*` and `/dev/ttyUSB*`)
- Verifies the device with a handshake, with a 4-second timeout
- Builds the sensor list from what the device reports
- Reports a lost connection in the status bar and errors as in-app notifications

### 📡 Live
- Real-time chart of the selected sensor, showing the last 120 samples
- List of the 30 most recent readings with units
- Start and stop the live view, or toggle an LED on the board

### 🕓 Historic
- Chart for any sensor and date/time range
- Count, min, max and average, calculated in SQL
- Long ranges are averaged down to about 200 points, so the chart stays readable

### 💾 Storage
- Samples are written in the background, in batches, one transaction per batch
- Timestamps are stored in UTC and shown in local time

---

## 🏗 Architecture

```mermaid
flowchart TD
    FW["RP2040 firmware<br/>UsbHost + ISensor drivers"] <-->|USB serial| SC[SerialConnection]
    SC <--> PD["PicoDevice<br/>handshake, commands, parsing"]
    PD -->|SampleReceived| MVM["MainViewModel<br/>queue + 50 ms UI timer"]
    PD -->|SampleReceived| SR["SampleRecorder<br/>background channel"]
    SR --> REPO["SqlSampleRepository"]
    REPO <--> DB[(SQLite)]
    REPO --> HVM[HistoryViewModel]
    MVM --> UI["MainWindow<br/>LIVE / Historic"]
    HVM --> UI
```

- **The UI never waits for the serial port.** A background task reads lines; samples go into a queue that a timer drains every 50 ms.
- **Plotting and recording are independent.** Both subscribe to the same event. *Stop sampling* pauses the live chart, while recording continues as long as the device is sending.
- **Storage sits behind `ISampleRepository`**, and services are wired together with dependency injection.
- **Firmware sensors share the `ISensor` interface**, so the main loop doesn't depend on a particular sensor.

---

## 📟 Serial protocol

Plain text, one message per line. The device sends data only after a handshake and a sensor selection.

| App sends | Meaning | Device replies |
|---|---|---|
| `'` | Handshake | `r` |
| `S` | List sensors | `S;L;T;U;` |
| `L` / `T` / `U` | Select light / temperature / ultrasonic | A stream of samples |
| `l` | Toggle the LED | nothing |

Samples look like `<code>;<raw value>`, for example `L;1520`. The device sends `E` when a reading fails or a command is unknown. The target rate is one sample every 50 ms; a slow sensor can lower it.

| Code | Sensor | Raw value | Shown as |
|---|---|---|---|
| `L` | LDR | 12-bit ADC, 0–4095 | % |
| `T` | DHT22 | whole degrees | °C |
| `U` | HC-SR04 | centimetres | cm |

---

## 🗄 Database

The app creates `pico.db` in its working directory on first start. It uses WAL mode and enforces foreign keys.

<p align="center">
  <img src="AvaloniaSerDem/db.png" alt="Entity-relationship diagram: Device, Sensor, SensorType, Sample" width="600">
</p>

---

## 🔧 Hardware

| Part | Pico pin |
|---|---|
| LDR (voltage divider) | GPIO 26 / ADC0 |
| DHT22 data | GPIO 15 |
| HC-SR04 TRIG | GPIO 14 |
| HC-SR04 ECHO | GPIO 13 |
| LED (with resistor) | GPIO 1 |

z
Pins are set in [`rp2040/main.cpp`](rp2040/main.cpp).

---

## 🧰 Tech stack

| Layer | Technology |
|---|---|
| Desktop app | C#, .NET 10, [Avalonia 12](https://avaloniaui.net/) |
| MVVM | [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet) |
| Charts | [LiveCharts2](https://github.com/beto-rodriguez/LiveCharts2) |
| Theme | [Material3Expressive.Avalonia](https://github.com/Shirasagi0012/Material3Expressive.Avalonia) |
| Database | SQLite via `Microsoft.Data.Sqlite` |
| Serial | `System.IO.Ports` |
| Firmware | C++, [Pico SDK](https://github.com/raspberrypi/pico-sdk), CMake |
| DHT22 driver | [pico_dht](https://github.com/vmilea/pico_dht) (included in the repository) |

---

## 🚀 Getting started

### Prerequisites

- **App:** [.NET 10 SDK](https://dotnet.microsoft.com/download), Linux with a Wayland session
- **Firmware:** Pico SDK, `arm-none-eabi-gcc`, CMake ≥ 3.25, Ninja and, for flashing from the command line, `picotool`

```bash
git clone https://github.com/SegFaultTeam/Serial_Port_Plotter.git
cd Serial_Port_Plotter
```

### 1. Flash the firmware

```bash
cd rp2040
export PICO_SDK_PATH=/path/to/pico-sdk
cmake --preset er
cmake --build build --target load
```

Without `picotool`, run `cmake --build build`, then hold **BOOTSEL** while plugging in the Pico and copy `build/rp2040.uf2` to the drive that appears.

### 2. Run the app

From the repository root:

```bash
cd AvaloniaSerDem
dotnet run
```

### 3. Use it

1. Choose the port (usually `/dev/ttyACM0`), enter a baud rate and press **Connect**. USB serial ignores the baud rate, so any positive number works, e.g. `115200`.
2. Select a sensor and press **Start sampling**.
3. Open **Historic**, choose a sensor and time range, and press **Load**.

> If the port is not accessible, add your user to the serial group (`dialout` on Debian/Ubuntu, `uucp` on Arch) and log in again.

---

## 📂 Project layout

```
Serial_Port_Plotter/
├── AvaloniaSerDem/        # desktop app
│   ├── Models/            # samples, SampleFactory, statistics
│   ├── Services/          # serial port, device protocol, recorder, SQLite repository
│   ├── ViewModels/        # live and historic logic
│   └── Views/             # main window
├── rp2040/                # Pico firmware
│   ├── UsbHost/           # connection state machine and commands
│   ├── sensors/           # LDR, DHT22 and HC-SR04 drivers
│   ├── ext/pico_dht/      # third-party DHT library
│   └── main.cpp           # pins and sensor setup
└── docs/screenshots/
```

---

## 🚧 Known limitations

- Only one sensor is streamed at a time.
- The firmware sends temperature as whole degrees.
- Distance is capped at 200 cm.
- The app is developed on Linux; other systems are untested.
- There are no automated tests yet.

---

## 📄 License

Distributed under the **MIT License**. See [`LICENSE`](LICENSE).
